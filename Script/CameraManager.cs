using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    Camera _camera;//���
    public Vector3 startPosition = new Vector3(65.75f, 186.9f, 111.4f);//��ʼ��λ��
    public float speed = 3;//�ٶ�
    bool isGameStart = false;//�Ƿ��ѿ�ʼ��Ϸ

    void Start()
    {
        _camera = transform.GetComponent<Camera>();
        transform.position = startPosition;
        _camera.fieldOfView = 60;
    }

    public void GameStart()
    {
        isGameStart = true;
    }

    public void GameStop()
    {
        isGameStart = false;
    }


    void Update()
    {
        if (!isGameStart)
        {
            return;
        }
        Move();
        ScaleView();
    }

    //摄像机的视野跟随移动
    private void Move()
    {
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");
            if (mouseX != 0 || mouseY != 0)
            {
                Vector3 target = transform.position + new Vector3(mouseX, 0, mouseY) * speed;
                transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * speed);
            }
        }
    }

    //通过鼠标滚轮控制视野缩放
    private void ScaleView()
    {
        float mouseScrollWheel = Input.GetAxis("Mouse ScrollWheel");
        if (mouseScrollWheel != 0)
        {
            _camera.fieldOfView += mouseScrollWheel * speed;
            //限制摄像机视野范围
            if (_camera.fieldOfView <= 38)
            {
                _camera.fieldOfView = 38;
            }
            else if (_camera.fieldOfView >= 95)
            {
                _camera.fieldOfView = 95;
            }
        }
    }

}
