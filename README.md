# COT 4900 — Facial Recognition for HCI (Eye Tracker)

**Course:** COT 4900 — Facial Recognition for HCI  
**Term:** Fall 2017  
**Updated:** November 2026 — modernized to **.NET 11** and **Emgu.CV 5.1** so the Windows app builds with current tools, and a **macOS** version added  
**School:** Florida Atlantic University (FAU)  
**Author:** John Hernandez  
**Repository:** [bluefate/cot4900-facial-recognition-hci-eyetracker](https://github.com/bluefate/cot4900-facial-recognition-hci-eyetracker)

Prototypes from an HCI coursework project focused on **real-time eye tracking**: locate a face in a camera frame, find the eyes within that face, and estimate iris position so gaze-related interaction can be studied.

## Purpose — eye tracking for HCI

The goal is not generic face ID. The Windows and mobile apps explore **facial-feature pipelines that support eye tracking** in human–computer interaction experiments:

1. **Face** — Haar-cascade detection of the frontal face region  
2. **Eyes** — cascades constrained to the upper half of each face  
3. **Iris** — Hough circle estimates inside each eye ROI  

Live video overlays make the pipeline visible for demos and capture sessions:

| Overlay | Color | Meaning |
|---------|-------|---------|
| Face box | Red | Detected face region |
| Eye boxes | Blue | Detected eye regions |
| Iris circles | Green | Estimated iris / pupil area |

Session recordings and stills under `Captures/` document how the tracker behaved during Fall 2017 labs.

## Paper

**Eye Tracking with OpenCV: Eye Detection and Gaze Estimation** — John Hernandez

- Blog post: [blog.bluefatelabs.com](https://blog.bluefatelabs.com/post/eye-tracking-with-opencv-from-eye-detection-to-gaze-estimation)
- PDF (local copy): [`docs/eye-tracking-john-hernandez.pdf`](docs/eye-tracking-john-hernandez.pdf)

## Historical screenshots (Fall 2017)

Stills from original **Eye Tracker Form** session recordings.

**3 October 2017**

<img src="Captures/stills/2017-10-03-eye-tracker-form.jpg" alt="Eye Tracker Form — 3 Oct 2017" width="560" />

**7 November 2017**

<img src="Captures/stills/2017-11-07-eye-tracker-form.jpg" alt="Eye Tracker Form — 7 Nov 2017" width="560" />

## What’s in this repo

| Path | Description |
|------|-------------|
| `EyeTracker.sln` | Full solution (projects under `src/`) |
| `src/EyeTracker/` | Primary WinForms eye tracker (`EyeTrackerOnWindows`) |
| `src/HaarCascades/` | Haar cascade XML files used by both the Windows and macOS apps |
| `src/EyeTrackerOnMac/` | macOS eye tracker (`EyeTrackerOnMac`), console app with an OpenCV window |
| `Captures/` | Session videos, logs, and stills |
| `submitted/orginal export submited/` | Original multipart `EyeTrackerTests.7z` submission archive |

## Current Windows stack

The desktop eye tracker is the maintained build target. It targets **.NET 11** (`net11.0-windows`) and runs on Windows only.

> **2026 update:** The original 2017 code no longer built with current tooling. In November 2026 it was updated to .NET 11 and Emgu.CV 5.1, its build errors were fixed, and iris detection was restored, so anyone with the .NET 11 SDK can clone, build and run it.

- **WinForms** UI (`EyeTrackerForm`) + webcam via Emgu.CV `VideoCapture`
- **Emgu.CV 5.1** (OpenCV .NET wrapper) + Haar cascade XML files in `src/HaarCascades/`
- Detection pipeline in `Classes/` (`DetectFace`, `ItemsDetected`, `Circle`)

The 2017 Android prototypes (`MobileEyeTracker`, `EyeTrackWithGoogleVision` and the `OpenCV.Binding` library they used) were removed in 2026. They only reached face detection, and Xamarin, which they were built with, is no longer supported. They remain in the git history before this change.

## Build (Windows eye tracker)

On Windows, install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).

```bash
dotnet restore src/EyeTracker/EyeTrackerOnWindows.csproj
dotnet build src/EyeTracker/EyeTrackerOnWindows.csproj -c Release
dotnet run --project src/EyeTracker/EyeTrackerOnWindows.csproj
```

Or open `EyeTracker.sln` in Visual Studio 2026 (or any version with .NET 11 support) and run `EyeTrackerOnWindows` with a webcam.

## macOS eye tracker

Added in November 2026, `src/EyeTrackerOnMac` runs the same face → eye → iris pipeline, with the same Haar cascades and red/blue/green overlays, on **Apple Silicon** Macs.

- **.NET 11** console app (`net11.0`); frames are shown in an OpenCV window instead of WinForms
- **OpenCvSharp 4.14** with `OpenCvSharp4.runtime.osx.arm64`, because Emgu.CV's only macOS runtime has no `CascadeClassifier`
- Webcam capture via AVFoundation

### Build and run (macOS)

Install the .NET 11 SDK (for example `brew install --cask dotnet-sdk`), then:

```bash
cd src/EyeTrackerOnMac
dotnet run
```

- The first run asks for camera access for your terminal. If it was denied, allow it in **System Settings → Privacy & Security → Camera**.
- The app opens camera **1** by default, which is the built-in camera when an iPhone (Continuity Camera) or OBS Virtual Camera is also connected. Pass another index to choose a different camera, for example `dotnet run -- 0`.
- Press **Esc** or **Q** in the video window to quit.

## Third-party / licenses

- Emgu.CV / OpenCV on Windows may be under LGPL; see `src/EyeTracker/License-LGPL.txt`.
- OpenCvSharp (macOS build) is under the Apache 2.0 license; OpenCV itself is under the Apache 2.0 license.
- The Haar cascade files in `src/HaarCascades/` come from OpenCV's `data/haarcascades` and are under the Intel License Agreement (Copyright © 2000, Intel Corporation). `haarcascade_frontalface_default.xml` and `haarcascade_frontalface_alt.xml` were created by Rainer Lienhart; `haarcascade_eye.xml` and `haarcascade_eye_tree_eyeglasses.xml` by Shameem Hameed. The license text is kept in each file's header.
