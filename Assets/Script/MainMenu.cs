using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Keluar()
    {
        Application.Quit();
        Debug.Log("Game Close");
    }

    public void Mulai ()
    {
        SceneManager.LoadScene("Mulai");
    }

    public void Kuis()
    {
        SceneManager.LoadScene("Kuis");
    }

    public void Kembali()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void Panduan()
    {
        SceneManager.LoadScene("Panduan");
    }
    public void Tentang()
    {
        SceneManager.LoadScene("Tentang");
    }
}

