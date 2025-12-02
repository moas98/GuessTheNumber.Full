# ?? Publishing GuessTheNumber to Android APK

This guide will walk you through publishing your .NET MAUI app as an Android APK.

## ?? Quick Start - Unsigned APK (for Testing)

### Method 1: Using Visual Studio (Recommended)

1. **Select Android Platform**
   - In Visual Studio, select `net9.0-android` from the target framework dropdown
   - Select your Android emulator or connected device

2. **Build in Release Mode**
   - Change configuration from `Debug` to `Release`
   - Build ? Clean Solution
   - Build ? Build Solution

3. **Publish APK**
   - Right-click on `GuessTheNumber` project
   - Select **Publish**
   - Choose **Android** ? **Ad Hoc**
   - Click **Create**
   - APK will be created in: `bin\Release\net9.0-android\publish\`

### Method 2: Using Command Line

```bash
# Clean the project
dotnet clean

# Restore packages
dotnet restore

# Build Release APK
dotnet build -c Release -f net9.0-android

# Publish APK
dotnet publish -c Release -f net9.0-android -o ./output
```

**APK Location:** `output\com.guessthenumber.app-Signed.apk`

---

## ?? Signed APK (for Distribution)

For distributing your app (Google Play, side-loading to users), you need a signed APK.

### Step 1: Create a Keystore

```bash
# Navigate to your project directory
cd C:\Users\msi\source\repos\GuessTheNumber

# Create keystore (one-time setup)
keytool -genkey -v -keystore guessthenumber.keystore -alias guessthenumber -keyalg RSA -keysize 2048 -validity 10000
```

**Enter these details when prompted:**
- Password: (choose a strong password)
- Name: Your Name
- Organization: Your Company
- City, State, Country: Your location

**?? IMPORTANT:** Store the keystore file and password safely! You'll need them for future updates.

### Step 2: Update Project Configuration

Edit `GuessTheNumber.csproj` and uncomment the signing section:

```xml
<PropertyGroup>
    <AndroidKeyStore>true</AndroidKeyStore>
    <AndroidSigningKeyStore>guessthenumber.keystore</AndroidSigningKeyStore>
    <AndroidSigningKeyAlias>guessthenumber</AndroidSigningKeyAlias>
    <AndroidSigningKeyPass>YOUR_KEY_PASSWORD</AndroidSigningKeyPass>
    <AndroidSigningStorePass>YOUR_STORE_PASSWORD</AndroidSigningStorePass>
</PropertyGroup>
```

**?? Security Note:** Don't commit passwords to Git! Use environment variables or user secrets.

### Step 3: Build Signed APK

```bash
dotnet publish -c Release -f net9.0-android -p:AndroidSigningKeyStore=guessthenumber.keystore -p:AndroidSigningKeyAlias=guessthenumber -p:AndroidSigningKeyPass=YOUR_PASSWORD -p:AndroidSigningStorePass=YOUR_PASSWORD
```

---

## ?? Build Configurations Explained

### Debug Build
- Larger file size
- Includes debugging symbols
- Not optimized
- Good for: Development and testing

### Release Build
- Smaller file size (~50% smaller)
- Optimized code
- R8 code shrinker enabled
- Good for: Distribution

---

## ?? Publishing Options

### Option 1: Side-Loading (Direct Install)
1. Build APK as described above
2. Transfer APK to Android device
3. Enable "Install from Unknown Sources" on device
4. Install APK

### Option 2: Google Play Store
1. Create a signed APK (see above)
2. Create a Google Play Developer account ($25 one-time fee)
3. Go to [Google Play Console](https://play.google.com/console)
4. Create new app
5. Upload signed APK
6. Fill in app details, screenshots, privacy policy
7. Submit for review

### Option 3: Alternative App Stores
- **Amazon Appstore**
- **Samsung Galaxy Store**
- **Huawei AppGallery**
- **APKPure**, **F-Droid** (for open-source)

---

## ?? Troubleshooting

### Issue: "Android SDK not found"
**Solution:**
```bash
# Check Android SDK location
"C:\Program Files (x86)\Android\android-sdk"

# Or install via Visual Studio Installer:
# Visual Studio Installer ? Modify ? Individual Components ? Android SDK
```

### Issue: Build fails with "keytool not found"
**Solution:**
```bash
# Add Java JDK to PATH
# JDK is usually at: C:\Program Files\Java\jdk-17\bin
```

### Issue: APK size too large
**Solution:**
1. Enable AOT compilation in Release mode
2. Use R8 code shrinker (already enabled)
3. Remove unused resources
4. Consider using Android App Bundle (AAB) instead of APK

### Issue: App crashes on startup
**Solution:**
1. Check `AndroidManifest.xml` permissions
2. Enable debugging: Add `<AndroidEnableProfiledAot>false</AndroidEnableProfiledAot>` temporarily
3. Check logs: `adb logcat`

---

## ?? Build Size Optimization

Current configuration includes:
- ? R8 code shrinker
- ? Profiled AOT
- ? Trimming enabled

**Expected APK sizes:**
- Debug: ~150-200 MB
- Release (unsigned): ~80-120 MB
- Release (signed, optimized): ~60-100 MB

---

## ?? Testing Your APK

### Before Publishing:
1. ? Test on multiple devices (emulator + physical)
2. ? Test all features (multiplayer, server connection, game logic)
3. ? Test different Android versions (API 21+)
4. ? Check app permissions
5. ? Test installation from APK file
6. ? Test app icons and splash screen
7. ? Verify server URL is production-ready

### Recommended Testing Flow:
```bash
# Install on emulator
adb install -r output\com.guessthenumber.app-Signed.apk

# View logs
adb logcat | findstr "GuessTheNumber"

# Uninstall
adb uninstall com.guessthenumber.app
```

---

## ?? Pre-Publishing Checklist

Before distributing your app:

- [ ] Update `ApplicationDisplayVersion` and `ApplicationVersion` in `.csproj`
- [ ] Change `ApplicationId` to your unique package name (e.g., `com.yourcompany.guessthenumber`)
- [ ] Update server URL to production server (not localhost)
- [ ] Create signed APK with production keystore
- [ ] Test APK installation on real device
- [ ] Prepare app store assets:
  - [ ] App icon (512x512 PNG)
  - [ ] Screenshots (4-8 images)
  - [ ] Feature graphic (1024x500 PNG)
  - [ ] App description
  - [ ] Privacy policy URL
- [ ] Set up Firebase/Analytics (optional)
- [ ] Test all multiplayer features with production server
- [ ] Review app permissions in `AndroidManifest.xml`

---

## ?? Server Configuration for Production

Don't forget to update the server URL in your app!

**File:** `Multiplayer\ViewModels\MultiplayerMenuViewModel.cs`

```csharp
// Change from:
private string _serverUrl = "https://10.0.2.2:5001";

// To your production server:
private string _serverUrl = "https://your-server.com";
```

Or make it configurable in app settings.

---

## ?? Additional Resources

- [.NET MAUI Publishing Docs](https://learn.microsoft.com/en-us/dotnet/maui/android/deployment/)
- [Android App Signing](https://developer.android.com/studio/publish/app-signing)
- [Google Play Console](https://play.google.com/console)
- [APK vs AAB](https://developer.android.com/guide/app-bundle)

---

## ?? Quick Command Reference

```bash
# Build unsigned APK
dotnet publish -c Release -f net9.0-android

# Build signed APK
dotnet publish -c Release -f net9.0-android -p:AndroidKeyStore=true

# Install APK to device
adb install output\com.guessthenumber.app-Signed.apk

# Check APK signature
jarsigner -verify -verbose -certs output\com.guessthenumber.app-Signed.apk

# View APK contents
"C:\Program Files\7-Zip\7z.exe" l output\com.guessthenumber.app-Signed.apk
```

---

## ? One-Line Build Commands

**Unsigned APK (Quick Test):**
```bash
dotnet publish -c Release -f net9.0-android -o .\apk-output
```

**Signed APK (For Distribution):**
```bash
dotnet publish -c Release -f net9.0-android -p:AndroidKeyStore=true -p:AndroidSigningKeyStore=guessthenumber.keystore -p:AndroidSigningKeyAlias=guessthenumber -o .\apk-output
```

---

**Happy Publishing! ??**
