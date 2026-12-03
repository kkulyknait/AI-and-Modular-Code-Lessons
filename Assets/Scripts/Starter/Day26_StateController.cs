using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Day26_AgentContext),typeof(Day26_NavigationAgent))]
public class Day26_StateController:MonoBehaviour
{
    [SerializeField]private List<Day26_PathNode> roomNodes=new List<Day26_PathNode>();
    public Day26_AgentContext Context{get;private set;}
    public Day26_NavigationAgent Navigation{get;private set;}
    public Day26_AgentState PatrolState{get;private set;}
    public Day26_AgentState ChaseKeyState{get;private set;}
    public Day26_AgentState SearchChestState{get;private set;}
    public Day26_AgentState ChaseChestState{get;private set;}
    public Day26_AgentState CompleteState{get;private set;}
    public Day26_AgentState CurrentState{get;private set;}
    public int RoomNodeCount=>roomNodes.Count;
    private void Awake()
    {
        Context=GetComponent<Day26_AgentContext>();
        Navigation=GetComponent<Day26_NavigationAgent>();
        /* TODO: Create states. */
        PatrolState = new Day26_PatrolState(this);
        ChaseKeyState = new Day26_ChaseKeyState(this);
        SearchChestState = new Day26_SearchChestState(this);
        ChaseChestState = new Day26_ChaseChestState(this);
        CompleteState = new Day26_CompleteState(this);
    }
    private void Start()
    {
        /* TODO: Enter Patrol. */
        TransitionTo(PatrolState, "Initial State");
    }
    private void Update()
    {
        CurrentState?.Update();
    }
    public Day26_PathNode GetRoomNode(int i)
    {
        return roomNodes.Count==0?null:roomNodes[i%roomNodes.Count];
    }
    public void TransitionTo(Day26_AgentState next,string reason)
    {
        /* TODO: Exit, assign, log, Enter. */
        if (next == null || next == CurrentState)
        {
            return;
        }
        string PreviousStateName = CurrentState == null ? "None" : CurrentState.Name;
        if (CurrentState != null)
        {
            CurrentState.Exit();
        }
        CurrentState = next;
        Day26_StateDebug.LogTransition(PreviousStateName, CurrentState.Name, reason);

        CurrentState.Enter();
    }
}
