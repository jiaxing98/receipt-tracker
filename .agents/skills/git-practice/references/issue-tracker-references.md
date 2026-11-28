# Issue Tracker References

Read this reference when a commit will include an issue, task, or
work-item reference. Project-specific configuration takes precedence
over these defaults.

## GitHub Issues

Reference an issue in the current repository:

```text
Refs: #42
```

Reference an issue in another repository:

```text
Refs: owner/repository#42
```

Close an issue only when explicitly authorized:

```text
Closes #42
```

## Azure DevOps Work Items

Default reference convention:

```text
Refs: #1981
```

When the configured Azure Boards integration requires it, use the
appropriate integration syntax, such as:

```text
AB#1981
```

Do not assume that a formatted reference automatically creates a link
in Azure Boards.

## GitLab Issues

Reference an issue in the current project:

```text
Refs: #42
```

Reference an issue in another project:

```text
Refs: group/project#42
```

Close an issue only when explicitly authorized:

```text
Closes #42
```

## Jira Issues

Reference a Jira issue using its issue key:

```text
Refs: PROJECT-123
```

Follow the project's configured Jira integration conventions when
available.

## Other Issue Trackers

Use the project's configured reference format. If none is configured,
use:

```text
Refs: <issue-reference>
```

Ask the user for clarification if the reference format cannot be
determined.
