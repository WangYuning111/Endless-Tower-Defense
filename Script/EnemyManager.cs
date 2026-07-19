using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public List<GameObject> prefab = new List<GameObject>();//�洢����Ԥ���壬��������Ե��˽���ʵ����
    public Transform[] path;//·���� ��Ҫ��hierarchy�����ȥ�����
    public List<GameObject> enemys = new List<GameObject>();//�洢��ǰ���ŵĵ���
    private bool isStop = false;//�Ƿ�ֹͣ���ɹ����bool��־λ

    private UIManager uiManager;//UI������
    // Start is called before the first frame update
    void Start()
    {
        uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();
        for (int i = 0; i < prefab.Count; i++)
        {
            var config = prefab[i].GetComponent<Enemy>();
            config.id = i;
        }
        StartCoroutine(Create());
    }

    //��������
    public IEnumerator Create()
    {
        while (!isStop)
        {
            if (GameData.enemyCount > 0)
            {
                GameData.enemyCount -= 1;
                uiManager.UpdateBattleData();//数据刷新
                int index = UnityEngine.Random.Range(0, prefab.Count - 1);
                GameObject enemy = GameObject.Instantiate(prefab[index].gameObject);//生成人
                Enemy enemyConfig = enemy.GetComponent<Enemy>();//获收到人的信息
                enemy.transform.position = path[0].position;//将敌人设置到寻路的起点
                enemy.transform.eulerAngles = path[0].eulerAngles;//设置角/度
                enemyConfig.SetData(path, this);//设置敌人信息
                enemys.Add(enemy);//添加到列/表
            }
            if (GameData.enemyCount <= 0)
            {
                break;
            }
            yield return new WaitForSeconds(1);//1秒生成一个人
        }
    }

    public void Stop()
    {
        isStop = true;//ֹͣ���ɵ��ˣ���������bool״̬
        //�������еĵ��ˣ����õ���ֹͣ�ƶ�
        for (int i = 0; i < enemys.Count; i++)
        {
            var config = enemys[i].GetComponent<Enemy>();
            config.Stop();
        }
        //�����еĵ��˴�list���Ƴ����������������������Ҳ������ˣ���ֹͣ����
        enemys.Clear();
    }
}
