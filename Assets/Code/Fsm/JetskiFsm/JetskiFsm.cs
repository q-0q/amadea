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
    }

    public class JetskiFsmTrigger : FsmTrigger
    {

    }

    protected override void OnAwake()
    {
        base.OnAwake();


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


        Vector2 playerXZ = new Vector2(transform.position.x, transform.position.z);
        DuneController.Singleton.Sample(playerXZ, out var height, out var normal);
        Quaternion targetRotation = Quaternion.FromToRotation(Vector3.up, normal);
        transform.position = new Vector3(transform.position.x, height, transform.position.z);
        transform.rotation = targetRotation;

    }
    

    private void OnStateChangeCompleted(TriggerParams? triggerParams)
    {
        
    }




    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {

    }
    
}
