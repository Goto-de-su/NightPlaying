using UnityEngine;

public class PlayerActionPromptUI : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("UIを設定しているオブジェクトを入れてください。")]
    [SerializeField] private GameObject m_UIObject;
    [SerializeField] private GameObject m_UIIconObject;

    [Header("ライト")]
    [Tooltip("ライトを操作するオブジェクトとUI画像を設定してください。")]
    [SerializeField] private GameObject m_LightStringObject;
    [SerializeField] private Sprite m_LightOnImage;
    [SerializeField] private Sprite m_LightOffImage;

    [Header("TV")]
    [Tooltip("TVを操作するオブジェクトとUI画像を設定してください。")]
    [SerializeField] private GameObject m_TVObject;
    [SerializeField] private Sprite m_TVImage;

    [Header("Guiter")]
    [Tooltip("ギターを操作するオブジェクトとUI画像を設定してください。")]
    [SerializeField] private GameObject m_GuiterObject;
    [SerializeField] private Sprite m_GuiterImage;

    [Header("Enemy")]
    [Tooltip("敵を操作するオブジェクトとUI画像を設定してください。")]
    [SerializeField] private GameObject m_EnemyObject;
    [SerializeField] private Sprite m_EnemyImage;

    // UI表示
    public void DisplayActionUI()
    {
        m_UIObject.SetActive(true);
    }

    // UI画像の設定
    public void ControllActionUIImage(GameObject targetObject)
    {
        // ライトをON/OFF
        if (targetObject.name == m_LightStringObject.name)
        {
            SetLightUIIMage(ObjectManager.Instance.isLightOn);
        }
        // テレビ
        if(targetObject.name == m_TVObject.name)
        {
            SpriteRenderer UISpriteRenderer = m_UIIconObject.GetComponent<SpriteRenderer>();
            UISpriteRenderer.sprite = m_TVImage;
        }
        // ギター
        if (targetObject.name == m_GuiterObject.name)
        {
            SpriteRenderer UISpriteRenderer = m_UIIconObject.GetComponent<SpriteRenderer>();
            UISpriteRenderer.sprite = m_GuiterImage;
        }
        // 敵
        if (targetObject.name == m_EnemyObject.name)
        {
            Ghost ghost = targetObject.GetComponent<Ghost>();
            bool canCatch = (ghost.CurrentState == GhostState.Escape);
            if (!canCatch)
            {
                return;
            }
            SpriteRenderer UISpriteRenderer = m_UIIconObject.GetComponent<SpriteRenderer>();
            UISpriteRenderer.sprite = m_EnemyImage;
        }
    }

    private void SetLightUIIMage(bool flag)
    {
        SpriteRenderer UISpriteRenderer = m_UIIconObject.GetComponent<SpriteRenderer>();
        if (flag == true)
        {
            UISpriteRenderer.sprite = m_LightOffImage;
        }
        else
        {
            UISpriteRenderer.sprite = m_LightOnImage;
        }
    }

    // UI非表示
    public void HideActionUI()
    {
        m_UIObject.SetActive(false);
    }

}
