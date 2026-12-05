using System;
using UnityEngine;

public class DuneController : MonoBehaviour
{

    public float XScale = 0.1f;
    public float YScale = 0.1f;
    
    public float XSpeed = 1.0f;
    public float YSpeed = 1.0f;

    public float Height = 10f;

    private Renderer _renderer;

    public static DuneController Singleton;

    private Transform _trail;

    private void Awake()
    {
        Singleton = this;
        _renderer = GetComponentInChildren<Renderer>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        
    }

    // Update is called once per frame
    void Update()
    {
        var playerPos = PlayerFsm.Singleton.transform.position;
        transform.position = new Vector3(playerPos.x, 0, playerPos.z);
        
        _renderer.material.SetFloat("_XScale", XScale);
        _renderer.material.SetFloat("_YScale", YScale);
        _renderer.material.SetFloat("_XSpeed", XSpeed);
        _renderer.material.SetFloat("_YSpeed", YSpeed);
        _renderer.material.SetFloat("_Height", Height);
    }
    
    
    private float GetHeight(Vector2 worldPos, float time)
    {
        Vector2 scaledPos = new Vector2(worldPos.x * XScale, worldPos.y * YScale);
        float baseHeight = Mathf.Sin(scaledPos.x + time * XSpeed) * Mathf.Cos(scaledPos.y + time * YSpeed);
        float detailNoise = Mathf.PerlinNoise(scaledPos.x * 3f, scaledPos.y * 3f) * 5f;
        return (baseHeight * Height);
    }
    
    public void Sample(Vector2 worldPos, out float height,
        out Vector3 normal)

    {
        var time = Time.time;
        float h0 = GetHeight(worldPos, time);
        
        float eps = 0.01f;
        float hx = GetHeight(worldPos + new Vector2(eps, 0f), time);
        float hz = GetHeight(worldPos + new Vector2(0f, eps), time);
        
        Vector3 tanX = new Vector3(eps, hx - h0, 0f);
        Vector3 tanZ = new Vector3(0f, hz - h0, eps);
        
        height = h0;
        normal = Vector3.Cross(tanZ, tanX).normalized;
    }
}
