using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverColl : MonoBehaviour
{
    // Start is called before the first frame update
    public TMP_Text tauntText;
    //public TMP_Text tauntText;
    public TMP_Text deathText;
    void Start()
    {
        if (tauntText == null)
        {
            Debug.LogError("❌ tauntText 未設定！");
            return;
        }
        /*if (tauntText == null)
        {
            Debug.LogError("❌ tauntText 未設定！");
            return;
        }*/  
        //deathText.text = "Deaths: " + GameDirector.instance.deathCount;
        //tauntText.text = "YOU DIED.\nAGAIN.";
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}
