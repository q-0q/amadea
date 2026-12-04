using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using FMOD.Studio;
using UnityEngine;
using UnityEngine.Identifiers;
using UnityEngine.InputSystem;
using Wasp;

public partial class JetskiFsm : Fsm
{
    public class JetskiFsmState : FsmState
    {
        public static int Idle;
        public static int Skim;
    }

    public class JetskiFsmTrigger : FsmTrigger
    {
        public static int Interacted;
        public static int PlayerNullParent;
    }

    protected override void OnAwake()
    {
        base.OnAwake();

        _interactable = GetComponentInChildren<Interactable>();
        
    }

    protected override void OnStart()
    {
        base.OnStart();
        InitState = JetskiFsmState.Idle;

    }

    protected override void OnStartComplete()
    {
        Machine.OnTransitionCompleted(OnStateChangeCompleted);
    }
    
    public override void OnUpdate()
    {
        base.OnUpdate();


        if (Machine.IsInState(JetskiFsmState.Skim))
        {
            SkimOnUpdate();
        }

    }
    


    private void OnStateChangeCompleted(TriggerParams? triggerParams)
    {
        
    }




    private void OnEnable()
    {
        _interactable.OnInteracted += OnInteracted;
        PlayerFsm.OnPlayerParentTransformChanged += OnPlayerParentChanged;
    }

    private void OnDisable()
    {
        _interactable.OnInteracted -= OnInteracted;
        PlayerFsm.OnPlayerParentTransformChanged -= OnPlayerParentChanged;
    }
    
}
