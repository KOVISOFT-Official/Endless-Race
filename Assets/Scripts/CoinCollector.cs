using UnityEngine;
using TMPro;

public class CoinCollector : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    public int score;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Coin"))
        {

        score = score + 10;
        Destroy(other.gameObject);
        UpdateScore();
        
        }
    }


    void UpdateScore()
    {
        scoreText.text = score.ToString();
    }
}
