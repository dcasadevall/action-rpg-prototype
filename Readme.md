# Jobaholics

A topdown office crawler hack and slash

## Level Generation

### How do I generate a level in editor mode (Testing only)

Drag the LevelRoot prefab to your scene. 

You can assign different level generation data if you wish.
That will help you test the different generation datas.

In the editor, click "generate level" to test a full level generation.
"Generate Step" generates 1 block of the level at a time.

The "Starting block" Will always be generated for you in editor mode, when using the LevelGeneratingBehaviour.
This is to facilitate testing. Don't need to modify the LevelRoot prefab even though it shows out of sync.

If you want to modify the Starting block, you will have to modify the actual prefab instead.

### How do I test the generated level in play mode

If you want to test the generated level, simply play a scene with a "LevelSceneContext" in it.
The loaded data will depend on whatever is assigned in the context.
Note that "LevelSandbox" has a context in it, so hitting play there should just work.

### How do I generate a level block?

* Go to Prefabs/RoomPrototypes/ and copy one of the existing prefabs.
* Open the prefab and Move the num tiles width + height on the inspector.
* Click the generate button

### How do I create a layout for a level block?

* Create a prefab with a specific layout. The layout can also include Spawners (look at existing layouts for reference).
* Open the prefab for the level block you want (i.e: 5x1 Room) and add the new layout to the Layout Pool in the "Layout Spawner" component.

### How do I create spawners that will spawn npcs, weapons, furniture, etc... in a given layout?

In your layout prefab, create a game object and add the "Layout Element Spawner" Monobehaviour to it.
Select the element type and chance of spawning.

Elements to be spawned (by their type) can be created by editing the LayoutElementPoolData Scriptablebject.
This object contains a list of Element Type -> Array of prefabs that represent that type.

## Pathfinding

### How do I setup NPC patrol routes?

* Select a Layout prefab which you want to setup patrol routes for.
* Add the "Layout Behaviour" component to the prefab (if it's not there).
* Drag the different kind of patrol prefabs to the layout (There are 4 different ones at the moment of this writing).
* Every node of type "PatrolA" will construct one route. Same goes for "PatrolB", "PatrolC" and so on...
* You can create different unconnected patrol routes by adding different types of Patrol nodes in the layout.
* Once the patrols are created, hit the "Bake Patrols" button.
* Now, any npcs spawned in that room, which have the "LayoutPatrolBehaviour" will roam around the CLOSEST patrol route they are spawned in.
