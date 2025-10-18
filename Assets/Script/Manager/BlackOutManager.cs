using UnityEngine;
using UnityEngine.UI;

public class BlackOutManager : MonoBehaviour
{
    private Image image;

    [Header("ブラックアウト時間")]
    [Tooltip("ブラックアウトにかかる時間")]
    [SerializeField] private float m_blackOutSpeed;

    private void Start()
    {
        image = this.gameObject.GetComponent<Image>();
    }

    private void Update()
    {
        if (ObjectManager.Instance.isLightOn)
        {
            isLightOn();
        }
        else
        {
            IsFadeIn();
        }
    }

    /// <summary>
    /// ライト消灯時のブラックアウト処理
    /// </summary>
    private void IsFadeIn()
    {
        if(image.color.a != 255)
        {
            image.color += new Color(0, 0, 0, m_blackOutSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// ライト点灯時のブラックアウト処理を無くす
    /// </summary>
    private void isLightOn()
    {
        if (image.color.a != 0)
        {
            image.color = new Color(0, 0, 0, 0);
        }
    }
}
