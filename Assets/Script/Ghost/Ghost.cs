using UnityEngine;

public class Ghost : MonoBehaviour
{
    private NPCMovement m_NPCMovement;
    private GhostStatusManager m_GhostStatusManager;
    private GhostVanishing m_GhostVanishing;
    // Œ»Ý‚Ìó‘Ô
    private GhostState m_CurrentState;
    private GhostTagManager m_GhostTagManager;

    public GhostState CurrentState => m_CurrentState;

    private void Awake()
    {
        m_NPCMovement = GetComponent<NPCMovement>();
        m_GhostStatusManager = GetComponent<GhostStatusManager>();
        m_GhostVanishing = GetComponent<GhostVanishing>();
        m_GhostTagManager = GetComponent<GhostTagManager>();
    }

    private void FixedUpdate()
    {
        m_CurrentState = m_GhostStatusManager.GhostState;
        switch (m_CurrentState) 
        {
            case GhostState.Chase:
                m_NPCMovement.Chase();
                m_GhostTagManager.ChangeTagToEnemy();
                break;
            case GhostState.Escape:
                m_NPCMovement.Escape();
                m_GhostTagManager.ChangeTagToCatced();
                break;
            case GhostState.Chatched:
                m_GhostVanishing.Vanish();
                break;
            default:
                break;
        }

    }
}