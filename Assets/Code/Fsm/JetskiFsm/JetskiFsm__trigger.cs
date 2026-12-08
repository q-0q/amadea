using Unity.VisualScripting;
using UnityEngine;

public partial class JetskiFsm
{

    public override void OnFireTriggers()
    {
        base.OnFireTriggers();

        
        Vector2 xz = new Vector2(transform.position.x, transform.position.z);
        DuneController.Singleton.Sample(xz, out var height, out var currentNormal);
        var currentDot = Vector3.Dot(Vector3.ProjectOnPlane(_currentVelocity, Vector3.up), currentNormal.normalized);

        Vector2 newXz = new Vector2(transform.position.x + _currentVelocity.x * Time.deltaTime,
            transform.position.z + _currentVelocity.z * Time.deltaTime);
        DuneController.Singleton.Sample(newXz, out var _, out var newNormal);
        var newDot = Vector3.Dot(Vector3.ProjectOnPlane(_currentVelocity, Vector3.up), newNormal.normalized);

        var dotDelta = newDot - currentDot;
        var speed = _currentVelocity.magnitude;
        
        tmp.text = dotDelta.ToString("F2") + "\n" + speed.ToString("F2");
        var heightDelta = height - transform.position.y;

        if (heightDelta < 0f)
        {
            Machine.Fire(JetskiFsmTrigger.Airborne);
        }
        
        if (dotDelta > -0.2f && speed > 20f && heightDelta < 0f)
        {
            Machine.Fire(JetskiFsmTrigger.HillCrested);
        }
        else if (heightDelta > 0f)
        {
            if (currentDot < 0f && DiveAngleCheck())
                Machine.Fire(JetskiFsmTrigger.Dive);
            else
                Machine.Fire(JetskiFsmTrigger.Skim);
        }


        
    }

    private bool DiveAngleCheck()
    {
        return Vector3.Angle(Vector3.ProjectOnPlane(transform.forward, Vector3.up), Vector3.ProjectOnPlane(_currentVelocity, Vector3.up)) < 25f;
    }
}