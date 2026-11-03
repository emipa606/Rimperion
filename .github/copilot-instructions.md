# GitHub Copilot Instructions for Rimperion (Continued)

## Mod Overview and Purpose

Rimperion (Continued) is an update to the RimWorld mod, NukaFrogs. This mod enhances the gaming experience by introducing new guns with negative recoil, which improves accuracy each time a gun is fired. The mod also includes the RimBuff prerequisite, which was not utilized in any other mod.

## Key Features and Systems

- **Negative Recoil**: This feature increases the accuracy rate of Hyperion weapons every time they are fired. If the player stops shooting, the accuracy rate will be restored rapidly.
- **New Guns**: The mod introduces new weapons that utilize the Negative Recoil technology.

## Coding Patterns and Conventions

- **C# Files**: The mod primarily uses C# for implementing game mechanics and logic. The code follows standard C# conventions, including naming conventions, comments, and proper code structure.
- **XML Integration**: XML files are used to define various game elements such as buffs, research projects, sound definitions, thing categories, and weapons. XML files should be well-structured and follow RimWorld's XML standards.

## XML Integration

- **Buff.xml**: Contains definitions for buffs, including the NegativeRecoilBuffDef.
- **ResearchProjects.xml**: Defines research projects and tabs related to the mod.
- **SoundDef.xml**: Contains sound definitions used in the mod.
- **ThingCategories.xml**: Defines thing categories, including those related to weapons.
- **Weapon.xml**: Contains definitions for weapons, including damage, pawn buff, thing, unfinished thing, and weapon buff.

## Harmony Patching

Rimperion (Continued) uses Harmony for patching existing RimWorld code to integrate new features. Harmony is a popular and effective tool for modding RimWorld, allowing developers to modify game behavior without altering the original codebase.

- **Patching Methods**: Developers should familiarize themselves with Harmony's API and how to apply patches to existing game methods. This includes understanding how to use prefixes, postfixes, and transpilers.

## Suggestions for Copilot

- **C# Files**: When generating code for C# files, Copilot should follow the established coding patterns and conventions. This includes using appropriate naming conventions, commenting code, and ensuring proper code structure.
- **XML Integration**: When generating XML files, Copilot should ensure that the generated files are well-structured and follow RimWorld's XML standards. This includes using the correct tags, attributes, and values.
- **Harmony Patching**: When generating code for Harmony patches, Copilot should ensure that the patches are applied correctly and do not interfere with existing game behavior. This includes understanding how to use prefixes, postfixes, and transpilers.
- **Documentation**: When generating code, Copilot should include comments and documentation where appropriate. This includes explaining the purpose of code sections, methods, and classes.

By following these guidelines, developers can use Copilot to enhance their modding experience and create high-quality RimWorld mods.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

