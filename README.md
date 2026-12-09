<p align="center"><img src="Assets/StreamingAssets/LittleHeroHomeTest/assets/logo-en.png" width="420" alt="Little Hero Home"></p>

# Little Hero Home

**Little steps. Real-life responsibilities. Rewards chosen together.**

A cozy, parent-guided routine game from **Lost Sparrow Studios**. Children help a cheerful friend care for a dollhouse, then try the same responsibilities in real life. Parents create tasks, review completion and turn earned stars into meaningful family rewards.

**[Download for Android](https://github.com/Karimi-Aflak/home-of-little-hero/releases/latest)** · **[Play / download on itch.io](https://lost-sparrow.itch.io/home-of-little-hero)**

The itch.io page is live. The Releases section provides versioned APK downloads and release notes.

## Why we built it

Daily routines can be easier to talk about when children can see a clear goal and participate in choosing their rewards. Little Hero Home connects a small, playful interaction with a real-world action: tidy a bed, put toys away, read together, or complete a task a parent has created.

Our goal is to give families a friendly structure for encouragement, shared expectations and conversations about responsibility. The game is designed to support positive reinforcement and practice; it does not promise specific developmental outcomes or replace a parent's judgment.

## Make the routine your own

| Feature | What your family can do |
| --- | --- |
| Custom parent tasks | Name a responsibility, choose stars, set days and daily frequency, and optionally add a timer. |
| Photo rewards | Pick an image from your device, position and crop it, and create a reward your child recognizes. |
| Parent approval | Keep real-life completion separate from playing the animation. Review tasks before awarding stars when approval is enabled. |
| A shared reward plan | Set prices, let the child request a reward, then mark it delivered or cancel the request. |
| A cozy dollhouse | Explore five rooms and seven built-in activities, including tidying the bed, brushing teeth and reading. |
| English and Persian | Switch the interface language, with matching direction and number formatting. Publication screenshots here use English. |
| Local backups | Export and restore game data as a JSON file. |

### Parents set the goal

<img src="docs/screenshots/03-custom-parent-task.jpg" width="340" alt="Custom task: Pack my school bag, 25 stars, five-minute timer, daily schedule and parent approval">

### Rewards can be personal

<img src="docs/screenshots/04-reward-photo-crop.jpg" width="300" alt="Choose and crop a custom reward photo"> <img src="docs/screenshots/05-custom-photo-reward.jpg" width="300" alt="A custom storybook reward with a photo and a 150-star price">

### A warm place to practice

<img src="docs/screenshots/02-dollhouse-home.jpg" width="300" alt="The dollhouse home and five rooms"> <img src="docs/screenshots/08-tidy-room-activity.jpg" width="300" alt="Interactive bedroom with a rumpled blanket to tidy">

Screenshots were captured from the working web version, which supplies the Android game's interface. They use fictional demo data. The book image demonstrates the photo-import feature; families can choose their own photos. These are not Android device captures.

## How a family session works

1. Choose a character and a name, then set a four-digit parent PIN.
2. Agree on a few manageable responsibilities and rewards together.
3. Let the child explore an activity or select a custom task.
4. Complete the real-world task and tap **I did it!** or **I did it too!**.
5. A parent reviews completion if required; earned stars can be used to request a reward.
6. Deliver the agreed reward and record it in the parent area.

Start with small, achievable goals. Shared reading, choosing a family activity or spending time together can be rewards too. Keep encouragement supportive rather than using points as punishment.

## Download and install

- Current prepared build: **1.9.9**, Android version code **199**.
- Android **7.1 / API 25 or later**, **ARM64** device required.
- Download the signed APK from GitHub Releases or the future itch.io page. Installation permission for that download source may be required by Android.
- To update an existing installation, use a build signed with the same signing key. Back up your game before uninstalling or changing installations.

There is no Windows, macOS or iOS application release in this repository. A browser preview is available for development.

## Privacy and family use

The game stores its profile, tasks, reward photos and progress locally in browser/WebView storage. Its game code does not require an account or implement a cloud upload service for reward photos. Exported backups may contain the child's chosen name, reward photos and progress; keep them private. Clearing application data or uninstalling may remove local progress.

The parent PIN is a convenience gate within the game, not an operating-system parental-control or monitoring service. This project is a routine companion, not a clinical or therapeutic intervention. Review platform and dependency behavior separately before making broader privacy claims.

## For developers

The Android app uses **Unity 6000.3.24f1** and **gree/unity-webview** to present the bundled HTML, CSS and JavaScript game offline.

| Location | Purpose |
| --- | --- |
| `Assets/StreamingAssets/LittleHeroHomeTest/` | Game interface, state engine, localization and media |
| `Assets/LittleHeroHome/Scripts/` | Android WebView bootstrap |
| `Assets/LittleHeroHome/Editor/` | Branding and build helpers |
| `Assets/LittleHeroHome/LittleHeroHomeTest.unity` | Android build scene |
| `docs/` | Publication copy, screenshots and release guidance |

Open the Unity project, restore its declared packages and install Android Build Support with compatible SDK, NDK and JDK. Configure your own local signing key in Publishing Settings before building. Never upload signing keys, passwords, backups or generated build caches to a public repository.

For a local browser preview, serve `Assets/StreamingAssets/LittleHeroHomeTest/` with a static HTTP server and open `index.html`. The Android bootstrap itself is device-only.

## Project status and credits

Created by **Mohammad Hossein Karimi Aflak** and **Iman Karimi Aflak**, under **Lost Sparrow Studios**. The current project includes a bilingual interface, custom responsibilities, reward photos, parent approvals, a dedicated studio launch sequence and a signed Android build. Artwork and branding include AI-assisted generation and editing.

The APK's signature and bundled game files were checked. The current build has not been installation-tested on a physical Android device in this release workflow. Feedback on readability, routine design and device compatibility is welcome through repository issues; do not post private family data.

## License

Original contributions covered by the scope notice use the **Mohammad Karimi License (MKL) 1.1**. This is a custom, non-commercial/source-available license with an independent-project exception; it should not be described as an OSI-approved open-source license. Read [LICENSE.txt](LICENSE.txt), [LICENSE-SCOPE.txt](LICENSE-SCOPE.txt) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). Third-party components retain their own terms.
