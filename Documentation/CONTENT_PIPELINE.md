# ZULA ↔ HOLIDAY RUN Content Pipeline

1. Create original concepts in ZULA using its ComfyUI workflows.
2. Review output for consistency, licensing and family suitability.
3. Export game-ready media (PNG/TGA textures, FBX/GLB models where supported, WAV/OGG audio).
4. Import into Unity under Assets/_Project/Art or Audio.
5. Create Unity materials, rigs, animation controllers and prefabs in the Editor.
6. Profile memory, draw calls, texture sizes and mobile GPU cost on target devices.

ComfyUI/ZULA can generate or assist with source media. Unity assembles scenes, runtime animation, physics, input, packaging and device builds. Generated meshes and animations may need retopology, rigging, cleanup and optimization.

Naming:
- Characters: CHR_<id>_<variant>
- Environment props: ENV_<world>_<name>
- Obstacles: OBS_<world>_<name>
- Collectibles: COL_<world>_<name>
- Materials: MAT_<world>_<name>
- Audio: AUD_<category>_<name>

Record source workflow, model/checkpoint, usage rights, creator, export date, target platform, texture resolution, triangle budget and approval status for every asset.
