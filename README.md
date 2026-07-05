# CorazonHUD 🎮❤️

Demo de **transformaciones geométricas** en Unity con estilo pixel-art retro:

- **Corazón 3D (voxels)** — ROTACIÓN: gira sobre su eje Y como ítem de videojuego, flota arriba/abajo, late "ba-dum" y proyecta sombra en el piso. Se puede mover con las flechas o WASD.
- **Vela pixel-art** — TRASLACIÓN: se desplaza de ida y vuelta (ping-pong) sobre el eje X.

## Requisitos

- Unity **2022.3.42f1** (LTS) o compatible.

## Cómo usarlo

1. Clona el repositorio.
2. En Unity Hub: **Add → Add project from disk** y selecciona la carpeta.
3. Al abrirlo, la escena `Transformaciones` se genera automáticamente (script en `Assets/Editor/`). Si no, menú **Herramientas → Crear Escena Transformaciones**.
4. Dale **▶ Play**.

## Estructura

```
Assets/
├── Editor/     SetupEscenaCorazon.cs   → arma las escenas automáticamente
├── Scenes/     Transformaciones.unity  → escena principal
│               CorazonJuego.unity      → demo del corazón sprite animado
├── Scripts/    RotacionObjeto.cs       → transformación: rotación
│               TraslacionObjeto.cs     → transformación: traslación
│               CorazonMovimiento.cs    → animación completa de ítem de juego
├── Sprites/    CorazonPixel.png, VelaPixel.png, Sombra.png
└── Materials/  materiales del corazón 3D
```

Los sprites pixel-art fueron generados por código y el corazón 3D se construye cubo por cubo (voxels) a partir de la misma cuadrícula de píxeles.
