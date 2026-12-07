OFFROAD 2D TOP-DOWN ASSET PACK  (SnowRunner-style, Unity-ready)
=================================================================
All sprites are transparent PNGs, drawn top-down with light from the TOP-LEFT
(shadows fall to the bottom-right and are baked in).

FOLDERS
  Vehicles/       light 4x4 trucks (9 colours + muddy + wrecks), 6x6 heavy trucks with
                  cargo (flatbed, logs, tarp, tanker, container, crates, pipes, chassis),
                  trailers, wrecked cars, wheels
  Trees/          pines (4 palettes x 3 sizes), snow pines, broadleaf/autumn trees, dead trees,
                  stumps, fallen logs
  Bushes_Plants/  bushes (berries/flowers), ferns, grass tufts, reeds, lilypads, flowers
  Rocks/          rocks (5 colours x 4 sizes), mossy, snowy, slabs, clusters, pebbles, cliff blocks
  Terrain_Tiles/  256x256 SEAMLESS ground tiles (grass, dirt, mud, deep mud, mud tracks, sand,
                  gravel, snow, forest floor, rock, asphalt, dirt road)
  Water/          water tiles, shore edge/corner tiles (grass/dirt/sand/mud), river straight /
                  bend / ford, ponds
  Buildings/      abandoned + intact houses, cabins, barns, warehouses, sheds, ruins, silos,
                  water towers, watchtowers, containers, caravans
  GasStation/     3 brands (red/green/blue) x clean + abandoned. Each set = ground+pumps,
                  canopy (TOP LAYER), store roof, FULL_preview (all combined), single pump
  Props_Fuel/     jerrycans, barrels, barrel stacks, fuel tanks, pallets of drums, pickup icons
  Props_Misc/     crates, pallets, tires, hay, log piles, tents, campfires, fences, barriers,
                  cones, signs, poles, dumpsters, well, outhouse, etc.
  Bridges/        wooden (intact/broken/rope), stone - vertical + horizontal
  Decals/         tire tracks, mud splats, oil stains, puddles, cracks, leaves, soft ground
                  patches (mud/dirt/grass/sand/snow) to hide tile repetition
  _Previews/      contact sheets of every folder (names under each sprite)

ORIENTATION: vehicles face UP (front of the truck at the top of the image).

UNITY IMPORT SETTINGS (select all PNGs in the Project window)
  Texture Type: Sprite (2D and UI)    Sprite Mode: Single
  Pixels Per Unit: 64 (a 256px tile = 4 units; pick one value and keep it for everything)
  Filter Mode: Bilinear (or Point for a pixel look)    Compression: None / High Quality
  Mesh Type: Full Rect for tiles.   Pivot: Center (vehicles: set pivot near rear axle if you like)
  Tiles: Wrap Mode = Repeat if you use them on a tiled/Sprite Renderer (Draw Mode: Tiled).

LAYERING TIP: ground tiles < decals < water/shore < rocks/bushes < buildings/vehicles
  < tree canopies and gas-station canopy (top).
