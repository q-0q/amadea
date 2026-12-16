using System.Linq;
using UnityEngine;

public partial class PlayerFsm
{
    private void InteractableOnUpdate()
    {
        if (AcquisitionCanvas.Singleton.isOpen) return;
        if (GameMenu.Singleton.IsMenuOpen()) return;
        if (PhotoManager.Singleton.IsActive()) return;
        if (KeyItemCanvas.Singleton.IsOpen()) return;
        
        var interacted = _playerInput.actions["Interact"].WasPressedThisFrame();
        if (currentPotentialInteractable != null && interacted) currentPotentialInteractable.TriggerInteraction();
        
        currentPotentialInteractable = InteractableRegistry.Interactables
            .Where(i => i != null)
            .Where(i => i.isEnabled)
            .Where(i => Vector3.Distance(transform.position, i.transform.position) <= i.triggerRange)
            .OrderBy(i => Vector3.Distance(transform.position, i.transform.position))
            .FirstOrDefault();

        currentInteractable = currentPotentialInteractable;
        if(currentPotentialInteractable is null) return;
    }

    private void InteractableConfigure()
    {
        Machine.Configure(PlayerFsmState.Interactable)
            .Permit(PlayerFsmTrigger.SurgePedestalInteracted, PlayerFsmState.SurgeStartup)
            .Permit(PlayerFsmTrigger.InteractWithSwitch, PlayerFsmState.WalkToSwitchPosition)
            .Permit(PlayerFsmTrigger.StartDialogue, PlayerFsmState.Dialogue)
            .PermitIf(PlayerFsmTrigger.Inventory, PlayerFsmState.InventorySlowdown, _ => !AcquisitionCanvas.Singleton.isOpen)
            .Permit(PlayerFsmTrigger.Map, PlayerFsmState.MapSlowdown);
    }
}