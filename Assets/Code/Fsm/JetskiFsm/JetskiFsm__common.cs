using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Code.TriggerParams;
using DG.Tweening;
using FMOD.Studio;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public partial class JetskiFsm
{

    private Interactable _interactable;
    public static event Action<Transform, Vector3, Quaternion> OnMoved;
    private Vector3 _currentVelocity;


    private Vector3 _velocity;
    private const float Acceleration = 10f;
    private const float Deceleration = 10f;

    private void SkimOnUpdate()
    {
        Vector2 xz = new Vector2(transform.position.x, transform.position.z);
        DuneController.Singleton.Sample(xz, out var height, out var normal);

        // 1. Handle Input & Target Velocity
        var inputMovementVector3 = PlayerFsm.Singleton.GetInputMovementVector3();
        Vector3 targetVelocity = Vector3.zero;

        if (inputMovementVector3.magnitude > 0.05f)
        {
            // Project input onto the slope plane so movement follows the hills
            var slopeAlignedInput = Vector3.ProjectOnPlane(inputMovementVector3, normal).normalized;
            targetVelocity = slopeAlignedInput * 130f; // Adjust max speed here
        }

        // 2. Apply Physics-like Forces (Gravity & Inertia)
        // Gravity pulls down, and projecting it onto the slope makes the vehicle slide down hills
        Vector3 gravityForce = Vector3.down * 30f;
        Vector3 slopeGravity = Vector3.ProjectOnPlane(gravityForce, normal);

        // Combine target movement with slope gravity
        Vector3 desiredVelocity = targetVelocity + slopeGravity;

        // Smoothly interpolate current velocity toward desired velocity (Creates Inertia)
        float accelerationRate = inputMovementVector3.magnitude > 0.05f ? 5f : 0.1f; 
        _currentVelocity = Vector3.Lerp(_currentVelocity, desiredVelocity, Time.deltaTime * accelerationRate);

        // Apply drag/friction so the vehicle doesn't slide infinitely
        _currentVelocity *= Mathf.Clamp01(1f - (3f * Time.deltaTime));

        // 3. Calculate Position Update
        var positionDelta = _currentVelocity * Time.deltaTime;
        var destinationPosition = transform.position + positionDelta;

        // Re-sample height at the new predicted position to hug the dunes accurately
        Vector2 newXz = new Vector2(destinationPosition.x, destinationPosition.z);
        DuneController.Singleton.Sample(newXz, out var newHeight, out var newNormal);

        // Smooth the height transition so it doesn't snap harshly over sharp procedural bumps
        destinationPosition.y = Mathf.Lerp(transform.position.y, newHeight, Time.deltaTime * 25f);

        // 4. Rotation Handling
        var destinationRotation = transform.rotation;
        if (_currentVelocity.sqrMagnitude > 0.5f)
        {
            // Face the direction of actual momentum/velocity rather than raw input
            var lookDir = Vector3.ProjectOnPlane(_currentVelocity, newNormal).normalized;
            if (lookDir != Vector3.zero)
            {
                var targetRotation = Quaternion.LookRotation(lookDir, newNormal);
                destinationRotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
            }
        }
        else
        {
            // Even when idle, keep the forward vector aligned to the slope plane
            Vector3 forward = destinationRotation * Vector3.forward;
            forward = Vector3.ProjectOnPlane(forward, newNormal).normalized;
            if (forward != Vector3.zero)
            {
                var targetRotation = Quaternion.LookRotation(forward, newNormal);
                destinationRotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 8f);
            }
        }

        var rotationDelta = destinationRotation * Quaternion.Inverse(transform.rotation);
        transform.position = destinationPosition;
        transform.rotation = destinationRotation;
            
        OnMoved?.Invoke(transform, positionDelta, rotationDelta);
        PlayerFsm.Singleton.transform.position = transform.TransformPoint(0f, 2f, 0f);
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