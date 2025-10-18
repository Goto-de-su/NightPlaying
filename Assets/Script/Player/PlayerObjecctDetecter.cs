using UnityEngine;
using System.Collections.Generic;

public class PlayerObjecctDetecter : MonoBehaviour
{
    [Header("干渉オブジェクトタグ")]
    [Tooltip("干渉オブジェクトのタグ一覧")]
    [SerializeField] private List<string> tagList = new List<string>() { "available"};

    private bool m_ObjectFlag;
    private CapsuleCollider m_DitecterCollider;
    private GameObject m_TargetObject;
    
    public GameObject TargetObject => m_TargetObject;
    public bool ObjectFlag => m_ObjectFlag;

    private void Awake()
    {
        // 検知するためのコライダー
        m_DitecterCollider = GetComponent<CapsuleCollider>();
        // コライダーを有効に
        m_DitecterCollider.isTrigger = true;
    }

    private void FixedUpdate()
    {
        GetNearObject();
    }

    // 最も近いオブジェクトを取得
    private void GetNearObject()
    {
        Debug.Log("Detecter");

        // コライダー範囲内のオブジェクトを全取得
        Collider[] colliders = Physics.OverlapSphere(this.transform.position, m_DitecterCollider.radius);
        GameObject nearestObject = null;
        float minDistance = float.MaxValue;

        //if(colliders == null)
        //{
        //    m_ObjectFlag = false;
        //    m_actionUIModule.HideUI();
        //    m_TargetObject = null;
        //}

        // コライダー範囲内の全オブジェクト確認
        foreach(Collider collider in colliders)
        {
            Debug.Log("コライダー" + collider.name);
            // 登録している全タグ確認
            foreach(string tag in tagList)
            {
                // 検知するオブジェクトじゃない場合は以降の処理スキップ
                if(collider.tag != tag)
                {
                    continue;
                }
                // オブジェクトと対象物の距離
                float distance = Vector3.Distance(this.transform.position, collider.transform.position);
                // 最短距離の場合、値を更新
                if(distance <= minDistance)
                {
                    minDistance = distance;
                    nearestObject = collider.gameObject;
                }
            }
        }

        if(nearestObject != null)
        {
            Debug.Log("検出物：" + nearestObject.name);
            Debug.Log("Yes検出");
            m_ObjectFlag = true;
            m_TargetObject = nearestObject;
        }
        else
        {
            Debug.Log("No検出");
            m_ObjectFlag = false;
            m_TargetObject = null;
        }
    }
}
