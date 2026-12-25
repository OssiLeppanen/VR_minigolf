# VR Minigolf

A team project built with Unity, C#, OpenXR and the XR Interaction Toolkit. Grip the club with one or both hands and line up your shot. 

## Videos

| [Gameplay](https://www.youtube.com/watch?v=1-RftztDcTo) | [Course Overview](https://www.youtube.com/watch?v=QkHTc2nW_us) |
| :---: | :---: |
| [![Watch VR Minigolf gameplay on YouTube](https://i.ytimg.com/vi/1-RftztDcTo/mqdefault.jpg)](https://www.youtube.com/watch?v=1-RftztDcTo) | [![Watch the course overview on YouTube](https://i.ytimg.com/vi/QkHTc2nW_us/mqdefault.jpg)](https://www.youtube.com/watch?v=QkHTc2nW_us) |

## My contributions (Ossi Leppänen)

- Implemented [two-handed club grips](Assets/Scripts/Hands/XRTwoHandAttach.cs) with separate attachment points for each hand.
- Calculated [club velocity at impact](Assets/Scripts/Club/ClubHit.cs) to set each shot’s [direction and strength](Assets/Scripts/Ball/BallMove.cs).
- Implemented [beach ball bounce](Assets/Scripts/Ball/BeachBall.cs) and [puck friction](Assets/Scripts/Ball/Puck.cs), and fixed issues with switching balls and recovering out-of-bounds shots.
- Added [audio mixer controls](Assets/Scripts/Sounds/SoundMixerManager.cs) for master, music and effects volume.

## Run in Unity

Clone the project with Git LFS enabled. Open `Assets/Scenes/Level Scene.unity` in Unity `6000.3.20f1` and use an OpenXR-compatible headset and controllers.
