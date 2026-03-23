using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OculusSampleFramework;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using OVR;


public class ShowMousePosition : MonoBehaviour
{
    public GameObject mousePointer;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        mousePointer.transform.position = snapPosition(getWorldPoint());
    }

    public Vector3 getWorldPoint(){
        Camera cam = GetComponent<Camera>();
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit)){
            return hit.point;
        }
        return Vector3.zero;
    }

    public Vector3 snapPosition(Vector3 original) {
        Vector3 snapped;
        snapped.x = Mathf.Round(original.x + 0.05f);
        snapped.y = Mathf.Round(original.y + 0.05f);
        snapped.z = Mathf.Round(original.z + 0.05f);
        return snapped;
    }
}