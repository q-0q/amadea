using System;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class VolcanoProjectileZone : MonoBehaviour
{
    private GameObject _prefab;
    public float playerRadius = 60f;
    public float spawnDensity = 1.5f;

    public float width = 200f;
    public float height = 200f;
    
    private float _timeSinceSpawn;
    private const float SpawnHeight = 300f;

    private void Awake()
    {
        _prefab = Resources.Load("Prefab/VolcanoProjectile") as GameObject;
        _timeSinceSpawn = spawnDensity + 1f;
    }

    private void OnEnable()
    {
    }
    
    private void OnDisable()
    {
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var baseY = PlayerFsm.Singleton.transform.position.y;
        var spawnCooldown = spawnDensity / (width * height);
        _timeSinceSpawn += Time.deltaTime;
        
        if (_timeSinceSpawn > spawnCooldown)
        {
            _timeSinceSpawn = 0f;
            
            var attemptedSpawnPosition = new Vector3(Random.Range(-width * 0.5f, width * 0.5f) + transform.position.x, baseY,
                Random.Range(-height * 0.5f, height * 0.5f) + transform.position.z);

            var d = Vector3.Distance(attemptedSpawnPosition, PlayerFsm.Singleton.transform.position);
            if (d > playerRadius) return;
            
            
            var pos = attemptedSpawnPosition + (Vector3.up * SpawnHeight);

            var playerMomentumOffset =
                Vector3.ProjectOnPlane(
                    PlayerFsm.Singleton.transform.forward *
                    Mathf.Lerp(0, 75f, PlayerFsm.Singleton.ComputeMomentumWeight()), Vector3.up);

            Instantiate(_prefab, pos, Quaternion.identity);
        }


    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        
        Gizmos.DrawWireCube(transform.position, new Vector3(width, 1f, height));
    }
}
