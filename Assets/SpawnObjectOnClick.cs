using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpawnObjectOnClick : MonoBehaviour
{
    public GameObject prefab;
    public float spawnDistance = 2f;
    private GameObject spawnedObject;

    public void TogglePrefab(bool isOn)
    {
        if (isOn)
        {
            Vector3 spawnPosition = Camera.main.transform.position + Camera.main.transform.forward * spawnDistance;
            spawnPosition.y = 0f;
            spawnedObject = Instantiate(prefab, spawnPosition, Quaternion.identity);
        }
    }
}