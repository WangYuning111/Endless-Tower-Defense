using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20;
    public float damage = 20;
    public float lifetime = 2;

    void Start()
    {
        Debug.Log($"[Bullet] 创建子弹: name={gameObject.name}, damage={damage}, speed={speed}, position={transform.position}, forward={transform.forward}");
        
        Destroy(gameObject, lifetime);
        
        Collider collider = GetComponent<Collider>();
        if (collider == null)
        {
            SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
            sphereCollider.radius = 1.0f;
            sphereCollider.isTrigger = true;
            Debug.Log("[Bullet] 添加了 SphereCollider");
        }
        else
        {
            collider.isTrigger = true;
            Debug.Log($"[Bullet] 使用现有 Collider: {collider.GetType().Name}");
        }
        
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            Debug.Log("[Bullet] 添加了 Rigidbody");
        }
        rb.isKinematic = false;
        rb.useGravity = false;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void Update()
    {
        float effectiveSpeed = GameData.gameSpeed > 0 ? GameData.gameSpeed : 1f;
        transform.Translate(Vector3.forward * speed * Time.deltaTime * effectiveSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[Bullet] OnTriggerEnter 被调用，碰撞对象: {other.gameObject.name}");
        
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            float actualDamage = enemy.TakeDamage(damage);
            Debug.Log($"[Bullet] 击中敌人，伤害: {damage}, 实际伤害: {actualDamage}");
            Destroy(gameObject);
            return;
        }
        
        if (other.GetComponent<Terrain>() != null || other.GetComponent<MeshCollider>() != null)
        {
            Destroy(gameObject);
        }
    }

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }

    public float GetDamage() => damage;
}
