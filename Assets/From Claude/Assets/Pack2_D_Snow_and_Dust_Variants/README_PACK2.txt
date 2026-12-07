OFFROAD 2D TOP-DOWN ASSET PACK 2  (SnowRunner-style, Unity-ready)
===================================================================
Same style as Pack 1: transparent PNGs, light from TOP-LEFT, baked shadows. Everything is meant to be
mixed with Pack 1. All vehicles face UP.

--- A: Terrain, Mountains, Mud, Waterfalls ---
Terrain_Tiles   256x256 seamless ground: ice, frozen lake, snow drifts / deep snow / snow tracks, desert dunes,
                cracked earth, cobblestone, canyon & rock strata, swamp, plowed field, crops, wheat, concrete,
                railway, wood planks, extra grass/mud/dirt/sand/gravel variants
Terrain_Blends  AUTOTILE transitions, 3 pieces per pair:  <top>_on_<base>_edge / _corner_in / _corner_out
                e.g. mud_on_grass_edge: mud fills the bottom half.  corner_in: top material only in the bottom-right
                quarter.  corner_out: base material only in the top-left quarter. Rotate in Unity to get all 4 sides.
                33 pairs: mud/deepmud/snow/sand/gravel/rock/forest/ice/swamp/asphalt/concrete on grass/dirt/etc.
Mountains       peaks (grey, brown, red, dark, sand, snow, forest), hills, mountain ranges, mesas, rock spires -
                shaded relief look, soft foothills so they blend with any ground
Cliffs          cliff wall strips (5 rock colours, snow-capped, h/v left/v right), canyon ravine tiles
Waterfalls      6 surfaces x 6 layouts (single, double cascade, wide, small stream, triple, twin cascade).
                The 'narrow' ones are 256 wide with a 124px channel - they connect to the river straight pieces (vertical).
Mud             mud lakes, clay pits, swamp bogs with reeds, tar pits, snow slush, mud puddles, rutted mud pits
                (soft alpha edges - drop them on top of any tile)

--- B: Rivers & Roads ---
Rivers          256x256 pieces on grass/snow/mud/sand/rock: straight, bend, T, cross, end (spring), wide, narrow,
                rapids, shallow ford, frozen river, plus big lakes (normal / swamp / frozen) and mist/foam FX.
                Suffix rXX = rotation. Bend r0 joins the LEFT and BOTTOM edges. T r0 joins left/right/bottom.
                'end' r0 is open on the left.
Roads           asphalt (clean/worn, with markings), dirt, gravel, concrete on grass/snow/sand: straight, bend, T,
                cross, dead-end. Same edge positions as the river pieces, so they line up.

--- C: Objects ---
Vehicles_Pack2  dump truck, logging crane truck, tow truck (+ with wreck), school bus, tractors, scout buggies, excavator,
                bulldozer, wheel loader, forklift, cement mixer, snowplow, 8x8 trucks, semi tractors, box / container /
                lowboy trailers (many colours, muddy + wreck versions)
Winch_Gear      winch hook, cable segments, tow strap, chain
Gas_Stations_Pack2  mini / truck-stop / diesel layouts x red/green/blue x clean/abandoned (ground+pumps, canopy TOP LAYER,
                building roof, FULL preview), gravel-pad versions, rural pumps, fuel depots
Garages         repair shop, hangar, service yards with lifts/pits, canopies, lifts, tool chests, benches, hoists
Village_Farm    village houses (6 roofs x intact/abandoned x 2 sizes), greenhouses, windmills, grain elevators, coops
Industrial      sawtooth factories, cooling towers, substations, pylons, radio towers, wind turbines, solar fields,
                lighthouse, radar, oil derricks, pumpjacks, bunker, mine entrance, tunnel portals, ore/sand piles,
                tower cranes, sawmills, church, sandbags, barbed wire, helipad, plane & helicopter wrecks
Railway_Docks   locomotives, wagons, boats (fishing, row, barge, ferry), piers
Trees_Pack2     palms, cacti, agave, willow, mangrove, birch, giant trees, forest clumps (pine/oak/autumn/snow/palm/dead),
                bush & grass clumps
Winter_Misc / Nature_Props   snow piles, ice chunks, mushrooms, root balls, winch anchor tree, long fallen logs
Cargo           SnowRunner-style cargo: concrete, pipes, beams, bricks, cable reels, generators, crates, log/plank bundles...
Map_Markers     delivery zones, objective rings, checkpoint flags
UI_Icons        21 glyphs x 5 badge colours (fuel, repair, garage, watchtower, truck, trailer, cargo, task, ...)
Props_Misc_Pack2 round road signs

--- D: Snow_Variants / Dust_Variants ---
Snow-covered and dusty (desert) versions of vehicles, buildings, gas stations - ready for winter / desert maps.

UNITY: Sprite (2D and UI), Single, Pixels Per Unit 64 (same value as Pack 1), Compression None, Tiles: Mesh Type Full Rect.
Previews of every folder are in the Previews zip.
