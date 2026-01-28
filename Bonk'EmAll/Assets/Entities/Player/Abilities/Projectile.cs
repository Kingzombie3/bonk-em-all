using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float size;
    public float speed;
    public float damage;
    public float reload;

    [SerializeField] public int level = 0;

    public float damageFact;

    [SerializeField] private GameObject particles;

    private void Awake()
    {
        particles.SetActive(false);
    }
    private void Start()
    { 

        damageFact = damage * PlayerController.damage_mp;

        if (gameObject.CompareTag("bullet"))
        {
            Destroy(gameObject, 5);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        
    }

    public void LevelUp(float valSpeed, float valDamage, float valReload)
    {
        //size += valSize;
        speed += valSpeed;
        damage += valDamage;
        reload -= valReload;
        level++;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("enemy"))
        {
            particles.SetActive(true);
            Destroy(transform);
        }
    }
}
