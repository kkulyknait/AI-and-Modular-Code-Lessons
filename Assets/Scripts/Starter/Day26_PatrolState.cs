public class Day26_PatrolState:Day26_AgentState
{
    private int currentPatrolIndex;
    public Day26_PatrolState(Day26_StateController a):base(a){}public override string Name=>"Patrol";
    protected override string Description()=>"Following the room route while watching for the Key and remembering the Chest.";
    protected override void OnEnter()
    {
        /* TODO */
        SetGoal();
    }
    protected override void OnUpdate()
    {
        /* TODO: Remember Chest node; chase Key; advance patrol. */
        if(agent.Context.VisibleChest != null)
        {
            Day26_PathNode chestNode = agent.Navigation.GetNearestNode(agent.Context.VisibleChest.position);
            agent.Context.RememberChest(agent.Context.VisibleChest, chestNode);
        }
        if(agent.Context.VisibleKey != null)
        {
            agent.TransitionTo(agent.ChaseKeyState, "Key is visible");
            return;
        }
        if(!agent.Navigation.HasReachedNavigationGoal())
        {
            return;
        }
        currentPatrolIndex = (currentPatrolIndex + 1) % agent.RoomNodeCount;
        SetGoal();

    }
    protected override void OnExit()
    {
    }
    private void SetGoal()
    {
        /* TODO: Choose room node and navigate. */
        Day26_PathNode roomNode = agent.GetRoomNode(currentPatrolIndex);
        if (roomNode == null)
        {
            return;
        }
        agent.Context.SetNavigationGoal(roomNode);
        Day26_StateDebug.LogNavigationGoal(Name, roomNode);
        agent.Navigation.RequestPath();
    }
}
