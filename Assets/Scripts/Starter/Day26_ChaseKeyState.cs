public class Day26_ChaseKeyState : Day26_AgentState
{
    public Day26_ChaseKeyState(Day26_StateController a) : base(a) { }
    public override string Name => "Chase Key";
    protected override string Description() => "Using contextual movement to approach the visible Key.";
    protected override void OnEnter()
    {
        /* TODO */
        agent.Navigation.ChaseLocalTarget(agent.Context.VisibleKey);
    }
    protected override void OnUpdate()
    {
        /* TODO: Remember Chest; update target; branch after collection. */
        if(agent.Context.VisibleChest != null)
        {
            Day26_PathNode chestNode = agent.Navigation.GetNearestNode(agent.Context.VisibleChest.position);
            agent.Context.RememberChest(agent.Context.VisibleChest, chestNode);
        }
        if(agent.Context.VisibleKey != null)
        {
            agent.Navigation.ChaseLocalTarget(agent.Context.VisibleKey);
        }
        if(!agent.Context.HasKey)
        { 
            return;
        }
        if(agent.Context.KnownChestNode != null)
        {
            agent.TransitionTo(agent.ChaseChestState, "Key collected, Chest known");
            return;
        }
        agent.TransitionTo(agent.SearchChestState, "Key collected, chest unknown");
    }
    protected override void OnExit()
    {
        /* TODO */
        agent.Context.ClearLocalTarget();
    }
}

