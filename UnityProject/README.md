# Karanlık Okul — Unity mobile source

Targets: Android + iOS. Intended presentation: landscape, third-person over-the-shoulder.

## Included source scripts
- `Assets/Scripts/Input/MobileJoystick.cs`: touch joystick for a UI background/handle.
- `Assets/Scripts/Player/ThirdPersonMobileController.cs`: CharacterController movement relative to the camera and optional Animator parameters.
- `Assets/Scripts/World/SchoolGate.cs`: smooth two-leaf gate opening/closing.
- `Assets/Scripts/Students/StudentAmbientMotion.cs`: subtle ambient idle movement for Animator-driven student characters.

## Setup
1. Create/open a Unity 6 3D project and copy this folder's `Assets` directory into it.
2. Add a CharacterController to the player and assign the joystick and camera pivot in the Inspector.
3. Create a Canvas joystick with background and handle RectTransforms; assign both to MobileJoystick.
4. Put each gate leaf pivot at its hinge, assign both leaves to SchoolGate, and call `Open()` or `Toggle()` from an interaction trigger/button.
5. Add an Animator to each student and assign a properly rigged character model. The student script only adds subtle idle motion; it does not create a character model or walking animation.
6. Configure Android and iOS Build Profiles in Unity on a supported build machine/service.

## Honest project status
This repository contains source-code building blocks only. It is **not yet a complete Unity project or playable installable game**: there is no configured Unity scene, licensed realistic character/school asset pack, finished animation controller, audio, camera-look UI, QA, APK, or IPA. These scripts have not been compiled or device-tested here.

## Phone-only development limitation
GitHub stores and versions the source; it does not run Unity or produce mobile app builds. Android/iOS packaging requires a compatible Unity build environment. iOS signing also requires Apple's signing workflow and certificates. A cloud build service may help, but it must be configured separately.

## Visual target
Aim for high-quality physically based school architecture, rigged student characters, facial and locomotion animation, realistic lighting, and scalable Low/Medium/High quality settings. PUBG-level visual fidelity is a long-term asset and optimization target, not something these starter scripts provide by themselves.
