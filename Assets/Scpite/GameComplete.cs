using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameComplete : MonoBehaviour
{
    public TMP_Text resultText;
    // Start is called before the first frame update
    void Start()
    {
        resultText.text =
           "GAME COMPLETE\n" +
           "Deaths: " + GameDirector.instance.deathCount;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
