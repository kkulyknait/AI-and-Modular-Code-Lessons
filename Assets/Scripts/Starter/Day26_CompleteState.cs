public class Day26_CompleteState:Day26_AgentState
{
    public Day26_CompleteState(Day26_StateController a):base(a)
    {}
    public override string Name=>"Complete";
    protected override string Description()=>"Stopping after the objective is complete.";
    protected override void OnEnter()
    {/* TODO */
        agent.Navigation.StopNavigation();
    }
    protected override void OnUpdate()
    {}
    protected override void OnExit()
    {}
}
