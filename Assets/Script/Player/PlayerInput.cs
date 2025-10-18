using UnityEngine;
using System.Collections;

public class PlayerInput : MonoBehaviour
{
    [Header("ControlKey")]
    [Tooltip("Use AWSD Key to move")]
    [SerializeField] private KeyCode m_ForwardKey = KeyCode.W;
    [SerializeField] private KeyCode m_BackwardKey = KeyCode.S;
    [SerializeField] private KeyCode m_LeftKey = KeyCode.A;
    [SerializeField] private KeyCode m_RightKey = KeyCode.D;

    [Header("ActionKey")]
    [Tooltip("Use Space Key to action")]
    [SerializeField] private KeyCode m_ActionKey = KeyCode.Space;

    private Vector3 m_InputVector;
    private float m_XInput;
    private float m_YInput;
    private float m_ZInput;

    private bool m_ActionFlag;
    // アクションボタンの連打禁止
    private bool m_CanAction;

    // プロパティ
    public Vector3 InputVector => m_InputVector;
    public bool ActionFlag => m_ActionFlag;

    private void Awake()
    {
        m_ActionFlag = false;
        m_CanAction = true;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        HandeleInput();
    }

    private void HandeleInput()
    {
        // 初期化
        m_XInput = 0;
        m_ZInput = 0;
        m_ActionFlag = false;

        if (Input.GetKey(m_ForwardKey))
        {
            m_ZInput++;
        }
        if (Input.GetKey(m_BackwardKey))
        {
            m_ZInput--;
        }
        if (Input.GetKey(m_RightKey))
        {
            m_XInput++;
        }
        if (Input.GetKey(m_LeftKey))
        {
            m_XInput--;
        }
        m_InputVector = new Vector3(m_XInput, m_YInput, m_ZInput);

        //Debug.Log("X : " + m_XInput.ToString());
        //Debug.Log("Y : " + m_YInput.ToString());
        //Debug.Log("Z : " + m_ZInput.ToString());

        // アクション
        if (Input.GetKeyDown(m_ActionKey))
        {
            m_ActionFlag = true;
            // クールダウン処理
            m_CanAction = false;
            //StartCoroutine(ButtonCooldown(0.2f));
        }
    }

    IEnumerator ButtonCooldown(float cooldownTime)
    {
        yield return new WaitForSeconds(cooldownTime);
        m_CanAction = true;
    }

    public void FinishAction()
    {
        m_ActionFlag = false;
    }
}
