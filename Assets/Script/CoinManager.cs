using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public GameObject item;

    public GameObject Create()
    {
        var go = GameObject.Instantiate(item);
        return go;
    }
}
