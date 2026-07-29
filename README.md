<p align="center">
  <img src="Assets/AppIcon/Icon.png" alt="Campus USV application icon" width="150" />
</p>

<h1 align="center">Campus USV</h1>

<p align="center">
  <strong>Android campus orientation and navigation using an interactive 2D map, augmented reality and a conversational assistant.</strong>
</p>

<p align="center">
  Bachelor’s thesis project developed at the Faculty of Electrical Engineering and Computer Science,<br>
  Ștefan cel Mare University of Suceava.
</p>

## Overview

**Campus USV** is an Android application designed to help students, university staff and visitors find destinations across the USV campus.

The application combines several functional modules into one coherent flow:

- an interactive 2D campus map;
- local route calculation on a waypoint graph;
- outdoor augmented-reality guidance;
- GPS and compass-based orientation;
- a campus-specific conversational assistant;
- contextual information about university locations and services.

## Screenshots

<table>
  <tr>
    <td align="center" width="33%">
      <img src="docs/screenshots/home-screen.png" alt="Campus USV home screen" width="220" />
      <br><sub><b>Home screen</b><br>Main access to the 2D map, AR navigation and AI assistant.</sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/screenshots/interactive-2d-route.png" alt="Campus USV interactive 2D map with a calculated route" width="220" />
      <br><sub><b>Interactive 2D map</b><br>Destination selection, local route preview and transition to AR.</sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/screenshots/ar-route-guidance.jpg" alt="Campus USV augmented-reality guidance towards Building C" width="220" />
      <br><sub><b>AR route guidance</b><br>Outdoor guidance using distance, route progress and waypoint breadcrumbs.</sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="33%">
      <img src="docs/screenshots/arrival-confirmation.jpg" alt="Campus USV destination arrival confirmation" width="220" />
      <br><sub><b>Arrival confirmation</b><br>Clear destination feedback after the final route segment.</sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/screenshots/ai-location-actions.jpg" alt="Campus USV conversational assistant identifying Auditorium Joseph Schmidt" width="220" />
      <br><sub><b>Location identification</b><br>Campus entity recognition with map and navigation actions.</sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/screenshots/ai-contextual-schedule.png" alt="Campus USV conversational assistant showing contextual swimming pool schedule information" width="220" />
      <br><sub><b>Contextual information</b><br>Campus-specific schedules and live information presented in conversation.</sub>
    </td>
  </tr>
</table>

## Main features

### Interactive 2D map

- Selectable buildings, entrances and points of interest
- Searchable campus locations
- User-position marker
- Route drawing directly on the map
- Map panning and zooming
- Direct transition from a selected destination to AR navigation

### Local route calculation

- Campus represented as a graph of intermediate waypoints
- Dijkstra-based shortest-path calculation
- Route reconstruction from the current position to the selected entrance
- Graph validation for duplicate IDs, missing neighbours, asymmetric links and isolated points
- Optional accessible-route preference

### Augmented-reality navigation

- Built with AR Foundation and Google ARCore
- GPS and compass-based heading
- 3D directional arrow
- Distance to the next waypoint
- Route breadcrumbs
- Arrival detection and destination panel
- Route resynchronisation when a waypoint is missed or passed
- Clear handling of the AR scene when no destination has been selected

### Conversational assistant

The assistant is connected to a local knowledge base containing campus-specific entities, including:

- university buildings and entrances;
- lecture rooms and amphitheatres;
- faculty secretariats and dean offices;
- the university library;
- the swimming pool;
- BookCafe;
- Auditorium Joseph Schmidt;
- admission-related locations and other campus points of interest.

Example requests:

```text
Where is Building C?
Show Building A on the map.
Start navigation to Auditorium Joseph Schmidt.
Where is the FIESC secretariat?
Is the library open now?
What events are taking place at the Auditorium?
What is the swimming pool schedule?
```

The assistant interprets the user’s intent and identifies the relevant campus entity. Route calculation and navigation remain deterministic and are performed locally by the application.

### Contextual live information

The project includes adapters for public information sources such as:

- library opening hours;
- swimming-pool schedules;
- events published for Auditorium Joseph Schmidt.

### User interface

- Romanian and English language support
- Light and dark themes
- Permission-status feedback
- Safe-area handling for modern Android devices
- Contextual suggestion chips and follow-up actions

## Application flow

1. The user searches for or selects a destination.
2. The destination is displayed on the interactive 2D map.
3. The application resolves the most suitable entrance and nearby waypoints.
4. A local route is calculated using the campus waypoint graph.
5. The route is transferred to the AR scene.
6. The user is guided using GPS, compass data and a 3D directional arrow.
7. The route advances dynamically until the destination is reached.

## Architecture

The project is organised around three Unity scenes:

- **Home** — main menu, settings and conversational assistant;
- **Harta2D** — interactive map, destination selection and route preview;
- **AR** — outdoor augmented-reality navigation.

Important modules include:

```text
Assets/Scripts/
├── AI/
│   ├── Actions/
│   ├── Conversation/
│   ├── Core/
│   ├── Data/
│   ├── LiveInfo/
│   ├── Providers/
│   └── UI/
├── AR/
├── Localization/
├── Map/
├── System/
└── UI/
```

## Technology stack

- Unity **2022.3.62f3 LTS**
- C#
- Android
- AR Foundation **5.2.0**
- Google ARCore XR Plugin **5.2.0**
- Unity UI and TextMesh Pro
- GPS and compass sensors
- UnityWebRequest for public contextual information
- Local campus knowledge base and waypoint graph

## Getting started

### Requirements

- Unity Hub
- Unity **2022.3.62f3** with Android Build Support
- Android SDK, NDK and OpenJDK installed through Unity Hub
- An ARCore-compatible Android device
- Camera and precise-location permissions

### Open the project

1. Clone the repository:

```bash
git clone https://github.com/AndreiBujor18/Campus-USV-Mobile-Navigation.git
```

2. Open Unity Hub and select **Add project from disk**.
3. Choose the cloned project directory.
4. Open it using Unity **2022.3.62f3**.
5. Allow Unity to restore the packages and regenerate the `Library` folder.

### Build for Android

1. Open **File → Build Settings**.
2. Select **Android** and choose **Switch Platform**.
3. Confirm that the scenes are enabled in this order:
   - `Assets/Scenes/Home.unity`
   - `Assets/Scenes/Harta2D.unity`
   - `Assets/Scenes/AR.unity`
4. Connect an ARCore-compatible device with USB debugging enabled.
5. Select **Build and Run**.

## AI provider and API-key security

The public repository is configured to use the local **MockOnly** provider and contains **no API key**.

The provider abstraction also contains an API implementation for educational and experimental use. A secret key must never be committed to the repository, stored in a Unity scene or embedded in a distributed Android application. A production implementation should send AI requests through a secured backend service that stores the credential server-side.

## Limitations

- Outdoor GPS and compass accuracy varies with the device and environment.
- AR guidance is designed primarily for outdoor campus navigation.
- Routes and entrances are modelled specifically for the USV campus.
- Some contextual information depends on the availability and structure of public external pages.
- The accessible-route option is a technical graph-filtering mechanism, not an official accessibility certification.

## Possible future improvements

- Secured backend for AI requests
- Administrative dashboard and online database
- User accounts, favourite destinations and route history
- Indoor navigation
- Extended and formally validated accessibility data
- A* pathfinding for a larger navigation graph
- Additional university locations and services
- Automated testing and continuous integration

## Academic context

This project was developed as a bachelor’s thesis in the **Computer Engineering** programme at the Faculty of Electrical Engineering and Computer Science, Ștefan cel Mare University of Suceava, in 2026.

**Bachelor’s thesis presentation grade: 10/10**

## Author

**Andrei Bujor**

- GitHub: [AndreiBujor18](https://github.com/AndreiBujor18)
- Faculty of Electrical Engineering and Computer Science
- Ștefan cel Mare University of Suceava

## Third-party components

The repository contains Unity packages, TextMesh Pro resources, fonts and the Unity UI Rounded Corners component. Their respective licences and notices remain included in their original directories.
