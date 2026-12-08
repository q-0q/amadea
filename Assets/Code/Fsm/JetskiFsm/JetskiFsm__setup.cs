using System.Collections;
using DG.Tweening;
using FMOD.Studio;
using UnityEngine;
using Util = Code.Misc.Util;

public partial class JetskiFsm
{

    public override void SetupMachine()
    {
        base.SetupMachine();

        Machine.Configure(JetskiFsmState.Idle)
            .Permit(JetskiFsmTrigger.Interacted, JetskiFsmState.Skim)
            .OnExit(_ =>
            {
                PlayerFsm.Singleton.SetParentTransform(transform);
                PlayerFsm.Singleton.Machine.Jump(PlayerFsm.PlayerFsmState.JetskiRide);
            })
            .OnEntry(_ =>
            {
                _trail.GetComponent<TrailRenderer>().emitting = false;
            });
        
        Machine.Configure(JetskiFsmState.Skim)
            .Permit(JetskiFsmTrigger.Interacted, JetskiFsmState.Idle)
            .Permit(JetskiFsmTrigger.PlayerNullParent, JetskiFsmState.Idle)
            .PermitIf(JetskiFsmTrigger.HillCrested, JetskiFsmState.Air, _ =>
            {
                if (Machine.IsInState(JetskiFsmState.SkimAfterDive)) return TimeInCurrentState() > 0.5f;
                return TimeInCurrentState() > 0.15f;
            })
            .OnEntry(_ =>
            {
                _currentVelocity = new Vector3(_currentVelocity.x, Mathf.Min(0f, _currentVelocity.y), _currentVelocity.z);
                _trail.GetComponent<TrailRenderer>().emitting = true;

            });

        Machine.Configure(JetskiFsmState.SkimAfterDive)
            .SubstateOf(JetskiFsmState.Skim);

        Machine.Configure(JetskiFsmState.Air)
            .Permit(JetskiFsmTrigger.Skim, JetskiFsmState.Skim)
            .Permit(JetskiFsmTrigger.Dive, JetskiFsmState.Dive)
            .OnEntry(_ =>
            {
                _stateEntryUp = transform.up;
                _trail.GetComponent<TrailRenderer>().emitting = false;
            });
        
        Machine.Configure(JetskiFsmState.Dive)
            .PermitIf(JetskiFsmTrigger.Skim, JetskiFsmState.SkimAfterDive, _ =>
            {
                if (_currentVelocity.y > 0f) return false;
                Vector2 xz = new Vector2(transform.position.x, transform.position.z);
                DuneController.Singleton.Sample(xz, out var height, out var currentNormal);
                var heightDelta = height - transform.position.y;
                return heightDelta < 0.5f;
            })
            .PermitIf(JetskiFsmTrigger.Airborne, JetskiFsmState.Skim, _ =>
            {
                return !DiveAngleCheck();
            }, 2)
            .Permit(JetskiFsmTrigger.Airborne, JetskiFsmState.Air)
            .OnEntry(_ =>
            {
                _stateEntryUp = transform.up;
                _trail.GetComponent<TrailRenderer>().emitting = false;
            });

    }
    
    public override void SetupStateMaps()
    {
        base.SetupStateMaps();
        
    }
}