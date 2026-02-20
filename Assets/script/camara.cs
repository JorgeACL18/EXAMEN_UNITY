using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject bola;
    private Vector3 offset;
    
    void Start()
    {
        offset = transform.position - bola.transform.position;
    }
    
    void LateUpdate()
    {
        transform.position = bola.transform.position + offset;
    }
}

