# Day 26 Walkthrough: State-Driven Sparse Navigation

## Before You Begin: Tags and Layers

Tags and Layers are project settings and are not included in the package. Create them first (see `setup-readme.md`):

```text
Tags:   Key, Chest
Layers: 3 Obstacle, 6 Agent, 7 Pickup, 8 Target, 9 Context Obstacle
```

## Demo Purpose

Day 26 combines systems students have already built into one state-driven agent.

The FSM decides what the agent is trying to do. A* provides room-to-room navigation through a sparse authored graph. Contextual movement handles immediate local movement, including approaching visible objects and moving around Chairs.

```text
State
→ selects behavioural goal

AgentContext
→ stores shared knowledge and current navigation intent

A*
→ calculates a route through PathNodes

Path Following
→ moves toward the next PathNode

Contextual Movement
→ adjusts immediate movement around local obstacles
```

The required FSM is:

```text
PATROL
↓ Key visible
CHASE KEY
↓ Key collected + Chest unknown
SEARCH CHEST
↓ Chest visible
CHASE CHEST
↓ Chest opened
COMPLETE
```

If the Chest is already known when the Key is collected:

```text
CHASE KEY
↓ Key collected + Chest known
CHASE CHEST
```

### Key Teaching Distinctions

- A perception event can update memory without causing a state transition.
- The same state can use A* at long range and contextual movement at short range.
- A Chair can change immediate movement without changing the FSM state.
- Patrol and Search can visit the same room nodes for different behavioural reasons.
- PathNodes are navigation data. FSM states are behavioural modes.

---

# Supplied Day 26 Systems

Students do not rebuild previously taught systems during this demo.

The package supplies completed versions of:

```text
Day26_PathNode.cs
Day26_PathGraph.cs
Day26_AStarPathfinder.cs
Day26_AgentContext.cs
Day26_NavigationAgent.cs
Day26_ContextSensor.cs
Day26_PerceptionSensor.cs
Day26_AgentState.cs
Day26_StateDebug.cs
Day26_KeyPickup.cs
Day26_ChestInteraction.cs
```

Students modify these Starter files:

```text
Day26_StateController.cs
Day26_PatrolState.cs
Day26_ChaseKeyState.cs
Day26_SearchChestState.cs
Day26_ChaseChestState.cs
Day26_CompleteState.cs
```

Complete code for every Starter file is listed step by step below.

---

# Part 1: Review the Sparse Navigation Graph

## Purpose

Before working on the FSM, confirm how the supplied navigation representation differs from the regular Day 21 grid.

The sparse graph uses meaningful authored locations rather than one node per floor cell.

Typical nodes include:

```text
Room centres
Doorways
Corridor turns
Intersections
```

Each `Day26_PathNode` contains an Inspector-authored `Neighbours` list.

A* still uses:

```text
G
H
F
Open
Closed
Parent
```

The change is only how neighbours are obtained.

### Regular Grid

```text
Neighbour coordinates are calculated.
```

### Sparse Graph

```text
Neighbours are explicitly authored.
```

## Instructor Review

Select several PathNodes in the scene.

Inspect:

```text
Room_A
Door_A_B
Room_B
Door_B_C
Room_C
Door_C_D
Room_D
Door_D_A
```

Confirm the neighbour relationships form a connected ring.

For example:

```text
Room_A
→ Door_A_B
→ Door_D_A

Door_A_B
→ Room_A
→ Room_B
```

Connections should normally be bidirectional.

If:

```text
Room_A → Door_A_B
```

then `Door_A_B` should generally also contain:

```text
Door_A_B → Room_A
```

## Discussion

Ask:

> Why don't we need a PathNode on every floor tile anymore?

Expected answer:

```text
A* only needs enough connected navigation data to describe the meaningful routes through this level.
```

Ask:

> Why might we still need a node at a doorway or corridor corner?

Expected answer:

```text
A connection between two nodes should represent a route the agent can actually move along directly.
```

## Testing Checkpoint

1. Enable Gizmos.
2. Confirm each PathNode appears at the intended navigation location.
3. Confirm neighbour connections appear between nodes.
4. Inspect each room node.
5. Confirm every room can reach every other room through the graph.

Do not continue if the graph is disconnected.

---

# Part 2: Review the AgentContext

Open:

```text
Day26_AgentContext.cs
```

This file is supplied complete.

## Perception State

```csharp
public Transform VisibleKey;
public Transform VisibleChest;
```

These values describe what the agent currently perceives.

## Memory State

```csharp
public Transform KnownChest;
public Day26_PathNode KnownChestNode;
```

These values persist after the Chest leaves perception.

## Interaction State

```csharp
public bool HasKey;
public bool IsChestOpen;
```

These values describe relevant game state.

## Navigation Goal State

```csharp
public Day26_PathNode NavigationGoalNode;
public Transform LocalTarget;
```

These represent two different movement intentions.

```text
NavigationGoalNode
→ global A* destination

LocalTarget
→ directly approached contextual target
```

## Discussion

Ask:

> If the agent sees the Chest while Patrolling, does the Chest automatically become the A* goal?

Expected answer:

```text
No.
```

The agent can remember:

```text
KnownChestNode
```

while continuing to use another:

```text
NavigationGoalNode
```

This is the distinction between:

```text
What I know
```

and:

```text
What I am currently trying to do.
```

---

# Part 3: Review the NavigationAgent

Open:

```text
Day26_NavigationAgent.cs
```

Students do not rewrite this file.

Review these public methods:

```csharp
public void RequestPath()
public void NavigateTo(Day26_PathNode node)
public void ChaseLocalTarget(Transform target)
public void StopNavigation()
public bool HasReachedNavigationGoal()
public Day26_PathNode GetNearestNode(Vector3 position)
```

## Global Navigation

A state can select an authored graph node:

```csharp
agent.Context.SetNavigationGoal(node);
agent.Navigation.RequestPath();
```

The NavigationAgent then:

```text
finds the nearest Start node
→ runs A*
→ follows the resulting PathNodes
→ applies local contextual direction selection
→ moves the Rigidbody
```

## Local Chase

A state can instead call:

```csharp
agent.Navigation.ChaseLocalTarget(target);
```

This bypasses A* and directly creates a desired direction toward the visible object.

The ContextSensor still adjusts immediate movement around Chairs.

## Discussion

Ask:

> Does switching from A* to direct contextual movement require an FSM state transition?

Expected answer:

```text
No.
```

The current state describes the behavioural objective. The movement mechanism can change while that objective remains the same.

---

# Part 4: Review the Base State and Debugging

Open:

```text
Day26_AgentState.cs
```

The base class supplies the common lifecycle and logging.

```csharp
public void Enter()
{
    Day26_StateDebug.LogEnter(Name, Description());
    OnEnter();
}
```

```csharp
public void Update()
{
    OnUpdate();
}
```

```csharp
public void Exit()
{
    OnExit();
    Day26_StateDebug.LogExit(Name);
}
```

Each state only implements:

```text
Description
OnEnter
OnUpdate
OnExit
```

The repeated lifecycle logging is handled once in the base class.

The controller will remain responsible for transition logging because it knows both the previous and next states.

---

# Part 5: Build the StateController

Open:

```text
Day26_StateController.cs
```

## Step 1: Create the States

### Location

Inside:

```csharp
private void Awake()
```

Locate:

```csharp
/* TODO: Create states. */
```

Replace it with:

```csharp
PatrolState = new Day26_PatrolState(this);
ChaseKeyState = new Day26_ChaseKeyState(this);
SearchChestState = new Day26_SearchChestState(this);
ChaseChestState = new Day26_ChaseChestState(this);
CompleteState = new Day26_CompleteState(this);
```

## Discussion

Each state receives the same `Day26_StateController`.

Through the controller, states can access shared systems such as:

```text
Context
Navigation
Room Nodes
Transitions
```

They do not need to search the scene for those systems independently.

## Step 2: Start in Patrol

### Location

Inside:

```csharp
private void Start()
```

Locate:

```csharp
/* TODO: Enter Patrol. */
```

Replace it with:

```csharp
TransitionTo(PatrolState, "Initial state");
```

## Step 3: Implement TransitionTo

### Location

Inside:

```csharp
public void TransitionTo(Day26_AgentState next, string reason)
```

Locate:

```csharp
/* TODO: Exit, assign, log, Enter. */
```

Replace it with:

```csharp
if (next == null || next == CurrentState)
{
    return;
}

string previousStateName = CurrentState == null ? "None" : CurrentState.Name;

if (CurrentState != null)
{
    CurrentState.Exit();
}

CurrentState = next;

Day26_StateDebug.LogTransition(previousStateName, CurrentState.Name, reason);

CurrentState.Enter();
```

### Ternary Operator

This line:

```csharp
string previousStateName = CurrentState == null ? "None" : CurrentState.Name;
```

has two possible results:

```text
CurrentState is null
→ "None"

CurrentState exists
→ CurrentState.Name
```

## Compile Checkpoint

1. Save `Day26_StateController.cs`.
2. Return to Unity.
3. Resolve all compiler errors before continuing.
4. Enter Play Mode.

Expected Console output should include:

```text
TRANSITION None -> Patrol: Initial state
ENTER Patrol: ...
```

The Human will not Patrol correctly until the Patrol state is implemented.

---

# Part 6: Build the Patrol State

Open:

```text
Day26_PatrolState.cs
```

Patrol uses A* to move through the Room Nodes configured on the StateController.

Patrol also demonstrates an important rule:

```text
Seeing the Chest
→ update memory
→ remain in Patrol
```

## Step 1: Start Moving on Enter

### Location

Inside:

```csharp
protected override void OnEnter()
```

Replace the TODO with:

```csharp
SetGoal();
```

## Step 2: Implement SetGoal

### Location

Inside:

```csharp
private void SetGoal()
```

Replace its TODO with:

```csharp
Day26_PathNode roomNode = agent.GetRoomNode(currentPatrolIndex);

if (roomNode == null)
{
    return;
}

agent.Context.SetNavigationGoal(roomNode);

Day26_StateDebug.LogNavigationGoal(Name, roomNode);

agent.Navigation.RequestPath();
```

## Discussion

The state does not calculate the route.

It says:

```text
My current objective is this Room Node.
```

The NavigationAgent and A* solve the route.

## Step 3: Remember the Chest

### Location

Inside:

```csharp
protected override void OnUpdate()
```

At the beginning of the method, add:

```csharp
if (agent.Context.VisibleChest != null)
{
    Day26_PathNode chestNode = agent.Navigation.GetNearestNode(agent.Context.VisibleChest.position);
    agent.Context.RememberChest(agent.Context.VisibleChest, chestNode);
}
```

## Discussion

No transition occurs.

The agent's knowledge changed:

```text
Unknown Chest
→ Known Chest
```

but its behaviour remains:

```text
Patrol
```

## Step 4: Transition When the Key Is Visible

Add directly after the Chest-memory block:

```csharp
if (agent.Context.VisibleKey != null)
{
    agent.TransitionTo(agent.ChaseKeyState, "Key became visible");
    return;
}
```

The `return` is important. Once the transition occurs, the old state's update should stop processing additional Patrol rules on the same frame.

## Step 5: Advance the Patrol Route

Add directly after the Key transition:

```csharp
if (!agent.Navigation.HasReachedNavigationGoal())
{
    return;
}

currentPatrolIndex = (currentPatrolIndex + 1) % agent.RoomNodeCount;
SetGoal();
```

The modulo operator wraps the index back to `0` after the final Room Node.

Example with four rooms:

```text
0 → 1 → 2 → 3 → 0
```

## Completed OnUpdate

```csharp
protected override void OnUpdate()
{
    if (agent.Context.VisibleChest != null)
    {
        Day26_PathNode chestNode = agent.Navigation.GetNearestNode(agent.Context.VisibleChest.position);
        agent.Context.RememberChest(agent.Context.VisibleChest, chestNode);
    }

    if (agent.Context.VisibleKey != null)
    {
        agent.TransitionTo(agent.ChaseKeyState, "Key became visible");
        return;
    }

    if (!agent.Navigation.HasReachedNavigationGoal())
    {
        return;
    }

    currentPatrolIndex = (currentPatrolIndex + 1) % agent.RoomNodeCount;
    SetGoal();
}
```

## Compile Checkpoint

Save and confirm Unity compiles.

## Testing Checkpoint

1. Move the Key outside the Human's perception.
2. Place the Chest where it can be seen from one Patrol room but not the starting room.
3. Enter Play Mode.
4. Confirm the agent follows graph paths between Room Nodes.
5. Confirm the current state remains Patrol as it moves.
6. Confirm the Chest becomes stored in `KnownChest` and `KnownChestNode` when perceived.
7. Confirm Patrol continues after the memory update.
8. Place a Chair on a traversable segment.
9. Confirm the Human moves locally around the Chair while remaining in Patrol.

---

# Part 7: Build Chase Key

Open:

```text
Day26_ChaseKeyState.cs
```

The Key is stationary and locally visible, so this state reuses contextual Chase rather than requesting A*.

## Step 1: Set the Local Target on Enter

### Location

Inside:

```csharp
protected override void OnEnter()
```

Replace the TODO with:

```csharp
agent.Navigation.ChaseLocalTarget(agent.Context.VisibleKey);
```

## Step 2: Continue Remembering the Chest

### Location

Inside:

```csharp
protected override void OnUpdate()
```

Add:

```csharp
if (agent.Context.VisibleChest != null)
{
    Day26_PathNode chestNode = agent.Navigation.GetNearestNode(agent.Context.VisibleChest.position);
    agent.Context.RememberChest(agent.Context.VisibleChest, chestNode);
}
```

## Step 3: Keep the Key Target Current

Add directly after the Chest-memory block:

```csharp
if (agent.Context.VisibleKey != null)
{
    agent.Navigation.ChaseLocalTarget(agent.Context.VisibleKey);
}
```

## Step 4: Wait for Collection

Add:

```csharp
if (!agent.Context.HasKey)
{
    return;
}
```

`Day26_KeyPickup` sets `HasKey` when the Human enters the Key trigger.

## Step 5: Branch Based on Memory

Add:

```csharp
if (agent.Context.KnownChestNode != null)
{
    agent.TransitionTo(agent.ChaseChestState, "Key collected and Chest known");
    return;
}

agent.TransitionTo(agent.SearchChestState, "Key collected but Chest unknown");
```

This is the important decision point:

```text
Same event:
Key collected

Different context:
Chest known / Chest unknown

Different transition:
Chase Chest / Search Chest
```

## Step 6: Clear Local Chase on Exit

### Location

Inside:

```csharp
protected override void OnExit()
```

Add:

```csharp
agent.Context.ClearLocalTarget();
```

## Compile Checkpoint

Save and compile.

## Testing Checkpoint A: Chest Known

1. Reset the scene.
2. Place the Chest where Patrol will perceive it before the Key.
3. Confirm the Chest becomes known while the agent remains in Patrol.
4. Move the Key into perception.
5. Confirm `Patrol → Chase Key`.
6. Allow the Human to collect the Key.
7. Confirm `Chase Key → Chase Chest`.

## Testing Checkpoint B: Chest Unknown

1. Reset the scene.
2. Move the Chest outside all initial perception.
3. Move the Key into a Patrol room.
4. Confirm `Patrol → Chase Key`.
5. Collect the Key.
6. Confirm `Chase Key → Search Chest`.

---

# Part 8: Build Search Chest

Open:

```text
Day26_SearchChestState.cs
```

Search uses the same Room Nodes as Patrol, but it is a separate behaviour with separate progress.

```text
Patrol
→ repeating normal route

Search Chest
→ purposeful room inspection that terminates when the Chest is discovered
```

## Step 1: Reset Search Progress on Enter

### Location

Inside:

```csharp
protected override void OnEnter()
```

Replace the TODO with:

```csharp
currentSearchIndex = 0;
SetGoal();
```

Unlike Patrol, Search intentionally restarts its own sequence when the state begins.

## Step 2: Implement SetGoal

### Location

Inside:

```csharp
private void SetGoal()
```

Add:

```csharp
Day26_PathNode roomNode = agent.GetRoomNode(currentSearchIndex);

if (roomNode == null)
{
    return;
}

agent.Context.SetNavigationGoal(roomNode);

Day26_StateDebug.LogNavigationGoal(Name, roomNode);

agent.Navigation.RequestPath();
```

## Step 3: Transition When the Chest Is Found

### Location

At the start of:

```csharp
protected override void OnUpdate()
```

Add:

```csharp
if (agent.Context.VisibleChest != null)
{
    Day26_PathNode chestNode = agent.Navigation.GetNearestNode(agent.Context.VisibleChest.position);
    agent.Context.RememberChest(agent.Context.VisibleChest, chestNode);
    agent.TransitionTo(agent.ChaseChestState, "Chest discovered");
    return;
}
```

## Step 4: Advance the Search

Add directly after the Chest block:

```csharp
if (!agent.Navigation.HasReachedNavigationGoal())
{
    return;
}

currentSearchIndex = (currentSearchIndex + 1) % agent.RoomNodeCount;
SetGoal();
```

## Compile Checkpoint

Save and compile.

## Testing Checkpoint

1. Reset the scene.
2. Keep the Chest unknown before collecting the Key.
3. Collect the Key.
4. Confirm `Search Chest` starts with its own index at `0`.
5. Confirm A* routes to the first Room Node.
6. Confirm the search advances after the node is reached.
7. Move the Chest into perception from a later Room Node.
8. Confirm the Chest is remembered.
9. Confirm `Search Chest → Chase Chest`.

---

# Part 9: Build Chase Chest

Open:

```text
Day26_ChaseChestState.cs
```

This state demonstrates that one behavioural state can use two movement strategies.

```text
Chest distant / not locally visible
→ A* toward remembered Chest node

Chest locally visible
→ contextual Chase toward Chest
```

The state remains:

```text
CHASE CHEST
```

through both phases.

## Step 1: Request A* on Enter

### Location

Inside:

```csharp
protected override void OnEnter()
```

Replace the TODO with:

```csharp
agent.Context.SetNavigationGoal(agent.Context.KnownChestNode);

Day26_StateDebug.LogNavigationGoal(Name, agent.Context.KnownChestNode);

agent.Navigation.RequestPath();
```

## Step 2: Switch to Local Movement When Visible

### Location

At the beginning of:

```csharp
protected override void OnUpdate()
```

Add:

```csharp
if (agent.Context.VisibleChest != null)
{
    Day26_PathNode chestNode = agent.Navigation.GetNearestNode(agent.Context.VisibleChest.position);
    agent.Context.RememberChest(agent.Context.VisibleChest, chestNode);
    agent.Navigation.ChaseLocalTarget(agent.Context.VisibleChest);
}
```

This changes the movement mechanism without changing state.

## Step 3: Complete the Objective

Add directly after the visible-Chest block:

```csharp
if (agent.Context.IsChestOpen)
{
    agent.TransitionTo(agent.CompleteState, "Chest opened");
}
```

## Step 4: Clear Local Movement on Exit

Inside:

```csharp
protected override void OnExit()
```

Add:

```csharp
agent.Context.ClearLocalTarget();
```

## Compile Checkpoint

Save and compile.

## Testing Checkpoint

1. Put the Human in a room away from the remembered Chest.
2. Enter Chase Chest through either branch.
3. Confirm the red/goal navigation node corresponds to `KnownChestNode`.
4. Confirm A* produces a path through door/corridor/junction nodes.
5. Confirm the Human follows that path.
6. When the Chest enters perception, confirm movement switches to direct contextual Chase.
7. Confirm the FSM remains in Chase Chest.

---

# Part 10: Build Complete

Open:

```text
Day26_CompleteState.cs
```

## Step 1: Stop Movement

Inside:

```csharp
protected override void OnEnter()
```

Replace the TODO with:

```csharp
agent.Navigation.StopNavigation();
```

`Complete` is a terminal state for this demo.

## Compile Checkpoint

Save and compile.

## Testing Checkpoint

Allow the Human to enter the Chest trigger while carrying the Key.

Expected sequence:

```text
ChestInteraction
→ IsChestOpen = true

Chase Chest Update
→ detects completed interaction

Transition
→ Complete

Complete Enter
→ StopNavigation
```

---

# Part 11: Full Integration Test

Move the Key, Chest, and Chairs between test runs as needed.

## Scenario A: Chest Found Before Key

1. Human begins in Patrol.
2. A* routes between Room Nodes.
3. Human perceives Chest.
4. KnownChestNode is populated.
5. Human remains in Patrol.
6. Human later perceives Key.
7. Patrol transitions to Chase Key.
8. Contextual movement approaches the Key.
9. Human collects Key.
10. Chase Key transitions directly to Chase Chest.
11. A* routes toward KnownChestNode.
12. Chest becomes visible.
13. Contextual movement approaches Chest.
14. Chest opens.
15. FSM transitions to Complete.

## Scenario B: Key Found Before Chest

1. Human begins in Patrol.
2. Key becomes visible.
3. Patrol transitions to Chase Key.
4. Human collects Key.
5. KnownChestNode is still null.
6. Chase Key transitions to Search Chest.
7. Search resets its search index.
8. A* moves between ordered Room Nodes.
9. Chest becomes visible.
10. Search stores Chest memory.
11. Search transitions to Chase Chest.
12. Human opens Chest.
13. FSM transitions to Complete.

## Scenario C: Chair During A* Movement

1. Place a Chair between two connected PathNodes where physical space exists to detour around it.
2. Enter Patrol or Search.
3. Confirm the calculated graph path does not change.
4. Confirm the agent locally moves around the Chair.
5. Confirm no FSM state transition occurs.
6. Confirm the agent resumes movement toward the next PathNode.

## Discussion

Ask:

> Which system owned the Chair problem?

Expected answer:

```text
Contextual movement.
```

Ask:

> Which system owned the room-to-room route?

Expected answer:

```text
A* over the sparse graph.
```

Ask:

> Which system decided that searching for the Chest was the current objective?

Expected answer:

```text
The FSM.
```

---

# Part 12: Troubleshooting

## No A* Path Is Generated

Check:

- the selected Goal Node is not null.
- every room is part of one connected graph.
- neighbour relationships are configured in both directions where appropriate.
- no required connection is missing from an intermediate doorway, turn, or junction node.
- the NavigationAgent references the PathGraph and AStarPathfinder.

## Agent Cuts Through a Wall Between PathNodes

The graph connection is invalid.

A PathNode edge should represent a direct traversable segment.

Add an intermediate node at:

```text
doorway
corridor turn
junction
```

instead of connecting nodes through geometry.

## Agent Starts From the Wrong Node

The sparse graph uses nearest-node lookup.

Add or reposition a PathNode so the Human's valid starting location has an appropriate nearest navigation node.

## Patrol Does Not Advance

Check:

- Room Nodes are assigned to the StateController.
- RoomNodeCount is greater than zero.
- HasReachedNavigationGoal returns true near the room node.
- the current room node is reachable.

## Search Appears Identical to Patrol

Check the state purpose and state-local progress.

```text
Patrol
→ retains and loops currentPatrolIndex

Search
→ resets and uses currentSearchIndex
→ terminates immediately when Chest is discovered
```

The movement system may be similar while the behavioural purpose differs.

## Chest Is Visible but Not Remembered

Check:

```text
Chest Tag: Chest
Chest Layer: Target
Perception Mask includes Target
Obstruction Mask includes permanent walls only
```

Confirm the active Patrol, Chase Key, or Search state contains the memory update at the expected point.

## Agent Skips Search Chest

The Chest was remembered before the Key was collected.

Reset the scene and place the Chest outside initial perception to test the Search branch.

## Agent Never Enters Chase Chest from Search

Move the Chest so that it becomes visible from one of the configured Room Nodes.

The search point represents a place where the room can be inspected. If perception cannot see the room from that point, reposition the Room Node or adjust the room setup.

## Chair Is Ignored

Check:

```text
Chair Layer: ContextObstacle
Chair has Collider
ContextSensor Blocking Mask includes ContextObstacle
```

## Chair Causes Route Failure

The Chair should not be represented in the sparse graph.

If the Chair completely blocks a one-person corridor, contextual movement has no physical route around it. Move the Chair to a space where a local detour is possible.

## State Changes but Agent Keeps Old Movement

Check state `OnExit()` cleanup.

For local movement states:

```csharp
agent.Context.ClearLocalTarget();
```

The next state should then set its own navigation goal or local target.

## Debug Output Is Missing

Check that the state classes inherit `Day26_AgentState` and use its public `Enter()` and `Exit()` lifecycle instead of directly calling `OnEnter()` or `OnExit()`.

---

# Part 13: Additional Practice

## Challenge 1: Random Search Order

Instead of searching Room Nodes sequentially, choose randomly from rooms not yet checked.

## Challenge 2: Resume Search Progress

Do not reset the Search index when re-entering Search Chest.

Compare this with the required demo, where Search starts fresh.

## Challenge 3: Key Becomes Unavailable

Add a transition from Chase Key back to Patrol if the Key disappears before collection.

## Challenge 4: Patrol Memory Indicator

Add a simple visual or Console message when the Chest becomes known without changing state.

## Challenge 5: Add Another Behavioural State

Add a state that uses the existing navigation systems but has a new behavioural purpose.

Do not put A* or Rigidbody movement code inside the new state.

---

# Completion Checklist

- sparse PathNodes represent rooms, doors, corridor turns, and junctions.
- graph connections are authored explicitly.
- A* reads `PathNode.Neighbours` rather than grid coordinates.
- A* costs use world distance.
- every room is reachable through the graph.
- StateController creates all required state instances.
- base state handles common lifecycle logging.
- StateController handles transition logging.
- Patrol uses A* between Room Nodes.
- Patrol remembers Chest without automatically changing state.
- Patrol transitions to Chase Key when Key is visible.
- Chase Key uses local contextual movement.
- Key collection branches based on Chest memory.
- Search Chest has its own search index.
- Search Chest uses A* between ordered Room Nodes.
- Search transitions to Chase Chest when Chest becomes visible.
- Chase Chest uses A* while the Chest is distant.
- Chase Chest uses contextual movement once the Chest is locally visible.
- Chairs alter immediate movement without changing A* graph data or FSM state.
- Chest opening transitions to Complete.
- Complete stops navigation.
- both Chest-memory branches have been tested.
- no Console errors remain.
