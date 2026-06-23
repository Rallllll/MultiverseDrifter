using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            if (player.currentHp < player.maxHp)
            {
                player.Heal(20);
                Destroy(gameObject);
            }
            else
            {
                player.Heal(0);
                Debug.Log("full");
            }
        }
    }
}
