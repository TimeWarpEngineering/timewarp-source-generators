# Delete build settings that do nothing, and reference Roslyn only where it is used

## Description

Several build settings and suppressions do nothing, and every project gets Roslyn although only some use it.

## Depends on

- 071
- 077

## Decisions

Steven decided on 2026-12-26:

- The code of an experiment is deleted once its question is answered. The written results stay, and name the commit that held the code.

## Checklist

- [x] **RR-packaging-06:** Every project references Roslyn, though only four use it.
  - Where: `Directory.Build.props:48-53`; `source/timewarp-source-generators/timewarp-source-generators.csproj:27-31`.
  - Fix: move the line and `Microsoft.CodeAnalysis.Analyzers` to `source/Directory.Build.props`, with `PrivateAssets="all"`, and delete the correction in A. HP needs its own line if it stays (RR-typestem-05). Keep the banned-API analyzer at the root.
  - Note: The root file gives every project Roslyn, and A then corrects for it
- [x] **RR-packaging-10:** Several build settings do nothing or repeat a parent.
  - Where: 

    | Setting | Why it can go |
    |---------|---------------|
    | `CS7035`, `NU1503`, `1503` in `Directory.Build.props:29` | A and F build without them, with no such warning (run). `1503` is a compile error number, which `NoWarn` cannot silence |
    | `1591` there and `CS1591` in `.editorconfig:276` | The same suppression twice. It is needed only because of the next row |
    | `GenerateDocumentationFile` in `Directory.Build.props:22` | The package does not contain the XML file, and D already turns it off because it broke publishing |
    | Target framework, language version, nullable and implicit usings in `A csproj:4,14-16`; all but the language version again in T, C, DT, HP and PP | Same values as `Directory.Build.props:17-20` |
    | `PackageOutputPath`, `PublishRepositoryUrl`, `IncludeSymbols` in `source/Directory.Build.props:24,29,31` | Same values as the root props |
    | `ContentTargetFolders` in `source/Directory.Build.props:19` | The package has no content files |
    | `csharp_prefer_braces = when-multiline` in `.editorconfig:134` | The value is spelled `when_multiline` |

  - Fix: delete the rows above, and the matching entries in the audit baseline.
  - Note: R1 upheld each row, among them `when-multiline`, which should be `when_multiline`
- [x] **RR-packaging-11:** Constructed: the CommitDate check fails every build made outside a git checkout.
  - Where: `Directory.Build.props:81-83`.
  - Fix: add `And '$(CommitHash)' != 'unknown'` to the condition.
  - Note: The task returns `unknown` outside git, and `Directory.Build.props:81-83` rejects it. Use R1's condition, which keeps the failure for a real hash. Low priority
- [x] **RR-filerules-04:** Root `.editorconfig` configures TW0001 and TW0007 where nothing loads them.
  Root `.editorconfig:277-281` has no effect. The only project that loads these analyzers is C, whose own `.editorconfig` sets
  `root = true`. The TW0001 value is also cut at its first `;`, which leaves `*.g.cs`, a built-in default.
  `TW0007.filename = global-usings.cs` repeats `DefaultFileName` (`source/timewarp-source-generators/global-usings-rule-analyzer.cs:34`).

  - **Fix:** delete lines 277 to 281, whether or not A and F load the rules later. The boundary text wanted to keep line 281 in
    that case; that is dropped.
- [x] **RR-delivery-07:** Several tooling settings do nothing.
  - Where: 

    | Setting | Why it can go |
    |---------|---------------|
    | 23 of the 27 ids in `tools/dev-cli/Directory.Build.props:9` | `RCS1046` is a Roslynator rule and Roslynator is not referenced. The IDE rules need `EnforceCodeStyleInBuild`, which nothing sets. The CA rules are not build warnings by default, and neither `.editorconfig` nor the props raise them. Only the four IL ids concern the AOT publish |
    | `TargetFramework` in `tools/dev-cli/Directory.Build.props:5-6` | Same value as the root props |
    | Six usings in `tools/dev-cli/global-usings.cs:10-15` | `ImplicitUsings` already adds them |
    | `DOTNET_ROLL_FORWARD` in `test-command.cs:13,146,149` | The tool started without it, from the manifest alone. That machine also has a .NET 10 runtime, so confirm once in CI |
    | `.gitignore:289-302,304,309-311` | Paths of the TimeWarp.State repository. None exists here |

  - Fix: delete the rows, run `dev self-install` once, and let the baseline shrink. Same kind of cleanup as RR-packaging-10.
  - Note: The dev CLI was not rebuilt without the suppressions, so the task has to

## Notes from the review

- **Decide the audit's `build-code-style` warning first.** It asks for `EnforceCodeStyleInBuild`. With that on, the IDE codes in
  `tools/dev-cli/Directory.Build.props:9` and `when_multiline` start to matter. Try a build with it on, then delete only the codes that hide
  nothing.
- T, C, DT and D were never built without these suppressions. Finish with `dev build`, `dev test` and one `dev self-install`.
- RR-packaging-11 is constructed. Add its one condition and keep the error for a real commit without a date.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T17 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

Short names from the review: A is `source/timewarp-source-generators/`, F is `source/timewarp-source-generators-code-fixes/`, T is `tests/timewarp-source-generators-analyzer-tests/`, C is `tests/timewarp-source-generators-test-console/`, DT is `tests/timewarp-source-generators-dev-cli-tests/`, D is `tools/dev-cli/`, HP is `spikes/analyzer-hot-paths/`, PP is `spikes/partial-properties-csharp13/`.
