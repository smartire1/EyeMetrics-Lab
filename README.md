# EyeMetrics Lab

EyeMetrics Lab is a Windows desktop application that combines eye tracking with explainable AI (XAI) for retinal image analysis.
It records where a person looks on a retinal image, compares that attention with the saliency produced by a deep-learning
classifier, and reports the agreement as NSS (Normalized Scanpath Saliency).

This repository contains **only the application framework** (C# / WinForms). Analysis scripts, the model, the Python
environment and the eye-tracking heatmap tool are separate components and are not included here.

## Features

- Gaze recording on a loaded retinal image (Tobii Eye Tracker 5, Tobii Stream Engine)
- Gaze heatmap generation and overlay on the image
- XAI analysis: predicted class, confidence and attention metrics from an external Python pipeline
- NSS between the recorded gaze and the XAI saliency map
- Lesion mask editor
- Session metadata (JSON) and export of heatmap, XAI image, merged results and metrics

## Analysis modes

| Mode | What it does |
|---|---|
| Tracker | Records gaze on the loaded image and generates the heatmap |
| XAI-VIS | Runs the XAI analysis on the loaded image |
| Tracker + XAI-VIS | Both, started together |
| XAI Demo Mode | Loads precomputed XAI outputs instead of running inference (for demonstrations; results are not computed live) |

## Requirements

- Windows 10/11 x64
- .NET 8 SDK (Windows Desktop)
- Tobii Eye Tracker 5 with its runtime, for the tracking modes
- External components (see below) for heatmap and XAI features

## Build

```powershell
dotnet build TobiiForm.csproj -c Release
```

Or open `TobiiForm.sln` in Visual Studio 2022.

## External components

At startup the application looks upwards from its executable for a folder containing `utils/` and expects this layout:

```
utils/
├── conda/venv/              Python virtual environment (Scripts/python.exe)
├── GazePointHeatMap-master/ gaze heatmap tool (gazeheatplot.py)
├── XAI_VIS/                 XAI pipeline (main.py, compute_nss.py, model weights)
│   └── DemoOutputs/<image_id>/   optional: precomputed outputs for XAI Demo Mode
└── Temp/                    session data, created at runtime
```

These folders are excluded from version control. Without them the application still starts, but the corresponding
features show an error message.

### Setting up from a clone

The external components are distributed separately as archives that mirror the `utils/` layout:
copy their `utils/` content into the repository root, place the model weights in `utils/XAI_VIS/`, then create the
Python environment where the application expects it:

```powershell
py -3.12 -m venv utils\conda\venv
utils\conda\venv\Scripts\pip install -r utils\XAI_VIS\requirements.txt --index-url https://download.pytorch.org/whl/cpu --extra-index-url https://pypi.org/simple
```

The XAI pipeline loads the DINOv2 code through `torch.hub` (`facebookresearch/dinov2`); on first use it is downloaded
unless it is already in the local torch hub cache.

## Notes

- Pupil data is not available with the current Tobii license and is not recorded.
- The application was developed as part of an academic internship and research project.
