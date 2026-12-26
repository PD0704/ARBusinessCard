# v1 Audit (26 Dec 2026)

## Works
- Unity project opens and builds an APK (2022.3.62f3, Android ARM64, min API 29)
- QR code generation
- Firebase auth, Firestore save and fetch

## Broken
- Build And Run: NullReferenceException in AndroidDeploymentTargetsExtension.StartApplication
- Card template: "CardTemplateUI component not found on prefab"
- Share and vCard: FileUriExposedException
- Vuforia 11.4.4 needs ARCore XR Plugin >= 6.1.0 (not available for Unity 2022.3)
- Profile not reliably kept after navigation (CurrentProfile null)

## Delete in v1
- Firebase (Auth, Firestore, Storage, functions/)
- Vuforia and Vuforia Cloud
- Card generation and share
- Auth, profile setup and scan-mode screens

## Decisions
- Tracking: AR Foundation image tracking only
- Profile data: local JSON file
- Deploy: build the APK, then install with Unity's adb
