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
            .OnEntry(_ =>
            {
                _trail.GetComponent<TrailRenderer>().emitting = false;
            });
        
        Machine.Configure(JetskiFsmState.Skim)
            .Permit(JetskiFsmTrigger.Interacted, JetskiFsmState.Idle)
            .Permit(JetskiFsmTrigger.PlayerNullParent, JetskiFsmState.Idle)
            .PermitIf(JetskiFsmTrigger.HillCrested, JetskiFsmState.Air, _=> TimeInCurrentState() > 0.15f)
            .OnEntry(_ =>
            {
                _trail.GetComponent<TrailRenderer>().emitting = true;
                PlayerFsm.Singleton.SetParentTransform(transform);
                PlayerFsm.Singleton.Machine.Jump(PlayerFsm.PlayerFsmState.JetskiRide);
            });

        Machine.Configure(JetskiFsmState.Air)
            .Permit(JetskiFsmTrigger.StartFrameOnDune, JetskiFsmState.Skim)
            .OnEntry(_ =>
            {
                _airEntryUp = transform.up;
                _trail.GetComponent<TrailRenderer>().emitting = false;
            });

    }
    
    public override void SetupStateMaps()
    {
        base.SetupStateMaps();
        
    }
}