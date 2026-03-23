using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingMenu : MonoBehaviour
{
    public GameObject menu;
    public float distanceFromCamera = 2f;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        Vector3 forwardDirection = mainCamera.transform.forward;
        menu.transform.position = mainCamera.transform.position + forwardDirection * distanceFromCamera;
        menu.transform.rotation = Quaternion.LookRotation(forwardDirection);
    }
}
