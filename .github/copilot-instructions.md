## Predictable Weather GitHub Copilot Instructions

### Overview

Predictable Weather is a RimWorld mod that aims to provide a more predictable and consistent weather system for players. The mod is designed to make weather patterns more reliable and easier to plan around, which can make gameplay more challenging or interesting depending on the player's preferences.

### Key Features and Systems

- **Predictable Weather Patterns**: This feature allows players to set specific weather patterns that will occur at certain times of the year or day, making it easier to plan and prepare for different weather conditions.
- **Customizable Weather Settings**: Players can adjust various weather settings such as temperature, precipitation, and wind speed to create the perfect weather scenario for their game.
- **Weather Forecasting**: Predictable Weather includes a forecasting system that allows players to view upcoming weather conditions and plan their actions accordingly. The weather icon in the bottom-right map controls toggles the forecast window; clicking the weather readout does not open it.

### Coding Patterns and Conventions

- **C# Language**: All code in Predictable Weather is written in C#, which is the primary programming language used for RimWorld modding.
- **Modding Best Practices**: Predictable Weather follows best practices for RimWorld modding, including proper naming conventions, clean and readable code, and adherence to the modding API.
- **Code Organization**: The mod is organized into three main C# files: PredictableWeatherSettings.cs, PredictableWeatherMod.cs, and PredictableWeather.cs. Each file contains specific functionality related to the mod's features and systems.

### XML Integration

Predictable Weather does not currently use any XML files. However, in the future, it may incorporate XML files for additional customization options or to define new weather patterns.

### Harmony Patching

Predictable Weather uses Harmony patching to modify the behavior of the vanilla RimWorld game. This allows the mod to change weather patterns and other aspects of the game without altering the original codebase.

### Suggestions for Copilot

- **Code Generation**: Use Copilot to generate code for new features or systems, such as additional weather patterns or customization options.
- **Debugging and Testing**: Use Copilot to help debug and test code, especially when working with Harmony patches.
- **Documentation**: Use Copilot to generate documentation for new features or systems, such as code comments or user guides.

By following these guidelines, developers can contribute to the Predictable Weather mod in a way that is consistent with the modding community's best practices and adheres to the RimWorld modding API.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

