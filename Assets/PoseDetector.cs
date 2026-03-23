using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;
using UnityEngine.SceneManagement;

public class PoseDetector : MonoBehaviour
{
    public List<ActiveStateSelector> poses;
    public TMPro.TextMeshPro text;
    public GameObject menu;
    public GameObject objectToMove;
    public GameObject room;
    public Vector3 lobbyPosition;
    public Vector3 roomPosition;
    public float moveSpeed = 10f;
    private bool shouldMoveForward = false;

    void Start()
    {
        foreach (var item in poses)
        {
            item.WhenSelected += () => SetTextToPoseName(item.gameObject.name);
            item.WhenUnselected += () => SetTextToPoseName("");
        }
    }
 
    void Update()
    {
        // if (menu.activeSelf)
        // {
        //     UpdateMenuPosition();
        // }

        if (shouldMoveForward)
        {
            //objectToMove.transform.Translate(objectToMove.transform.forward * moveSpeed * Time.deltaTime);
            Vector3 forwardDirection = Camera.main.transform.forward;
            forwardDirection.y = 0f;
            objectToMove.transform.position += forwardDirection.normalized * moveSpeed * Time.deltaTime;
        }
    }

    void SetTextToPoseName(string newText)
    {
        text.text = newText;

        switch (newText)
        {
            //Open and close menu
            case "LRight":
                menu.SetActive(!menu.activeSelf);
                shouldMoveForward = false;
                break;
            //TP to lobby
            case "spiderRight":
                objectToMove.transform.position = lobbyPosition;
                shouldMoveForward = false;
                break;
            //TP to room
            case "okRight":
                objectToMove.transform.position = room.transform.position;
                shouldMoveForward = false;
                break;
            //move forward
            //bunny is 3first fingers up
            case "bunnyRight":
                shouldMoveForward = true;
                break;
            //reset all
            case "porraRight":
                RestartScene();
                objectToMove.transform.position = lobbyPosition;
                shouldMoveForward = false;
                break;
            default:
                shouldMoveForward = false;
                break;
        }
    }

    void RestartScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    void UpdateMenuPosition()
    {
        Camera mainCamera = Camera.main;
        Vector3 forwardDirection = mainCamera.transform.forward;
        menu.transform.position = mainCamera.transform.position + forwardDirection * 2f;
        menu.transform.rotation = Quaternion.LookRotation(forwardDirection);
    }
}