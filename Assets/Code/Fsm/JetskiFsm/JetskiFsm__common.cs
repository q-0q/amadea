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
    private Vector3 _currentAngularVelocity;

    public TextMeshProUGUI tmp;


    private Vector3 _velocity;
    private const float Acceleration = 10f;
    private const float Deceleration = 10f;

    private Transform _trail;
    private Material _trailMaterial;


    private static readonly Vector3 playerLocalPos = new Vector3(0f, 2f, 0f);

private void SkimOnUpdate()
{
    Vector2 xz = new Vector2(transform.position.x, transform.position.z);
    DuneController.Singleton.Sample(xz, out var height, out var normal);

    // 1. Handle Input & Target Velocity (Driven by Transform Forward)
    var inputMovementVector3 = PlayerFsm.Singleton.GetInputMovementVector3();
    
    Vector3 forwardDir = Vector3.ProjectOnPlane(transform.forward, normal).normalized;
    float speedMultiplier = inputMovementVector3.magnitude;
    Vector3 targetVelocity = forwardDir * (speedMultiplier * 130f);

    // 2. Apply Physics-like Forces (Gravity & Inertia)
    Vector3 gravityForce = Vector3.down * 30f;
    Vector3 slopeGravity = Vector3.ProjectOnPlane(gravityForce, normal);

    Vector3 desiredVelocity = targetVelocity + slopeGravity;

    float accelerationRate = inputMovementVector3.magnitude > 0.05f ? 3f : 0.1f; 
    _currentVelocity = Vector3.Lerp(_currentVelocity, desiredVelocity, Time.deltaTime * accelerationRate);
    _currentVelocity *= Mathf.Clamp01(1f - (3f * Time.deltaTime));

    // 3. Calculate Position Update
    var positionDelta = _currentVelocity * Time.deltaTime;
    var destinationPosition = transform.position + positionDelta;

    Vector2 newXz = new Vector2(destinationPosition.x, destinationPosition.z);
    DuneController.Singleton.Sample(newXz, out var newHeight, out var newSampleNormal);


    // var dot = Vector3.Dot(_currentVelocity, newSampleNormal);
    // var yLerpSpeed = Mathf.Lerp(0.5f, 8f, Mathf.InverseLerp(-30f, -4f, dot));
    // yLerpSpeed = Mathf.Lerp(yLerpSpeed, 25f, Mathf.InverseLerp(0.5f, 1.5f, TimeInCurrentState()));
    
    destinationPosition.y = Mathf.Lerp(transform.position.y, newHeight, Time.deltaTime * 25f);

    // 4. Rotation Handling with Separate Angular Velocity Rates
    // Define independent acceleration rates

    
    Quaternion targetRotation = transform.rotation;
    
    // Define your separate acceleration rates here (adjust to taste)
    float steeringRotationRate = 2f;  // How fast the vehicle turns left/right
    float duneAlignRate = 60f;         // How fast the vehicle tilts to match the slope

    Vector3 newUp = Vector3.Lerp(transform.up, newSampleNormal, Time.deltaTime * Mathf.Lerp(0.5f, 15f, Mathf.InverseLerp(0f, 0.125f, TimeInCurrentState())));
    
    Vector3 projectedInput = Vector3.ProjectOnPlane(inputMovementVector3, newUp);
    Vector3 currentForwardOnPlane = Vector3.ProjectOnPlane(transform.forward, newUp);
    Vector3 targetForward = Vector3.Lerp(currentForwardOnPlane, projectedInput, Time.deltaTime * 4f);
    transform.rotation = Quaternion.LookRotation(targetForward, newUp);

    
    
    
    // Apply updates
    transform.position = destinationPosition;
    
    OnMoved?.Invoke(transform, positionDelta, Quaternion.identity);
    PlayerFsm.Singleton.transform.position = transform.TransformPoint(playerLocalPos);
}   

    private void AirOnUpdate()
    {
        var inputMovementVector3 = PlayerFsm.Singleton.GetInputMovementVector3();

        Vector3 gravityForce = Vector3.down * 40f;
        Vector3 desiredVelocity = _currentVelocity + gravityForce;
        float accelerationRate = 1f;
        _currentVelocity = Vector3.Lerp(_currentVelocity, desiredVelocity, Time.deltaTime * accelerationRate);
        var positionDelta = _currentVelocity * Time.deltaTime;
        var destinationPosition = transform.position + positionDelta;
        
        
        
        float steeringRotationRate = 2f;  // How fast the vehicle turns left/right
        float duneAlignRate = 60f;         // How fast the vehicle tilts to match the slope

        // Vector3 desiredUp = Vector3.Lerp(Vector3.up, new Vector3(0f, 1f, 0.5f),
            // Time.deltaTime * Mathf.Lerp(0.5f, 15f, Mathf.InverseLerp(0f, 0.125f, TimeInCurrentState())));
        

        var finalUp = Vector3.ProjectOnPlane(transform.forward, Vector3.up) + Vector3.up;
        var desiredUp = Vector3.Lerp(Vector3.up, finalUp, Mathf.InverseLerp(0, 3f, TimeInCurrentState()));
        Vector3 newUp = Vector3.Lerp(transform.up, desiredUp, Time.deltaTime * Mathf.Lerp(0.5f, 15f, Mathf.InverseLerp(0f, 2f, TimeInCurrentState())));
        
        Vector3 projectedInput = Vector3.ProjectOnPlane(inputMovementVector3, newUp);
        Vector3 currentForwardOnPlane = Vector3.ProjectOnPlane(transform.forward, newUp);
        Vector3 targetForward = Vector3.Lerp(currentForwardOnPlane, projectedInput, Time.deltaTime * 2.5f);
        transform.rotation = Quaternion.LookRotation(targetForward, newUp);
        
        
        transform.position = destinationPosition;
        OnMoved?.Invoke(transform, positionDelta, Quaternion.identity);
        PlayerFsm.Singleton.transform.position = transform.TransformPoint(playerLocalPos);
    }

    private void OnInteracted()
    {
        Machine.Fire(JetskiFsmTrigger.Interacted);
    }

    private void OnPlayerParentChanged(Transform arg1, float arg2, float arg3)
    {
        if (arg1 == null) Machine.Fire(JetskiFsmTrigger.PlayerNullParent);
     }
    
    
private void UpdateRotation(Vector3 desiredForwardDirection, Vector3 desiredUpDirection, float steeringAccelerationRate, float upAlignRate, float dampeningRate)
{
    
    if (GameMenu.Singleton.IsMenuOpen()) return;
    
    // Target 1: Steering Rotation (Heading based on input)
    Quaternion targetSteeringRotation = transform.rotation;
    if (desiredForwardDirection.sqrMagnitude > 0.0025f)
    {
        var lookDir = Vector3.ProjectOnPlane(desiredForwardDirection, desiredUpDirection).normalized;
        if (lookDir != Vector3.zero)
        {
            targetSteeringRotation = Quaternion.LookRotation(lookDir, desiredUpDirection);
        }
    }
    else
    {
        Vector3 forward = transform.rotation * Vector3.forward;
        forward = Vector3.ProjectOnPlane(forward, desiredUpDirection).normalized;
        if (forward != Vector3.zero)
        {
            targetSteeringRotation = Quaternion.LookRotation(forward, desiredUpDirection);
        }
    }

    Quaternion rotDiffSteering = targetSteeringRotation * Quaternion.Inverse(transform.rotation);
    rotDiffSteering.ToAngleAxis(out float steerAngle, out Vector3 steerAxis);
    if (steerAngle > 180f) steerAngle -= 360f;
    Vector3 desiredSteeringAngularVelocity = steerAxis * (steerAngle * Mathf.Deg2Rad / Time.deltaTime);

    // Target 2: Dune Normal Alignment Rotation (Pitch/Roll to match slope)
    Vector3 currentFwd = transform.rotation * Vector3.forward;
    currentFwd = Vector3.ProjectOnPlane(currentFwd, desiredUpDirection).normalized;
    Quaternion targetDuneRotation = currentFwd != Vector3.zero 
        ? Quaternion.LookRotation(currentFwd, desiredUpDirection) 
        : transform.rotation;

    Quaternion rotDiffDune = targetDuneRotation * Quaternion.Inverse(transform.rotation);
    rotDiffDune.ToAngleAxis(out float duneAngle, out Vector3 duneAxis);
    if (duneAngle > 180f) duneAngle -= 360f;
    Vector3 desiredDuneAngularVelocity = duneAxis * (duneAngle * Mathf.Deg2Rad / Time.deltaTime);

    // --- TRUE INDEPENDENCE FIX ---
    // Calculate independent desired angular velocity changes from our current momentum
    Vector3 steeringVelocityChange = Vector3.zero;
    if (desiredForwardDirection.sqrMagnitude > 0.0025f)
    {
        steeringVelocityChange = Vector3.Lerp(Vector3.zero, desiredSteeringAngularVelocity, Time.deltaTime * steeringAccelerationRate);
    }
    
    Vector3 duneVelocityChange = Vector3.Lerp(Vector3.zero, desiredDuneAngularVelocity, Time.deltaTime * upAlignRate);

    // Combine current momentum with both independent acceleration influences
    _currentAngularVelocity = _currentAngularVelocity + steeringVelocityChange + duneVelocityChange;

    // Apply rotational drag/friction
    _currentAngularVelocity *= Mathf.Clamp01(1f - (dampeningRate * Time.deltaTime));
}
}