using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "GameData/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Основне")]
    public string enemyName;
    public int health;
    public float speed;
    public int damage;

    [Header("Візуал")]
    public Color enemyColor = Color.white;
    public Sprite enemySprite;
}