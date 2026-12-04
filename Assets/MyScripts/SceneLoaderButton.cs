using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderButton : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private GameObject objectToDisableOnLoad;

    public void LoadTargetScene()
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            return;
        }

        if (objectToDisableOnLoad != null)
        {
            objectToDisableOnLoad.SetActive(false);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}