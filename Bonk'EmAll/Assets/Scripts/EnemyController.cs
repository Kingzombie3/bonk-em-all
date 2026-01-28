using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{

    private Transform player; // Трансформ игрока

    [SerializeField] public EnemyScriptable enemyData;

    public float speed;
    public float damage;
    public float maxHealth;
    public float health;
    //public float regen;
    private SpriteRenderer _rend;
    [SerializeField] private GameObject xp, bonk_cloud;
    [SerializeField] private Material white;
    private Material normalMaterial;

    private void Start()
    {
        //Debug.Log(GameController.seconds);
        //double a = GameController.seconds / 120;
        //var mult = Math.Pow(GameController.seconds, 2);
        maxHealth = (float)Math.Round(enemyData.health * Math.Pow(2f, (float)GameController.seconds / 120),2);
        health = maxHealth;
        damage = (float)Math.Round(enemyData.damage * Math.Pow(1.1f, (float)GameController.seconds / 60),2);
        speed = enemyData.speed;

        player = GameObject.FindGameObjectWithTag("Player").transform;
        _rend = GetComponent<SpriteRenderer>();

        var _col = GetComponent<BoxCollider2D>();

        normalMaterial = _rend.material;

        try
        {
            _rend.sprite = GameController.enemySprites[enemyData.enemyName];
        }
        catch (KeyNotFoundException e)
        {
            Debug.LogWarning($"{enemyData.enemyName} NO FOUND!!!!!");
        }

        switch (enemyData.enemyName)
        {
            case "Cactus":
                _col.size = new Vector2(20, 21);
                break;
            case "Snake":
                _col.size = new Vector2(20, 18);
                break;
            case "Cactus Great":
                transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
                _col.size = new Vector2(20, 21);
                break;
            default:
                _col.size = new Vector2(20, 20); 
                break;
        }
    }

    private void Update()
    {
        if (player != null)
        {
            // Вычисляем направление к игроку
            Vector2 direction = (Vector2)(player.position - transform.position);
            direction.Normalize();

            // Двигаемся к игроку
            GetComponent<Rigidbody2D>().velocity = direction * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("bullet"))
        {
            health -= collision.gameObject.GetComponent<Projectile>().damageFact * PlayerController.damage_mp;
            StartCoroutine(ChangeMaterialOnDamage());
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("aura"))
        {
            //Debug.Log("aura");
            float rt = collision.GetComponent<AuraWeapon>().rate;
            float dmg = collision.GetComponent<AuraWeapon>().damage;
            StartCoroutine(ChangeMaterialOnDamage());
            StartCoroutine(GetAuraDamage(rt, dmg));
        }

        if (collision.gameObject.CompareTag("fireball"))
        {
            Debug.Log("hit by fireball");
            StartCoroutine(ChangeMaterialOnDamage());
            health -= collision.gameObject.GetComponentInParent<Fireball_aura>().damage * PlayerController.damage_mp;
        }

        if (health <= 0) OnDeath();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("aura"))
        {
            StopCoroutine(GetAuraDamage(0,0));
        }
    }

    private void OnDeath()
    {
        Instantiate(xp, transform.position, Quaternion.identity);
        Instantiate(xp, new Vector3 (transform.position.x + 1, transform.position.y + 1, transform.position.z), Quaternion.identity);
        Instantiate(xp, new Vector3(transform.position.x - 1, transform.position.y - 1, transform.position.z), Quaternion.identity);
        Instantiate(bonk_cloud, transform.position, Quaternion.identity);
        StopCoroutine(GetAuraDamage(0, 0));
        Destroy(gameObject);
    }

    private IEnumerator GetAuraDamage(float rate, float damage)
    {
        health -= damage * PlayerController.damage_mp;
        StartCoroutine(ChangeMaterialOnDamage());
        if (health <= 0)
        {
            OnDeath();
            StopCoroutine(GetAuraDamage(0, 0));
        }
        yield return new WaitForSeconds(1 / rate);
        StartCoroutine(GetAuraDamage(rate, damage));
    }

    private IEnumerator ChangeMaterialOnDamage()
    {
        _rend.material = white;
        yield return new WaitForSeconds(0.2f);
        _rend.material = normalMaterial;
    }
}
