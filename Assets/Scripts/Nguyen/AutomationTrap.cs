using UnityEngine;

public class AutomationTrap : MonoBehaviour
{
    [Header("Cài đặt Bẫy")]
    public float damageAmount = 1f; 
    public float damageTickRate = 0.5f; 

    private bool isDangerous = false;
    private float nextDamageTime = 0f; 

    public void TurnOnDanger()
    {
        isDangerous = true;
    }

    public void TurnOffDanger()
    {
        isDangerous = false;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        
        if (isDangerous && Time.time >= nextDamageTime)
        {
            
            if (other.CompareTag("Player") || other.CompareTag("PlayerFeet"))
            {
                
                Player playerScript = other.GetComponentInParent<Player>();

                if (playerScript != null)
                {
                    playerScript.TakeDamage(damageAmount);

                    
                    nextDamageTime = Time.time + damageTickRate;
                }
            }
        }
    }
}