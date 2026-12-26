# RR-filerules-03 by gpt-6.3-astra (reviewer-codex)

RR-filerules-03 Uphold

The round-1 corrected claim holds. `file-name-rule-analyzer.cs:44-61,101` and `global-usings-rule-analyzer.cs:48-60` contain 25 entries. Five cannot pass the extension check, four duplicate case variants, and four match broader patterns. `source-path-matching.cs:119-153` confirms the case-insensitive wildcard semantics.

Roslyn normally recognizes generated suffixes, but `generated_code = false` can override that classification. The explicit exclusions therefore retain independent value. Share the six suffixes to preserve behavior, test both rules, and resolve the unexplained TW0007 Razor exclusion separately.


Status: complete
