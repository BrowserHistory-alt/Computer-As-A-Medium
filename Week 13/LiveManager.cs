using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LiveManager : MonoBehaviour
{
    // Start is called before the first frame update
    public int lives = 1;
    public TMP_Text livesText;
    // Start is called before the first frame update
    void Start()
    {
        UpdateLives();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void UpdateLives()
    {
        livesText.text = "Lives: " + lives;
    }
    public void AddLives(int ammount)
    {
        lives = Mathf.Min(lives + ammount, 3);
        UpdateLives();
    }
}
