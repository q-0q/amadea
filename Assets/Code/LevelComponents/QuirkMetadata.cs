using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class QuirkMetadata : MonoBehaviour
{

    private GameObject _editRenderersObject;
    private Collider _depenetrator;


    private void Awake()
    {
        _editRenderersObject = transform.Find("EditRenderers").gameObject;
        _editRenderersObject.SetActive(false);
        _depenetrator = transform.Find("Depenetrator").GetComponent<Collider>();
    }

    

    public void StartEdit()
    {
        _editRenderersObject.SetActive(true);
    }

    public void EndEdit()
    {
        _editRenderersObject.SetActive(false);
        transform.parent.DOComplete();
        transform.parent.DOPunchPosition(Vector3.up * 0.6f, 0.5f, 9, 0f);
    }

    public void FixAlignment( Collider collider)
    {
        
        if (Physics.ComputePenetration(_depenetrator, _depenetrator.transform.position,
                _depenetrator.transform.rotation, collider,
                collider.transform.position, collider.transform.rotation, out Vector3 direction,
                out float distance))
        {
            direction = new Vector3(direction.x, 0f, direction.z);
            transform.parent.position += direction * distance;
        }
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
