using UnityEngine;

public class Player : MonoBehaviour
{
    private PlayerInput m_PlayerInput;
    private PlayerMovement m_PlayerMovement;
    private DirectionSpriteSwitcher m_DirectionSpriteSwitcher;
    private PlayerObjecctDetecter m_PlayerObjectDitecter;
    private PlayerObjectOperation m_PlayerObjectOperation;
    private PlayerActionPromptUI m_ActionUIModule;
    // 直す
    //LightSwitchModule m_Light;
    //[SerializeField] private GameObject lightObject;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        m_PlayerInput = GetComponent<PlayerInput>();
        m_PlayerMovement = GetComponent<PlayerMovement>();
        m_DirectionSpriteSwitcher = GetComponent<DirectionSpriteSwitcher>();
        m_PlayerObjectDitecter = GetComponentInChildren<PlayerObjecctDetecter>();
        m_PlayerObjectOperation = GetComponent<PlayerObjectOperation>();
        m_ActionUIModule = GetComponent<PlayerActionPromptUI>();
    }

    private void FixedUpdate()
    {
        // 移動処理
        Vector3 inputVector = m_PlayerInput.InputVector;
        m_PlayerMovement.Move(inputVector);
        // 入力があった場合はスプライトを切り替える
        if (!(inputVector.x == 0 && inputVector.z == 0))
        {
            //Debug.Log("----Player----");
            m_DirectionSpriteSwitcher.ChangeDirectionSprite(inputVector);
        }        

        // アクション用UI処理()
        if (m_PlayerObjectDitecter.ObjectFlag == true)
        {
            Debug.Log("Yes検出-Player");
            m_ActionUIModule.ControllActionUIImage(m_PlayerObjectDitecter.TargetObject);
            m_ActionUIModule.DisplayActionUI();
        }
        else
        {
            Debug.Log("No検出-Player");
            m_ActionUIModule.HideActionUI();
        }

        //// アクション処理
        //bool isAction = m_PlayerInput.ActionFlag;
        //if (isAction && m_PlayerObjectDitecter.ObjectFlag)
        //{
        //    m_PlayerObjectOperation.OperateObject(m_PlayerObjectDitecter.TargetObject);
        //    m_PlayerInput.FinishAction();
        //}
    }

    private void Update()
    {
        //if (m_PlayerObjectDitecter.TargetObject == null)
        //{
        //    m_ActionUIModule.HideActionUI();
        //    return;
        //}
        // アクション処理
        bool isAction = m_PlayerInput.ActionFlag;
        if (isAction && m_PlayerObjectDitecter.ObjectFlag)
        {
            m_PlayerObjectOperation.OperateObject(m_PlayerObjectDitecter.TargetObject);
            m_PlayerInput.FinishAction();
        }
    }
}
