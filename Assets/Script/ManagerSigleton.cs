using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class  ManagerSigleton : MonoBehaviour
{

    public static ManagerSigleton Instance;
    public int scene = 0;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (Instance != null && Instance != this)
            Instance = this;


    }

   

    [ContextMenu("LoadScene")]

    public void LoadScene()
    {
        SceneManager.LoadScene(scene);
    }
}


