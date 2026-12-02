# Day 26 Scene Setup

The scene combines a sparse authored A* graph (Day26_PathGraph) with the Day 25 state-machine architecture and the contextual movement systems from earlier days.

## Project Settings (once per project)
Tags and Layers are project settings, so they do not travel inside a .unitypackage. Create them before pressing Play.

Tags: `Key`, `Chest`

Layers (User Layer index matters):

```text
3  Obstacle
6  Agent
7  Pickup
8  Target
9  Context Obstacle
```

Without the Key and Chest tags, the Perception Sensor throws "Tag: Key is not defined".

## Human
Rigidbody, Collider, Day26_AgentContext, Day26_PerceptionSensor, Day26_ContextSensor, Day26_NavigationAgent, and Day26_StateController. Agent layer (6). Rigidbody constraints: Freeze Position Y, Freeze Rotation X and Z (Y rotation stays available).

## Key
Layer `Pickup` (7), Tag `Key`, trigger Collider, Day26_KeyPickup.

## Chest
Layer `Target` (8), Tag `Chest`, trigger Collider, Day26_ChestInteraction.

## Chairs
Layer `Context Obstacle` (9), Collider required. A Rigidbody is optional for a stationary Chair. The Context Sensor Blocking Mask includes Obstacle and Context Obstacle. Chairs are never added to the PathGraph.

## Room Points
Day26_StateController has an ordered Room Nodes list (Room_A, Room_B, Room_C, Room_D). Patrol and Search use the same points but keep separate indices.

## Navigation Object
The Navigation object holds Day26_PathGraph. Its Nodes list contains all eight PathNodes (four rooms, four doors). Context is the Human's Day26_AgentContext and Agent Transform is the Human root. The Pathfinder object holds Day26_AStarPathfinder. The active state sets `NavigationGoalNode`; the Chest is never hard-wired as the A* goal.

## Perception
Perception Mask: `Pickup`, `Target`. Obstruction Mask: `Obstacle`.
