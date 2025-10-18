using UnityEngine;
using System.Collections.Generic;

public class GuiterSoundModule : MonoBehaviour
{
    [Header("サウンドリスト")]
    [Tooltip("ギターのサウンドリスト")]
    [SerializeField] private List<AudioClip> m_AudioList;

    public void OperatedGuiter()
    {
        if(m_AudioList.Count <= 0)
        {
            return;
        }
        AudioClip audioClip = this.SelectRandomAudio();
        PlaySound(audioClip);
        Debug.Log("音を鳴らします");
    }

    private AudioClip SelectRandomAudio()
    {
        // ランダム
        int randomIndex = Random.Range(0, m_AudioList.Count);

        AudioClip audioClip = m_AudioList[randomIndex];

        return audioClip;
    }

    private void PlaySound(AudioClip audio)
    {
        AudioManager.Instance.PlaySFX(audio);
    }
}
