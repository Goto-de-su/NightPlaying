using UnityEngine;

public class PlayerObjectOperation : MonoBehaviour
{
    [Header("ライト")]
    [Tooltip("ひもにアクションすることで、ライトをON/OFFできます。")]
    [SerializeField] private GameObject m_LightStringObject;
    LightSwitchModule m_LightModule;

    [Header("TV")]
    [Tooltip("TVにアクションすることで、TVをON/OFFできます。")]
    [SerializeField] private GameObject m_TVObject;
    TVSwitchModule m_TVModule;

    [Header("Guiter")]
    [Tooltip("Guiterにアクションすることで、ランダムな音が再生されます。")]
    [SerializeField] private GameObject m_GuiterObject;
    GuiterSoundModule m_GuiterModule;

    [Header("Enemy")]
    [Tooltip("Enemyにアクションすることで、捕まえられます。")]
    [SerializeField] private GameObject m_EnemyObject;

    private GameObject m_OperationObject;

    private void Awake()
    {
        m_LightModule = GetComponent<LightSwitchModule>();
        m_TVModule = GetComponent<TVSwitchModule>();
        m_GuiterModule = GetComponent<GuiterSoundModule>();
    }

    public void OperateObject(GameObject targetObject)
    {
        m_OperationObject = targetObject;

        //m_actionUIModule.ControllUIImage(m_OperationObject, m_LightModule.LightFlag);

        // ライトをON/OFF
        if (m_OperationObject.name == m_LightStringObject.name)
        {
            TurnLight();
        }
        // TVをOn/OFF
        if (m_OperationObject.name == m_TVObject.name)
        {
            m_TVModule.TurnTV();
        }
        // ギターをOn/Off
        if (m_OperationObject.name == m_GuiterObject.name)
        {
            m_GuiterModule.OperatedGuiter();
        }
        // 敵
        if (targetObject.name == m_EnemyObject.name)
        {
            GhostStatusManager ghostStatus = targetObject.GetComponent<GhostStatusManager>();
            bool canCatch = (ghostStatus.GhostState == GhostState.Escape);

            if (!canCatch)
            {
                return;
            }

            // Ghostの状態をCatchedへ
            ghostStatus.ChatchedGhost();
        }

        //m_actionUIModule.DisplayUI();
    }

    // ライトのON/OFF
    private void TurnLight()
    {
        m_LightModule.ToggleFlag();
        m_LightModule.TurnLight();
    }
}
