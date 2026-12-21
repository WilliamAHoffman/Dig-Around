# Dig-Around

Dig-Around is a Unity 2D project with a procedurally generated, tile-based world. The world is divided into chunks, and each cell can have a floor tile and a wall tile. Noise settings and configurable generation rules determine the tiles; chunks are generated and rendered as the player moves through the world.

## Requirements

- Unity Editor **6000.3.11f1** (the version recorded in `ProjectSettings/ProjectVersion.txt`)
- The Unity packages and assets included with the project

## Open and run

1. Open Unity Hub and choose **Add** or **Open**, selecting the project folder that contains `Assets`, `Packages`, and `ProjectSettings`.
2. Open the included `Tester` scene from `Assets/Scenes`.
3. Enter Play mode.

The scene must retain its Inspector references between the game controller, managers, databases, generator, tilemaps, player, and input actions. Those references are part of the project setup.

## How the code is organized

- **`Assets/Scripts/FractalGen`** — Generates cells using world layers, noise-based layer selection, decorators, conditions, and tile-setting actions.
- **`Assets/Scripts/Chunks`** — Stores chunk data, converts between world/chunk/local coordinates, queues chunk work, and renders floor and wall tilemaps.
- **`Assets/Scripts/BloxelData`** — Defines Bloxel assets and their floor/wall tile properties.
- **`Assets/Scripts/DataBaseAssets`** — Registers and looks up Bloxel and noise assets by ID or stable name.
- **`Assets/Scripts/Noise` and `Assets/Scripts/Randomness`** — Configure FastNoiseLite sampling and deterministic pseudo-random values.
- **`Assets/Scripts/Game Logic`** — Exposes shared game references, stores world settings, and starts or clears world data.
- **`Assets/Scripts/Input` and `Assets/Scripts/Movement`** — Pass input actions to the player's Rigidbody2D movement.
- **`Assets/Scripts/DevTools` and `Assets/Scripts/Editors`** — Provide development and Unity editor helpers.

## World generation flow

1. `GameManager` sets up the game and can choose a new world seed. It asks `ChunkManager` to create the starting area.
2. `ChunkLoader` tracks the target's position and requests nearby chunks. It keeps a wider outer range of generated chunks before unloading them.
3. `FractalWorldGenerator` visits every cell in a chunk. It initializes each cell with the configured default Bloxel ID and runs the configured world layers at that world coordinate.
4. Each `FactalWorldLayer` can apply a base decorator, sample a `NoiseSettings` asset, and run child layers whose configured noise ranges include that sample.
5. A `FractalDecorator` runs its rules in list order. A rule applies its tile actions only when all of its configured conditions pass. Conditions can use noise ranges, noise similarity, existing floor/wall IDs, or a coordinate-based chance.
6. The generated chunk stores floor and wall IDs. `ChunkManager` looks up the corresponding Bloxel assets and places their selected Unity tiles into the floor and wall Tilemaps.

The chunk loader's generation uses Unity coroutines to spread work over frames. It is not worker-thread or background-thread generation.

## Configuration notes

World content is primarily configured through ScriptableObject assets under `Assets/ScriptableObjects`. The generator's layer list, each layer's noise and sublayer ranges, decorators, conditions, Bloxel database, and default Bloxel all affect the resulting terrain.

- `GameVariables` contains the world seed, chunk size, and world frequency scale.
- Noise samples are remapped from FastNoiseLite's `-1…1` output to `0…1` for layer ranges and noise-target rules.
- Bloxel database IDs must be unique and nonnegative. The configured default asset must be registered in the database.
- Generation and tile variation use deterministic hashes based on the world seed, coordinates, and other values. With the same configuration and seed, choices are intended to be repeatable.
- Noise assets need to be initialized before sampling. The game controller prepares the databases during startup; keep that setup in place.

## Player movement

`PlayerController` reads the configured movement and sprint Input Actions and passes them to `PlayerMovement`. Movement is applied in physics updates through `Rigidbody2D.MovePosition`; diagonal input is clamped so it does not increase movement speed. Sprinting toggles between the configured normal and sprint speeds.

## Chunk terms

- **Chunk coordinate:** identifies a chunk in the world.
- **Local coordinate:** identifies a cell inside one chunk.
- **World coordinate:** identifies a cell across the complete world.
- **Unload:** removes a rendered chunk from the Tilemaps and cancels queued work while keeping its generated chunk data.
- **Delete:** removes the chunk data as well as its rendered tiles.

## Example worlds

- ![Project world one](World_Images/Combined_44.png)
- ![Project world two](World_Images/Combined_47.png)

## Older iterations

- ![Project older worlds one](World_Images/Combined_1.png)
- ![Project older worlds two](World_Images/Combined_10.png)
- ![Project older worlds three](World_Images/Combined_18.png)
- ![Project older worlds four](World_Images/Combined_2.png)
- ![Project older worlds five](World_Images/Combined_4.png)

## River Tests

- ![Project river world one](World_Images/Combined_42.png)
- ![Project river world two](World_Images/Combined_43.png)