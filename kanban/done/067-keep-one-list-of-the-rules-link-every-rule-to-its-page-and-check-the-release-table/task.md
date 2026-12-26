# Keep one list of the rules, link every rule to its page, and check the release table

## Description

The list of rules is repeated by hand in several documents, no rule links to its page, and the check of the release table is turned off. Keep one table and let the build check it.

## Checklist

- [x] **RR-packaging-03:** No rule has a help link, and seven documents each list the eight rules by hand.
  - Where: the descriptors at `source/timewarp-source-generators/comment-region-analyzer.cs:45,57`, `source/timewarp-source-generators/file-length-analyzer.cs:38`, `source/timewarp-source-generators/file-name-rule-analyzer.cs:28`, `source/timewarp-source-generators/global-usings-rule-analyzer.cs:38`, `source/timewarp-source-generators/override-calls-base-analyzer.cs:41`, `source/timewarp-source-generators/purpose-region-analyzer.cs:37`, `source/timewarp-source-generators/type-stem-identifier-analyzer.cs:88`. The lists: `readme.md:62-122`, `documentation/overview.md:16-28`, `documentation/developer/overview.md:18-26`, `documentation/developer/reference/overview.md:16,26-40`, `documentation/developer/reference/analyzers/overview.md`, `documentation/developer/conceptual/analyzer-release-tracking.md:70-86`, `documentation/releases.md`.
  - Fix: Set `helpLinkUri` on every descriptor to its page under `documentation/developer/reference/analyzers/`. - Keep one table, in `documentation/developer/reference/analyzers/overview.md`. Let the readme show it once in short form, and let the other pages link to it. - Cut the Notes column to the class name.
  - Note: No descriptor sets `helpLinkUri`, and the rule list is repeated by hand
- [x] **RR-packaging-05:** The RS2001 suppression hides nothing and turns off the check that the rule table matches the code.
  - Where: `source/timewarp-source-generators/timewarp-source-generators.csproj:9`; `documentation/developer/conceptual/analyzer-release-tracking.md:24,45-53,107`; `.tools/timewarp/ganda/audit/suppression-baseline.json` (owned by `delivery`).
  - Fix: delete `RS2001` from `NoWarn` and from the audit baseline. Changing a severity then means editing its table row in the same commit. "Always unshipped" still works.
  - Note: `RS2001` in `NoWarn` turns off the check of the release table. Leave `NU5128`
- [x] **RR-packaging-12:** Documentation drift: five statements in the overview documents no longer match the code.
  - Where: 

    | Where | Statement | Compared with |
    |-------|-----------|---------------|
    | `documentation/overview.md:26`, `documentation/developer/conceptual/overview.md:15`, `documentation/developer/reference/overview.md:16` | "XML documentation stays in the C# file" | TWA0053 reports every `///` comment outside the three regions (`source/timewarp-source-generators/comment-region-analyzer.cs:8`). The sentence meant "no markdown sidecar", which is gone |
    | `documentation/developer/conceptual/overview.md:21`, `documentation/developer/overview.md:42` | "Everything is configurable through `.editorconfig`" | The TWA0023 skip set, the TWA0054 phrases and the build-output folders are fixed in code |
    | `readme.md:21,73`, `documentation/developer/reference/analyzers/overview.md:77`, `documentation/developer/reference/overview.md:38` | The TWA0055 fix inserts the base call | It also awaits a call that is already there (`documentation/releases.md:8`) |
    | `readme.md:110` | A property "is skipped only when its type is one of those" | The next sentences name two more cases |
    | `documentation/releases.md:155` | beta.13 is still to be published | beta.23 is on nuget.org |

  - Fix: correct the text, or delete it where RR-packaging-03 removes the paragraph.
- [x] **RR-filerules-06:** Documentation drift: guides deny that `TWA*` ids belong here and repeat the reference pages.
  - Where: `documentation/developer/how-to-guides/configure-file-name-analyzer.md:5,87,98-99`; `documentation/developer/how-to-guides/configure-global-usings-analyzer.md:5`; `documentation/developer/how-to-guides/overview.md:10,13,29-33`; `documentation/developer/reference/analyzers/file-name-rule-analyzer.md:14`; `documentation/developer/reference/analyzers/global-usings-rule-analyzer.md:14`.
  - Fix: delete both guides and link the reference pages from the how-to overview. Move the steps for moving a using into the TW0007 page first, because only the guide has them. In the reference pages, say that this rule is not a `TWA*` id, without saying who owns the prefix.
  - Note: The guide says `TWA*` ids do not belong to this package, which ships six of them. Drift: the document changes

## Notes from the review

- Do this early. Every later rule task then edits one page instead of up to eight.
- The one table is in `documentation/developer/reference/analyzers/overview.md`. Turn on RS1015, so that a rule without a link does not build.
- Move the steps for moving a using into the TW0007 page before deleting the two guides.
- Leave `readme.md:21` as true apart from one point: the TWA0055 fix also awaits a call that is already there.
- Delete only `RS2001` from `NoWarn`. `NU5128` is still needed.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T6 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

Short names from the review: C is `tests/timewarp-source-generators-test-console/`.

## Resume note

2026-12-26

```text
Pull request #84 has merge conflicts with master, because other tasks of the same set merged first. Merge origin/master into this branch, resolve the conflicts so that both sides keep their intent (new or deleted rules on master must be in the one list of rules and in the release table), run the build and the tests, and commit. Do not rebase.
```
