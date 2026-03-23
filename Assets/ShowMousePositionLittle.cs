using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowMousePositionLittle : MonoBehaviour
{
    public GameObject mousePointer2;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        mousePointer2.transform.position = snapPosition(getWorldPoint());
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
        snapped.x = Mathf.Round(original.x * 10) / 10;
        snapped.y = Mathf.Round(original.y * 10) / 10;
        snapped.z = Mathf.Round(original.z * 10) / 10;
        return snapped;
    }
}


//////////////////////////////////////////////////////////////////////////////////


// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using OVR;

// public class ShowMousePositionLittle : MonoBehaviour
// {
//     public GameObject mousePointer2;

//     void Start()
//     {

//     }

//     void Update()
//     {
//         mousePointer2.transform.position = snapPosition(getWorldPoint());
//     }

//     public Vector3 getWorldPoint()
//     {
//         Camera cam = GetComponent<Camera>();
//         Ray ray = cam.ScreenPointToRay(Input.mousePosition);
//         RaycastHit hit;
//         if (Physics.Raycast(ray, out hit))
//         {
//             return hit.point;
//         }
//         return Vector3.zero;
//     }

//     // public Vector3 getWorldPoint()
//     // {
//     //     Vector3 position;
//     //     position = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
//     //     return position;
//     // }

//     // public Vector3 getWorldPoint()
//     // {
//     //     Vector3 controllerPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
//     //     Quaternion controllerRotation = OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch);
//     //     return controllerPosition + controllerRotation * Vector3.forward;
//     // }

//     // public Vector3 getWorldPoint()
//     // {
//     //     lastPosition = OVRInput.GetLocalControllerPosition(handController);
//     //     lastRotation = OVRInput.GetLocalControllerRotation(handController);

//     //     handPointer.transform.position = snapPosition(lastPosition);
//     //     handPointer.transform.rotation = lastRotation;
//     // }

//     public Vector3 snapPosition(Vector3 original)
//     {
//         Vector3 snapped;
//         snapped.x = Mathf.Round(original.x * 10) / 10;
//         snapped.y = Mathf.Round(original.y * 10) / 10;
//         snapped.z = Mathf.Round(original.z * 10) / 10;
//         return snapped;
//     }
// }
