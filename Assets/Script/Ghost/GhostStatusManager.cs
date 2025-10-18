using UnityEngine;

public class GhostStatusManager : MonoBehaviour
{
    private GhostState m_GhostState;

    public GhostState GhostState => m_GhostState;

    private void FixedUpdate()
    {
        this.JudgeState();
    }

    private void JudgeState()
    {
        if (ObjectManager.Instance.isLightOn)
        {
            m_GhostState = GhostState.Escape;
            //Debug.Log("Escape");
        }
        else if (!ObjectManager.Instance.isLightOn)
        {
            m_GhostState = GhostState.Chase;
            //Debug.Log("Chase");
        }
    }

    /// <summary>
    /// お化けがキャッチされた(Playerから呼び出される)
    /// </summary>
    public void ChatchedGhost()
    {
        m_GhostState = GhostState.Chatched;
    }
}

/// <summary>
/// お化けの状態
/// </summary>
public enum GhostState
{
    Idle,
    Chase,
    Escape,
    Play,
    Operate,
    Chatching,
    Chatched,
    DeSpown,
}
