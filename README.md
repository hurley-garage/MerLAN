# MerLAN (2011 Archive)

A preserved snapshot of **MerLAN**, a legacy 2011 WPF/C# multi-rig hardware telemetry dashboard originally built to monitor local Folding@home and overclocked workstation nodes over the LAN.

This repository is maintained as a historical artifact for the **hurley-garage** showcase—preserved as-is rather than ported to modern .NET.

## Original 2011 Fleet Monitored
* **`CHARLIE-SR2`** — Dual Intel Xeon X5680 (EVGA Classified SR-2), GTX 580 / GTX 465 / GTX 480
* **`CHARLIESB1-PC`** — Intel Core i7-2600K (ASUS P8P67 EVO), Dual GTX 580
* **`CHARLIE-PC2`** — Intel Core i7-965 (ASUS P6T6 WS Revolution), GTS 450
* **`CJSERV2`** — Intel Core i7-965 (EVGA 121-BL-E756), GTS 450
* **`CJPORT12`** — Intel Core 2 / Genuine Intel laptop node, Dual GeForce 8700M GT

## Solution Layout
* **`MerLAN/`** — Main WPF desktop UI (`MerLANMain.xaml`, `ComputerGUI`, `HardwareGUI`, `SensorGUI`, drag-and-drop canvas)
* **`MerLANLib/`** — Core library containing:
  * `Dashboarding/` — Custom skeuomorphic WPF gauges, dials, odometers, LEDs, and thermometers
  * `HardwareMonitor/` — OpenHardwareMonitor-era sensor/LPC/NVAPI/SMART polling layer
  * `Newtonsoft.Json/` — Vendored 2010–2011 source copy for serialization
* **`MerLANPrey/`** — Lightweight remote node/agent helper

## Archive Notes
* **Kernel driver binaries omitted:** Legacy unsigned `WinRing0*.sys` driver binaries were intentionally stripped from this repository to prevent Windows Defender/AV heuristics flags. Source files (`KernelDriver.cs`, `Opcode.cs`, `Ring0.cs`) remain for historical reference only.
* **Build artifacts stripped:** `bin/`, `obj/`, `.vs/`, `.pdb`, `.cache`, `*.user`, `*.suo`, and generated `FileListAbsolute.txt` manifests are excluded.
* **Screenshots:** Add `Shot1.jpg`, `Shot4.jpg`, `Shot5.jpg`, and `Shot6.jpg` under `screenshots/` to complete the archive.

## Status
**Archived / Read-Only.** Built for the .NET Framework 3.5/4.0 era on Windows.
