using UnityEngine;
using System.Collections.Generic;
using System;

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
        }
        transform.Translate(escapeDirection * m_ChaseSpeed * m_PlayerSpeedRatio);
        m_DirectionSpriteSwitcher.ChangeDirectionSprite(escapeDirection);
    }
}
