using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{   
    static ScoreKeeper instance;
    int score=0;
        void Awake()
    {
        ManageSingleton();
    }
    

    public int GetScore()
    {
        return score;
    }


    public void ModifyScore(int scoreAdd)
    {
        score+=scoreAdd;
        score=Mathf.Clamp(score,0,int.MaxValue);

    }

    public void ResetScore()
    {
        score=0;
    }


    void ManageSingleton()
    {
        
       // int instanceCount=FindObjectsByType<AudioManager>(FindObjectsSortMode.None).Length;

        if (instance!=null)
        {
            //disabling just in case 
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            //the first AudioManager we see will be instance and all others will be destroyed 
            instance=this; 
            DontDestroyOnLoad(gameObject);
        }

    }
}
