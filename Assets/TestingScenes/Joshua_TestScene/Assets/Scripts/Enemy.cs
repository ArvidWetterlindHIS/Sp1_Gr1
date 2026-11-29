using UnityEngine;



public class Enemy : Actor
{
    public int enemyAmount = Random.Range(1, 3);

    public static Enemy CreateEnemy(string objectName, string enemyName, Sprite enemySprite, Vector3 enemyPosition, int enemyDamage, int enemyMaxHealth, int enemyHealth)
    {
        GameObject enemyObject = new GameObject(objectName);
        Enemy enemy = enemyObject.AddComponent<Enemy>();
        enemy.Initialize(enemyName, enemySprite, enemyPosition, enemyDamage, enemyMaxHealth, enemyHealth);
        return enemy;
    }
}
