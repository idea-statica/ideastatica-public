# SAF FEA link example

This example links an FEA application to IDEA StatiCa Checkbot through SAF files. The FEA application saves the
selected part of its model as a SAF file, and the [IdeaStatiCa.SAF2IOM](https://www.nuget.org/packages/IdeaStatiCa.SAF2IOM)
package converts the file for Checkbot. A small fake FEA application stands in for yours, so the example runs without
any FEA software. The link is written in C#. An application written in native C++ uses the same link through a small
C++/CLI bridge, so the fake application comes twice: in C# and in C++.

To link through the API of your application instead, see the [FEA link example](../FeaExample/README.md).
[Why use SAF for a Checkbot link?](what_is_SAF.md) helps you choose. To see what SAF2IOM makes of a SAF file of
your application, without Checkbot, use the [SAF to IOM example](../../Saf2IomExample/README.md).

The fake model is a steel truss: 25 members, one load case, and the internal forces of the members. It comes as two
SAF files in the `SafFiles` folder: the truss as designed, and the same truss with smaller cross-sections.

## What it shows

- Importing connections and members from a SAF file.
- Synchronizing: Checkbot asks for the objects it imported before, and updates them from a new SAF file.
- Keeping track of which IDEA StatiCa object came from which SAF object, so a sync updates the objects instead of
  adding new ones, even after Checkbot has been closed and opened again.
- Calling the C# link from a native C++ application, through one exported C++ function.

## Projects

| Project | What it is |
|---|---|
| `SafFeaExampleLink` | The link. Start your own link from a copy of it. |
| `SafFeaExampleApp` | The fake FEA application in C#: a window that starts Checkbot. Your application saves its own SAF files instead. |
| `CppSafFeaExampleApp` | The same fake FEA application in native C++, with MFC. |
| `CppSafFeaExampleBridge` | C++/CLI. Lets a native C++ application start the C# link. |

Start reading at `CheckbotLink.cs`, then `ISafExport.cs`, then `SafApplication.cs`. For a native C++ application,
`CppSafFeaExampleBridge/CheckbotLink.h` is all it uses.

## How the link works

1. `CheckbotLink.Run` starts Checkbot, and answers its requests until Checkbot is closed.
2. When the user imports connections or members in Checkbot, `SafApplication` asks the FEA application to save the
   selected objects to a SAF file: `ISafExport.ExportSelection`.
3. SAF2IOM reads the file, and BimImporter builds the IDEA StatiCa model from it. For connections, BimImporter finds
   the nodes where members meet.
4. When the user synchronizes, `SafApplication` asks the FEA application for the objects Checkbot imported before,
   by their SAF ids: `ISafExport.ExportObjects`. Then it imports them again.

Checkbot's requests arrive on a background thread, not on the thread of the application's window. If the API of your
application must be called on that thread, pass the request over to it.

Every object keeps its SAF id from one export to the next. The link remembers which IDEA StatiCa id belongs to which
SAF id, in `bimapi-data.json` in the Checkbot project folder. The last SAF file stays in the same folder, as
`export.xlsx`, so you can open it to see what was imported. Close it before the next import or sync: while Excel has
it open, the FEA application cannot overwrite it.

### A native C++ application

`CppSafFeaExampleBridge/CheckbotLink.h` has the two things a native application needs:

- `ISafExport`, the C++ twin of the link's `ISafExport`. The application implements it.
- `StartCheckbot`, which starts Checkbot with the C# link, and returns as soon as Checkbot has started, which takes
  a few seconds. The function is plain C++ to the application, so the application needs no .NET code of its own.

The bridge is a .NET 10 DLL that the application loads like any other DLL. It passes each request of the link on to
the application's `ISafExport`. To start .NET in a native application, the bridge needs files next to it: the ones its
build creates, `SafFeaExampleLink.dll`, and the .NET assemblies of the NuGet packages. The
[C++ FEA link example](../CppFeaExample/README.md#net-in-a-native-application) explains why. The C++ projects build
into one folder, `bin\Release` or `bin\Debug`, and the build of the bridge copies all of these files there.

## Requirements

- Windows with IDEA StatiCa 26.1 or later installed.
- The .NET 10 SDK.
- For the C++ application: Visual Studio 2026 with the **Desktop development with C++** workload, including its
  **C++/CLI support** and **C++ MFC** components.

The link targets .NET Framework 4.8 and .NET 10. The C# fake application and the bridge run on .NET 10. All packages
come from nuget.org.

## Run it

1. Build and start one of the fake applications:
   - C#: build `SafFeaExampleApp` and start it. It references the link, so the link is built with it.
   - C++: open `CppSafFeaExample.slnx` in Visual Studio, build it, and start `CppSafFeaExampleApp`. Set it as the
     startup project, or run `bin\Release\CppSafFeaExampleApp.exe`.
2. The window shows the path to Checkbot of IDEA StatiCa 26.1. Change it if your Checkbot is elsewhere, and click
   **Start Checkbot**.
3. Checkbot opens and asks for a new project. Keep the EN design code and create the project.
4. Import the connections. Checkbot imports the 25 members of the truss and a connection at each of its 14 nodes.
5. In the example window, tick **Smaller cross-sections**. Then click **Sync** in Checkbot. All the members change to
   SHS100/100/6.0.

If Checkbot does not know a cross-section or material name from the SAF file, it asks you to pick the matching one
from its library.

The Checkbot project is kept in a folder next to the application, `SafFeaExampleCheckbotProject` or
`CppSafFeaExampleCheckbotProject`, and the next run opens it again. Delete the folder to start over. The log goes to
`%TEMP%\IdeaStatiCa\Logs\SafFeaExampleApp.log` for the C# application, and to
`%TEMP%\IdeaStatiCa\Logs\CppSafFeaExampleBridge.log` for the C++ one.

## Make it your own

1. Copy `SafFeaExampleLink` into your own solution and rename it, for example to `MySafLink`. Its package references
   have no versions, because here they come from `Directory.Packages.props` in the examples folder. Add a `Version`
   to each of them: the package version on nuget.org that matches your IDEA StatiCa, 26.1 or later. Give all four
   parts of it, as nuget.org lists it.
2. Implement `ISafExport` with the SAF export of your application. Give every object the same SAF id in every export.
3. Call `CheckbotLink.Run` from a command in your application. Give it a writable folder for the Checkbot project,
   one per model, for example next to the model file.
4. Change `ApplicationName` in `SafApplication.cs`: Checkbot shows it as the name of your application.

For a native C++ application, copy `CppSafFeaExampleBridge` too. Give its package references a `Version` as in
step 1, and point its project reference to your renamed link. Implement its `ISafExport` instead, and call its
`StartCheckbot` in step 3. Keep the object you pass to it until the application ends, because Checkbot can ask for a
SAF file at any time. Install the bridge with your application, with all the files of
[A native C++ application](#a-native-c-application) next to it. The computer needs the .NET 10 runtime.
