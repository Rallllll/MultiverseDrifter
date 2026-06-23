using UnityEngine;

public class PortalDebris : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Đã nhặt được Mảnh vỡ!");
            Destroy(gameObject);
        }
    }
}