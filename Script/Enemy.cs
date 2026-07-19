using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 1.���˵ĳ�����2.���˵ļ����ײ(�������ӵ�) 3.�����ǲ��ǵ����յ�
public class Enemy : MonoBehaviour
{
    //��ʼ������
    public int id;       //ID
    public string enemyName;//����
    public int type;//����

    public int level = 1;//�ȼ�
    public float hp = 100;//����ֵ
    public float attack = 1;//������
    public float defensive = 10;//������
    public float moveSpeed = 5;//�ƶ��ٶ�
    public float gold = 50;//����������
    private float InitialMoveSpeed;//��ʼ�ٶ�
    private bool moving = false;//�Ƿ��ƶ��� �����ж��Ƿ����Ѱ·��
    private Animator animator;//����������
    private Rigidbody _rigidbody;//����
    private int pointIndex = 0;//·������
    private Transform nextPoint;//��һ��·��
    private Transform[] pointLst;//·�㼯�� ���·��������Ҫȥ�����ڳ����л���������

    private UIManager uiManager;//UI������ ����UI�����ϵ����� 
    private EnemyManager enemyManager;//���˿����� ���Ƶ��˵����״̬

  


    private void Awake()
    {
        animator = this.GetComponent<Animator>();
        _rigidbody = this.GetComponent<Rigidbody>();
        uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();
    }

    public void SetData(Transform[] pointLst, EnemyManager enemyManager)
    {
        if (GameData.levelId <= 0)
        {
            return;
        }
        level = GameData.levelId;
        hp = 100 * level;
        attack = 1 * level;
        defensive = 10 * level;
        moveSpeed = 5 * level;
        gold = 10 * level;
        InitialMoveSpeed = moveSpeed;
        this.pointLst = pointLst;
        this.enemyManager = enemyManager;
        moving = true;
    }



    //Ѱ·�ƶ�
    public void Move()
    {
        //�������Ѱ·״̬�Ͳ�ִ��
        if (!moving)
        {
            return;
        }
        //����Ѱ·��Ϊ ·���б�����ĵ�һ��
        if (nextPoint == null)
        {
            pointIndex = 0;
            nextPoint = pointLst[pointIndex];
        }
        //�жϵ�ǰ����λ�ú�·����λ�ô���1�ף�����Ҫ�õ��˳���·��������ƶ�
        if (Vector3.Distance(this.transform.position, nextPoint.position) >= 1f)
        {
            transform.LookAt(nextPoint.position, Vector3.up);
            //transform.rotation = nextPoint.rotation;//  Quaternion.Lerp(transform.rotation, nextPoint.rotation, Time.deltaTime*5);
            this._rigidbody.velocity = transform.forward * moveSpeed;
        }
        else
        {
            //�����˵���·�������·������Ҫƫ�Ƶ���һ��·����
            pointIndex += 1;
            //��·���㳬��������Ѱ·������ܳ���ʱ�����ʾ���ﵽ���յ��
            if (pointIndex >= pointLst.Length)
            {
                this._rigidbody.velocity = Vector3.zero;
                //Debug.Log($"�ѵ����յ�");
                moving = false;
                if (GameData.homeHP > 0)
                {
                    //ˮ����Ѫ
                    GameData.homeHP -= this.attack * 100;
                    //����UI����
                    uiManager.UpdateBattleData();
                }
                if (GameData.homeHP <= 0)
                {
                    //����Ϸʧ�ܵĽ���
                    uiManager.ShowGameResult(false);
                    //ֹͣ���˵�����
                    enemyManager.Stop();
                }
                //�����˵����յ�󣬵��˾Ϳ�����ʧ������Ϊ�൱�ڵ����Ѿ�����ˮ��
                this.gameObject.SetActive(false);
                return;
            }
            //�����µ���һ��Ѱ·��
            nextPoint = pointLst[pointIndex];
        }
    }
   

    //������ײ��ʱ��
    private void OnCollisionEnter(Collision collision)
    {
        //���������ӵ�ʱ
        if (collision.gameObject.CompareTag("Bullet"))
        {
            //�ж�Ѫ���Ƿ��㹻
            if (hp <= 0)
            {
                return;
            }
            //�۳�Ѫ��
            hp -= 50;
            //�۳�Ѫ�����ж��Ƿ�����
            if (hp <= 0)
            {
                moving = false;//ֹͣѰ·
                animator.Play("death_1");//������������
                if (enemyManager != null)//�������ĵ��˽������б����Ƴ���
                {
                    enemyManager.enemys.Remove(this.gameObject);
                }
                this.GetComponent<Rigidbody>().isKinematic = true;//������ֹͣ�˶�
                this.transform.GetComponent<Collider>().enabled = false;//�ر���ײͼ
                GameData.killCount += 1;//��������
                GameData.coins += this.gold; //���ӽ��
                uiManager.UpdateBattleData();//����UI����

                if (GameData.killCount == GameData.allEnemyCount)//��ɱ�������ڹ���������������Ϸʤ����ʤ���Ľ�������Լ�ȥ���
                {
                    uiManager.ShowGameResult(true);
                }

                var coinManager = GameObject.Find("CoinManager").GetComponent<CoinManager>();
                var coinObject = coinManager.Create();
                coinObject.transform.position = this.transform.position + new Vector3(0, 0.5f, 0);
                coinObject.gameObject.SetActive(true);
                GameObject.Destroy(coinObject.gameObject, 1f);

                GameObject.Destroy(this.gameObject, 2f);//����������2������
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        Move();
    }

    //���봥��������ʵ���Ҳ����һ��������ʽ
    private void OnTriggerEnter(Collider other)
    {
        //��������Ч���򽫵�ǰ�ٶȼ���һ��
        if (other.gameObject.CompareTag("Effect"))
        {
            if (InitialMoveSpeed == moveSpeed)
            {
                moveSpeed /= 2;//����һ��
            }
        }
    }

    //�뿪�˼��ٵ�����
    private void OnTriggerExit(Collider other)
    {
        //���뿪�˴���������ָ�ԭ�����ٶ�
        if (other.gameObject.CompareTag("Effect"))
        {
            moveSpeed = InitialMoveSpeed;//��ԭΪ��ʼ�趨���ٶ�
        }
    }
    //ֹֹͣͣ������ʱ����Ҫ������������ã����Ҳ���idle״̬
    public void Stop()
    {
        moving = false;
        this._rigidbody.Sleep();
        animator.Play("idle01");
    }
   
}
