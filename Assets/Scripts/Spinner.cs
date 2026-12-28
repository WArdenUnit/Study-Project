using System;
using Unity.VisualScripting;
using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] [Range(0, 360)] private float _speed = 90f;
    [SerializeField] private Vector3 _axis = Vector3.up;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(_axis, _speed * Time.deltaTime, 0);
    }
}
