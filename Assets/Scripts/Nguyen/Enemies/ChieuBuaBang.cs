using UnityEngine;

public class ChieuBuaBang : MonoBehaviour
{
    public GameObject bangObject; // Kéo GameObject Băng ở Bước 1 vào đây

    // Hàm này sẽ được gọi bởi Animation Event
    public void TriggerBang()
    {
        if (bangObject != null)
        {
            bangObject.SetActive(true);
        }
    }
}
