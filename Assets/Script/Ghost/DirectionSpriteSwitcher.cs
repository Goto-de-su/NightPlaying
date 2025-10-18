using UnityEngine;
using System.Collections.Generic;

public class DirectionSpriteSwitcher : MonoBehaviour
{
    [Header("角度幅")]
    [Tooltip("何度刻みか記入してください。")]
    [SerializeField] private int m_DegreeStep;
    [Header("角度毎の画像")]
    [Tooltip("角度幅ごとの画像")]
    [SerializeField] private List<Sprite> m_DirectionSprites;

    //private GameObject m_SwitchSpriteObject;

    public void ChangeDirectionSprite(Vector3 direction)
    {
        float degree = CalculateDegree(direction);
        int spriteNumber = JudgeDegreeRange(degree);

        //Debug.Log("角度" + degree);
        //Debug.Log("画像番号" + spriteNumber);

        SetDirectionSprite(spriteNumber);
    }

    private float CalculateDegree(Vector3 direction)
    {
        // zは値が反転していたため、-をつけた
        float radians = Mathf.Atan2(direction.x, -direction.z);

        float degree = radians * (180f / Mathf.PI);

        if(degree < 0)
        {
            degree += 360f;
        }

        //Debug.Log("SpriteClass x : " + direction.x);
        //Debug.Log("SpriteClass z : " + direction.z);
        //Debug.Log("角度" + degree);
        return degree;
    }

    private int JudgeDegreeRange(float degree)
    {
        int spriteNumber = 0;

        if(degree != 0)
        {
            //spriteNumber = (int)(degree / m_DegreeStep) - 1;
            spriteNumber = (int)(degree / m_DegreeStep);
        }

        return spriteNumber;
    }

    private void SetDirectionSprite(int spriteNumber)
    {
        if (m_DegreeStep == 0)
        {
            return;
        }
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = m_DirectionSprites[spriteNumber];
    }
}
