# Karanlık Okul — Unity project source

**Target:** Android + iOS, landscape, third-person over-the-shoulder camera.

This repository contains a Unity project skeleton and runtime scene builder. It is a gameplay foundation, **not a finished commercial-quality game or a verified mobile build**.

## Create the gameplay scene

1. Install the Unity Editor version listed in `ProjectSettings/ProjectVersion.txt` with Android Build Support. Add iOS Build Support if building on macOS.
2. Open the `UnityProject` folder in Unity Hub.
3. Wait for packages and scripts to compile.
4. In Unity, choose **Karanlik Okul → Build Playable Scene** from the top menu.
5. Open `Assets/Scenes/KaranlikOkul.unity` and press Play.
6. For a phone build, choose File → Build Profiles, select Android or iOS, and configure signing/build settings.

The Editor menu command creates the initial scene and adds it to Build Settings. The runtime bootstrap creates the courtyard, school entrance, classroom blockout, player, camera, touch controls and story prompts.

## Included gameplay systems

- Runtime-generated school courtyard and classroom blockout.
- Third-person camera rig with shoulder offset and touch look input.
- CharacterController player movement and on-screen movement joystick.
- Hold-to-run and action buttons.
- Animated opening gate and double doors.
- Story checkpoints and objective/subtitle progression.
- Ambient student NPC movement and a temporary procedural student/player visual rig.

## Controls

- Left virtual joystick: move.
- Drag the right side of the screen: rotate camera.
- RUN: hold to run.
- ACTION: open nearby doors and advance nearby story interactions.
- Keyboard: WASD/arrow keys through Unity legacy input axes.

## Honest quality and build status

The generated people are still primitive placeholder meshes. The school and classroom are greybox/procedural geometry. There are no production-quality skinned human models, facial rigs, professional locomotion/mocap animations, finished soundscape, enemy AI, complete chapter, save system, graphics settings, device QA, APK or IPA yet. No Unity editor/compiler or physical-device build has been run from this chat, so compilation and runtime behavior still need verification in Unity.

The next major work is replacing placeholder meshes with properly licensed realistic 3D assets, authoring a polished school environment, implementing the full story and enemy behavior, then profiling and optimizing on multiple Android/iOS devices. Source code alone cannot create those art assets or sign/install an iOS app.

## Phone-only workflow

GitHub stores the project but cannot run Unity. A computer with Unity Hub is needed at least once to activate a Unity Personal license and produce the `.ulf` license file. A compatible cloud Unity environment or build service may be another route, but it has not been configured or verified here. iOS signing requires Apple's signing workflow.

## Automated Android build (GitHub Actions)

The repository includes `.github/workflows/build-android.yml`. It checks for these repository Actions secrets before building:

- `UNITY_LICENSE`: contents of the activated Unity Personal `.ulf` license file
- `UNITY_EMAIL`: email for the Unity account
- `UNITY_PASSWORD`: password for the Unity account

For a Personal license, use Unity Hub on a computer to activate the free license and create the `.ulf` file. Then add the three values privately under GitHub repository **Settings → Secrets and variables → Actions**. Never put license contents, passwords, or access tokens in source files or chat. Follow the official [GameCI activation instructions](https://game.ci/docs/github/activation/).

If the secrets are missing, the workflow will explain that setup is required and will not attempt a build. Once configured, it can build an Android APK when UnityProject changes or when manually started from the Actions tab. The APK is uploaded as an Actions artifact named `Karanlik-Okul-Android`.

The workflow has **not yet completed a successful Unity build**. This automated workflow is only a build pipeline; it does not replace realistic character/environment assets, gameplay completion, device testing, or iOS signing.
