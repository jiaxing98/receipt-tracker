-- Shops issue receipts to customers.
--
-- * merchants.owner_user_id: the account that created the merchant (a shop).
--   Only the owner can issue receipts for it. Existing merchants have no owner.
-- * receipts.issued: a receipt issued by a shop. Its user_id is NULL until it is
--   assigned to a customer (by member number), and the shop keeps seeing it.
--   Personal receipts (issued = false) work as before: user_id is the owner.
-- * receipts.external_id: the client's own id. Creating the same receipt twice
--   returns the first one instead of a duplicate.
-- * receipts.updated_at: set when a receipt is created or assigned, for
--   "what's new since" lists.
-- * members: one member number per user (8 digits, the last a Luhn check digit),
--   shown as a barcode in the app and scanned at the till.

ALTER TABLE merchants ADD COLUMN owner_user_id text NULL;
ALTER TABLE merchants ADD CONSTRAINT fk_merchants_owner FOREIGN KEY (owner_user_id) REFERENCES "AspNetUsers" ("Id");
CREATE INDEX ix_merchants_owner_user_id ON merchants (owner_user_id);

ALTER TABLE receipts ALTER COLUMN user_id DROP NOT NULL;
ALTER TABLE receipts ADD COLUMN external_id text NULL;
ALTER TABLE receipts ADD COLUMN issued boolean NOT NULL DEFAULT false;
ALTER TABLE receipts ADD COLUMN updated_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP;
UPDATE receipts SET updated_at = created_at;
ALTER TABLE receipts ADD CONSTRAINT ck_receipts_owner CHECK (issued OR user_id IS NOT NULL);

CREATE UNIQUE INDEX ux_receipts_issued_external_id ON receipts (merchant_id, external_id)
    WHERE issued AND external_id IS NOT NULL;
CREATE UNIQUE INDEX ux_receipts_personal_external_id ON receipts (user_id, external_id)
    WHERE NOT issued AND external_id IS NOT NULL;
CREATE INDEX ix_receipts_user_id_updated_at ON receipts (user_id, updated_at);

CREATE TABLE members (
    member_no text NOT NULL,
    user_id text NOT NULL,
    created_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_members PRIMARY KEY (member_no),
    CONSTRAINT ux_members_user_id UNIQUE (user_id),
    CONSTRAINT fk_members_users FOREIGN KEY (user_id) REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE,
    CONSTRAINT ck_members_member_no CHECK (member_no ~ '^[0-9]{8}$')
);

-- These return different columns now, so they are replaced.
DROP FUNCTION sp_create_merchant(text);
DROP FUNCTION sp_list_receipts(text);
DROP FUNCTION sp_create_receipt(text, integer, text);
DROP FUNCTION sp_get_receipt(integer, text);

-- ---- merchants -------------------------------------------------------------

CREATE FUNCTION sp_create_merchant(p_merchant_name text, p_owner_user_id text)
RETURNS TABLE ("MerchantId" integer, "MerchantUid" uuid, "MerchantName" text, "CreatedAt" timestamptz)
LANGUAGE sql AS $$
    INSERT INTO merchants AS m (merchant_name, owner_user_id) VALUES (p_merchant_name, p_owner_user_id)
    RETURNING m.merchant_id, m.merchant_uid, m.merchant_name, m.created_at;
$$;

CREATE FUNCTION sp_list_owned_merchants(p_owner_user_id text)
RETURNS TABLE ("MerchantId" integer, "MerchantUid" uuid, "MerchantName" text, "CreatedAt" timestamptz)
LANGUAGE sql STABLE AS $$
    SELECT m.merchant_id, m.merchant_uid, m.merchant_name, m.created_at
    FROM merchants AS m WHERE m.owner_user_id = p_owner_user_id
    ORDER BY m.merchant_id;
$$;

CREATE FUNCTION sp_is_merchant_owner(p_merchant_id integer, p_user_id text)
RETURNS boolean
LANGUAGE sql STABLE AS $$
    SELECT EXISTS (SELECT 1 FROM merchants AS m WHERE m.merchant_id = p_merchant_id AND m.owner_user_id = p_user_id);
$$;

-- ---- a customer's own receipts ---------------------------------------------
-- Columns: ReceiptId, ReceiptUid, UserId, MerchantId, Content, ExternalId,
-- Issued, Assigned, CreatedAt, UpdatedAt (+ Created when saving).

CREATE FUNCTION sp_list_receipts(p_user_id text, p_since timestamptz)
RETURNS TABLE ("ReceiptId" integer, "ReceiptUid" uuid, "UserId" text, "MerchantId" integer, "Content" text,
               "ExternalId" text, "Issued" boolean, "Assigned" boolean, "CreatedAt" timestamptz, "UpdatedAt" timestamptz)
LANGUAGE sql STABLE AS $$
    SELECT r.receipt_id, r.receipt_uid, r.user_id, r.merchant_id, r.content,
           r.external_id, r.issued, true, r.created_at, r.updated_at
    FROM receipts AS r
    WHERE r.user_id = p_user_id AND (p_since IS NULL OR r.updated_at > p_since)
    ORDER BY r.created_at DESC, r.receipt_id DESC;
$$;

CREATE FUNCTION sp_get_receipt(p_receipt_id integer, p_user_id text)
RETURNS TABLE ("ReceiptId" integer, "ReceiptUid" uuid, "UserId" text, "MerchantId" integer, "Content" text,
               "ExternalId" text, "Issued" boolean, "Assigned" boolean, "CreatedAt" timestamptz, "UpdatedAt" timestamptz)
LANGUAGE sql STABLE AS $$
    SELECT r.receipt_id, r.receipt_uid, r.user_id, r.merchant_id, r.content,
           r.external_id, r.issued, true, r.created_at, r.updated_at
    FROM receipts AS r WHERE r.receipt_id = p_receipt_id AND r.user_id = p_user_id;
$$;

-- Returns the new receipt (Created = true), or the one already saved with the
-- same external id (Created = false).
CREATE FUNCTION sp_create_receipt(p_user_id text, p_merchant_id integer, p_content text, p_external_id text)
RETURNS TABLE ("ReceiptId" integer, "ReceiptUid" uuid, "UserId" text, "MerchantId" integer, "Content" text,
               "ExternalId" text, "Issued" boolean, "Assigned" boolean, "CreatedAt" timestamptz, "UpdatedAt" timestamptz,
               "Created" boolean)
LANGUAGE sql AS $$
    WITH ins AS (
        INSERT INTO receipts AS r (user_id, merchant_id, content, external_id)
        VALUES (p_user_id, p_merchant_id, p_content, p_external_id)
        ON CONFLICT (user_id, external_id) WHERE NOT issued AND external_id IS NOT NULL DO NOTHING
        RETURNING r.*
    )
    SELECT ins.receipt_id, ins.receipt_uid, ins.user_id, ins.merchant_id, ins.content,
           ins.external_id, ins.issued, true, ins.created_at, ins.updated_at, true
    FROM ins
    UNION ALL
    SELECT r.receipt_id, r.receipt_uid, r.user_id, r.merchant_id, r.content,
           r.external_id, r.issued, true, r.created_at, r.updated_at, false
    FROM receipts AS r
    WHERE r.user_id = p_user_id AND r.external_id = p_external_id AND NOT r.issued
      AND NOT EXISTS (SELECT 1 FROM ins);
$$;

-- A customer deletes a receipt: their own copy is deleted; a shop-issued one is
-- only taken out of their account (the shop keeps its record).
CREATE FUNCTION sp_delete_receipt(p_receipt_id integer, p_user_id text)
RETURNS boolean
LANGUAGE sql AS $$
    WITH unassigned AS (
        UPDATE receipts AS r SET user_id = NULL, updated_at = CURRENT_TIMESTAMP
        WHERE r.receipt_id = p_receipt_id AND r.user_id = p_user_id AND r.issued
        RETURNING 1
    ), deleted AS (
        DELETE FROM receipts AS r
        WHERE r.receipt_id = p_receipt_id AND r.user_id = p_user_id AND NOT r.issued
        RETURNING 1
    )
    SELECT EXISTS (SELECT 1 FROM unassigned) OR EXISTS (SELECT 1 FROM deleted);
$$;

-- ---- receipts issued by a shop ---------------------------------------------
-- UserId is always NULL here: a shop sees whether a receipt is assigned, not to whom.

CREATE FUNCTION sp_issue_receipt(p_merchant_id integer, p_content text, p_external_id text)
RETURNS TABLE ("ReceiptId" integer, "ReceiptUid" uuid, "UserId" text, "MerchantId" integer, "Content" text,
               "ExternalId" text, "Issued" boolean, "Assigned" boolean, "CreatedAt" timestamptz, "UpdatedAt" timestamptz,
               "Created" boolean)
LANGUAGE sql AS $$
    WITH ins AS (
        INSERT INTO receipts AS r (user_id, merchant_id, content, external_id, issued)
        VALUES (NULL, p_merchant_id, p_content, p_external_id, true)
        ON CONFLICT (merchant_id, external_id) WHERE issued AND external_id IS NOT NULL DO NOTHING
        RETURNING r.*
    )
    SELECT ins.receipt_id, ins.receipt_uid, NULL::text, ins.merchant_id, ins.content,
           ins.external_id, ins.issued, ins.user_id IS NOT NULL, ins.created_at, ins.updated_at, true
    FROM ins
    UNION ALL
    SELECT r.receipt_id, r.receipt_uid, NULL::text, r.merchant_id, r.content,
           r.external_id, r.issued, r.user_id IS NOT NULL, r.created_at, r.updated_at, false
    FROM receipts AS r
    WHERE r.merchant_id = p_merchant_id AND r.external_id = p_external_id AND r.issued
      AND NOT EXISTS (SELECT 1 FROM ins);
$$;

CREATE FUNCTION sp_list_issued_receipts(p_merchant_id integer, p_since timestamptz)
RETURNS TABLE ("ReceiptId" integer, "ReceiptUid" uuid, "UserId" text, "MerchantId" integer, "Content" text,
               "ExternalId" text, "Issued" boolean, "Assigned" boolean, "CreatedAt" timestamptz, "UpdatedAt" timestamptz)
LANGUAGE sql STABLE AS $$
    SELECT r.receipt_id, r.receipt_uid, NULL::text, r.merchant_id, r.content,
           r.external_id, r.issued, r.user_id IS NOT NULL, r.created_at, r.updated_at
    FROM receipts AS r
    WHERE r.merchant_id = p_merchant_id AND r.issued AND (p_since IS NULL OR r.updated_at > p_since)
    ORDER BY r.created_at DESC, r.receipt_id DESC;
$$;

-- Gives an issued receipt to a customer. No row = not found, or already
-- assigned to someone else. Assigning to the same customer again is a no-op.
CREATE FUNCTION sp_assign_receipt(p_merchant_id integer, p_receipt_id integer, p_user_id text)
RETURNS TABLE ("ReceiptId" integer, "ReceiptUid" uuid, "UserId" text, "MerchantId" integer, "Content" text,
               "ExternalId" text, "Issued" boolean, "Assigned" boolean, "CreatedAt" timestamptz, "UpdatedAt" timestamptz)
LANGUAGE sql AS $$
    UPDATE receipts AS r
    SET user_id = p_user_id,
        updated_at = CASE WHEN r.user_id IS NULL THEN CURRENT_TIMESTAMP ELSE r.updated_at END
    WHERE r.receipt_id = p_receipt_id AND r.merchant_id = p_merchant_id AND r.issued
      AND (r.user_id IS NULL OR r.user_id = p_user_id)
    RETURNING r.receipt_id, r.receipt_uid, NULL::text, r.merchant_id, r.content,
              r.external_id, r.issued, true, r.created_at, r.updated_at;
$$;

CREATE FUNCTION sp_issued_receipt_exists(p_merchant_id integer, p_receipt_id integer)
RETURNS boolean
LANGUAGE sql STABLE AS $$
    SELECT EXISTS (SELECT 1 FROM receipts AS r
                   WHERE r.receipt_id = p_receipt_id AND r.merchant_id = p_merchant_id AND r.issued);
$$;

-- ---- members ---------------------------------------------------------------

CREATE FUNCTION sp_get_member(p_user_id text)
RETURNS TABLE ("MemberNo" text, "CreatedAt" timestamptz)
LANGUAGE sql STABLE AS $$
    SELECT m.member_no, m.created_at FROM members AS m WHERE m.user_id = p_user_id;
$$;

-- No row when the number is taken or the user already has one (the caller retries).
CREATE FUNCTION sp_create_member(p_user_id text, p_member_no text)
RETURNS TABLE ("MemberNo" text, "CreatedAt" timestamptz)
LANGUAGE sql AS $$
    INSERT INTO members AS m (member_no, user_id) VALUES (p_member_no, p_user_id)
    ON CONFLICT DO NOTHING
    RETURNING m.member_no, m.created_at;
$$;

CREATE FUNCTION sp_find_member_user(p_member_no text)
RETURNS text
LANGUAGE sql STABLE AS $$
    SELECT m.user_id FROM members AS m WHERE m.member_no = p_member_no;
$$;
