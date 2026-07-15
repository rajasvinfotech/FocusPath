# Android release checklist

1. Set a unique `ApplicationId` and increment `ApplicationDisplayVersion` / `ApplicationVersion`.
2. Install .NET 10 Android and MAUI workloads.
3. Verify notification permission on Android 13+ and exact-alarm behaviour on target devices.
4. Create a signing keystore and keep it outside source control.
5. Build APK: `dotnet publish src/FocusPath.App/FocusPath.App.csproj -f net10.0-android -c Release -p:AndroidPackageFormat=apk`.
6. Build AAB: `dotnet publish src/FocusPath.App/FocusPath.App.csproj -f net10.0-android -c Release -p:AndroidPackageFormat=aab`.
7. Test offline launch, backups, restore, reboot rescheduling, permission denial, low storage, and force-stop limitations on a physical device.
8. Publish a privacy statement: all personal data stays on device; uninstall may remove it; backups are the user’s responsibility.
