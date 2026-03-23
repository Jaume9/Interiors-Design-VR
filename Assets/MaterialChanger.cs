using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;

public class MaterialChanger : MonoBehaviour
{
    public List<ActiveStateSelector> poses;
    public TMPro.TextMeshPro text;
    public Material[] materials;
    private int currentIndex = 0;
    private Renderer objectRenderer;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        
        foreach (var item in poses)
        {
            item.WhenSelected += () => SetTextToPoseName(item.gameObject.name);
            item.WhenUnselected += () => SetTextToPoseName("");
        }
    }

    void Update()
    {

    }

    void SetTextToPoseName(string newText)
    {
        text.text = newText;

        switch (newText)
        {
            //Change material
            case "surfRight":
            currentIndex = (currentIndex + 1) % materials.Length;
            objectRenderer.material = materials[currentIndex];
                break;
            default:
                break;
        }
    }
}
