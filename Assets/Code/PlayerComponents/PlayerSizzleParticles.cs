using System;
using FMOD.Studio;
using UnityEngine;

public class PlayerSizzleParticles : MonoBehaviour
{
    private ParticleSystem _contactParticles;
    private ParticleSystem _burnParticles;

    private bool _burnThisFrame;
    private bool _contactThisFrame;

    private EventInstance _contactEventInstance;
    private EventInstance _burnEventInstance;

    private void Awake()
    {
        _contactParticles = transform.Find("ContactParticles").GetComponent<ParticleSystem>();
        _burnParticles = transform.Find("BurnParticles").GetComponent<ParticleSystem>();
        _contactEventInstance = FMODUnity.RuntimeManager.CreateInstance("event:/SizzleContact");
        _burnEventInstance = FMODUnity.RuntimeManager.CreateInstance("event:/SizzleBurn");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LateUpdate()
    {
        if (_contactThisFrame)
        {
            if (!_contactParticles.isEmitting)
            {
                _contactParticles.Play();
                FMODUnity.RuntimeManager.AttachInstanceToGameObject(_contactEventInstance, gameObject);
                _contactEventInstance.start();
            };
        }
        else
        {
            _contactParticles.Stop();
            _contactEventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
        
        
        if (_burnThisFrame)
        {
            if (!_burnParticles.isEmitting)
            {
                _burnParticles.Play();
                FMODUnity.RuntimeManager.AttachInstanceToGameObject(_burnEventInstance, gameObject);
                _burnEventInstance.start();
            };
        }
        else
        {
            _burnParticles.Stop();
            _burnEventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
        
        _contactThisFrame = false;
        _burnThisFrame = false;
    }

    private void OnEnable()
    {
        PlayerSizzleCollider.OnBurn += OnBurn;
        PlayerSizzleCollider.OnContact += OnContact;
    }

    private void OnContact()
    {
        _contactThisFrame = true;
    }

    private void OnBurn()
    {
        _burnThisFrame = true;
    }
    
    private void OnDisable()
    {
        PlayerSizzleCollider.OnBurn -= OnBurn;
        PlayerSizzleCollider.OnContact -= OnContact;
    }
}
