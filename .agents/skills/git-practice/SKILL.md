
---
name: git-practice
description: >
  Prepare, validate, create, and amend Git commits following
  standardized commit message conventions. Use when writing
  commit messages, reviewing staged changes, creating commits,
  amending commits, or referencing issues, tasks, and work items
  from any issue tracking platform.
---

# Git Practice

## Purpose

Maintain consistent, meaningful, and traceable Git commit
history across software projects, independently of Git hosting
providers and issue tracking platforms.

## Principles

- Write clear and meaningful commit messages.
- Keep each commit focused on a single logical change.
- Maintain traceability between commits and requirements.
- Preserve existing Git history whenever possible.
- Respect project-specific conventions.
- Do not perform unauthorized Git operations.

## Configuration

Read project-specific instructions from `AGENTS.md` or other
applicable repository configuration files.

Supported configuration:

- Issue tracking platform
- Issue reference format
- Issue reference requirement
- Commit scope conventions
- Branch naming conventions

Follow explicit project-specific conventions when they differ
from the defaults defined in this skill.

Do not assume the Git hosting provider is also the issue
tracking platform.

## Commit Message Format

Follow this structure:

```text
<type>[(scope)]: <Description>

<Optional body>

<Optional footers>
```

When a reusable starting point is useful, adapt
[the commit-message template](assets/git-practice-template.md).
Do not copy its placeholders into a final commit message.

## Commit Message Rules

### Subject

- Keep the complete subject within 50 characters.
- Keep the type lowercase.
- Capitalize the description's first word.
- Start the description with an imperative verb, such as
  Add, Fix, Remove, Extract, or Refactor.
- Omit the subject's trailing period.
- Describe the actual change.
- Avoid vague descriptions such as "Update stuff".
- Include a scope when it provides meaningful context.
- Follow existing scope conventions when available.

### Body

- Separate the subject and body with a blank line.
- Wrap body lines at 72 characters.
- Explain what changed and why.
- Focus on the motivation and consequences of the change.
- Avoid repeating information already stated in the subject.
- Omit the body when the subject provides sufficient context.
- Do not invent motivations or implementation details.

### Footers

- Separate footers from the preceding content with a blank line.
- Include issue references when relevant.
- Follow the project's configured issue reference format.
- Preserve relevant existing footers when amending commits.
- Do not invent issue references.

## Commit Types

| Type | Purpose |
| --- | --- |
| feat | New functionality |
| fix | Bug correction |
| refactor | Restructuring without behavior changes |
| perf | Performance improvement |
| docs | Documentation |
| style | Formatting only |
| test | Test additions or corrections |
| build | Build tooling or dependencies |
| ci | Continuous integration |
| ops | Infrastructure or deployment |
| chore | Miscellaneous maintenance |
| revert | Undoing a commit |

Select the commit type based on the actual purpose of the
changes rather than the filenames alone.

## Issue Tracking

### Platform Detection

Determine the issue tracking platform using the following
sources, in order of priority:

1. Explicit user instructions.
2. Project-specific configuration.
3. Existing repository documentation.
4. Existing commit message conventions.

Git remote URLs may provide additional context but must not
be treated as definitive evidence of the issue tracking platform.

If the platform cannot be determined and an issue reference
is required, ask the user.

Do not require platform identification when no issue reference
is needed.

### Issue Reference Confirmation

Before creating or amending a commit, ask whether an issue,
task, or work item should be attached, unless:

- The user has already provided the reference.
- The user has explicitly stated that no reference is needed
  for the current commit.
- The project explicitly disables issue references.

If the project requires issue references, do not create or
amend a commit until a valid reference has been provided.

Do not reuse references from previous commits without
confirming that they apply to the current commit.

### Default Reference Format

When no project-specific format is defined, use:

```text
Refs: <issue-reference>
```

The reference value depends on the issue tracking platform.
When a reference is required or supplied, read
[Issue tracker references](reference/issue-tracker-references.md)
for platform-specific formats and constraints.

### Issue Tracking Rules

- Never invent issue identifiers.
- Never assume that an issue exists.
- Never automatically close or resolve issues.
- Never trigger issue status transitions without authorization.
- Never add unrelated issue references.
- Support multiple references when relevant.
- Follow project-specific integration requirements.
- Distinguish referencing an issue from closing an issue.
- Do not claim an issue has been linked successfully unless
  the integration result has been verified.

## Workflow

### 1. Inspect Repository

Before preparing a commit message:

- Run `git status --short`.
- Run `git diff --cached` to inspect staged changes.
- Run `git diff` when unstaged changes are relevant.
- Run `git log -5 --oneline` when existing commit
  conventions need to be understood.
- Identify the purpose and scope of the changes.
- Identify unrelated changes.

Do not assume the purpose of changes based solely
on filenames.

If no changes are staged, distinguish between preparing
a proposed commit message and creating an actual commit.

### 2. Determine Commit Scope

- Identify the primary purpose of the commit.
- Select the appropriate commit type.
- Select a meaningful scope when applicable.
- Identify related and unrelated changes.
- Recommend separate commits for unrelated changes.
- Do not split or stage changes without authorization.

Prefer atomic commits that represent a single logical change.

### 3. Prepare Commit Message

- Write a concise subject.
- Include a body when additional context is useful.
- Include relevant footers.
- Follow all commit message conventions.
- Describe only the changes intended for the commit.
- Distinguish confirmed facts from assumptions.

If the motivation for a change cannot be determined,
ask the user rather than inventing a rationale.

### 4. Confirm Issue References

Follow the Issue Tracking section.

Before creating or amending a commit:

- Determine whether an issue reference is required.
- Obtain the reference when applicable.
- Determine the appropriate reference format.
- Confirm whether the issue should only be referenced
  or explicitly closed.

Do not delay commit message suggestions solely because
an optional issue reference has not been provided.

### 5. Validate Commit Message

Before creating or amending a commit, verify that:

- The commit type is supported.
- The complete subject is at most 50 characters.
- The type is lowercase.
- The description starts with a capitalized imperative verb.
- The subject has no trailing period.
- Body lines are at most 72 characters.
- Subject, body, and footers are separated correctly.
- The message accurately describes the intended changes.
- Issue references follow the configured format.
- Required issue references are present.
- Closing keywords are explicitly authorized.

Revise the message if any validation fails.

### 6. Create Commit

- Create a commit only when requested by the user.
- Commit only the intended staged changes.
- Do not automatically stage unrelated files.
- Do not use `git add .` unless the user has authorized
  staging all changes.
- Do not bypass Git hooks.
- Do not create an empty commit unless explicitly requested.
- Do not push unless explicitly requested.
- Verify the resulting commit after creation.

Use `git show --stat HEAD` or an equivalent command
to verify the resulting commit.

If the commit fails, report the failure and its cause.
Do not bypass validation or hooks to force a successful commit.

### 7. Amend Commit

Prefer amending local, unpublished commits when correcting
or completing the same logical change.

Before amending:

- Inspect the latest commit.
- Inspect staged changes.
- Determine whether the commit has been published.
- Confirm that the changes belong to the same logical commit.
- Apply the same validation and issue reference rules.
- Preserve relevant existing commit footers.

Do not amend a commit merely because it is the latest commit.

Avoid rewriting published history unless explicitly requested.

If publication status cannot be determined reliably,
ask the user before amending.

Do not treat the absence of an upstream branch as proof
that a commit has never been published.

Do not force push without explicit authorization.

### 8. Verify Result

After creating or amending a commit:

- Verify the resulting commit hash.
- Verify the resulting commit message.
- Verify the committed files.
- Check the remaining working tree status.
- Report unexpected remaining changes.

Do not claim a commit succeeded until Git confirms success.

## Safety Rules

- Never discard unrelated changes.
- Never expose secrets in commit messages.
- Never knowingly commit credentials or secrets.
- Never invent issue references.
- Never bypass Git hooks.
- Never rewrite published history without authorization.
- Never force push without authorization.
- Never execute destructive Git commands without
  explicit authorization.
- Never modify Git configuration without authorization.
- Never create a commit when the user only requests
  a commit message.
- Never push when the user only requests a commit.
- Never automatically close external issues.

If potentially sensitive files or credentials are detected
in the intended changes, stop and notify the user.

## Output

### When Preparing a Commit Message

Return:

- Proposed commit message.
- Validation issues, if any.
- Outstanding issue reference confirmation, if applicable.
- Recommendations for splitting unrelated changes, if relevant.

### After Creating or Amending a Commit

Return:

- Commit hash.
- Commit message.
- Summary of committed changes.
- Remaining staged or unstaged changes, if any.
- Warnings or unresolved issues.

Keep the output concise and relevant.

## Examples

### Feature

```text
feat(auth): Add token validation

Validate access tokens before processing authenticated requests
to prevent unauthorized access.

Refs: #42
```

### Bug Fix

```text
fix(client): Set the debug working directory

Resolve Secrets from the project folder when debugging so uploads
can find their input files.
```

### Refactoring

```text
refactor(auth): Extract token validation
```

### Documentation

```text
docs(adr): Clarify approval requirements
```

### Performance

```text
perf(query): Reduce database round trips

Retrieve related entities in a single query to reduce database
round trips and improve response times.
```

### Azure DevOps Work Item

```text
feat(order): Add order cancellation

Allow customers to cancel eligible orders before fulfillment.

Refs: #1981
```

### Jira Issue

```text
fix(payment): Prevent duplicate charges

Reject duplicate payment requests using an idempotency key.

Refs: PAYMENT-123
```

### Multiple Issue References

```text
fix(auth): Correct session expiration

Refs: #42
Refs: #56
```

### Explicitly Authorized Issue Closure

```text
fix(order): Correct order status

Closes #42
```

## References

- [Conventional Commits](https://www.conventionalcommits.org/)
- [Git Commit Documentation](https://git-scm.com/docs/git-commit)
