using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 25f;
    [SerializeField] private float timeDestroy = 0.5f;
    [SerializeField] private float damage = 10f;
    [SerializeField] GameObject bloodPrefabs;

    // Thay Start bằng OnEnable vì object sẽ được bật/tắt liên tục
    void OnEnable()
    {
        // Tự động cất vào Pool sau timeDestroy
        ObjectPooler.Instance.ReturnToPool(gameObject, timeDestroy);
    }

    void Update()
    {
        MoveBullet();
    }

    void MoveBullet()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                SpawnBlood();
            }

            CanChien cc = collision.GetComponent<CanChien>();
            if (cc != null)
            {
                cc.TakeDamage(damage);
                SpawnBlood();
            }

            TamXa tx = collision.GetComponent<TamXa>();
            if (tx != null)
            {
                tx.TakeDamage(damage);
                SpawnBlood();
            }
            ObjectPooler.Instance.ReturnToPool(gameObject);
        }
        else if (collision.CompareTag("Surround") || collision.CompareTag("Destruct") || collision.CompareTag("Wall"))
        {
            ObjectPooler.Instance.ReturnToPool(gameObject);
        }
        else if (collision.CompareTag("SkeletonBoss"))
        {
            Boss boss = collision.GetComponent<Boss>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
                SpawnBlood();
            }
            ObjectPooler.Instance.ReturnToPool(gameObject);
        }
        else if (collision.CompareTag("Boss"))
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage);
                SpawnBlood();
            }
            ObjectPooler.Instance.ReturnToPool(gameObject);
        }
    }

    // Hàm hỗ trợ để code gọn hơn và dùng Pool cho hiệu ứng máu
    private void SpawnBlood()
    {
        GameObject blood = ObjectPooler.Instance.SpawnFromPool(bloodPrefabs, transform.position, Quaternion.identity);
        ObjectPooler.Instance.ReturnToPool(blood, 1f); // Cất hiệu ứng máu sau 1 giây
    }
}