using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    public static GameDirector instance;

    public int deathCount = 0;
    GameObject player;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void PlayerDied()
    {
        deathCount++;
        SceneManager.LoadScene("GameOver");
    }

    public void GameComplete()
    {
        SceneManager.LoadScene("GameComplete");
    }

    public void RestartGame()
    {
        deathCount = 0;
        SceneManager.LoadScene("SampleScene");
    }
    // Start is called before the first frame update
    void Start()
    {
       // this.player = GameObject.Find("Mr Green");
    }


    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene("SampleScene");
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("ESC 按下，正在關閉遊戲...");

            // 執行結束程式
            Application.Quit();

            // 如果在 Unity 編輯器內執行，讓編輯器停止播放 (方便測試)
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
        // if (player == null) { SceneManager.LoadScene("Start"); }
    }
  
   
}
