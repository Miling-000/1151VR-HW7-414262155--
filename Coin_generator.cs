
using System.Collections;
using UnityEngine;
using TMPro;

public class coinGenerator : MonoBehaviour
{
    public GameObject[] coinPrefabs;

    // 每種硬幣對應的分數
    public int[] coinScores = { 1000, 100, 10 };
    


    // UI
    public TMP_Text timeText;
    public TMP_Text scoreText;

    // 時間與分數
    public float timeLimit = 60f;
    float timeLeft;
    int score = 0;
    bool gameOver = false;

    // 生成位置
    public float xMin = -8f;
    public float xMax = 8f;
    public float ySpawn = 10f;
    public float zSpawn = 0f;

    // 生成參數
    public float Interval = 2f;
    public float Speed = 5f;
    public int Rate = 3;

    void Start()
    {
        timeLeft = timeLimit;
        UpdateUI();

        StartCoroutine(GenerateCoin());
    }

    void Update()
    {
        if (gameOver)
            return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            gameOver = true;
        }

        UpdateUI();
    }

    IEnumerator GenerateCoin()
    {

        while (!gameOver)
        {
            for (int i = 0; i < Rate; i++)
            {
                if (gameOver)
                    yield break;

                int index = Random.Range(0, coinPrefabs.Length);

                float x = Random.Range(xMin, xMax);
                Vector3 pos = new Vector3(x, ySpawn, zSpawn);

                GameObject coin = Instantiate(
                    coinPrefabs[index],
                    pos,
                    coinPrefabs[index].transform.rotation
                );

                coin_controller controller =
                    coin.GetComponent<coin_controller>();

                if (controller != null)
                {
                    controller.speed = Speed;
                    controller.scoreValue = coinScores[index];
                    controller.generator = this;
                }
            }

            yield return new WaitForSeconds(Interval);
        }
    }

    public void AddScore(int value)
    {
        if (gameOver)
            return;

        score += value;
        UpdateUI();
    }

    void UpdateUI()
    {
        timeText.text = "Time : " + Mathf.CeilToInt(timeLeft);
        scoreText.text = "Money: " + score;
    }
}
