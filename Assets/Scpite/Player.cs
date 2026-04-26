using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    Rigidbody2D rrbgid2D;
    Animator anim;
    SpriteRenderer spr;
    float jumpForce = 150f;
    float walkForce = 1.2f;
    bool isGrounded = true;

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;
        anim = GetComponent<Animator>();
        spr = GetComponent<SpriteRenderer>();
        this.rrbgid2D = GetComponent<Rigidbody2D>();
        //bool isGrounded = false;

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // 檢查是否碰到終點標籤
        
        if (collision.gameObject.CompareTag("Egde"))
        {
            //Destroy(gameObject);
            Debug.Log("Dead");
            SceneManager.LoadScene("GameOver");
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 檢查是否碰到地面標籤
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            anim.SetBool("Jump", false);
        }
        if (collision.gameObject.CompareTag("EndPoint"))//for(int i ;i <3;i++{}) SceneManager.LoadScene("Hell[i] ")
        {
            SceneManager.LoadScene("Hell2");
            // Debug.Log("change Hell2");
        }
        if (collision.gameObject.CompareTag("EndPoint2"))//for(int i ;i <3;i++{}) SceneManager.LoadScene("Hell[i] ")
        {
            SceneManager.LoadScene("Hell3");
            // Debug.Log("change Hell2");
        }
        if (collision.gameObject.CompareTag("EndPoint3"))//for(int i ;i <3;i++{}) SceneManager.LoadScene("Hell[i] ")
        {
            SceneManager.LoadScene("Hell4 1");
            // Debug.Log("change Hell2");
        }
        if (collision.gameObject.CompareTag("EndPoint4"))//for(int i ;i <3;i++{}) SceneManager.LoadScene("Hell[i] ")
        {
            SceneManager.LoadScene("Hell4");
            // Debug.Log("change Hell2");
        }
        if (collision.gameObject.CompareTag("EndPoint5"))//for(int i ;i <3;i++{}) SceneManager.LoadScene("Hell[i] ")
        {
            SceneManager.LoadScene("GameComplete");
            // Debug.Log("change Hell2");
        }
        if (collision.gameObject.CompareTag("Arorrw"))
        {
            // 重力反轉
            rrbgid2D.gravityScale *= -1;

            Vector3 scale = transform.localScale;
            scale.y *= -1;
            transform.localScale = scale;

              //Destroy(collision.gameObject);
            // 順便給一個推力，避免卡住
            // rrbgid2D.velocity = Vector2.zero;
            //  rrbgid2D.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
        }
        if (collision.gameObject.CompareTag("Up"))//for(int i ;i <3;i++{}) SceneManager.LoadScene("Hell[i] ")
        {
            this.rrbgid2D.AddForce(transform.up * jumpForce);
        }
        if (collision.gameObject.CompareTag("FakeUP"))//for(int i ;i <3;i++{}) SceneManager.LoadScene("Hell[i] ")
        {
            this.rrbgid2D.AddForce(transform.up * jumpForce * 10);
        }
        
        /*  if (collision.gameObject.CompareTag("trap"))
          {
              Destroy(gameObject);
              Debug.Log("Dead");
              SceneManager.LoadScene("SampleScene");
          }*/
    }
    // Update is called once per frame
    void Update()
       {
        if (Input.GetKeyDown(KeyCode.W)&&isGrounded==true)
            {
            // this.rrbgid2D.AddForce(transform.up * jumpForce);
            //isGrounded = false;
            float jumpDirection = rrbgid2D.gravityScale > 0 ? 0.02f : -0.02f;

            rrbgid2D.velocity = Vector2.zero; // 防止殘留速度
            rrbgid2D.AddForce(transform.up * jumpForce * jumpDirection, ForceMode2D.Impulse);

            isGrounded = false;
        }
        if (Input.GetKey(KeyCode.A))
        { 
        transform.Translate(-walkForce * Time.deltaTime, 0, 0);
            anim.SetBool("Run", true);
            spr.flipX = true;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(walkForce * Time.deltaTime, 0, 0);
            anim.SetBool("Run", true);
            spr.flipX = false;
        }
        else
        {
            anim.SetBool("Run", false);
        }
    }
   
}

/* else
       {
          transform.Translate(walkForce * 0, 0, 0);
          anim.SetBool("State", false);
          }*/
//trash
// float maxWalkSpeed = 2f;
// bool isGrounded = false;
/*void OnTriggerEnter2D(Collider2D other) {
   if(other.gameObject.tag == "Ground")
       {
           isGrounded = true;
           anim.SetBool("Jump", false);
       }
   }
   void OnTriggerExit2D(Collider2D other)
   {
       if (other.gameObject.tag == "Ground")
       {
           isGrounded = false;
           anim.SetBool("Jump", true);
       }
   }*/
