# Operación Frontline — Shooter 3D FPS (Unity 6 URP)

Videojuego Shooter 3D en primera persona desarrollado en **Unity 6 (`6000.3.30f1`, Universal Render Pipeline)** con **12 niveles progresivos** (`Level01` a `Level12`), menú principal con selector de niveles, IA con navegación (`NavMeshSurface` + `NavMeshAgent`), combate por raycast, sistema de salud, pickups (botiquines y munición), HUD con TextMeshPro y audio sintetizado en tiempo real.

## Estructura del proyecto

- `Assets/_Game/Scenes/`: `MainMenu.unity` y `Level01.unity` a `Level12.unity`
- `Assets/_Game/Scripts/`: `FPSPlayer.cs`, `Health.cs`, `GunRaycast.cs`, `EnemyAI.cs`, `GameManager.cs`, `ShooterHUD.cs`, `Medkit.cs`, `AmmoPickup.cs`, `MainMenu.cs`, `AudioManager.cs` y `Editor/ProjectBuilder.cs`
- `Assets/_Game/Prefabs/`: `Enemy_Soldier`, `Enemy_Scout`, `Enemy_Heavy`, `Enemy_Sniper`, `Enemy_Boss`, `Medkit_01`, `AmmoBox_01`
- `Assets/_Game/Textures/` y `Assets/_Game/Materials/`: Texturas PBR CC0 de Poly Haven y materiales `URP/Lit`
- `Assets/_Game/Documentation/ASSETS_Y_LICENCIAS.txt`: Registro completo de URLs, autores y licencias CC0

## Controles

- **WASD / Flechas**: Moverse
- **Shift izquierdo**: Correr
- **Espacio**: Saltar
- **Ratón**: Apuntar / mirar
- **Clic izquierdo**: Disparar
- **R**: Recargar
- **Esc**: Pausar / liberar cursor
- **Enter** (al finalizar): Reiniciar nivel
- **N** (al ganar): Siguiente nivel
- **M** (al finalizar): Volver al Menú Principal

## Progresión de los 12 niveles

| Nivel | Misión | Enemigos | Vida Base | Vel. IA | Daño / Cadencia | Munición Inicial |
|---:|---|---:|---:|---:|---:|---|
| 1 | Puesto de Avanzada | 3 (Soldados) | 50 | 2.8 | 8 / 1.20s | 12 / 48 |
| 2 | Perímetro Sur | 4 (+Explorador) | 55 | 3.1 | 9 / 1.15s | 12 / 48 |
| 3 | Depósito de Suministros | 5 | 60 | 3.4 | 10 / 1.10s | 12 / 42 |
| 4 | Trincheras del Este | 6 | 65 | 3.6 | 11 / 1.05s | 12 / 36 |
| 5 | Sector Industrial | 7 (+Pesado) | 75 | 3.8 | 12 / 1.00s | 12 / 36 |
| 6 | Ruinas Urbanas | 8 (+Francotirador) | 80 | 4.0 | 13 / 0.95s | 12 / 36 |
| 7 | Puente Fortificado | 9 | 85 | 4.2 | 14 / 0.90s | 12 / 32 |
| 8 | Base de Comunicaciones | 10 | 90 | 4.4 | 15 / 0.85s | 12 / 32 |
| 9 | Asalto Nocturno | 11 | 95 | 4.6 | 16 / 0.80s | 12 / 28 |
| 10 | Búnker Blindado | 12 | 100 | 4.8 | 17 / 0.78s | 12 / 28 |
| 11 | Línea Crítica | 14 | 110 | 5.1 | 18 / 0.72s | 12 / 24 |
| 12 | Ciudadela Frontline (Jefe) | 15 (+Comandante Jefe) | 120 (Jefe 300) | 5.4 | 20 / 0.68s | 12 / 24 |
