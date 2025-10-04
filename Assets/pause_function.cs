using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pause_function : MonoBehaviour
{
    public string current_game_scene_name = "";
    public GameObject root;
    public GameObject all_menu;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(root);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && SceneManager.GetActiveScene().buildIndex != 0){
            all_menu.SetActive(true);
            Time.timeScale = 0f; // Pause the game by setting time scale to 0
        }
    }
    public void set_current_game_scene_name(string name)
    {
        current_game_scene_name = name;
    }
    public void move_to_menu()

    {
        SceneManager.LoadScene("Menu"); // Loads the scene named "MyNewScene"
        Time.timeScale = 1f; // Resume the game by setting time scale back to normal
        all_menu.SetActive(false);

        Destroy(root);
    }
    public void ResumeGame()
    {
        Time.timeScale = 1f; // Resume the game by setting time scale back to normal
                             // Optionally, you can also hide the pause menu UI here
        
        all_menu.SetActive(false);
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(current_game_scene_name); // Loads the scene named "MyNewScene"
        // Time.timeScale = 1f; // Resume the game by setting time scale back to normal
        all_menu.SetActive(false);
    }
}
