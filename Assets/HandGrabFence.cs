using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus;
using OVR;

public class HandGrabFence : MonoBehaviour
{
    bool creating;
    public GameObject polePrefab;
    public GameObject fencePrefab;
    GameObject lastPole;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        getInput();
    }

    void getInput()
    {
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            startFence();
        }
        if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger))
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

    void startFence()
    {
        creating = true;
        Vector3 startPos = OVRInput.GetLocalControllerPosition(OVRInput.Controller.LHand);
        startPos = snapPosition(startPos);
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
        Vector3 current = OVRInput.GetLocalControllerPosition(OVRInput.Controller.LHand);
        current = snapPosition(current);
        current = new Vector3(current.x, current.y + 0f, current.z);
        if (!current.Equals(lastPole.transform.position)) {
            CreateFenceSegment(current);
        }
    }

    void CreateFenceSegment(Vector3 current) {
        GameObject newPole = Instantiate(polePrefab, current, Quaternion.identity);
        Vector3 middle = Vector3.Lerp(newPole.transform.position, lastPole.transform.position, 0.5f);
        GameObject newFence = Instantiate(fencePrefab, middle, Quaternion.identity);
        newFence.transform.LookAt(lastPole.transform);
        lastPole = newPole;
    }

    Vector3 snapPosition(Vector3 original) {
        Vector3 snapped;
        snapped.x = Mathf.Round(original.x * 10) / 10;
        snapped.y = Mathf.Round(original.y * 10) / 10;
        snapped.z = Mathf.Round(original.z * 10) / 10;
        return snapped;
    }
}