public partial class PlayerFsm
{
    private void EditingHouseOnUpdate()
    {
        if (_playerInput.actions["Interact"].WasPressedThisFrame() && TimeInCurrentState() > 0.25f)
        {
            HouseController.Singleton.ExitEditMode(true);
            Machine.Jump(PlayerFsmState.IdleLongLoop);
        }
        
        if (_playerInput.actions["Inventory"].WasPressedThisFrame() && TimeInCurrentState() > 0.25f)
        {
            HouseController.Singleton.ExitEditMode(false);
            Machine.Jump(PlayerFsmState.IdleLongLoop);
        }
    }
    
    private void HouseConfigure()
    {
        Machine.Configure(PlayerFsmState.EditingHouse)
            .SubstateOf(GravityFsmState.IgnoreDepenetration)
            .OnEntry(@params =>
            {
                MakeAllRenderersInvisible();
            })
            .OnExit(_ =>
            {
                _inputBuffer.ConsumeBuffer("Interact");
                _inputBuffer.ConsumeBuffer("Inventory");
                _inputBuffer.ConsumeBuffer("Jump");
                MakeAllRenderersVisible();
            });
    }
}