using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TextMeshProUGUI text;
    int score;
    void Start()
    {
        if(instance == null)
        {
            instance = this;
        }
    }    
    public void ChangeScore(int coinValue = 0 , int enemyValue = 0 , int rangedValue = 0, int patrolValue = 0 )
    {
        score += coinValue;
        text.text = "Score: " + score.ToString();
        score += enemyValue;
        text.text = "Score: " + score.ToString();
        score += rangedValue;
        text.text = "Score: " + score.ToString();
        score += patrolValue;
        text.text = "Score: " + score.ToString();
    }

    public void ChangeScore(int Value)
    {
        score += Value;
        text.text = "Score: " + score.ToString();
    }

}
