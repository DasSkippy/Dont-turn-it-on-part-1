using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject optionsMenu;
    public GameObject credits;

    private GameObject currentMenu;

    public void Play()
    {
        SceneManager.LoadScene("Prison");
    }

    public void Options()
    {
        mainMenu.SetActive(false);
        optionsMenu.SetActive(true);
        currentMenu = optionsMenu;
    }

    public void Credits()
    {
        mainMenu.SetActive(false);
        credits.SetActive(true);
        currentMenu = credits;
    }

    public void Back()
    {
        currentMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
