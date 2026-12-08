using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Cinemachine.Utility;
using Code.TriggerParams;
using DG.Tweening;
using FMOD.Studio;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public partial class JetskiFsm
{

    private Interactable _interactable;
    public static event Action<Transform, Vector3, Quaternion> OnMoved;
    private Vector3 _currentVelocity;

    public TextMeshProUGUI tmp;

    
    private Vector3 _stateEntryUp;

    private Transform _trail;
    private Material _trailMaterial;


    private static readonly Vector3 playerLocalPos = new Vector3(0f, 2f, 0f);

    private void SkimOnUpdate()
    {
        var xz = new Vector2(transform.position.x, transform.position.z);
        DuneController.Singleton.Sample(xz, out var height, out var normal);

        var inputVector3 = PlayerFsm.Singleton.GetInputMovementVector3();
        var acceleration = 50f;
        var maxSpeed = 80f;
        var desiredVelocity = Vector3.zero;
        var duneAlignmentRate = Mathf.Lerp(5f, 25f, Mathf.InverseLerp(0f, 0.1f, TimeInCurrentState()));
        var newUp = Vector3.Lerp(transform.up, normal, Time.deltaTime * duneAlignmentRate);
        var normalProjectedForward = Vector3.ProjectOnPlane(transform.forward, newUp);
        if (inputVector3.magnitude > PlayerFsm.InputMagnitudeThreshhold)
        {
            acceleration = 40f;
            desiredVelocity = transform.forward * maxSpeed;
        }
        else
        {
            inputVector3 = normalProjectedForward;
        }
        var normalProjectedInput = Vector3.ProjectOnPlane(inputVector3, newUp);
        var steeringW = Mathf.InverseLerp(10f, 180f, Vector3.Angle(normalProjectedInput, normalProjectedForward));
        var steeringRate =  Mathf.Lerp(2f, 8f, steeringW);
        desiredVelocity *= Mathf.Lerp(1f, 0.01f, steeringW);
        acceleration *= Mathf.Lerp(1f, 10f, steeringW);
        
        
        
        
        // var gravityVelocity = Vector3.ProjectOnPlane(Vector3.down, normal.normalized) * 60f;
        // desiredVelocity += gravityVelocity;

        _currentVelocity = Vector3.RotateTowards(_currentVelocity, desiredVelocity, steeringRate * Time.deltaTime, acceleration * Time.deltaTime);
        transform.position = new Vector3(transform.position.x + _currentVelocity.x * Time.deltaTime, height,
            transform.position.z + _currentVelocity.z * Time.deltaTime);
        

        var newForward =
            Vector3.RotateTowards(normalProjectedForward, normalProjectedInput, steeringRate * Time.deltaTime, 10f);

        
        transform.rotation = Quaternion.LookRotation(newForward, newUp);
        PlayerFsm.Singleton.transform.position = transform.TransformPoint(playerLocalPos);
    }   

    private void AirOnUpdate()
    {



        var desiredVelocity = _currentVelocity;
        _currentVelocity = new Vector3(desiredVelocity.x, Mathf.Lerp(_currentVelocity.y, -35f, Time.deltaTime * 5f), desiredVelocity.z);
        transform.position = transform.position + _currentVelocity * Time.deltaTime;
        
        
        // rotation
        var newUp = Vector3.Lerp(_stateEntryUp, Vector3.ProjectOnPlane(transform.forward, Vector3.up) + Vector3.up, Mathf.InverseLerp(0, 1.5f, TimeInCurrentState()));
        
        var inputVector3 = PlayerFsm.Singleton.GetInputMovementVector3();
        var normalProjectedForward = Vector3.ProjectOnPlane(transform.forward, newUp);
        if (inputVector3.magnitude < PlayerFsm.InputMagnitudeThreshhold)
        {
            inputVector3 = normalProjectedForward;
        }
        
        var normalProjectedInput = Vector3.ProjectOnPlane(inputVector3, newUp);
        var steeringRate =  Mathf.Lerp(0.1f, 5f, Mathf.InverseLerp(10f, 90f, Vector3.Angle(normalProjectedInput, normalProjectedForward)));

        var newForward =
            Vector3.RotateTowards(normalProjectedForward, normalProjectedInput, steeringRate * Time.deltaTime, 10f);
        
        transform.rotation = Quaternion.LookRotation(newForward, newUp);

    }
    
    private void DiveOnUpdate()
    {

        var xz = new Vector2(transform.position.x, transform.position.z);
        DuneController.Singleton.Sample(xz, out var height, out var normal);

        var inputVector3 = PlayerFsm.Singleton.GetInputMovementVector3();
        if (inputVector3.magnitude < PlayerFsm.InputMagnitudeThreshhold) inputVector3 = transform.forward;
        inputVector3 = Vector3.ProjectOnPlane(inputVector3, Vector3.up).normalized;
        var projectedDesiredVelocity = (inputVector3 * 70f);
        var projectedCurrentVelocity = Vector3.ProjectOnPlane(_currentVelocity, Vector3.up);
        
        var newProjectedCurrentVelocity = Vector3.RotateTowards(projectedCurrentVelocity, projectedDesiredVelocity,
            Time.deltaTime * 5f, 10f);
        
        _currentVelocity = new Vector3(newProjectedCurrentVelocity.x, Mathf.Lerp(_currentVelocity.y, 35f, Time.deltaTime * 5f), newProjectedCurrentVelocity.z);
        
        transform.position = transform.position + _currentVelocity * Time.deltaTime;
        var up = normal;
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(_currentVelocity, up), Time.deltaTime * 10f);
    }

    private void OnInteracted()
    {
        Machine.Fire(JetskiFsmTrigger.Interacted);
        
    }

    private void OnPlayerParentChanged(Transform arg1, float arg2, float arg3)
    {
        if (arg1 == null) Machine.Fire(JetskiFsmTrigger.PlayerNullParent);
     }
}