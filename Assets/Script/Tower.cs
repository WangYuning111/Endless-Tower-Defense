using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    public string towerName = "基础炮台";
    public float attack = 20;
    public float attackSpeed = 1;
    public float attackRange = 10;
    public Transform target;
    public float rotateSpeed = 5;
    public float lastShootTime;
    public float recharge = 1;
    public int expend = 100;
    public List<Transform> muzzle;
    public Transform turret;
    public GameObject bullet;
    public int level = 1;
    
    private EnemyManager enemyManager;

    public static void AdjustTowerStats(Tower tower)
    {
        if (tower == null) return;
        
        int exp = tower.expend;
        
        switch (exp)
        {
            case 100:
                tower.towerName = "基础炮塔";
                tower.attack = 20;
                tower.attackSpeed = 1.0f;
                tower.attackRange = 8;
                tower.recharge = 1.0f;
                break;
            case 200:
                tower.towerName = "高速炮塔";
                tower.attack = 120;
                tower.attackSpeed = 2.0f;
                tower.attackRange = 8;
                tower.recharge = 0.5f;
                break;
            case 300:
                tower.towerName = "远射炮塔";
                tower.attack = 350;
                tower.attackSpeed = 1.0f;
                tower.attackRange = 15;
                tower.recharge = 1.0f;
                break;
            case 400:
                tower.towerName = "重击炮塔";
                tower.attack = 300;
                tower.attackSpeed = 1.0f;
                tower.attackRange = 10;
                tower.recharge = 1.0f;
                break;
            case 600:
                tower.towerName = "范围炮塔";
                tower.attack = 280;
                tower.attackSpeed = 1.0f;
                tower.attackRange = 12;
                tower.recharge = 1.0f;
                break;
            case 800:
                tower.towerName = "精英炮塔";
                tower.attack = 800;
                tower.attackSpeed = 1.2f;
                tower.attackRange = 14;
                tower.recharge = 0.83f;
                break;
            default:
                tower.towerName = "超级炮塔";
                tower.attack = 50;
                tower.attackSpeed = 1.5f;
                tower.attackRange = 18;
                tower.recharge = 0.67f;
                break;
        }
    }

    void Start()
    {
        enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
        if (enemyManager == null)
        {
            enemyManager = FindObjectOfType<EnemyManager>();
        }
    }

    void Update()
    {
        if (turret == null)
        {
            return;
        }
        
        GetAttackTarget();
        Rotate();
        Shooting();
    }

    private void GetAttackTarget()
    {
        if (target != null)
        {
            Enemy targetEnemy = target.GetComponent<Enemy>();
            if (targetEnemy == null || !targetEnemy.IsAlive() || targetEnemy.gameObject == null)
            {
                target = null;
            }
            else if (Vector3.Distance(target.position, transform.position) <= attackRange)
            {
                return;
            }
            else
            {
                target = null;
            }
        }
        
        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;
        
        if (enemyManager != null)
        {
            foreach (GameObject enemy in enemyManager.enemys)
            {
                if (enemy == null) continue;
                
                Enemy enemyComp = enemy.GetComponent<Enemy>();
                if (enemyComp == null || !enemyComp.IsAlive()) continue;
                
                float distance = Vector3.Distance(enemy.transform.position, transform.position);
                if (distance <= attackRange && distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = enemy.transform;
                }
            }
        }
        
        target = closestEnemy;
    }

    private void Rotate()
    {
        if (target != null)
        {
            Vector3 direction = target.position - turret.position;
            direction.y = 0;
            
            if (direction.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                Quaternion smoothRotation = Quaternion.Lerp(turret.rotation, targetRotation, Time.deltaTime * rotateSpeed * GameData.gameSpeed);
                turret.rotation = smoothRotation;
            }
        }
    }

    private void Shooting()
    {
        if (target == null) return;
        
        Vector3 directionToTarget = (target.position - turret.position).normalized;
        directionToTarget.y = 0;
        
        Vector3 forward = turret.forward;
        forward.y = 0;
        
        float angle = Vector3.Angle(forward, directionToTarget);
        
        if (angle <= 15)
        {
            if (Time.time - lastShootTime <= recharge / attackSpeed)
            {
                return;
            }
            
            lastShootTime = Time.time;
            
            if (bullet != null)
            {
                foreach (Transform m in muzzle)
                {
                    GameObject bulletObj = Instantiate(bullet);
                    bulletObj.transform.position = m.position;
                    bulletObj.transform.LookAt(target);
                    
                    try
                    {
                        bulletObj.tag = "Bullet";
                    }
                    catch (UnityException)
                    {
                    }
                    
                    Bullet bulletComp = bulletObj.GetComponent<Bullet>();
                    if (bulletComp == null)
                    {
                        bulletComp = bulletObj.AddComponent<Bullet>();
                    }
                    bulletComp.SetDamage(attack);
                    
                    AudioSource audio = bulletObj.AddComponent<AudioSource>();
                    audio.clip = Resources.Load<AudioClip>("audio/attack");
                    audio.Play();
                }
            }
        }
    }
}
