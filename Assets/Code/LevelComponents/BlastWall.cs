using System;
using System.Collections;
using Cinemachine;
using Code.Misc;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public class BlastWall : MonoBehaviour
{
    private Interactable _interactable;
    private CinemachineVirtualCamera _virtualCamera;
    private ParticleSystem _particleSystem;
    private CinemachineImpulseSource _impulse;
    private CustomPointLight _blastLight;
    private GameObject _decalObject;
    private Transform _cameraStart;
    private Transform _cameraEnd;
    private float _bombLightTimer;
    private Color _bombLightBaseColor;
    private float _bombLightMod;

    public string persistentEvent = "blast-door-";
    public GameObject rockObject;
    public CustomPointLight _bombLight;


    private void Awake()
    {
        _interactable = GetComponentInChildren<Interactable>();
        _virtualCamera = GetComponentInChildren<CinemachineVirtualCamera>();
        _impulse = GetComponentInChildren<CinemachineImpulseSource>();
        _particleSystem = transform.Find("Particles").GetComponent<ParticleSystem>();
        _blastLight = transform.Find("CPL").GetComponent<CustomPointLight>();
        _blastLight.gameObject.SetActive(false);
        _decalObject = transform.Find("Decal").gameObject;
        _decalObject.gameObject.SetActive(false);
        _cameraStart = transform.Find("CameraStart");
        _cameraEnd = transform.Find("CameraEnd");
        _bombLightTimer = 0f;
        _bombLightMod = 10f;
        _bombLightBaseColor = _bombLight.Color;
        
        if (SaveSystem.GetPersistentEventCompleted(persistentEvent))
        {
            MakeComplete();
        }
    }


    private void OnEnable()
    {
        _interactable.OnInteracted += OnInteracted;
    }
    
    private void OnDisable()
    {
        _interactable.OnInteracted -= OnInteracted;
    }

    private void OnInteracted()
    {
        _interactable.SetEnabled(false);
        SaveSystem.WritePersistentEvent(persistentEvent);
        StartCoroutine(MainCoroutine());
    }
    private void MakeComplete()
    {
        _decalObject.gameObject.SetActive(true);
        _interactable.SetEnabled(false);
        rockObject.SetActive(false);
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _bombLightTimer += Time.deltaTime * _bombLightMod;
        var w = Mathf.InverseLerp(0.45f, 0.55f, Mathf.Sin(_bombLightTimer));
        _bombLight.Color = Color.Lerp(Color.black, _bombLightBaseColor, w);
    }

    IEnumerator MainCoroutine()
    {
        CutsceneManager.Singleton.SetPseudoCutsceneActive();
        _virtualCamera.Priority = 100;

        _virtualCamera.transform.position = _cameraStart.position;
        _virtualCamera.transform.rotation = _cameraStart.rotation;
        
        yield return new WaitForSeconds(0.25f);
        
        
        var t = 0f;
        var d = 1.5f;
        while (t < d)
        {
            var w = Util.SmoothLerp01(Mathf.Pow(t/d, 0.75f));
            _virtualCamera.transform.position = Vector3.Lerp(_cameraStart.position, _cameraEnd.position, w);
            _virtualCamera.transform.rotation = Quaternion.Lerp(_cameraStart.rotation, _cameraEnd.rotation, w);
            if (t > 0.5f) _bombLightMod = 35f;
            t += Time.deltaTime;
            yield return null;
        }

        
        rockObject.transform.DOComplete();
        rockObject.transform.DOShakePosition(0.45f, 0.25f, 40, 90F, false, false);

        yield return new WaitForSeconds(0.45f);

        
        _particleSystem.Play();
        _impulse.GenerateImpulse();
        Util.InvokeSphereEffect(_blastLight.transform.position, Vector3.one * 40f, 1.25f, 1.3f, -17f);
        _blastLight.gameObject.SetActive(true);
        MakeComplete();
        PlayerCinemachineFreeLook.Singleton.OnPlayerCinemachineFreeLookScript(_virtualCamera.transform.forward, 0.75f, 0.5f);
        yield return new WaitForSeconds(0.15f);
        _blastLight.gameObject.SetActive(false);
        yield return new WaitForSeconds(1f);
        _virtualCamera.Priority = -50;
        CutsceneManager.Singleton.ClearPseudoCutsceneActive();
    }
}
