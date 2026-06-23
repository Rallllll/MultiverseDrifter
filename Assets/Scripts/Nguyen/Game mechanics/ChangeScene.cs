using UnityEngine;
using UnityEngine.SceneManagement;

public class TimelineSceneLoader : MonoBehaviour
{
    public string sceneToLoad;

    // Hàm này sẽ được Signal gọi
    public void ChuyenSceneNgay()
    { 
        SceneManager.LoadScene(sceneToLoad);
    }
}