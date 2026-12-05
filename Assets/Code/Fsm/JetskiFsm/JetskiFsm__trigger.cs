using Unity.VisualScripting;
using UnityEngine;

public partial class JetskiFsm
{

    public override void OnFireTriggers()
    {
        base.OnFireTriggers();


        Vector2 xz = new Vector2(transform.position.x, transform.position.z);
        DuneController.Singleton.Sample(xz, out var height, out var normal);

        var dot = Vector3.Dot(_currentVelocity, normal);
        var speed = _currentVelocity.magnitude;
        tmp.text = dot.ToString("F2") + "\n" + speed.ToString("F2");

        if (dot > 1f && speed > 50f)
        {
            Machine.Fire(JetskiFsmTrigger.HillCrested);
        }

        if (transform.position.y - height < 0f)
        {
            Machine.Fire(JetskiFsmTrigger.StartFrameOnDune);
        }
        
    }
    
    
}