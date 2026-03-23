using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveObject : MonoBehaviour
{
    public Transform object1;
    public Transform object2;

    private Vector3 initialObject1Position;
    private Vector3 initialObject2Position;

    private void Start()
    {
        initialObject1Position = object1.position;
        initialObject2Position = object2.position;
    }

    private void Update()
    {
        float distanceMoved = Vector3.Distance(initialObject1Position, object1.position);

        Vector3 newObject2Position = initialObject2Position + (object1.position - initialObject1Position) * 25f;

        object2.position = newObject2Position;
    }
}
