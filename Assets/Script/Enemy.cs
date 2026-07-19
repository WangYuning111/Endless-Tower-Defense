using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int id;
    public string enemyName;
    public int type;

    public int level = 1;
    public float hp = 100;
    public float maxHP = 100;
    public float attack = 1;
    public float defensive = 10;
    public float moveSpeed = 5;
    public float gold = 50;
    private float InitialMoveSpeed;
    public bool moving = false;
    private Animator animator;
    private Rigidbody _rigidbody;
    private int pointIndex = 0;
    private Transform nextPoint;
    private Transform[] pointLst;

    private UIManager uiManager;
    private EnemyManager enemyManager;
    private EnemyHealthBar healthBar;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody>();
        if (_rigidbody == null)
        {
            _rigidbody = gameObject.AddComponent<Rigidbody>();
            _rigidbody.isKinematic = true;
            Debug.Log("[Enemy] 添加了 Rigidbody");
        }
        
        Collider collider = GetComponent<Collider>();
        if (collider == null)
        {
            CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
            capsuleCollider.radius = 0.5f;
            capsuleCollider.height = 1.8f;
            Debug.Log("[Enemy] 添加了 CapsuleCollider");
        }
        
        healthBar = GetComponent<EnemyHealthBar>();
        if (healthBar == null)
        {
            healthBar = gameObject.AddComponent<EnemyHealthBar>();
            Debug.Log("[Enemy] EnemyHealthBar 组件不存在，已自动添加");
        }
        try
        {
            if (tag != "Enemy")
            {
                tag = "Enemy";
                Debug.Log("[Enemy] 自动设置 tag 为 Enemy");
            }
        }
        catch (UnityException e)
        {
            Debug.Log($"[Enemy] tag 设置失败（可能未在 Tag Manager 中定义）: {e.Message}");
        }
        uiManager = GameObject.Find("Canvas")?.GetComponent<UIManager>();
    }

    public void SetData(Transform[] pointLst, EnemyManager enemyManager)
    {
        this.pointLst = pointLst;
        this.enemyManager = enemyManager;
        
        if (GameData.levelId <= 0)
        {
            level = 1;
            hp = 2000;
            maxHP = hp;
            attack = 20;
            defensive = 20;
            moveSpeed = 3;
            gold = 40;
        }
        else
        {
            level = GameData.levelId;
            hp = 2000 + level * 400;
            maxHP = hp;
            attack = 20 + level * 10;
            defensive = 20 + level * 10;
            moveSpeed = 3 + level * 0.5f;
            gold = 40 + level * 20;
        }
        
        InitialMoveSpeed = moveSpeed;
        moving = true;
        
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHP);
            healthBar.Initialize(maxHP);
        }
        
        Debug.Log($"[Enemy] SetData completed. level={level}, moveSpeed={moveSpeed}, pathLength={pointLst?.Length ?? 0}");
    }

    public void Move()
    {
        if (!moving)
        {
            return;
        }
        
        if (pointLst == null || pointLst.Length == 0)
        {
            Debug.LogError("[Enemy] Move: pointLst is null or empty!");
            return;
        }
        
        if (nextPoint == null)
        {
            pointIndex = 0;
            nextPoint = pointLst[pointIndex];
            Debug.Log($"[Enemy] Move: 初始化路径点，开始移动到点 {pointIndex}");
        }
        
        float distance = Vector3.Distance(transform.position, nextPoint.position);
        
        if (distance >= 0.5f)
        {
            Vector3 direction = (nextPoint.position - transform.position).normalized;
            transform.Translate(direction * moveSpeed * GameData.gameSpeed * Time.deltaTime, Space.World);
            transform.LookAt(nextPoint.position, Vector3.up);
        }
        else
        {
            Debug.Log($"[Enemy] 到达路径点 {pointIndex}，移动到下一个点");
            pointIndex++;
            
            if (pointIndex >= pointLst.Length)
            {
                moving = false;
                
                if (GameData.homeHP > 0)
                {
                    GameData.homeHP -= attack;
                    uiManager?.UpdateBattleData();
                    Debug.Log($"[Enemy] 到达终点，对基地造成 {attack} 点伤害，基地剩余 HP: {GameData.homeHP}");
                }
                
                if (GameData.homeHP <= 0)
                {
                    uiManager?.ShowGameResult(false);
                    enemyManager?.Stop();
                }
                
                bool wasLastEnemy = enemyManager != null && enemyManager.enemys.Count == 1;
                enemyManager?.enemys.Remove(gameObject);
                
                if (wasLastEnemy && GameData.homeHP > 0)
                {
                    Debug.Log($"[Enemy] Move: 到达终点, wasLastEnemy={wasLastEnemy}, homeHP={GameData.homeHP}, 调用 ShowGameResult(true)");
                    uiManager?.ShowGameResult(true);
                }
                else
                {
                    Debug.Log($"[Enemy] Move: 到达终点, wasLastEnemy={wasLastEnemy}, homeHP={GameData.homeHP}, enemys.Count={enemyManager?.enemys.Count ?? 0}");
                }
                
                Destroy(gameObject);
                return;
            }
            
            nextPoint = pointLst[pointIndex];
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Effect"))
        {
            if (InitialMoveSpeed == moveSpeed)
            {
                moveSpeed /= 2;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Effect"))
        {
            moveSpeed = InitialMoveSpeed;
        }
    }

    public float TakeDamage(float damage)
    {
        float actualDamage = Mathf.Max(1, damage - defensive * 0.1f);
        hp -= actualDamage;
        
        if (healthBar != null)
        {
            healthBar.UpdateHealth(hp);
        }
        
        if (hp <= 0)
        {
            Die();
        }
        
        return actualDamage;
    }

    private void Die()
    {
        moving = false;
        
        if (animator != null)
        {
            animator.Play("death_1");
        }
        
        bool wasLastEnemy = enemyManager != null && enemyManager.enemys.Count == 1;
        
        if (enemyManager != null)
        {
            enemyManager.enemys.Remove(gameObject);
        }
        
        GetComponent<Rigidbody>().isKinematic = true;
        GetComponent<Collider>().enabled = false;
        
        GameData.killCount++;
        GameData.coins += gold;
        
        if (uiManager != null)
        {
            uiManager.ShowCoinGain((int)gold);
        }
        
        if (wasLastEnemy && GameData.homeHP > 0)
        {
            Debug.Log($"[Enemy] Die: wasLastEnemy={wasLastEnemy}, homeHP={GameData.homeHP}, 调用 ShowGameResult(true)");
            uiManager?.ShowGameResult(true);
        }
        else
        {
            Debug.Log($"[Enemy] Die: wasLastEnemy={wasLastEnemy}, homeHP={GameData.homeHP}, enemys.Count={enemyManager?.enemys.Count ?? 0}");
        }
        
        CoinManager coinManager = GameObject.Find("CoinManager")?.GetComponent<CoinManager>();
        if (coinManager != null)
        {
            GameObject coinObject = coinManager.Create();
            coinObject.transform.position = transform.position + new Vector3(0, 0.5f, 0);
            coinObject.SetActive(true);
            Destroy(coinObject, 1f);
        }
        
        Destroy(gameObject, 2f);
    }

    void Update()
    {
        Move();
    }

    public void Stop()
    {
        moving = false;
        _rigidbody.Sleep();
        animator?.Play("idle01");
    }

    public float GetHP() => hp;
    public float GetMaxHP() => maxHP;
    public float GetSpeed() => moveSpeed;
    public bool IsAlive() => hp > 0 && moving;
}
