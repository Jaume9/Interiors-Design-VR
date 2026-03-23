using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class JsonHelper
{
    // convertir una cadena JSON en un array d'objectes
    public static T[] FromJson<T>(string json)
    {
        // Deserialitzar la cadena JSON en un objecte Wrapper<T>
        Wrapper<T> wrapper = UnityEngine.JsonUtility.FromJson<Wrapper<T>>(json);
        return wrapper.items; // Retornar l'array d'objectes contingut en el wrapper
    }

    // array d'objectes
    [System.Serializable]
    private class Wrapper<T>
    {
        public T[] items;
    }
}
