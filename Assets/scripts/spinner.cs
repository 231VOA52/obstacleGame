using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] Vector3 rotateSpeed;

    void Start()
    {
    }

    void Update()
    {
        transform.Rotate(rotateSpeed * Time.deltaTime);
    }
}
