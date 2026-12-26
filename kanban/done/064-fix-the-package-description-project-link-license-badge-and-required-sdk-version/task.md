# Fix the package description, project link, license badge and required SDK version

## Description

The package page on nuget.org shows placeholder text and a project link that does not exist. The readme does not name the SDK the package needs, and its license badge links to the wrong page.

## Checklist

- [x] **RR-packaging-01:** Published package says "Package Description" and links to a page that returns 404.
  - Where: `source/Directory.Build.props:6-20`; the dead link is `:16`.
  - Fix: add a one-sentence `<Description>`. Point `PackageProjectUrl` at the GitHub repository.
  - Note: 23 nuspec and the 404 page. `source/Directory.Build.props` has no `Description`
- [x] **RR-x-02:** Documentation drift: the readme license badge opens the issues list.
  - Fix: link the badge to the license, as line 151 of the readme does.
  - Note: `readme.md:9` links the license badge to `/issues`; line 151 has the right target. Raised by grok-4.7
- [x] **RR-packaging-08:** Documentation drift: the readme asks for the .NET 11 SDK, but 11.0.100 cannot load the package.
  - Where: `readme.md:142-144`; `documentation/releases.md:129`.
  - Fix: state "SDK 11.0.101 or later (Roslyn 5.12)" in the readme. Raise it whenever the Roslyn pin rises.
  - Note: Roslyn 5.12 is pinned and the readme names no SDK patch. The exact minimum SDK has to be looked up in the task

## Notes from the review

- Look up the first SDK that carries Roslyn 5.12. The packaging review read 11.0.101.
- Let `VerifyAnalyzerPackage` fail on the text `Package Description`. The audit covers the link.
- nuget.org shows the change only after the next release.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T2 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
