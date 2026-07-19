using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveTween : MonoBehaviour
{
    public float speed = 100;//向上飘的速度
    public float destroyTime = 2;//什么时候销毁

    void Start()
    {
        GameObject.Destroy(this.gameObject, destroyTime);
    }

    void Update()
    {
        this.GetComponent<RectTransform>().anchoredPosition += new Vector2(0, speed * Time.deltaTime);
    }
}
