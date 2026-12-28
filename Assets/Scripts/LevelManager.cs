using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    
    ScoreKeeper scoreKeeper;
    void Awake()
    {
        scoreKeeper=FindFirstObjectByType<ScoreKeeper>();
    }
    public void LoadGame()
    {
        //loading with the scene name
        SceneManager.LoadScene("GameScene");
        scoreKeeper.ResetScore();
    }
    public void QuitGame()
    {
        
        Application.Quit();
    }
    public void LoadGameOver()
    {
       StartCoroutine(WaitAndLoad("GameOver",2));
    }


        public void LoadMainMenu()
    {
        //loading with the scene name
        SceneManager.LoadScene("MainMenu");
    }

    IEnumerator WaitAndLoad(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }
    

  
}
