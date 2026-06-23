using UnityEngine;

public class Viet_DoubleDashItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Kiểm tra xem Player đã có "con chip" Double Dash chưa
            Viet_DoubleDashSkill existingSkill = collision.GetComponent<Viet_DoubleDashSkill>();

            if (existingSkill == null)
            {
                // Bơm trực tiếp Script kỹ năng vào người Player
                collision.gameObject.AddComponent<Viet_DoubleDashSkill>();
                Debug.Log("Đã nhặt Item! Bơm thành công Kỹ năng Double Dash vào Player.");
            }

            // Xóa cục item trên bản đồ
            Destroy(gameObject);
        }
    }
}