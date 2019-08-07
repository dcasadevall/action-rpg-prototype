# Jobaholics

A topdown office crawler hack and slash

## Level Generation

## How do I generate a level?

Drag the LevelRoot prefab to your scene. 

If using nested prefabs, YOU MUST UNPACK THE PREFAB. Right click on the level root prefab
imported in your scene then click "Unpack Prefab Completely".

You can assign different level generation data if you wish.
The level will be generated when you play the scene.

In the editor, click "generate level" to test a full level generation.
"Generate Step" generates 1 block of the level at a time.

## How do I generate a level block?

* Go to Prefabs/RoomPrototypes/ and copy one of the existing prefabs.
* Open the prefab and Move the num tiles width + height on the inspector.
* Click the generate button

