using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class life : MonoBehaviour
{
    public int health = 3;
    public GameObject loseUI;
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;

    public int score;
    public Text ScoreUI;
    public Text Final_score;
    public GameObject score_canvas;
    // Start is called before the first frame update
    void Start()
    {
        ScoreUI.text = "Score : " + score;
        loseUI.SetActive(false);
        score_canvas.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (health == 2)
        {
            Destroy(heart1);
        }
        if (health == 1)
        {
            Destroy(heart2);
        }
        if (health == 0)
        {
            Destroy(heart3);
            loseUI.SetActive(true);
            Final_score.text = "" + score;
            score_canvas.SetActive(false);
        }

        ScoreUI.text = "Score : " + score;
    }

    
}
