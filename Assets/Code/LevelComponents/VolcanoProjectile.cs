using System;
using System.Collections;
using Cinemachine;
using FMOD.Studio;
using UnityEngine;
using Random = UnityEngine.Random;
using Util = Code.Misc.Util;

public class VolcanoProjectile : MonoBehaviour
{

    private CustomPointLight _indicatorLight;
    private Transform _projectile;
    private Color _baseIndicatorLightColor;
    private bool _impacted;
    private bool _rippled;
    private ParticleSystem _impactParticles;
    private float _age;
    private Vector3 _lateralVelocity;
    private CustomPointLight _flash;

    private EventInstance _fallInstance;
    

    private CinemachineImpulseSource _impulse;

    private const float Speed = 130f;
    public static event Action<Vector3, float, float> OnRipple;

    private void Awake()
    {
        _indicatorLight = transform.Find("IndicatorLight").GetComponent<CustomPointLight>();
        _baseIndicatorLightColor = _indicatorLight.Color;
        _indicatorLight.Color = Color.black;
        _projectile = transform.Find("Projectile");
        _flash = _projectile.Find("Flash").GetComponent<CustomPointLight>();
        _flash.gameObject.SetActive(false);
        _fallInstance = FMODUnity.RuntimeManager.CreateInstance("event:/VolcanoFall");
        FMODUnity.RuntimeManager.AttachInstanceToGameObject(_fallInstance, _projectile.gameObject);
        // _fallInstance.start();
        
        _impacted = false;
        _rippled = false;
        _age = 0f;
        _impactParticles = transform.Find("Projectile").Find("ImpactParticles").GetComponent<ParticleSystem>();
        _impulse = GetComponentInChildren<CinemachineImpulseSource>();
        var onUnitCircle = Random.onUnitCircle;
        _lateralVelocity = new Vector3(onUnitCircle.x, 0f, onUnitCircle.y) * 9f;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_impacted) return;
        _age += Time.deltaTime;
        if (Physics.Raycast(_projectile.position, Vector3.down, out var lightHit, 1000f, Fsm.GetEnvironmentalLayermask(),
                QueryTriggerInteraction.Ignore))
        {
            var d = lightHit.distance;
            _indicatorLight.transform.position = lightHit.point + Vector3.up * 2f;
            _indicatorLight.Color = Color.Lerp(Color.black, _baseIndicatorLightColor, Mathf.InverseLerp(250f, 75f, d));
        }

        var positionDelta = (Vector3.down) * (Time.deltaTime * Mathf.Lerp(Speed * 0.5f, Speed, Mathf.InverseLerp(0, 1.5f, _age)));
        positionDelta += _lateralVelocity * Time.deltaTime;
        
        
        if (!_rippled && Physics.Raycast(_projectile.position, positionDelta, out var waterHit, positionDelta.magnitude,
                LayerMask.GetMask("Water"), QueryTriggerInteraction.Collide))
        {
            _rippled = true;
            // OnRipple?.Invoke(_projectile.position, 1.0f, 0.005f); //todo: fix
        }
        
        
        
        
        if (Physics.Raycast(_projectile.position, positionDelta, out var impactHit, positionDelta.magnitude,
                Fsm.GetEnvironmentalLayermask(), QueryTriggerInteraction.Ignore))
        {
            StartCoroutine(ImpactCoroutine());
            _projectile.rotation = Quaternion.LookRotation(impactHit.normal, Vector3.up);
        }
        
        _projectile.position += positionDelta;
    }
    
    private IEnumerator ImpactCoroutine()
    {
        _impacted = true;
        _impactParticles.Play();
        _impulse.GenerateImpulse();

        // _flash.gameObject.SetActive(true);
        _indicatorLight.gameObject.SetActive(false);

        var radius = 11f;
        var toPlayer = PlayerFsm.Singleton.transform.position - _projectile.position;
        if (toPlayer.magnitude < radius && !(PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.Dead) || PlayerFsm.Singleton.Machine.IsInState(PlayerFsm.PlayerFsmState.Dying)) && PlayerFsm.Singleton.GetTimeSinceRespawn() > 2f)
        {
            // var origin = _projectile.position;
            PlayerFsm.Singleton.InvokePlayerDeath();
            // if (!Physics.Raycast(origin, toPlayer, out var hit, Mathf.Min(radius, toPlayer.magnitude),
                    // Fsm.GetEnvironmentalLayermask(),
                    // QueryTriggerInteraction.Ignore)) PlayerFsm.Singleton.InvokePlayerDeath();
        }
        _fallInstance.stop(STOP_MODE.ALLOWFADEOUT);
        
        if (toPlayer.magnitude < 90f) FMODUnity.RuntimeManager.PlayOneShotAttached(FMODUnity.RuntimeManager.PathToEventReference("event:/VolcanoRubble"), _projectile.gameObject);
        // FMODUnity.RuntimeManager.PlayOneShotAttached(FMODUnity.RuntimeManager.PathToEventReference("event:/SentryProjectileImpact"), gameObject);
        // _ambientInstance.stop(STOP_MODE.ALLOWFADEOUT);
        // Util.InvokeSphereEffect(_projectile.position - Vector3.up, Vector3.one * 8f, 1.5f, 0.8f, -1f);
        yield return new WaitForSeconds(0.1f);
        _flash.gameObject.SetActive(false);
        yield return new WaitForSeconds(1.9f);
        Destroy(gameObject);
    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        _fallInstance.stop(STOP_MODE.ALLOWFADEOUT);
    }
}
