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
        public static int SkimAfterDive;
        public static int Air;
        public static int Dive;
    }

    public class JetskiFsmTrigger : FsmTrigger
    {
        public static int Interacted;
        public static int PlayerNullParent;
        public static int HillCrested;
        public static int Airborne;
        public static int Skim;
        public static int Dive;
    }

    protected override void OnAwake()
    {
        base.OnAwake();

        _interactable = GetComponentInChildren<Interactable>();
        _trail = GetComponentInChildren<TrailRenderer>().transform;
        _trail.SetParent(null);
        _trailMaterial = _trail.GetComponent<TrailRenderer>().material;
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

        var startPosition = transform.position;
        var startRotation = transform.rotation;


        if (Machine.IsInState(JetskiFsmState.Skim))
        {
            SkimOnUpdate();
        }
        
        if (Machine.IsInState(JetskiFsmState.Air))
        {
            AirOnUpdate();
        }
        
        if (Machine.IsInState(JetskiFsmState.Dive))
        {
            DiveOnUpdate();
        }

        UpdateTrail();
        
        
        var positionDelta = transform.position - startPosition;
        var rotationDelta = transform.rotation * Quaternion.Inverse(startRotation);
        OnMoved?.Invoke(transform, positionDelta, Quaternion.identity);
        if (!Machine.IsInState(JetskiFsmState.Idle))
        {
            PlayerFsm.Singleton.transform.position = transform.TransformPoint(playerLocalPos);
        }

    }

    private void UpdateTrail()
    {
        var follow = transform.Find("TrailFollow");
        _trail.position = new Vector3(follow.position.x, 0f, follow.position.z);
        
        _trailMaterial.SetFloat("_XScale", DuneController.Singleton.XScale);
        _trailMaterial.SetFloat("_YScale", DuneController.Singleton.YScale);
        _trailMaterial.SetFloat("_XSpeed", DuneController.Singleton.XSpeed);
        _trailMaterial.SetFloat("_YSpeed", DuneController.Singleton.YSpeed);
        _trailMaterial.SetFloat("_Height", DuneController.Singleton.Height);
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
