public partial class PlayerFsm
{

    private void JetskiConfigure()
    {
        Machine.Configure(PlayerFsmState.JetskiRide)
            .SubstateOf(GravityFsmState.IgnoreDepenetration)
            .Permit(PlayerFsm.PlayerFsmTrigger.Jump, PlayerFsmState.Idle)
            .OnEntry(_ =>
            {
                
            });
    }

    private void JetskiRideOnUpdate()
    {
        
    }
}