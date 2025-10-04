using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class uimanager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ExitApplication()
    {
        // This will only quit the application when it's built.
        // In the Unity Editor, it will not stop Play Mode.
        Application.Quit();


    }
    public void move_to_game(string name)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(name);

        GameObject.FindObjectOfType<pause_function>().set_current_game_scene_name(name);
    }
}