using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerBase : MonoBehaviour
{
    public Transform towerPosition;//炮塔创建后放在哪个位置
    public GameObject tower;//创建的炮塔

    public void Awake()
    {
        towerPosition = transform.Find("pos");
    }
}
