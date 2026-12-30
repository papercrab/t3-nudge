# Security policy

## Supported versions

Security fixes go into the [latest release](https://github.com/papercrab/t3-nudge/releases/latest).
Please update before you report a problem, in case it is already fixed.

## Report a vulnerability

**Do not open a public issue.** Report it privately instead:

1. Open the [private report form](https://github.com/papercrab/t3-nudge/security/advisories/new).
   You need a GitHub account.
2. Describe the problem, how to reproduce it, and which version and system you use.

Only the project's maintainers can see your report. Do not include real secrets or your
`statev2.sqlite` file.

We will reply on the report, and publish the details once a fix is available. We are glad to credit
you if you would like.

## What to report

For example, anything that lets someone:

- Approve or decline a request without the user clicking.
- Make the pop-up show something different from what T3 Code is asking.
- Run code or read files through a shared theme or an added font.
- Get hold of the short-lived permission used to send answers to T3 Code.

Some limits are already known and described in the README: the Windows file is unsigned, and the filter that
hides secrets [does not catch everything](README.md#privacy).

Report problems in T3 Code itself to its own developers. T3 Nudge is a separate, unofficial project.
