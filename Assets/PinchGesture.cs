using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using OculusSampleFramework;
using OVR;

public class PinchGesture : MonoBehaviour
{
   public UnityEvent onPinch;
    public UnityEvent onRelease;
    private bool isPinched = false;
    private OVRGrabbable grabbable;

    private void Start()
    {
        grabbable = GetComponent<OVRGrabbable>();
        if (grabbable != null)
        {
            //grabbable.GrabBegin += OnGrabBegin;
            //grabbable.GrabEnd += OnGrabEnd;
        }
    }

    private void OnGrabBegin(string hand)
    {
        isPinched = false;
        onPinch.Invoke();
    }

    private void OnGrabEnd(string hand)
    {
        isPinched = false;
        onRelease.Invoke();
    }

    private void Update()
    {
        if (isPinched)
        {
            // Agrega cualquier otro comportamiento que desees que ocurra cuando se pellizque el objeto.
            // Por ejemplo, puedes desactivar el objeto desactivando su game object.
            gameObject.SetActive(false);
        }
    }
}
