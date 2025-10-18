using UnityEngine;
using System.Collections.Generic;

public class TVSwitchModule : MonoBehaviour
{
    [Header("TV番組スクリーンオブジェクト")]
    [Tooltip("TVオブジェクトの番組画像のオブジェクト")]
    [SerializeField] private GameObject m_TVObject;

    [Header("番組画像リスト")]
    [Tooltip("TVがONの画像リスト")]
    [SerializeField] private List<Sprite> m_ImageList;
    [Header("番組音声リスト")]
    [Tooltip("TVがONの音声リスト")]
    [SerializeField] private List<AudioClip> m_SoundList;

    private void Awake()
    {
        ObjectManager.Instance.isTVOn = false;
    }

    public void TurnTV()
    {
        TurnTVFlag();
        TurnStateTV();
    }

    private void TurnTVFlag()
    {
        ObjectManager.Instance.isTVOn = !ObjectManager.Instance.isTVOn;
    }

    private void TurnStateTV()
    {
        this.ChangeRandomSprite();
        m_TVObject.SetActive(ObjectManager.Instance.isTVOn);
    }

    private void ChangeRandomSprite()
    {
        int spriteNum = m_ImageList.Count;

        if (spriteNum <= 1)
        {
            AudioManager.Instance.PlaySFX(m_SoundList[0]);
            return;
        }
        // ランダム
        int randomIndex = Random.Range(0, m_ImageList.Count);

        // 画像切り替え
        SpriteRenderer spriteRenderer = m_TVObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            return;
        }
        spriteRenderer.sprite = m_ImageList[randomIndex];

        if (ObjectManager.Instance.isTVOn)
        {
            AudioManager.Instance.PlaySFX(m_SoundList[randomIndex]);
        }
    }
}
