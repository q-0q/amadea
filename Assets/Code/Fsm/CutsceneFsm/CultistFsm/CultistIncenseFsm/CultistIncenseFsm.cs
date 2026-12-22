using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using DG.Tweening;
using FMOD.Studio;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Wasp;
using Util = Code.Misc.Util;

public class CultistIncenseFsm : CultistFsm
{
    
    public static event Action OnItemGiven;
    
    public class CultistIncenseFsmState : CultistFsmState
    {

    }

    public class CultistIncenseFsmTrigger : CultistFsmTrigger
    {
        
    }

    protected override void OnAwake()
    {
        base.OnAwake();
        
        DialogueController.currentDialogueIndex = SaveSystem.GetAllItems().Contains("IncenseBurner") ? 1 : 0;
        
        robeDetailRenderer.enabled = false;

    }

    protected override void OnStart()
    {
        base.OnStart();
        
        //
        
    }
    
    public override void SetupMachine()
    {
        base.SetupMachine();

        Machine.Configure(CultistFsmState.Give)
            .OnEntry(_ =>
            {
                DialogueController.currentDialogueIndex = 1;
                Interactable.SetEnabled(false);
                StartCoroutine(IncenseBurnerCoroutine());
                
                IEnumerator IncenseBurnerCoroutine()
                {
                    yield return new WaitForSeconds(0.5f);
                    PlayerFsm.Singleton.CollectItem("IncenseBurner");
                }
                
            })
            .OnExit(_ =>
            {
                Interactable.SetEnabled(true);
            });

    }
    
    public override void SetupStateMaps()
    {
        base.SetupStateMaps();

        

    }
    
    public override void OnUpdate()
    {
        base.OnUpdate();
    }

    protected override void OnStartComplete()
    {
        base.OnStartComplete();
        
    }

    protected override void OnStateChanged(TriggerParams triggerParams)
    {
        base.OnStateChanged(triggerParams);
    }
    
    protected override void OnDialogueCompleted()
    {
        base.OnDialogueCompleted();
        
        if (!SaveSystem.GetAllItems().Contains("IncenseBurner")) Machine.Jump(CultistFsmState.Give);
    }
    
}
