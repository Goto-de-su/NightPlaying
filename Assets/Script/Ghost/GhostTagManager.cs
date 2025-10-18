using UnityEngine;

public class GhostTagManager : MonoBehaviour
{
    [Header("Tag")]
    [Tooltip("“Gó‘Ô")]
    [SerializeField] private string enemyTagName = "Enemy";
    [Tooltip("•ßŠl‰Â”\ó‘Ô")]
    [SerializeField] private string catchedTagName = "available";

    /// <summary>
    /// “G‚Ìƒ^ƒO‚É‚µ‚Ü‚·
    /// </summary>
    public void ChangeTagToEnemy()
    {
        if (this.tag == enemyTagName)
        {
            return;
        }
        this.tag = enemyTagName;
    }

    /// <summary>
    /// •ßŠl‰Â”\‚Èƒ^ƒO‚É‚µ‚Ü‚·
    /// </summary>
    public void ChangeTagToCatced()
    {
        if (this.tag == catchedTagName)
        {
            return;
        }
        this.tag = catchedTagName;
    }

}
