# Android publish fix (v4)

The Android notification implementation previously referenced `Android.App.Application.Context`
from inside the namespace `FocusPath.App.Platforms.Android`. C# resolved the leading `Android`
as the current namespace segment, producing CS0234.

The implementation now uses `global::Android.App.Application.Context`, adds null-safe Android
service and PendingIntent handling, and guards exact-alarm APIs by Android version.

Build an APK from the repository root:

```powershell
dotnet publish .\src\FocusPath.App\FocusPath.App.csproj -f net10.0-android -c Release -p:AndroidPackageFormats=apk
```

Typical output:

```text
src\FocusPath.App\bin\Release\net10.0-android\publish\
```
