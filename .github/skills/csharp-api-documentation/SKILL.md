---
name: csharp-api-documentation
description: Write and maintain concise C# XML summaries for methods, properties, and public API members in StateNet.
---

# C# API documentation

## Required for new or changed code

- Add a concise XML `<summary>` to every new or changed method and property in the `StateNet` library, including overloads. Document constructors, delegates, and public fields when they form part of the API.
- For existing methods and properties touched by a change, add or revise the summary so it accurately describes current behavior.
- Describe when and why a member is used, its effect, or the lifecycle point at which it runs. Prefer practical usage over restating the identifier or signature.
- Avoid naming parameter and return types in prose unless a type is essential to understanding behavior; the IDE already displays signatures.
- Keep each summary brief, precise, and consistent with actual behavior. Do not add redundant `<param>` or `<returns>` tags unless they clarify a usage requirement or result that the summary cannot convey.
- Add summaries to non-public members when their role, side effects, or lifecycle are not self-evident; avoid comments that merely repeat the implementation.

## Organization and maintenance

- This skill is the single source of detailed C# documentation guidance. Extend these sections rather than creating duplicate skills or repeating the rules in other files.
- The always-loaded `.github/copilot-instructions.md` points C# work here; keep that pointer intact when reorganizing the skill.
- Apply normal XML documentation syntax and ensure generated package documentation remains free of missing-public-member warnings.
