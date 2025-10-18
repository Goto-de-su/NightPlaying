using UnityEngine;
using System.Threading.Tasks;

public class GhostVanishing : MonoBehaviour
{
    [Header("消失時間(秒)")]
    [Tooltip("完全に消えるまでの時間")]
    [SerializeField] private float m_VanishingTime;
    private float m_VanishingSpeed;
    private bool m_flag_loop = false;

    private void Awake()
    {
        m_VanishingTime = 1f;
        // 後で修正
        m_VanishingSpeed = 1f;
    }

    /// <summary>
    /// アプリ終了時の処理（無限ループを解放）
    /// </summary>
    private void OnApplicationQuit()
    {
        m_flag_loop = false;//無限ループフラグを下げる
    }

    public void Vanish()
    {
        SpriteRenderer spriteRenderer = this.GetComponent<SpriteRenderer>();
        m_flag_loop = true;
        Debug.Log("今から消えるよ");

        //できるなら、VanishingTimeから、m_VanishingSpeedを求めたい
        
        //スレッドを変えて、色を薄くする無限ループ
        Task.Run(() =>
        {
            while (m_flag_loop)
            {
                Debug.Log("消えます");
                // 色を薄くする
                spriteRenderer.color -= new Color(0, 0, 0, m_VanishingSpeed * Time.deltaTime);
                if (spriteRenderer.color.a == 0)
                {
                    Debug.Log("消えました");
                    break;
                }
            }
            m_flag_loop = false;
        });
    }
}
