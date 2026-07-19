using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerManager : MonoBehaviour
{
    public List<GameObject> prefabs;
    public int selectIndex;
    private UIManager uiManager;

    void Start()
    {
        uiManager = GameObject.Find("Canvas")?.GetComponent<UIManager>();
        
        EnsureTowerInfoUI();
        
        for (int i = 0; i < prefabs.Count; i++)
        {
            Tower tower = prefabs[i].GetComponent<Tower>();
            if (tower != null)
            {
                Tower.AdjustTowerStats(tower);
            }
        }
    }
    
    private void EnsureTowerInfoUI()
    {
        if (TowerInfoUI.Instance == null)
        {
            GameObject uiObj = new GameObject("TowerInfoUI");
            uiObj.AddComponent<TowerInfoUI>();
        }
    }
    
    void Update()
    {
        HandleTowerHover();
        
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo, 100, LayerMask.GetMask("TowerBase")))
            {
                if (hitInfo.collider.gameObject.CompareTag("TowerBase"))
                {
                    TowerBase towerBase = hitInfo.collider.gameObject.GetComponent<TowerBase>();
                    if (towerBase != null && towerBase.tower == null)
                    {
                        if (selectIndex < 0 || selectIndex >= prefabs.Count)
                        {
                            Debug.LogWarning("TowerManager: Invalid selectIndex");
                            return;
                        }
                        
                        GameObject towerObj = GameObject.Instantiate(prefabs[selectIndex]);
                        Tower tower = towerObj.GetComponent<Tower>();
                        
                        if (tower != null)
                        {
                            Tower.AdjustTowerStats(tower);
                            
                            if (GameData.coins >= tower.expend)
                            {
                                towerObj.transform.position = towerBase.towerPosition.position;
                                towerObj.transform.eulerAngles = hitInfo.collider.transform.eulerAngles;
                                towerBase.tower = towerObj;
                                GameData.coins -= tower.expend;
                                uiManager?.UpdateBattleData();
                            }
                            else
                            {
                                Destroy(towerObj);
                                uiManager?.CoinTips();
                            }
                        }
                    }
                }
            }
        }
    }
    
    private void HandleTowerHover()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;
        
        if (Physics.Raycast(ray, out hitInfo, 100))
        {
            Tower tower = hitInfo.collider.GetComponentInParent<Tower>();
            if (tower != null)
            {
                TowerInfoUI.Instance.Show(tower);
                Debug.Log($"[TowerManager] Hovering over tower: {tower.towerName}, collider={hitInfo.collider.name}");
                return;
            }
            else
            {
                Debug.Log($"[TowerManager] Hit something but not a tower: {hitInfo.collider.name}, tag={hitInfo.collider.tag}");
            }
        }
        else
        {
            Debug.Log("[TowerManager] Raycast didn't hit anything");
        }
        
        TowerInfoUI.Instance.Hide();
    }
}
