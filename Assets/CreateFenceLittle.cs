using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateFenceLittle : MonoBehaviour
{
    bool creating;
    ShowMousePositionLittle pointer;
    public GameObject polePrefab;
    public GameObject fencePrefab;
    GameObject lastPole;
    // int fenceCount = 0;

    // Start is called before the first frame update
    void Start()
    {
        pointer = GetComponent<ShowMousePositionLittle>();
    }

    // Update is called once per frame
    void Update()
    {
        getInput();
    }

    void getInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startFence();
        }
        if (Input.GetMouseButtonUp(0))
        {
            setFence();
        }
        else
        {
            if (creating)
            {
                updateFence();
            }
        }
    }

//     void getInput()
// {
//     if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger) || OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
//     {
//         startFence();
//     }
//     if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger) || OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
//     {
//         setFence();
//     }
//     else
//     {
//         if (creating)
//         {
//             updateFence();
//         }
//     }
// }

    void startFence()
    {
        creating = true;
        Vector3 startPos = pointer.getWorldPoint();
        startPos = pointer.snapPosition(startPos);
        GameObject startPole = Instantiate(polePrefab, startPos, Quaternion.identity);
        startPole.transform.position = new Vector3(startPos.x, startPos.y + 0f, startPos.z);
        lastPole = startPole;
    }

    void setFence()
    {
        creating = false;
    }

    void updateFence()
    {
        Vector3 current = pointer.getWorldPoint();
        current = pointer.snapPosition(current);
        current = new Vector3(current.x, current.y + 0f, current.z);
        if (!current.Equals(lastPole.transform.position)) {
            CreateFenceSegment(current);
        }
    }

    void CreateFenceSegment(Vector3 current) {
        // fenceCount++;
        GameObject newPole = Instantiate(polePrefab, current, Quaternion.identity);
        // newPole.GetComponent<TextMesh>().text = fenceCount.ToString(); 
        Vector3 middle = Vector3.Lerp(newPole.transform.position, lastPole.transform.position, 0.5f);
        GameObject newFence = Instantiate(fencePrefab, middle, Quaternion.identity);
        newFence.transform.LookAt(lastPole.transform);
        lastPole = newPole;
    }

}


//////////////////////////////////////////////////////////////////////////////////


// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class CreateFenceLittle : MonoBehaviour
// {
//     bool creating;
//     ShowMousePositionLittle pointer;
//     public GameObject polePrefab;
//     public GameObject fencePrefab;
//     GameObject lastPole;
//     private bool isTouchingPaper = false;


//     // Start is called before the first frame update
//     void Start()
//     {
//         pointer = GetComponent<ShowMousePositionLittle>();
//     }

//     // Update is called once per frame
//     void Update()
//     {
//         getInput();
//     }

//     void OnCollisionEnter(Collision collision)
//     {
//         if (collision.gameObject.CompareTag("paper"))
//         {
//             isTouchingPaper = true;
//         }
//     }

//     void OnCollisionExit(Collision collision)
//     {
//         if (collision.gameObject.CompareTag("paper"))
//         {
//             isTouchingPaper = false;
//         }
//     }

//     void getInput()
//     {
//         if (isTouchingPaper = true)
//         {
//             startFence();
//         }
//         if (isTouchingPaper = false)
//         {
//             setFence();
//         }
//         else
//         {
//             if (creating)
//             {
//                 updateFence();
//             }
//         }
//     }

//     void startFence()
//     {
//         creating = true;
//         Vector3 startPos = pointer.getWorldPoint();
//         startPos = pointer.snapPosition(startPos);
//         GameObject startPole = Instantiate(polePrefab, startPos, Quaternion.identity);
//         startPole.transform.position = new Vector3(startPos.x, startPos.y + 0f, startPos.z);
//         lastPole = startPole;
//     }

//     void setFence()
//     {
//         creating = false;
//     }

//     void updateFence()
//     {
//         Vector3 current = pointer.getWorldPoint();
//         current = pointer.snapPosition(current);
//         current = new Vector3(current.x, current.y + 0f, current.z);
//         if (!current.Equals(lastPole.transform.position))
//         {
//             CreateFenceSegment(current);
//         }
//     }

//     void CreateFenceSegment(Vector3 current)
//     {
//         GameObject newPole = Instantiate(polePrefab, current, Quaternion.identity);
//         Vector3 middle = Vector3.Lerp(newPole.transform.position, lastPole.transform.position, 0.5f);
//         GameObject newFence = Instantiate(fencePrefab, middle, Quaternion.identity);
//         newFence.transform.LookAt(lastPole.transform);
//         lastPole = newPole;
//     }

// }
