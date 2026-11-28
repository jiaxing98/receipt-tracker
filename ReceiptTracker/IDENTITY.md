# Identity API

Apply the DbUp scripts before starting the API (see `../ReceiptTracker.DbUp/README.md`).
Run the API with its HTTPS profile and use the register and login examples in
`ReceiptTracker.http`. Login returns an Identity bearer token by default; use it as a
Bearer token for protected endpoints such as `/api/v1/auth/manage/info`. These tokens are
proprietary Identity tokens, not JWTs or an OpenID Connect implementation. Cookie
login is also available with the `useCookies=true` login query parameter.

`MapIdentityApi` in `Program.cs` provides `POST /api/v1/auth/login` and
`POST /api/v1/auth/refresh`; they are not controller actions. A successful login
returns an access token and a refresh token. Send the access token as a Bearer token,
and send the refresh token as `{ "refreshToken": "..." }` to the refresh endpoint
to obtain a new token pair. See `ReceiptTracker.http` for request examples.

The built-in endpoints include password reset and email confirmation, but no real email
sender is configured, so those email-dependent flows are not usable yet. Registration
does not require a confirmed email by default. Configure an email sender and confirmation
policy before relying on them. Configure persistent, shared Data Protection keys for
deployments where tokens and cookies must survive restarts or work across instances.
Protect application endpoints explicitly with authorization; the existing weather endpoint
remains public.

All Identity API routes share a per-IP fixed-window limit (30 requests per 60 seconds by
default), configured in `appsettings.json` under `RateLimitingMiddlewares:Identity`. Exceeded requests
receive HTTP 429. This limiter is per application instance and is not a substitute for
account lockout or edge protection. If deployed behind a reverse proxy, configure trusted
forwarded headers or rate-limit at the trusted proxy; otherwise clients may share the
proxy's IP address. Never trust forwarded IP headers from arbitrary clients.
