using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerBase : MonoBehaviour
{
    public Transform towerPosition;
    public GameObject tower;

    public void Awake()
    {
        towerPosition = transform.Find("pos");
    }
}
