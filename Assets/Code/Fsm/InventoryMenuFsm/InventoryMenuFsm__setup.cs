using Code.Misc;
using Code.TriggerParams;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class InventoryMenuFsm
{

    public override void SetupMachine()
    {
        base.SetupMachine();

        Machine.Configure(InventoryMenuFsmState.Closed)
            .PermitIf(InventoryMenuFsmTrigger.Opened, InventoryMenuFsmState.Quirks, _ => HouseController.IsPlayerInHouse() || KeyItemCanvas.Singleton.IsQuirkPromptActive(), 2)
            .PermitIf(InventoryMenuFsmTrigger.Opened, InventoryMenuFsmState.Bag, _ =>
                (TutorialCanvas.Singleton.GetCurrentAction() == "Inventory" && TutorialCanvas.Singleton.IsOpen()) || KeyItemCanvas.Singleton.IsUsePromptActive(), 1)
            .PermitIf(InventoryMenuFsmTrigger.Opened, InventoryMenuFsmState.Movelist, _ => true)
            .OnEntryFrom(InventoryMenuFsmTrigger.Use, _  =>
            {
                KeyItemRegistry.KeyItemRegistrations[_confirmationData.id].onUse();
            })
            .OnEntry(_ =>
            {
                _canvasGroup.blocksRaycasts = false;
                _listCanvasGroup.blocksRaycasts = false;
                _useConfirmationCanvasGroup.blocksRaycasts = false;
        
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                
                FMODUnity.RuntimeManager.PlayOneShotAttached("event:/InventoryClose", gameObject);

                StartCoroutine(DelayedClearSelect());
            });
        
        Machine.Configure(InventoryMenuFsmState.Open)
            .PermitIf(InventoryMenuFsmTrigger.Closed, InventoryMenuFsmState.Closed, _ => true)
            .OnEntryFrom(InventoryMenuFsmTrigger.Opened, _ =>
            {
                _canvasGroup.blocksRaycasts = true;
                _listCanvasGroup.blocksRaycasts = true;
                _useConfirmationCanvasGroup.blocksRaycasts = false;
                _useConfirmationCanvasGroup.alpha = 0;

                FMODUnity.RuntimeManager.PlayOneShotAttached("event:/InventoryOpen", gameObject);
                
                
                if (TutorialCanvas.Singleton.GetCurrentAction() == "Inventory") TutorialCanvas.Singleton.HideTutorialText();
                if (TutorialCanvas.Singleton.GetCurrentAction() == "Movelist") TutorialCanvas.Singleton.HideTutorialText();
                if (TutorialCanvas.Singleton.GetCurrentAction() == "Quirk") TutorialCanvas.Singleton.HideTutorialText();
            });

        

        Machine.Configure(InventoryMenuFsmState.UseConfirmation)
            .Permit(InventoryMenuFsmTrigger.Back, InventoryMenuFsmState.Bag)
            .Permit(InventoryMenuFsmTrigger.Use, InventoryMenuFsmState.Closed)
            .SubstateOf(InventoryMenuFsmState.Open)
            .OnEntry(_ =>
            {
                _listCanvasGroup.blocksRaycasts = false;
                _useConfirmationCanvasGroup.blocksRaycasts = true;
                var btn = _useConfirmationCanvasGroup.transform.Find("Selection").Find("Buttons").Find("Back")
                    .GetComponent<Button>();
                StartCoroutine(DelayedSelect(btn));
            })
            .OnExit(_ =>
            {
                _listCanvasGroup.blocksRaycasts = true;
                _useConfirmationCanvasGroup.blocksRaycasts = false;
            });
        
        Machine.Configure(InventoryMenuFsmState.Movelist)
            .PermitIf(InventoryMenuFsmTrigger.Bag, InventoryMenuFsmState.Bag, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Quirks, InventoryMenuFsmState.Quirks, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Right, InventoryMenuFsmState.Bag, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Left, InventoryMenuFsmState.Quirks, _ => true)
            .SubstateOf(InventoryMenuFsmState.Open)
            .OnEntry(_ =>
            {
                _listCanvasGroup.GetComponentInChildren<ScrollRect>().content.anchoredPosition = new Vector2(0,0);
                _listSelection.SetActive(true);
                PopulateMovelistData(SaveSystem.LoadCachedSaveData());
                OnInventoryTabSelected?.Invoke("Movelist");
            });
        
        
        Machine.Configure(InventoryMenuFsmState.Bag)
            .PermitIf(InventoryMenuFsmTrigger.Use, InventoryMenuFsmState.Closed, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Movelist, InventoryMenuFsmState.Movelist, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Quirks, InventoryMenuFsmState.Quirks, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Right, InventoryMenuFsmState.Quirks, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Left, InventoryMenuFsmState.Movelist, _ => true)
            .SubstateOf(InventoryMenuFsmState.Open)
            .OnEntry(_ =>
            {
                _listCanvasGroup.GetComponentInChildren<ScrollRect>().content.anchoredPosition = new Vector2(0, 0);
                _listSelection.SetActive(true);
                PopulateBagData(SaveSystem.LoadCachedSaveData());

                if (SaveSystem.LoadCachedSaveData().items.Count == 0) OnListItemSelected(null);
                
                OnInventoryTabSelected?.Invoke("Use");
            });


        Machine.Configure(InventoryMenuFsmState.Quirks)
            .PermitIf(InventoryMenuFsmTrigger.Use, InventoryMenuFsmState.Closed, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Bag, InventoryMenuFsmState.Bag, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Movelist, InventoryMenuFsmState.Movelist, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Right, InventoryMenuFsmState.Movelist, _ => true)
            .PermitIf(InventoryMenuFsmTrigger.Left, InventoryMenuFsmState.Bag, _ => true)
            .SubstateOf(InventoryMenuFsmState.Open)
            .OnEntry(_ =>
            {
                _listCanvasGroup.GetComponentInChildren<ScrollRect>().content.anchoredPosition = new Vector2(0, 0);
                _listSelection.SetActive(true);
                PopulateQuirksData(SaveSystem.LoadCachedSaveData());

                if (SaveSystem.LoadCachedSaveData().quirks.Count == 0) OnListItemSelected(null);

                OnInventoryTabSelected?.Invoke("Quirks");
            });
    }

    public override void SetupStateMaps()
    {
        base.SetupStateMaps();
        
    }
}