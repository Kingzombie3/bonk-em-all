using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Random = UnityEngine.Random;
using static UnityEngine.JsonUtility;

public class GameController : MonoBehaviour
{
    [SerializeField] public static int seconds;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject enemy;
    private EnemyController _enemy;
    [SerializeField] private GameObject[] enemyArr = new GameObject[2];
    [SerializeField] private EnemyScriptable[] enemyTypes = new EnemyScriptable[2];

    [SerializeField] public List<CharacterData> charactersTypes = new List<CharacterData>(); //персонаж один

    public List<EnemyScriptable> enemies;
    //public List<Sprite> enemySprites;
    public static Dictionary<string, Sprite> enemySprites = new Dictionary<string, Sprite>();
    public Dictionary<string, Sprite> playerSprites = new Dictionary<string, Sprite>();
    //private string jsonpath = "Assets/Entities/EnemyData.json";
    public static Action onPlayerLoadFinished;


    private void Start()
    {
        LoadEnemies();
        LoadPlayers();
        seconds = 0;
        _enemy = enemy.GetComponent<EnemyController>();
/*        for (int i = 0; i < enemyArr.Length; i++)
        {
            enemyArr[i].GetComponent<EnemyController>().enemyData = enemyTypes[i];
        }*/
     
        Spawn(0, 4); //first spawn
        //Spawn(1, 3);
        StartCoroutine(GameTimer(0));
        StartCoroutine(EnemySpawner(0));
    }

    private IEnumerator GameTimer(int num)
    {
        yield return new WaitForSeconds(1f);
        seconds++;
        StartCoroutine(GameTimer(num+1));
        StopCoroutine(GameTimer(num));
    }

    private IEnumerator EnemySpawner(int num)
    {
        if (TimeInRange(0, 30))
        {
            yield return new WaitForSeconds(5);
            Spawn(0, 2);
        }

        if (TimeInRange(31, 60))
        {
            yield return new WaitForSeconds(5);
            Spawn(0, 3);
        }

        if (TimeInRange(61, 90))
        {
            yield return new WaitForSeconds(4);
            Debug.Log("snakes!");
            Spawn(0, 4);
            Spawn(1, 2);
        }

        if (TimeInRange(91, 120))
        {
            yield return new WaitForSeconds(5);
            Spawn(0, 6);
            Spawn(1, 1);
        }

        if (TimeInRange(121, 122))
        {
            yield return new WaitForSeconds(1);
            Debug.Log("Big swarm!");
            Spawn(0, 40);
            //Spawn(1, 1);
        }

        if (TimeInRange(123, 180))
        {
            yield return new WaitForSeconds(4);
            Spawn(0, 4);
            Spawn(1, 4);
        }

        if (TimeInRange(180, 210))
        {
            yield return new WaitForSeconds(5);
            Spawn(1, 8);
        }
        if (TimeInRange(211, 240))
        {
            yield return new WaitForSeconds(3);
            Spawn(0, 15);
        }
        if (TimeInRange(241, 242))
        {
            yield return new WaitForSeconds(1);
            Spawn(2, 1);
        }
        if (TimeInRange(243, 360))
        {
            yield return new WaitForSeconds(3);
            Spawn(0, 8);
            Spawn(1, 8);
        }
        Debug.Log($"секунды {seconds}, корутина{num}");
        StartCoroutine(EnemySpawner(num+1));
        StopCoroutine(EnemySpawner(num));

    }

    private bool TimeInRange(int a, int b)
    {
        return (seconds >= a) && (seconds < b);
    }

    private void Spawn(int index, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var sign1 = Math.Sign(Random.Range(-2, 1));
            if (sign1 == 0) sign1++;
            var sign2 = Math.Sign(Random.Range(-2, 1));
            if (sign1 == 0) sign2++;

            float posx = player.transform.position.x + sign1 * Random.Range(200, 250);
            float posy = player.transform.position.y + sign2 * Random.Range(200, 250);

            float delta = Random.Range(0, 6.283185f);
            posx = player.transform.position.x + 200 * (float)Math.Cos(delta);
            posy = player.transform.position.y + 200 * (float)Math.Sin(delta);

            Vector3 pos = new Vector3(posx, posy, -1);
            _enemy.enemyData = enemyTypes[index];
            var mob = Instantiate(enemy, pos, Quaternion.identity);
            /*mob.GetComponent<EnemyController>().health *= (float)Math.Pow(2f, seconds / 120);
            mob.GetComponent<EnemyController>().damage *= (float)Math.Pow(1.1f, seconds / 60);*/
        }
    }

    private void LoadEnemies()
    {
        Debug.Log("Loading enemies!");
        TextAsset a = Resources.Load<TextAsset>("EnemyData");
        string json = a.text;

        //Debug.Log(json);
        EnemiesContainer container = FromJson<EnemiesContainer>(json);

        Sprite[] sprites = Resources.LoadAll<Sprite>("Sprites");

        for (int i = 0; i < container.enemies.Count; i++)
        {
            Debug.Log($"{container.enemies[i].enemyName} \n{container.enemies[i].description}\n {container.enemies[i].health}\n {container.enemies[i].speed}\n {container.enemies[i].damage}");

            enemyTypes[i].enemyName = container.enemies[i].enemyName;
            enemyTypes[i].description = container.enemies[i].description;
            enemyTypes[i].health = container.enemies[i].health;
            enemyTypes[i].speed = container.enemies[i].speed;
            enemyTypes[i].damage = container.enemies[i].damage;

            foreach(Sprite sprite in sprites)
            {
                if (sprite.name == container.enemies[i].spriteName)
                { 
                    enemyTypes[i].spriteName = sprite.name;
                    enemySprites.Add(enemyTypes[i].enemyName, sprite);
                }
            }
        }

        Debug.Log("Loading finished!");
        
    }

    private void LoadPlayers()
    {
        Debug.Log("Loading players!");
        TextAsset a = Resources.Load<TextAsset>("PlayerData");
        string json = a.text;

        //Debug.Log(json);
        CharacterContainer containerp = FromJson<CharacterContainer>(json);
        //Debug.Log(containerp.characters.Count);
        Sprite[] sprites = Resources.LoadAll<Sprite>("Sprites");

        for (int i = 0; i < containerp.characters.Count; i++)
        {
            CharacterData element = new CharacterData();
            /*Debug.Log($"{container.characters[i].characterName} \n{container.characters[i].description}\n {container.characters[i].maxHealth}\n {container.characters[i].speed}\n " +
                $"{container.characters[i].damage_mp} \n {container.characters[i].regen} \n {container.characters[i].startWeapon}");*/

            element.name = containerp.characters[i].name;
            element.description = containerp.characters[i].description;
            element.maxHealth = containerp.characters[i].maxHealth;
            element.speed = containerp.characters[i].speed;
            element.damage_mp = containerp.characters[i].damage_mp;
            element.regen = containerp.characters[i].regen;
            element.startWeapon = containerp.characters[i].startWeapon;

            foreach (Sprite sprite in sprites)
            {
                if (sprite.name == containerp.characters[i].spriteName)
                {
                    element.spriteName = sprite.name;
                    Debug.Log(element.name);
                    playerSprites.Add(element.name, sprite);
                }
            }

            charactersTypes.Add(element);

        }
        onPlayerLoadFinished?.Invoke();
        Debug.Log("Loading (Players) finished!");
    }
    private void OnApplicationQuit()
    {
        Resources.UnloadUnusedAssets();       
    }
}

