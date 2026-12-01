using UnityEngine;

public class WaterHazardType : MonoBehaviour
{
    public enum Type
    {
        InstantDrown,
        Freeze,
        None,
        Lava,
    }

    public Type type;
}
