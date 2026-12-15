# Art style guide — v1 (draft for owner review)

Reference mood: cozy, high-resolution isometric pixel art in the vein of modern cozy pixel management sims
(e.g. Bedside Manor: Hospital Tycoon). Use references for mood only; never copy assets.
Must look clearly different from Kairosoft: higher resolution, true isometric, pastel palette, smoother animation.

## Projection and sizes
- Isometric 2:1. Floor tile 64 × 32 px. Wall height: low, about hip height of a character, with glass windows.
- Characters about 40 px tall, 2 drawn directions (front-left, back-left) mirrored to make 4.
- Integer scaling only in game (2x / 3x / 4x). Never sub-pixel positions or rotation of sprites.
- No camera rotation: every object is drawn from one angle only.

## Colour
- Warm cream base floor. Each room type has its own floor colour (e.g. dev room soft blue, break room soft green, meeting room soft pink).
- Outlines in a darker shade of the fill colour, never pure black.
- Light from top-left. Two shade steps per material is enough.
- Each era shifts the palette slightly: 1980s neon accents, 1990s pastel, 2000s glossy blue, 2010s clean white, 2020s–30s soft futuristic.

## Characters
- Layered so they can be recoloured and combined: body, skin tone, hair, top, bottom, accessory.
- Readable silhouettes and big expressive faces; mood shown with a small icon above the head (cloud = burnout, spark = idea).
- Portraits: separate 96 × 96 px bust per head/hair combination, 4 expressions (neutral, happy, tired, angry).

## Animations (frames)
- Walk 6, type at desk 4, idle 2, sleep at desk 2, celebrate 4, argue 4.

## Props that tell time
- Computers per era: beige box + CRT → tower + CRT → flat monitor → slim laptop → VR headset / holo desk.
- Studio flavour: arcade cabinet, console shelf, whiteboard with sticky notes, server rack, trophy shelf, plants, coffee machine.

## UI (not pixel art)
- Flat, rounded panels with soft shadow, rounded readable font, rendered at native resolution above the pixel scene.

## Deliverables format
- Aseprite or PNG sprite sheets, transparent background, 1x scale, one sheet per object or character layer, consistent naming:
  `<category>_<name>_<era>_<direction>.png` (e.g. `prop_desk_80s_left.png`).
