using UnityEngine;

public class EnemyMap : MonoBehaviour
{
    public float scale;
    public Color color = new Color(1f, 0f, 0f, 1f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Minimap.Instance.RegisterEnemy(this);
    }


}
