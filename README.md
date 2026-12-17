This repository contains samples demonstrating the usage of the PICO Avatar SDK.
The `release/6.1.0` branch uses PICO Avatar SDK 6.1.0 and its public samples.

# Requirement

| Environment                 | Version            |
|-----------------------------|--------------------|
| Unity Editor                | &ge;2022.3         |
| PICO Avatar SDK             | &ge;6.1.0          |
| PICO Unity SDK (XR)         | &ge;6.0.0          |
| PICO Device's System Version| &ge;6.0.0          |

# SampleList

The `MenuEntry` scene is the entry point that links to every sample scene below.
The imported samples are located at `Assets/Samples/PICO Avatar/6.1.0/PicoAvatarSamples`.

| Sample                     | Description                                                                   |
|----------------------------|-------------------------------------------------------------------------------|
| LoadAvatarSample           | Load and render a PICO Avatar.                                                |
| AvatarIKSample             | Avatar inverse kinematics (IK) usage.                                         |
| AvatarMirrorSample         | Mirror and IK synchronization for the avatar.                                 |
| BodyTrackingSample         | Full-body tracking driven by the PICO Body Tracker.                          |
| HandPoseAPISample          | Custom hand pose and gesture API usage.                                       |
| HeightAutoFitAPISample     | Height auto-fit API usage.                                                    |
| DynamicAnimationClipSample | Play and control dynamic animation clips.                                     |
| PacketSyncAPISample        | Network packet data sync reference; the transport layer is not included.      |
