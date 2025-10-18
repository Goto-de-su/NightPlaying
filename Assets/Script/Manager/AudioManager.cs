using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // シングルトンインスタンス
    public static AudioManager Instance;

    // オーディオソース
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    private void Awake()
    {
        // インスタンスがまだ存在しない場合
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // シーンをまたいで永続化
        }
        else
        {
            // 既にインスタンスが存在する場合、新しいものを破棄
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.Play();
    }
}
