public class Day26_SearchChestState:Day26_AgentState
{
    private int currentSearchIndex;
    public Day26_SearchChestState(Day26_StateController a):base(a){}public override string Name=>"Search Chest";
    protected override string Description()=>"Using A* to inspect room nodes until the Chest is perceived.";
    protected override void OnEnter()
    {/* TODO */
        currentSearchIndex = 0;
        SetGoal();
    }
    protected override void OnUpdate()
    {/* TODO: Transition on Chest; advance rooms. */
        if (agent.Context.VisibleChest != null)
        {
            Day26_PathNode chestNode =
                agent.Navigation.GetNearestNode(agent.Context.VisibleChest.position);
            agent.Context.RememberChest(agent.Context.VisibleChest, chestNode);
            agent.TransitionTo(agent.ChaseChestState, "Chest is visible");
            return;
        }
        if(!agent.Navigation.HasReachedNavigationGoal())
        {
            return;
        }
        currentSearchIndex = (currentSearchIndex + 1) % agent.RoomNodeCount;
        SetGoal();
    }
    protected override void OnExit()
    {}
    private void SetGoal()
    {/* TODO */
    Day26_PathNode roomNode = agent.GetRoomNode(currentSearchIndex);
        if (roomNode == null)
        {
            return;
        }
        agent.Context.SetNavigationGoal(roomNode);
        Day26_StateDebug.LogNavigationGoal(Name, roomNode);
        agent.Navigation.RequestPath();
    }
}
