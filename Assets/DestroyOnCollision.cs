using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOnCollision : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
{
    TagHolder tagHolder = other.GetComponent<TagHolder>();
    if (tagHolder != null && tagHolder.Tag1 == "AZ")
    {
        Destroy(other.gameObject);
        Debug.Log("Object collided with the trash");
    }
}


    // private void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag("AZ"))
    //     {
    //         Destroy(other.gameObject);
    //         Debug.Log("Objeto ha colisionat amb la basura");
    //     }
    // }

    // private void OnTriggerExit(Collider other)
    // {
    //     if (other.CompareTag("AZ"))
    //     {
    //         Debug.Log("ObjetoA ha parat de colisionar amb la basura");
    //     }
    // }

    // void OnCollisionEnter(Collision collision) {
    //     if (collision.gameObject.CompareTag("AZ")) {
    //         Destroy(collision.gameObject);
    //     }
    // }
}
