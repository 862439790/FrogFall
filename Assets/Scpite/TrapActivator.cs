using UnityEngine;

// 將此腳本附加到你的所有 Tester (觸發點) 物件上
public class TrapActivator : MonoBehaviour
{
    [Header("TargetSet")]
    [Tooltip("拖曳此 Tester 應控制的 Trap 或 Player 物件")]
     public Transform targetToMove;
    //public Transform checkpiont;

    [Tooltip("偵測到玩家後，目標物件的移動向量 (x, y)")]
    //public Vector3 moveVector = new Vector3(0, 0.0f, 0);
    public Vector3 checkpiont;
    // 確保玩家物件設定了 Tag，例如 "Player"
    public string playerTag = "Player";

  
    // 1. 此物件 (Tester) 必須有 Collider2D (例如 CircleCollider2D)。
    // 2. Collider2D 必須勾選 Is Trigger。
    // 3. Player 必須有 Collider2D 和 Rigidbody2D。

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check player?
        if (other.CompareTag(playerTag))
        {
            // Check
            if (targetToMove != null)
            {
                // 執行目標物件的移動

                //targetToMove.Translate(moveVector);
                targetToMove.position = (checkpiont);
                // Debug.Log("Trap Activated: " + targetToMove.name);

                // 陷阱只被觸發一次
                 Destroy(gameObject);
            }
            
            else
            {
                Debug.LogError("Trap/Target not assigned on Tester: " + gameObject.name);
            }
        }
    }
}