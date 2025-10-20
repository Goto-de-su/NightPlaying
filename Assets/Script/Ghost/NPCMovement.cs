using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Collections;

public class NPCMovement : MonoBehaviour
{
    [Header("追跡ターゲット")]
    [Tooltip("お化けが追う者を入力してください。")]
    [SerializeField] private GameObject m_Target;
    [Header("移動ルート")]
    [Tooltip("経由地ポイントを指定してください。")]
    [SerializeField] private List<GameObject> m_WayPoints;
    [SerializeField] private float m_ChaseSpeed;
    [Header("移動ルート")]
    [Tooltip("経由地ポイントを指定してください。")]
    [SerializeField] private GameObject m_House;
    [SerializeField] private float m_EscapeSpeed;
    [Header("到着判定距離")]
    [Tooltip("到着判定距離を指定してください。")]
    [SerializeField] private float m_arriveDistance;

    [SerializeField] private float m_PlayerSpeedRatio = 1f / 100f;

    private DirectionSpriteSwitcher m_DirectionSpriteSwitcher;

    private TVSwitchModule m_TVSwitchModule;

    private int m_CurrentPointNumber;

    private void Awake()
    {
        m_DirectionSpriteSwitcher = GetComponent<DirectionSpriteSwitcher>();
        m_CurrentPointNumber = 0;
        m_TVSwitchModule = GetComponent<TVSwitchModule>();
    }

    public void Chase()
    {
        Debug.Log(m_CurrentPointNumber.ToString());
        GameObject targetObject;
        // 最終目的地をプレイヤーに
        if(m_CurrentPointNumber == m_WayPoints.Count)
        {
            targetObject = m_Target;
        }
        else
        {
            targetObject = m_WayPoints[m_CurrentPointNumber];
        }

        // wayPointに到着した場合の処理
        float distance = Vector3.Distance(this.gameObject.transform.position, targetObject.transform.position);
        if (distance < m_arriveDistance)
        {
            m_CurrentPointNumber++;
            m_TVSwitchModule.TurnTV();
            Debug.Log("新機能");
        }
        else
        {
            // 移動プログラム
            Vector3 targetDirection = targetObject.transform.position - this.gameObject.transform.position;
            transform.Translate(targetDirection * m_ChaseSpeed * m_PlayerSpeedRatio);
            //Debug.Log("----NPC----");
            m_DirectionSpriteSwitcher.ChangeDirectionSprite(targetDirection);
        }

        if (m_CurrentPointNumber > m_WayPoints.Count)
        {
            m_CurrentPointNumber = 0;
        }
    }

    public void Escape()
    {
        GameObject targetObject;
        Vector3 escapeDirection;
        // 家がない場合は、プレイヤーから最長方向へ逃げる
        if (m_House == null)
        {
            targetObject = m_Target;
            escapeDirection = -(targetObject.transform.position - this.gameObject.transform.position);
        }
        else
        {
            targetObject = m_House;
            escapeDirection = targetObject.transform.position - this.gameObject.transform.position;
            float distance = Vector3.Distance(targetObject.transform.position, this.gameObject.transform.position);
            if(distance < m_arriveDistance)
            {
                StartCoroutine(VanishScaleCoroutine());
                escapeDirection = new Vector3(0, 0, 0);
            }
        }
        transform.Translate(escapeDirection * m_ChaseSpeed * m_PlayerSpeedRatio);
        m_DirectionSpriteSwitcher.ChangeDirectionSprite(escapeDirection);
    }

    //public void ReturnHome()
    //{
    //    float vanishingSpeed = 1f;
    //    float scaleChangeValue = vanishingSpeed * Time.deltaTime;

    //    Task.Run(() =>
    //    {
    //        while (true)
    //        {
    //            Debug.Log("消えます");
    //            // 色を薄くする
    //            this.transform.localScale -= new Vector3(scaleChangeValue, scaleChangeValue, scaleChangeValue);
    //            if (this.transform.localScale.x <= 0)
    //            {
    //                Debug.Log("消えました");
    //                break;
    //            }
    //        }
    //    });
    //}

    IEnumerator VanishScaleCoroutine()
    {
        float vanishingDuration = 1f;
        float timer = 0f;
        Vector3 initialScale = transform.localScale;

        while (timer < vanishingDuration)
        {
            // 経過時間を更新
            timer += Time.deltaTime;

            // 経過時間に基づいてスケールを線形補間 (Lerp)
            // timer / vanishingDuration は 0 から 1 に向かう割合
            float scaleFactor = 1f - (timer / vanishingDuration);
            transform.localScale = initialScale * scaleFactor;

            Debug.Log("消えます - スケール: " + transform.localScale.x);

            // 1フレーム待機
            yield return null;
        }

        // 完全にスケールを0に設定して終了
        transform.localScale = Vector3.zero;
        Debug.Log("消えました");

        // 必要に応じてオブジェクトを削除する
        // Destroy(gameObject);
    }
}
