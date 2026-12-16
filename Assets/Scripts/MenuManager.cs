using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    void Start()
    {
        
    }

    public void StartGame()
    {
        Debug.Log("Przejœcie do sceny gry");
        SceneManager.LoadScene("ScenaGra");
    }

    public void CloseGame()
    {
        Debug.Log("Wyjœcie z gry");
        Application.Quit();
    }
}
