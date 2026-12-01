using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LayerSurfaceTransform : MonoBehaviour
{

    public LayerMask mask;

    public float verticalLerpSpeed = 1f;

    private List<CustomPointLight> _lights;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _lights = GetComponentsInChildren<CustomPointLight>().ToList();
    }

    // Update is called once per frame
    void Update()
    {


        var rayDirection = PlayerFsm.Singleton.GetDownVector();
        var rayOrigin = PlayerFsm.Singleton.transform.position + (rayDirection * -5f);
        var maxDistance = 100f;

        if (Physics.Raycast(rayOrigin, rayDirection, out var hit, maxDistance, mask,
                QueryTriggerInteraction.Collide))
        {
            foreach (var light in _lights)
            {
                light.gameObject.SetActive(true);
            }
            
            var customUp = -rayDirection;
            float currentHeight = Vector3.Dot(transform.position, customUp);
            float targetHeight = Vector3.Dot(hit.point, customUp);
            float newHeight = Mathf.Lerp(currentHeight, targetHeight, Time.deltaTime * verticalLerpSpeed);
            Vector3 positionOnPlane = Vector3.ProjectOnPlane(hit.point, customUp);
            transform.position = positionOnPlane + (customUp * newHeight);
        }

        else
        {
            foreach (var light in _lights)
            {
                light.gameObject.SetActive(false);
            }
        }
    }
}
