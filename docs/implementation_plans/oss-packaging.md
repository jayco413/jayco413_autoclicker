# OSS packaging: AutoClicker

## Objective

Make `jayco413/jayco413_autoclicker` a properly packaged, public, MIT-licensed open-source project
(December 2026 repo reorganization):
history secret scan, OSS community files, CI, a self-contained win-x64 release workflow, a first
`v1.0.0` release, and the visibility flip.

## Branch and workspace

- Branch: `feature/oss-packaging` (from `develop`; `master` and `develop` were created from the original `main`,
  which was deleted; `develop` is the GitHub default branch like the other repos).
- Workspace: the maintainer's local agent workspace (outside the repo).

## Applicability Summary

- [x] Applicable - `AGENTS.md`: added a minimal root `AGENTS.md` pointing at the shared guidelines.
- [x] Applicable - `CHECKIN_GUIDELINES.md`: feature -> develop PR with independent review, then release -> master and sync-back.
- [x] Not applicable - `MODEL_DELEGATION_GUIDELINES.md`: OpenCode Task-tool delegation is not available in this Claude Code session; recorded as a tooling limitation. Independent review used a separate Claude subagent.
- [x] Applicable - `IMPLEMENTATION_PLAN_GUIDELINES.md`: this file.
- [x] Applicable - `CSHARP_GUIDELINES.md`: hotkey formatting moved into a testable static class.
- [x] Not applicable - `DESKTOP_WPF_GUIDELINES.md`: WinForms, not WPF; no UI behavior change.
- [x] Not applicable - `JAVA_DESKTOP_GUIDELINES.md`: no Java.
- [x] Applicable - `DOTNET_PROJECT_METADATA_GUIDELINES.md`: `Directory.Build.props` with Company, Copyright, license, version fields.
- [x] Not applicable - `JAVASCRIPT_GUIDELINES.md`, `CSS_GUIDELINES.md`, `HTML_FRONTEND_GUIDELINES.md`, `WEB_DEVELOPMENT_GUIDELINES.md`: no web code.
- [x] Not applicable - `DATABASE_GUIDELINES.md`: no database.
- [x] Applicable - `USER_DOCUMENTATION_GUIDELINES.md`: README is the user guide for this one-window tool.
- [x] Not applicable - `SAVE_FILE_GUIDELINES.md`: the app stores nothing.
- [x] Applicable - `SOLUTION_STRUCTURE_GUIDELINES.md`: test project added under `tests/`.
- [x] Not applicable - `WINDOWS_INSTALLER_GUIDELINES.md`: distributed as a zip, no installer.

## Checklist

- [x] [Model: anthropic/claude-opus-5-5] gitleaks full-history scan (all refs) + manual grep: no findings.
- [x] [Model: anthropic/claude-opus-5-5] Trademark review: no third-party branding in names/UI/docs.
- [x] [Model: anthropic/claude-opus-5-5] LICENSE (MIT), README, CONTRIBUTING, SECURITY, CODE_OF_CONDUCT, CHANGELOG, .editorconfig.
- [x] [Model: anthropic/claude-opus-5-5] Directory.Build.props metadata; app icon-free (no third-party assets).
- [x] [Model: anthropic/claude-opus-5-5] Unit tests for hotkey formatting/modifier mapping.
- [x] [Model: anthropic/claude-opus-5-5] Issue/PR templates, Dependabot, CI workflow, release workflow.
- [x] [Model: anthropic/claude-opus-5-5] PR to develop, independent review, merge; release to master; tag v1.0.0; release published.
- [x] [Model: anthropic/claude-opus-5-5] Release follow-up: `.sha256` written with an LF ending (the v1.0.0 file has CRLF, which breaks `sha256sum -c` but not `Get-FileHash` comparison).
- [x] [Model: anthropic/claude-opus-5-5] Portability gate: `tools/Test-Portability.ps1` run in CI; tree has no machine-specific values. Maintainer-specific patterns are supplied privately (`PORTABILITY_EXTRA_PATTERNS` or a git-ignored `.portability-patterns.local`), never committed.
- [x] [Model: anthropic/claude-opus-5-5] Public AGENTS.md (#10) replaced the private guideline pointer; no portability exceptions remain.
- [x] [Model: anthropic/claude-opus-5-5] Contact points use GitHub private reporting instead of a personal email.
- [x] [Model: anthropic/claude-opus-5-5] Flip public; enable secret scanning, push protection, Dependabot alerts, private vulnerability reporting.
- [x] [Model: anthropic/claude-opus-5-5] Republish with a fresh single-commit history (owner decision: the first portability script in the old history named maintainer-specific identifiers). Full history, PR and release exports archived privately; the GitHub repository was deleted and recreated under the same name. PR numbers above refer to the archived history.
- [x] [Model: anthropic/claude-opus-5-5] Independent review of #1 and the release-workflow follow-up #4 (tag must match `<Version>`, idempotent release); release #5, sync-back #6; gitleaks, author and portability checks on every commit; flipped public again with the security settings restored; `v1.0.0` re-tagged on the new `master`, release run 49036926937 rebuilt the release (zip checksum verified).

## Code paths and validation

| Path | Verification |
|---|---|
| `AutoClicker/HotkeyText.cs` (new, extracted from `MainForm`) | `tests/AutoClicker.Tests` xUnit tests |
| `AutoClicker/MainForm.cs` (calls extracted helpers) | build; behavior unchanged (same strings/flags) |
| `.github/workflows/*.yml` | GitHub Actions runs on the PR and on the `v1.0.0` tag |

## Validation record

- Local: `dotnet build -c Release` 0 warnings; `dotnet test -c Release` 14 passed.
- Local publish of the release command: single-file exe, FileVersion/ProductVersion stamped (`1.0.0+<commit>`).
- CI (windows-latest) green on PR #1, release PR #2 and `master`.
- Release workflow for `v1.0.0` green; downloaded `AutoClicker-1.0.0-win-x64.zip` (46 MB; exe, LICENSE, README, CHANGELOG),
  hash matched, exe launched (window title AutoClicker, ProductVersion `1.0.0+c818388…`) and closed.

## Review record (PR #1, CHECKIN trigger: feature -> develop)

Reviewer: independent Claude Sonnet subagent (OpenCode Task tool unavailable in this Claude Code session).
Threads are PR issue comments (`Code Review NNN`) with replies.

| # | Summary | Outcome |
|---|---|---|
| 001 | Release does not enforce master / changelog section | Accepted, fixed in c6c1fc3, reviewer Closed |
| 002 | Tag interpolated into PowerShell | Accepted, fixed in c6c1fc3, reviewer Closed |
| 003 | Global TreatWarningsAsErrors fragile | Rejected (warnings are defects per shared guidelines); reviewer accepted, Closed |
| 004 | pdb shipped, no compression | Accepted, fixed in c6c1fc3, reviewer Closed |
| 005 | Private vulnerability reporting enabled? | Accepted with conditions: enabled after the public flip |
| 006 | InformationalVersion hides commit hash (pass 2) | Rejected with evidence (SDK appends the hash anyway); pass limit not exceeded, self-verified |

Release PR #2 and sync-back PR #6 used the one-feature release and sync-back review exceptions
(`Promote-DevelopToMaster.ps1` created #2 but timed out waiting for CI; #2 and #6 were completed by hand).

## Deviations

- `main` replaced by `master` + `develop` to match the shared check-in workflow.
- Dependabot opened action/test-SDK bump PRs right after the first merge; merged after green CI.

## Lessons Learned

- A denylist of personal identifiers is itself personal data: keep such patterns out of public files (supply them via environment or an ignored local file). The first version of `tools/Test-Portability.ps1` (#9) contained them and is in this public repo's history.

## Commits / PRs

- PR #1 feature/oss-packaging -> develop (82e01c3, c6c1fc3; merge 11ea80b)
- PR #2 Release 1.0.0 -> master (c818388); tag `v1.0.0`; https://github.com/jayco413/jayco413_autoclicker/releases/tag/v1.0.0
- PR #6 sync-back master -> develop
- This follow-up: feature/release-record
