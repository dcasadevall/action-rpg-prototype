# Jobaholics

A topdown office crawler hack and slash

## Level Generation

## How do I generate a level?

Drag the LevelRoot prefab to your scene. 

You can assign different level generation data if you wish.
The level will be generated when you play the scene.

In the editor, click "generate level" to test a full level generation.
"Generate Step" generates 1 block of the level at a time.

The "Starting block" Will always be generated for you in editor mode, when using the LevelGeneratingBehaviour.
This is to facilitate testing. Don't need to modify the LevelRoot even though it shows out of sync.

## How do I generate a level block?

* Go to Prefabs/RoomPrototypes/ and copy one of the existing prefabs.
* Open the prefab and Move the num tiles width + height on the inspector.
* Click the generate button

