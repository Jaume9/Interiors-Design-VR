using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TagHolder : MonoBehaviour
{
    [SerializeField]
    private string tag1;

    public string Tag1 => tag1;
}
