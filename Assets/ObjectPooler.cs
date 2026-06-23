using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance { get; private set; }

    // Lưu trữ các hàng đợi (Queue) object dựa trên tên của Prefab
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        poolDictionary = new Dictionary<string, Queue<GameObject>>();
    }

    // Hàm lấy Object ra từ Pool thay cho Instantiate
    public GameObject SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        string key = prefab.name;

        // Nếu loại đạn/hiệu ứng này chưa có trong Pool thì tạo key mới
        if (!poolDictionary.ContainsKey(key))
        {
            poolDictionary.Add(key, new Queue<GameObject>());
        }

        GameObject objectToSpawn;

        // Nếu trong kho có sẵn object đang rảnh
        if (poolDictionary[key].Count > 0)
        {
            objectToSpawn = poolDictionary[key].Dequeue();
            objectToSpawn.transform.position = position;
            objectToSpawn.transform.rotation = rotation;
            objectToSpawn.SetActive(true);
        }
        else
        {
            // Nếu kho hết object rảnh thì tạo mới (chỉ tốn chi phí lúc này)
            objectToSpawn = Instantiate(prefab, position, rotation);
            objectToSpawn.name = key; // Giữ nguyên tên để lúc trả về đúng key (không bị thêm chữ (Clone))
        }

        return objectToSpawn;
    }

    // Hàm cất Object vào Pool thay cho Destroy
    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false); // Tắt object đi
        if (poolDictionary.ContainsKey(obj.name))
        {
            poolDictionary[obj.name].Enqueue(obj); // Cất vào lại hàng đợi
        }
    }

    // Hàm cất Object vào Pool có thời gian trễ (thay cho Destroy(obj, time))
    public void ReturnToPool(GameObject obj, float delay)
    {
        StartCoroutine(ReturnRoutine(obj, delay));
    }

    private IEnumerator ReturnRoutine(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        ReturnToPool(obj);
    }
}