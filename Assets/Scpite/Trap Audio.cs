using UnityEngine;

public class SolidTrap : MonoBehaviour
{
    private AudioSource trapAudio;

    void Start()
    {
        // 取得物件上的 Audio Source 元件
        trapAudio = GetComponent<AudioSource>();
    }

    // 當有實體物體撞擊到此物件時執行
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 檢查碰撞到的物件是否標記為 Player
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("實體碰撞！角色撞到陷阱了！");

            // 播放音效
            if (trapAudio != null && !trapAudio.isPlaying)
            {
                trapAudio.Play();
            }

            // (選填) 如果你想要在撞到後讓角色受傷或死亡，可以在這裡呼叫
            // collision.gameObject.SendMessage("TakeDamage", 10);
        }
    }
}