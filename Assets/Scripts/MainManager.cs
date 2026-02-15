using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public Text HiScoreText;
    public GameObject GameOverText;

    public string m_PlayerName;
    private string m_HiScorePlayerName;
    
    private bool m_Started = false;
    private int m_Points;
    private int m_HiScore;
    
    private bool m_GameOver = false;

    private string SavePath;

    // Start is called before the first frame update
    void Start()
    {
        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);
        
        int[] pointCountArray = new [] {1,1,2,2,5,5};
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }

        // Set the save file path
        SavePath = Application.persistentDataPath + "/savefile.json";
        // Load Hiscores
        LoadHiScore();
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Score : {m_Points}";
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);
        SaveHiScore();
    }

    [System.Serializable]
    class SaveData
    {
        public int HiScore;
        public string PlayerName;
    }

    public void SaveHiScore()
    {
        if (m_Points > m_HiScore)
        {
            //HiScoreText.text = $"Best Score : Name : {m_Points}";
            SaveData data = new SaveData();

            data.HiScore = m_Points;
            data.PlayerName = m_PlayerName;
            UpdateHiScoreText(data.HiScore, data.PlayerName);

            string json = JsonUtility.ToJson(data);
            File.WriteAllText(SavePath, json);
        }
    }

    public void LoadHiScore()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            m_HiScore = data.HiScore;
            m_HiScorePlayerName = data.PlayerName;

            //HiScoreText.text = $"Best Score : {m_PlayerName} : {m_HiScore}";
            UpdateHiScoreText(m_HiScore, m_HiScorePlayerName);
        }
    }

    private void UpdateHiScoreText(int hiScore, string playerName)
    {
        HiScoreText.text = $"Best Score : {playerName} : {hiScore}";
    }
}
