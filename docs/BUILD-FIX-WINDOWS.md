# Windows build configuration fix

The project is configured as an unpackaged Windows MAUI application.

The following settings resolve the MSIX/AppxManifest configuration error:

```xml
<WindowsPackageType>None</WindowsPackageType>
```

The MAUI packages are also explicitly referenced at the same version to resolve MA002 warnings:

```xml
<MauiVersion>10.0.20</MauiVersion>
<PackageReference Include="Microsoft.Maui.Controls" Version="$(MauiVersion)" />
<PackageReference Include="Microsoft.AspNetCore.Components.WebView.Maui" Version="$(MauiVersion)" />
```

## Clean rebuild in Visual Studio

1. Close Visual Studio.
2. Delete every `bin` and `obj` directory under the solution.
3. Reopen `FocusPath.sln`.
4. Select **Restore NuGet Packages**.
5. Select the Windows Machine or an Android emulator target.
6. Run **Build > Rebuild Solution**.

## Command line

```powershell
dotnet workload restore .\FocusPath.sln
dotnet restore .\FocusPath.sln
dotnet build .\FocusPath.sln -c Debug
```

If version 10.0.20 is unavailable on the machine, update `MauiVersion` to the exact installed .NET 10 MAUI servicing version and keep both package references aligned.
