using UnityEngine;

public class Slow : MonoBehaviour
{
    public float speedInArea = 6.0f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerFeet"))
        {
            Player player = other.GetComponentInParent<Player>();
            if (player != null)
            {
                player.moveSpeed = speedInArea;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("PlayerFeet"))
        {
            Player player = other.GetComponentInParent<Player>();
            if (player != null)
            {
                player.moveSpeed = 10f;
            }
        }
    }
}


