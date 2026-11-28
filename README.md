# COT 4900 — Facial Recognition for HCI (Eye Tracker)

**Course:** COT 4900 — Facial Recognition for HCI  
**Term:** Fall 2017  
**Updated:** November 2026 — modernized to **.NET 11** and **Emgu.CV 5.1** so the Windows app builds with current tools  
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
| `src/MobileEyeTracker/` | Xamarin / OpenCV Android eye tracker (archived stack) |
| `src/EyeTrackWithGoogleVision/` | Android Google Vision face tracker (archived stack) |
| `src/OpenCV.Binding/` | **Third-party** OpenCV Android binding (see `THIRD_PARTY.md`) |
| `Captures/` | Session videos, logs, and stills |
| `submitted/orginal export submited/` | Original multipart `EyeTrackerTests.7z` submission archive |

## Current Windows stack

The desktop eye tracker is the maintained build target. It targets **.NET 11** (`net11.0-windows`) and runs on Windows only.

> **2026 update:** The original 2017 code no longer built with current tooling. In November 2026 it was updated to .NET 11 and Emgu.CV 5.1, its build errors were fixed, and iris detection was restored, so anyone with the .NET 11 SDK can clone, build and run it.

- **WinForms** UI (`EyeTrackerForm`) + webcam via Emgu.CV `VideoCapture`
- **Emgu.CV 5.1** (OpenCV .NET wrapper) + Haar cascade XML files in `src/EyeTracker/`
- Detection pipeline in `Classes/` (`DetectFace`, `ItemsDetected`, `Circle`)

Mobile / Google Vision / OpenCV.Binding remain as **historical** Android coursework; they are not part of the .NET 11 modernization. They are Xamarin.Android projects, which Microsoft stopped supporting in May 2024 and current Visual Studio can't open, so they are kept as source archives only and are no longer in `EyeTracker.sln`.

## Build (Windows eye tracker)

On Windows, install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).

```bash
dotnet restore src/EyeTracker/EyeTrackerOnWindows.csproj
dotnet build src/EyeTracker/EyeTrackerOnWindows.csproj -c Release
dotnet run --project src/EyeTracker/EyeTrackerOnWindows.csproj
```

Or open `EyeTracker.sln` in Visual Studio 2026 (or any version with .NET 11 support) and run `EyeTrackerOnWindows` with a webcam.

## Third-party / licenses

- `src/OpenCV.Binding/` — vendor OpenCV binding used by `MobileEyeTracker` only; not authored coursework. Details: [`src/OpenCV.Binding/THIRD_PARTY.md`](src/OpenCV.Binding/THIRD_PARTY.md).
- Emgu.CV / OpenCV on Windows may be under LGPL; see `src/EyeTracker/License-LGPL.txt`.
