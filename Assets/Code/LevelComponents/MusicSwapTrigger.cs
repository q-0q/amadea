using System;
using UnityEngine;

public class MusicSwapTrigger : MonoBehaviour
{
    public FMODSceneManager.MusicEvent MusicEvent;
    public static event Action<FMODSceneManager.MusicEvent, float> OnMusicSwapTrigger;

    private void OnTriggerStay(Collider other)
    {
        OnMusicSwapTrigger?.Invoke(MusicEvent, 0);
    }
}
