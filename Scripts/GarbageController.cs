using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GarbageController : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collison)
    {
        Destroy(collison.gameObject);
    }
}