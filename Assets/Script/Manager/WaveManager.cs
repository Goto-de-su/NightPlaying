using UnityEngine;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    [Header("Wave数")]
    [Tooltip("Waveの数を入力してください。")]
    [SerializeField] private int m_WaveCount;
    [Header("敵の数")]
    [Tooltip("各Waveの敵の数を入力してください。")]
    [SerializeField] private List<int> m_EnemyCount;
    [Header("waveの時間")]
    [Tooltip("各Waveの制限時間(秒数)を入力してください。")]
    [SerializeField] private List<float> m_WaveTime;

    private int m_CurrentWave;
    private bool m_IsStartingGame;
    private bool m_IsFinishingWave;



    private void Awake()
    {
        m_IsStartingGame = false;
        m_IsFinishingWave = false;
        m_CurrentWave = 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        // Waveが開始しているか確認
        if(m_IsStartingGame == false)
        {
            CheckStartingGame();
            return;
        }


    }

    private void CheckStartingGame()
    {
        if (ObjectManager.Instance.isLightOn)
        {
            m_IsStartingGame = true;
        }
    }

}
