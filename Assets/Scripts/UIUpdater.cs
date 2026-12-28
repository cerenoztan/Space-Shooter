using UnityEngine;
using UnityEngine.UI; // Slider
using TMPro;         // TextMeshProUGUI
public class UIUpdater : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] Slider slider;
    [SerializeField] Health playerHealth;
    [Header("Score")]
    [SerializeField] TextMeshProUGUI scoreText ;

    ScoreKeeper scoreKeeper;


    void Start()
    {
        scoreKeeper=FindFirstObjectByType<ScoreKeeper>();
        slider.maxValue=playerHealth.GetHealth();
    }

    void Update()
    {
        scoreText.text=scoreKeeper.GetScore().ToString();
       
        slider.value=playerHealth.GetHealth();
    }


}
