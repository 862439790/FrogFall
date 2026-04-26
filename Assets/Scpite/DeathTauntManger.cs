using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class DeathTauntManager : MonoBehaviour
{
    public TMP_Text tauntText; //  TMP_Text
    public int deathCount;

    Dictionary<int, string[]> taunts = new Dictionary<int, string[]>()
    {
        { 5, new string[] {
            "THIS IS JUST THE BEGINNING.",
            "DON'T WORRY. YOU'LL GET USED TO DYING."
        }},
        { 10, new string[] {
            "STILL LEARNING?",
            "WE BELIEVED IN YOU. ONCE."
        }},
        { 15, new string[] {
            "YOU ARE VERY PERSISTENT.",
            "IMPRESSIVE. IN A BAD WAY."
        }},
        { 20, new string[] {
            "THE LEVEL IS FINE.",
            "YOU ARE NOT."
        }},
        { 25, new string[] {
            "HAVE YOU CONSIDERED GIVING UP?",
            "THIS IS PAINFUL TO WATCH."
        }},
        { 30, new string[] {
            "YOU MUST REALLY LIKE THIS LEVEL.",
            "MOST PEOPLE WOULD QUIT BY NOW."
        }},
        { 35, new string[] {
            "WE'RE STARTING TO RESPECT YOUR STUBBORNNESS.",
            "STILL NO PROGRESS. AMAZING."
        }},
        { 40, new string[] {
            "THIS LEVEL OWNS YOU.",
            "YOU ARE EXACTLY WHERE WE WANT YOU."
        }},
        { 45, new string[] {
            "YOU CAN STOP ANYTIME.",
            "OR CAN YOU?"
        }},
        { 50, new string[] {
            "CONGRATULATIONS.",
            "YOU'VE MASTERED FAILURE."
        }}
    };

    public void ShowTaunt()
    {
        int level = GetTauntLevel();
        string[] pool = taunts[level];
        tauntText.text = pool[Random.Range(0, pool.Length)];
    }

    int GetTauntLevel()
    {
        int currentLevel = 5;
        foreach (int key in taunts.Keys)
        {
            if (deathCount >= key && key > currentLevel)
            {
                currentLevel = key;
            }
        }
        return currentLevel;
    }
}
