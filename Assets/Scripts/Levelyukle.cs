using UnityEngine;
using UnityEngine.SceneManagement;

public class Levelyukle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!PlayerPrefs.HasKey("Elmas"))
        {
            PlayerPrefs.SetInt("Elmas", 0);
            PlayerPrefs.SetInt("Level", 1);

        }

        SceneManager.LoadScene(PlayerPrefs.GetInt("Level"));
    }

    
}
