### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
TW0001 | Naming | Info | FileNameRuleAnalyzer, enabled by default; multi-dot kebab basenames accepted (every segment kebab-case)
TW0007 | Usage | Warning | GlobalUsingsRuleAnalyzer, enabled by default; visits every using including file-scoped namespace-first; default filename kebab global-usings.cs; skips a file whose text starts with #!
TWA0004 | Documentation | Warning | PurposeRegionAnalyzer, enabled by default; moved from TimeWarp.Architecture.Analyzers with the same id
TWA0023 | Naming | Warning | TypeStemIdentifierAnalyzer, enabled by default; moved from TimeWarp.Architecture.Analyzers with the same id; skips Guid, DateTime, DateTimeOffset, DateOnly, TimeOnly, TimeSpan, JsonElement, and OneOf/OneOfBase (namespace OneOf, any arity) by metadata name; Nullable of those is unwrapped first; skips Microsoft.AspNetCore.Components.EventCallback and EventCallback`1; skips a public property, and the parameters of a public method, that implicitly implements an interface member
TWA0038 | Maintainability | Warning | FileLengthAnalyzer, enabled by default; moved from TimeWarp.Architecture.Analyzers with the same id; max_lines and exclude_paths editorconfig keys; skips files the consuming repo does not own (NuGet package root, outside ProjectDir and RepositoryRoot)
TWA0053 | Documentation | Warning | CommentRegionAnalyzer, enabled by default; comment trivia outside Purpose, Design, and Open Questions; allowed_prefixes editorconfig key, default &lt;auto-generated; remove-comment code fix
TWA0054 | Documentation | Warning | CommentRegionAnalyzer, enabled by default; task numbers and since/until/before/from/as-of dating inside those regions; phrases match ganda source-comments
TWA0055 | Usage | Warning | OverrideCallsBaseAnalyzer, enabled by default; an override of a virtual void, Task, or ValueTask calls that base method; a bare Task or ValueTask call does not count, including an async expression body that is only that call; OmitsBaseCall attribute is embedded; exempt_methods editorconfig key; code fix inserts the base call, awaits an existing discarded call of the overridden method (bound by symbol) instead of inserting a second one, and skips a non-async Task or ValueTask override
