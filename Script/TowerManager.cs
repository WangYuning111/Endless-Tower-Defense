using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerManager : MonoBehaviour
{
    public List<GameObject> prefabs;//�洢����Ԥ���� MOBA and Tower Defense/Prefabs_Turrets�µ�Tow_Cannon3��Tow_Crystal3��Tow_Gauss3��Tow_Laser3��Tow_Rocket2_3��5��������ΪԤ���壬��Ȼ������Ԥ����Ҳ����ȥ����Ϊ����
    public int selectIndex;//��ǰѡ����������������ѡ��Ҫ����������ʱ������
    private UIManager uiManager;

    void Start()
    {
        uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo, 100, LayerMask.GetMask("TowerBase")))//获取到点击的炮塔底座
            {
                if (hitInfo.collider.gameObject.CompareTag("TowerBase"))//判断是否是已建造的炮塔
                {
                    TowerBase towerBase = hitInfo.collider.gameObject.GetComponent<TowerBase>();
                    if (towerBase != null && towerBase.tower == null) //判断是否已建造炮塔
                    {
                        GameObject towerObj = GameObject.Instantiate(prefabs[selectIndex]);
                        Tower tower = towerObj.GetComponent<Tower>();
                        if (GameData.coins >= tower.expend)//判断是否拥有足够的金币
                        {
                            towerObj.transform.position = towerBase.towerPosition.position;
                            towerObj.transform.eulerAngles = hitInfo.collider.transform.eulerAngles;
                            towerBase.tower = towerObj;
                            GameData.coins -= tower.expend;
                            uiManager.UpdateBattleData();
                        }
                        else
                        {
                            uiManager.CoinTips();
                        }
                    }
                }
            }
        }
    }

}
