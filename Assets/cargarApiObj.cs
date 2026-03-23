using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;

public class cargarApiObj : MonoBehaviour
{
    public TMP_Text nombreObjetoText;
    public TMP_Text categoriaText;
    public TMP_Text precioText;
    public int variableInicio = 1;

    public List<Toggle> toggles;

    void Start()
    {
        if (variableInicio == 1)
        {
            foreach (Toggle toggle in toggles)
            {
                toggle.onValueChanged.AddListener((isSelected) =>
                {
                    if (isSelected)
                    {
                        ObtenerTagYGetData(toggle.tag);
                    }
                });
            }
        }
    }

    void ObtenerTagYGetData(string tag)
    {
        StartCoroutine(GetObjectData(tag));
    }

    IEnumerator GetObjectData(string tag)
    {
        string url = "http://localhost:3000/v1/objecte/" + tag;
        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = www.downloadHandler.text;
                ObjectData[] objectData = JsonHelper.FromJson<ObjectData>(json);

                if (objectData.Length > 0)
                {
                    nombreObjetoText.text = objectData[0].Nom_objecte;
                    categoriaText.text = objectData[0].Categoria;
                    precioText.text = objectData[0].Preu;
                }
            }
            else
            {
                Debug.Log("Error: " + www.error);
            }
        }
    }

    [System.Serializable]
    public class ObjectData
    {
        public string id;
        public string Nom_objecte;
        public string Categoria;
        public string Preu;
    }
}
