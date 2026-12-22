using System;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class FMODSceneManager : MonoBehaviour
{
    public enum MusicEvent
    {
        Sustain,
        Off,
        Awakening,
        Glyph,
        Steppe,
        Ouro,
        CultCamp
    }

    public enum AmbientEvent
    {
        Wind,
        Cave,
        Tech,
        Deep,
        Storm,
        StormFar
    }

    public enum SubMusicEvent
    {
        Off,
        Trial
    }
    
    private static Dictionary<MusicEvent, EventInstance> _musicInstances;
    private static Dictionary<AmbientEvent, EventInstance> _ambientInstances;
    private static Dictionary<SubMusicEvent, EventInstance> _subMusicInstances;
    
    private static FMODSceneManager _singleton;
    private bool _isSubMusicActive;
    public static FMODSceneManager Singleton
    {
        get
        {
            if (_singleton == null)
            {
                var go = new GameObject("FMODSceneManager");
                _singleton = go.AddComponent<FMODSceneManager>();
            }
            return _singleton;
        }
    }

    private EventInstance _reverbControllerInstance;
    
    void Awake()
    {
        if (_singleton != null && _singleton != this)
        {
            Destroy(gameObject);
            return;
        }

        _singleton = this;
        DontDestroyOnLoad(gameObject);

        _musicInstances = new Dictionary<MusicEvent, EventInstance>
        {
            [MusicEvent.Awakening] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/M_Awakening")),
            [MusicEvent.Glyph] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/M_Glyph")),
            [MusicEvent.Steppe] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/M_Steppe")),
            [MusicEvent.Ouro] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/M_Ouro")),
            [MusicEvent.CultCamp] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/M_CultCamp")),
        };
        
        _ambientInstances = new Dictionary<AmbientEvent, EventInstance>
        {
            [AmbientEvent.Cave] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/CaveAmbience")),
            [AmbientEvent.Wind] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/WindAmbience")),
            [AmbientEvent.Tech] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/TechAmbience")),
            [AmbientEvent.Deep] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/DeepAmbience")),
            [AmbientEvent.Storm] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/StormAmbience")),
            [AmbientEvent.StormFar] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/StormFarAmbience")),
        };
        
        _subMusicInstances = new Dictionary<SubMusicEvent, EventInstance>
        {
            [SubMusicEvent.Trial] = RuntimeManager.CreateInstance(FMODUnity.RuntimeManager.PathToEventReference("event:/M_Trial")),
        };
        

        _reverbControllerInstance =
            FMODUnity.RuntimeManager.CreateInstance(
                FMODUnity.RuntimeManager.PathToEventReference("event:/SYS_ReverbController"));

        _reverbControllerInstance.start();
        
        SetSubMusicEvent(SubMusicEvent.Off);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("SubMusicWeight", 0);
        _isSubMusicActive = false;
    }

    private void Update()
    {
        FMODUnity.RuntimeManager.StudioSystem.getParameterByName("SubMusicWeight", out float currentSubMusicWeight);
        var newSubMusicWeight = Mathf.Lerp(currentSubMusicWeight, _isSubMusicActive ? 1f : 0f, Time.deltaTime * 2f);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("SubMusicWeight", newSubMusicWeight);
    }


    public void SetAmbientEvents(List<AmbientEvent> ambientEvents)
    {
        foreach (var (key, instance) in _ambientInstances)
        {
            if (!ambientEvents.Contains(key))
            {
                instance.stop(STOP_MODE.ALLOWFADEOUT);
                continue;
            }
            
            if (PlaybackState(instance) == PLAYBACK_STATE.PLAYING) continue;
            instance.start();
        }
    }

    public void StopMusic()
    {
        foreach (var (key, instance) in _musicInstances)
        {
            instance.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }

    public void SetMusicEvent(MusicEvent musicEvent, float musicProgression)
    {
        if (musicEvent == MusicEvent.Sustain) return;
        if (musicEvent == MusicEvent.Off)
        {
            StopMusic();
            return;
        };
        
        var isMusicMaskActive = IsMusicMaskActive();
        
        foreach (var (key, instance) in _musicInstances)
        {
            if (key != musicEvent)
            {
                instance.stop(STOP_MODE.ALLOWFADEOUT);
                continue;
            }
            
            if (isMusicMaskActive) continue;
            if (PlaybackState(instance) == PLAYBACK_STATE.PLAYING) continue;
            instance.start();
            FMODUnity.RuntimeManager.StudioSystem.setParameterByName("MusicProgression", musicProgression);
        }
    }
    
    

    public void StopAll()
    {
        foreach (var (_, instance) in _musicInstances)
        {
            instance.stop(STOP_MODE.ALLOWFADEOUT);
        }
        
        foreach (var (_, instance) in _ambientInstances)
        {
            instance.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }
    
    
    
    FMOD.Studio.PLAYBACK_STATE PlaybackState(FMOD.Studio.EventInstance instance) 
    {
        FMOD.Studio.PLAYBACK_STATE pS;
        instance.getPlaybackState(out pS);
        return pS;
    }

    private bool IsMusicMaskActive()
    {
        return Physics.CheckSphere(PlayerFsm.Singleton.transform.position, 3f,
            LayerMask.GetMask("AudioRequestorMask"));
    }
    
    
    public void SetSubMusicEvent(SubMusicEvent subMusicEvent)
    {
        if (subMusicEvent == SubMusicEvent.Off)
        {
            _isSubMusicActive = false;
            
            foreach (var (key, instance) in _subMusicInstances)
            {
                instance.stop(STOP_MODE.ALLOWFADEOUT);
            }
            return;
        };

        _isSubMusicActive = true;
        
        foreach (var (key, instance) in _subMusicInstances)
        {
            if (key != subMusicEvent)
            {
                instance.stop(STOP_MODE.ALLOWFADEOUT);
                continue;
            }
            
            if (PlaybackState(instance) == PLAYBACK_STATE.PLAYING) continue;
            instance.start();
        }
    }
    

    private void OnEnable()
    {
        MusicSwapTrigger.OnMusicSwapTrigger += SetMusicEvent;
    }

    private void OnDisable()
    {
        MusicSwapTrigger.OnMusicSwapTrigger -= SetMusicEvent;
    }
}


