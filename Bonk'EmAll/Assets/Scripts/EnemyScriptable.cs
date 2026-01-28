using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyScriptable
{
    public string enemyName;
    public string description;
    public float health;
    public float speed;
    public float damage;
    public string spriteName;
}

[System.Serializable]
public class EnemiesContainer
{
    public List<EnemyScriptable> enemies;
}


