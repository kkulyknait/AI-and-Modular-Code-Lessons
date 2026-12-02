public class Day26_ChaseChestState:Day26_AgentState{public Day26_ChaseChestState(Day26_StateController a):base(a){}
    public override string Name=>"Chase Chest";
    protected override string Description()=>"Using A* to reach the remembered Chest room, then contextual movement to approach it.";
    protected override void OnEnter()
    {/* TODO */
        agent.Context.SetNavigationGoal(agent.Context.KnownChestNode);
        Day26_StateDebug.LogNavigationGoal(Name, agent.Context.KnownChestNode);
        agent.Navigation.RequestPath();
    }
    protected override void OnUpdate()
    {/* TODO: local chase when visible; Complete when opened. */
        if (agent.Context.VisibleChest != null)
        {
            Day26_PathNode chestNode =
                agent.Navigation.GetNearestNode(agent.Context.VisibleChest.position);
            agent.Context.RememberChest(agent.Context.VisibleChest, chestNode);
            agent.Navigation.ChaseLocalTarget(agent.Context.VisibleChest);
        }
        if (agent.Context.IsChestOpen)
        {
            agent.TransitionTo(agent.CompleteState, "Chest opened");
        }
    }
    protected override void OnExit()
    {/* TODO */
        agent.Context.ClearLocalTarget();
    }
}
