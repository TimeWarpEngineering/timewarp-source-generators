# Configure SDK-aware Roslyn package ceiling

## Description

Configure the root `.editorconfig` `[ganda.audit]` section with
`package-pin-currency.ceiling = Microsoft.CodeAnalysis.*=sdk-roslyn` so this repo's
Roslyn package pins cannot advance beyond the Roslyn compiler shipped by the SDK selected
for this repo. Preserve the existing audit settings.

Before editing, inspect the actual package IDs matched by the glob and confirm each is a
Roslyn package whose version should track the SDK compiler ceiling. If the glob includes
an unrelated package, use the narrowest explicit rules that preserve the requested ceiling
for compiler-coupled packages and explain the exact matching set in `work.md`.

Verify behavior with the installed Ganda CLI at the current SDK (expected `dotnet --version`
11.0.101 / Roslyn 5.12): audit should pass the current 5.12 pins, while `nuget outdated`
should report a higher incompatible Roslyn release such as 5.13 as deferred and should not
propose it as the eligible update. Verify the existing Ganda wave dry-run uses the same
eligible version selection. Run the repo's compatible build and relevant tests. Do not
change package versions, resume or modify parked task 060, launch a broader wave, or publish
a release as part of this task.

## Checklist

- [ ] Inspect and document the glob's exact matched package IDs and current SDK/Roslyn version.
- [ ] Add the SDK-aware ceiling to root `.editorconfig` without disturbing other audit settings.
- [ ] Verify audit, outdated selection/deferred versions, and wave dry-run with installed Ganda.
- [ ] Run compatible build and relevant tests; record results and limitations.
- [ ] Keep task 060, package pins, and releases untouched.

## Session

- Created: 01a29936-4993-7e21-b429-261f61f634d1 (2026-12-22)

## Notes

Task 060 is parked after upgrading Roslyn references to 5.13.0, which produced CS9057 under
the repository's selected .NET SDK 11.0.101 (Roslyn 5.12). This task adds the compatibility
ceiling in its own change and leaves the parked task untouched. The `.editorconfig` already
contains repo-specific audit settings; preserve them.
