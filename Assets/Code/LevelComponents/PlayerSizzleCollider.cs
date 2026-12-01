using System;
using FMOD.Studio;
using UnityEngine;

public class PlayerSizzleCollider : MonoBehaviour
{
    private ParticleSystem _particleSystem;
    private bool _isPlayerParented = false;
    private float _timeSinceSizzleStarted = 0f;
    private const float PlayerKillTimeout = 0.75f;
    private EventInstance _eventInstance;

    public static event Action OnContact;
    public static event Action OnBurn;

    private void Awake()
    {
        // _particleSystem = GetComponentInChildren<ParticleSystem>();
        // _eventInstance = FMODUnity.RuntimeManager.CreateInstance("event:/LightPlatformCharge");
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Update()
    {

        var lerpSpeed = -1f;
        var w = 0f;
        var color = Color.white;

        if (!_isPlayerParented) return;
        
        if (PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.Dead) ||
            PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.Dying) ||
            PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.Respawn))
        {
            _timeSinceSizzleStarted = 0f;
            return;
        }
        else if (_isPlayerParented && (PlayerFsm.Singleton.GetMomentum() > 12f &&
                                       !PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.Wallsquat)  ||
                                       PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.Tinsica) ||
                                       PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.HardLandRoll)
                                       || (PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.Wallstep) && PlayerFsm.Singleton.TimeInCurrentState() > 0.1f)))
        {
            lerpSpeed = 10f;
            color = Color.darkRed;
            w = 0f;
            _timeSinceSizzleStarted = 0f;
            OnContact?.Invoke();
        }
        else if (_isPlayerParented)
        {
            
            _timeSinceSizzleStarted += Time.deltaTime;
            w = Mathf.Lerp(0.5f, 0.75f, Mathf.InverseLerp(0, 0.5f, _timeSinceSizzleStarted/ PlayerKillTimeout));
            color = Color.darkRed;
            OnContact?.Invoke();
            OnBurn?.Invoke();
        }
        else
        {
            _timeSinceSizzleStarted = 0f;
            _eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }

        
        if (_timeSinceSizzleStarted > PlayerKillTimeout)
        {
            _timeSinceSizzleStarted = 0;
            Shader.SetGlobalFloat("_PlayerTintWeight", 0);
            Shader.SetGlobalColor("_PlayerTintColor", Color.white);
            PlayerFsm.Singleton.InvokePlayerDeath();
            return;
            
        };

        var currentColor = Shader.GetGlobalColor("_PlayerTintColor");
        var currentW = Shader.GetGlobalFloat("_PlayerTintWeight");
        
        Shader.SetGlobalColor("_PlayerTintColor", color);
        Shader.SetGlobalFloat("_PlayerTintWeight", lerpSpeed > 0f ? Mathf.Lerp(currentW, w, Time.deltaTime * lerpSpeed) : w);

    }
    
    
    private void OnEnable()
    {
        PlayerFsm.OnPlayerParentTransformChanged += OnPlayerParentTransformChanged;
    }

    private void OnDisable()
    {
        PlayerFsm.OnPlayerParentTransformChanged -= OnPlayerParentTransformChanged;
    }

    private void OnPlayerParentTransformChanged(Transform t, float momentum, float yVelocity)
    {
        if (t == null)
        {
            _isPlayerParented = false;
            _eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
            _timeSinceSizzleStarted = 0f;
            Shader.SetGlobalColor("_PlayerTintColor", Color.white);
            Shader.SetGlobalFloat("_PlayerTintWeight", 0f);
            return;
        };
        if (!t.IsChildOf(transform))
        {
            _isPlayerParented = false;
            _eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
            _timeSinceSizzleStarted = 0f;
            Shader.SetGlobalColor("_PlayerTintColor", Color.white);
            Shader.SetGlobalFloat("_PlayerTintWeight", 0f);
            return;
        }
        
        _isPlayerParented = true;
        
        // FMODUnity.RuntimeManager.AttachInstanceToGameObject(_eventInstance, PlayerFsm.Singleton.gameObject);
        // _eventInstance.start();

    }
}
