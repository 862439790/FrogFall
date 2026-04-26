using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tester : MonoBehaviour
{
    GameObject player;
    //----------------------------
    //r1
    GameObject trap;
    GameObject trap1;
    //r2
    GameObject trap2;
    //r3
    GameObject trap3;
    GameObject trap4;
    GameObject trap5;
    GameObject trap6;
    GameObject trap7;
    GameObject trap8;
    ///-----------------------------
    GameObject tester;
    GameObject tester1;
    GameObject tester2;
    GameObject tester3;
    GameObject tester4;
    //-----------------------------
    // Start is called before the first frame update
    void Start()
    {
        this.player = GameObject.Find("Mr Green");
        //------------------------------
        this.trap = GameObject.Find("Trap");
        this.trap1 = GameObject.Find("Trap1");
        //r2
        this.trap2 = GameObject.Find("TrapBrown");
        //------------------------------R1
        this.tester = GameObject.Find("Tester");
        this.tester1 = GameObject.Find("Tester (1)");
        //R2
        this.tester2 = GameObject.Find("TesterR2");
       this.tester3 = GameObject.Find("TesterR2(1)");
        //------------------------------
        this.tester4 = GameObject.Find("Tester (3)");
        this.trap3 = GameObject.Find("Idle (1)");
        this.trap4 = GameObject.Find("Idle (2)");
        this.trap5 = GameObject.Find("Idle (3)");
        this.trap6 = GameObject.Find("Idle (4)");
        this.trap7 = GameObject.Find("Idle (5)");
        this.trap8 = GameObject.Find("Idle");
        //------------------------------
    }

    // Update is called once per frame
    void Update()
    {       //R1
            // Vector2 p3 = this.trap.transform.position;//trap position
        Vector2 p1 = this.transform.position;//tester position
     //   this.player = GameObject.Find("Mr Green");
       // if (this.player == null) return;

        Vector2 p2 = this.player.transform.position;//player position
        Vector2 dir = p1 - p2;
        float d = dir.magnitude;
        float r1 = 0.1f;
        float r2 = 0.1f;

        if (d < r1 + r2) { this.trap.transform.Translate(0, +0.1f, 0); }

        Vector2 p3 = this.tester1.transform.position;//tester position
        Vector2 dir1 = p3 - p2;
        float d1 = dir1.magnitude;
        float r3 = 0.1f;
        float r4 = 0.1f;
        if (d1 < r3 + r4) { this.trap1.transform.Translate(0, +0.1f, 0); }
        //R1

        /*Vector2 p4 = this.tester2.transform.position;
        Vector2 dir2 = p4 - p2;
        float d2 = dir2.magnitude;
        float r5 = 0.1f;
        float r6 = 0.1f;
        if (d2 < r5 + r6){ this.trap2.transform.Translate(0, 2, 0); }
        */
      
    }
}
