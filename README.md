# Up all

Juego desarrollado en **Unity 6000.0.36f1** (URP).

## Abrir el proyecto

1. Instalar Unity Hub.
2. Desde el Hub instalar el editor **6000.0.36f1** exacto (`Installs -> Install Editor -> Archive`).
3. `Add project from disk` y seleccionar esta carpeta.

La primera apertura regenera `Library/` y reimporta los assets, lo que toma varios minutos.

## Estructura

- `Assets/scripts/` — codigo propio del juego
  - `personaje.cs` — controlador del personaje
  - `legs.cs` — logica de piernas
  - `cambiarEscena.cs` — transiciones entre escenas
- `Assets/Scenes/` — `SampleScene.unity` (principal), `menu.unity`
- `Assets/character/`, `animations/`, `sounds/`, `images/` — recursos del juego
- `Assets/BrokenVector/`, `Polygonal Mind/`, `FastMesh/`, `SKY city lite/`, `Skybox/` — asset packs de terceros

## Paquetes principales

Universal Render Pipeline 17.0.3, Cinemachine 3.1.3, Input System 1.12.0,
ProBuilder 6.0.4, AI Navigation 2.0.5, Timeline, Visual Scripting.
