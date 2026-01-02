using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    // Variable statique pour vérifier si le jeu est en pause
    public static bool gameIsPaused;

    // Référence au canvas du menu
    private GameObject menuCanvas;

    // Start est appelée avant la première frame
    private void Start()
    {
        // Trouve le GameObject avec le nom "Panel" dans la scène
        menuCanvas = GameObject.Find("Panel");

        // Désactive le canvas du menu au début du jeu
        menuCanvas.SetActive(false);
    }

    // Update est appelée une fois par frame
    private void Update()
    {
        // Vérifie si la touche Escape est enfoncée
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Inverse l'état d'activation du canvas du menu
            menuCanvas.SetActive(!menuCanvas.activeSelf);

            // Inverse l'état du jeu en pause
            gameIsPaused = !gameIsPaused;

            // Appelle la fonction pour mettre en pause ou reprendre le jeu
            PauseGame();
        }
    }

    // Fonction pour mettre en pause ou reprendre le jeu
    void PauseGame()
    {
        // Vérifie si le jeu est en pause
        if (gameIsPaused)
        {
            // Met la vitesse du temps à zéro (pause)
            Time.timeScale = 0f;
        }
        else
        {
            // Remet la vitesse du temps à 1 (reprendre le jeu)
            Time.timeScale = 1;
        }
    }

    // Fonction appelée lors du clic sur le bouton "Resume" du menu
    public void Resume()
    {
        // Désactive le canvas du menu
        menuCanvas.SetActive(false);

        // Marque que le jeu n'est plus en pause
        gameIsPaused = false;

        // Appelle la fonction pour mettre en pause ou reprendre le jeu
        PauseGame();
    }

    // Fonction appelée lors du clic sur le bouton "Quit" du menu
    public void Quit()
    {
        // Quitte l'application
        Application.Quit();
    }

    // Fonction appelée lors du clic sur le bouton "LoadMenu" du menu
    public void LoadMenu()
    {
        // Marque que le jeu n'est plus en pause
        gameIsPaused = false;

        // Appelle la fonction pour mettre en pause ou reprendre le jeu
        PauseGame();

        // Charge la scène du menu
        SceneManager.LoadScene("Menu");
    }
}
