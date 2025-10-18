using UnityEngine;

public class LightSwitchModule : MonoBehaviour
{
    [SerializeField] private GameObject m_LightObject;
    //private bool m_LightFlag;

    //public bool LightFlag => m_LightFlag;

    private void Awake()
    {
        ObjectManager.Instance.isLightOn = true;
        //m_LightFlag = true;
    }

    // フラグを反転させる
    public void ToggleFlag()
    {
        ObjectManager.Instance.isLightOn = !ObjectManager.Instance.isLightOn;
    }

    // フラグに対応してライトを変化
    public void TurnLight()
    {
        if (ObjectManager.Instance.isLightOn == true)
        {
            this.TurnOn();
        }
        else
        {
            this.TurnOff();
        }
    }

    // ライトをOFF
    public void TurnOff()
    {
        m_LightObject.SetActive(false);
    }

    // ライトをON
    public void TurnOn()
    {
        m_LightObject.SetActive(true);
    }
}
