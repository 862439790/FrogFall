using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Trap : MonoBehaviour
{
    GameObject player;

    // Start is called before the first frame update
    void Start()
    {
       this.player = GameObject.Find("Mr Green");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 p1 = transform.position;
        //this.player = GameObject.Find("Mr Green");
        //if (this.player == null) return;

        Vector2 p2 = this.player.transform.position;
        Vector2 dir = p1 - p2;
        float d = dir.magnitude;
        float r1 = 0.1f;
        float r2 = 0.1f;

        if (d < r1 + r2) {
            // Destroy(player);
            //SceneManager.LoadScene("SampleScene");
            GameDirector.instance.PlayerDied();
            //SceneManager.LoadScene("GameOver");
            //Debug.Log("Trap Activated");
        }
        //if (this.player.transform.position == null) { SceneManager.LoadScene("SampleScene"); }
    }
}
