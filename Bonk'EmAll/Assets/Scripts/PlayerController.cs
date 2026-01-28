using System.Collections;
using UnityEngine;
using UnityEngine.U2D;
using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using Unity.VisualScripting;
using Object = UnityEngine.Object;

public class PlayerController : MonoBehaviour
{
    //[SerializeField] private CharacterData characterData;
    //private Transform playerTransform;       
    private Animator animator;

    //public static Object objectToLoad;

    public GameObject bullet;    // Снаряд, загружаемый из ресурсов
    public GameObject aura; //Аура, также из ресурсов  
    [SerializeField] public GameObject fireball_aura; //Огненные шары прикреплены сразу

    private Projectile _bullet;
    private AuraWeapon _aura;
    private Fireball_aura _fireball_aura;

    public float speed;
    public static float damage_mp;
    public float maxHealth;
    public float health;
    public float regen;

    private Vector3 moveVector;
    

    [SerializeField] public float xp = 0;
    [SerializeField] public int xp_need = 5;
    [SerializeField] public int level = 0;

    private Rigidbody2D _rb;

    private SpriteRenderer _sprite;
    [SerializeField] private Material white;
    private Material normalMaterial;

    private bool isInvis;
    public bool hasBullet, hasAura, hasFireball = false;
    private bool isAlive;

    [SerializeField] public List<GameObject> listEnemies = new List<GameObject>();

    public static Action onXPgained, onLevelUp, onDeath;

    private void Awake()
    {
        fireball_aura.SetActive(false);
        UpgradeButton.NewWeapon += AddNewWeapon;
        UpgradeButton.UpgradeWeapon += UpgradeWeapon;
        GameController.onPlayerLoadFinished += SetCharacterData;
    }
    private void Start()
    {
        

        

        //hasBullet = true; //это единственное стартовое оружие пока что!
        isAlive = true;
        isInvis = false;
        level = 0;
        xp = 0;
        
        //bulletStart = new Vector3(transform.position.x + 4, transform.position.y + 4, -2); //позиция пули при встреле
        //Instantiate(bullet, , Quaternion.identity);
        //playerTransform = transform;
        //animator = GetComponent<Animator>();

        
        _rb = GetComponent<Rigidbody2D>();
        normalMaterial = _sprite.material;

        //SpawnBulletWeapon(); //стартовое оружие это снаряд

        //SpawnAura();
        //SpawnFireballs();

        //_bullet.LevelUp(1,5,1.5f);
        
        StartCoroutine(Regeneration(0)); //корутина регенерации
    }

    private void OnDestroy()
    {
        UpgradeButton.NewWeapon -= AddNewWeapon;
        UpgradeButton.UpgradeWeapon -= UpgradeWeapon;
        GameController.onPlayerLoadFinished -= SetCharacterData;
        //Resources.UnloadAsset();
        //Resources.UnloadAsset(aura);
    }

    private void Update()
    {
        Move();
        //AttackEnemiesInRange();

        if (Input.GetAxis("Horizontal") != 0)
        {
            Vector2 dir = transform.right * Input.GetAxis("Horizontal");
            _sprite.flipX = dir.x < 0.0f;
        }

        
    }

    private void FixedUpdate()
    {
        FindEnemies();
    }

    
    private IEnumerator Regeneration(int num)
    {
        yield return new WaitForSeconds(0.2f);

        if (health < maxHealth)
        {
            health += regen / 300;
        }

        if (health > maxHealth)
        {
            health = maxHealth;
        }

        StartCoroutine(Regeneration(num+1));
        StopCoroutine(Regeneration(num));
    }

    private IEnumerator ChangeMaterialOnDamage()
    {
        isInvis = true;

        for (int i = 0; i < 4; i++)
        {
            _sprite.material = white;
            yield return new WaitForSeconds(0.1f);
            _sprite.material = normalMaterial;
            yield return new WaitForSeconds(0.1f);
        }

        isInvis = false;
    }

    // Перемещение персонажа
    private void Move()
    {
        
        //moveVector.Normalize();
        moveVector.x = Input.GetAxis("Horizontal");
        moveVector.y = Input.GetAxis("Vertical");
        moveVector.z = 0;

        transform.position = Vector3.MoveTowards(transform.position, transform.position + moveVector, 3 * speed * Time.deltaTime);

        

        //_rb.MovePosition(_rb.position + moveVector * speed * 50 * Time.deltaTime);
    }

    // Нахождение врагов и атака
    void FindEnemies()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, 130);

        listEnemies.Clear();

        foreach (Collider2D col in hitColliders)
        {
            if (col.gameObject.CompareTag("enemy"))
            {
                listEnemies.Add(col.gameObject);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("enemy")) 
        { 
           
            if (!isInvis && isAlive)
            {
                Debug.Log("ауч");
                StartCoroutine(ChangeMaterialOnDamage());
                health -= collision.gameObject.GetComponent<EnemyController>().damage;
            }



        }

        if (health <= 0 && isAlive)
        {
            health = 0;
            Die();
        }
    }
    // Стрельба снарядом в указанную позицию
    private void Shoot()
    {
        if (listEnemies.Count == 0) return;
        GameObject enemy = listEnemies[Random.Range(0, listEnemies.Count)];
        if (enemy == null) return;
        Vector2 enemyPos = enemy.transform.position;
        
        GameObject projectile = Instantiate(bullet, new Vector3(transform.position.x, transform.position.y, 2), Quaternion.identity);

        
        Rigidbody2D pro_rb = projectile.GetComponent<Rigidbody2D>();
        if (enemy == null) return;
        Vector2 bulletPosition = projectile.transform.position; // позиция пули
        Vector2 enemyPosition = enemy.transform.position;     // позиция врага

        Vector2 directionToEnemy = enemyPosition - bulletPosition;

        float angleInDegrees = Mathf.Atan2(directionToEnemy.y, directionToEnemy.x) * Mathf.Rad2Deg;

        projectile.transform.localRotation = Quaternion.Euler(0, 0, angleInDegrees);
        
        pro_rb.AddForce(directionToEnemy.normalized * projectile.GetComponent<Projectile>().speed, ForceMode2D.Impulse); //5 это скорость снаряда, подтягивать потом
    }

    private void SpawnAura()
    {
        aura = Instantiate(Resources.Load("wizard_aura") as GameObject, new Vector3(transform.localPosition.x, transform.localPosition.y - 9.34f, 2), Quaternion.identity, transform);
        hasAura = true;
        _aura = aura.GetComponent<AuraWeapon>();
    }
    private void SpawnFireballs()
    {
        fireball_aura.SetActive(true);
        hasFireball = true;
        _fireball_aura = fireball_aura.GetComponent<Fireball_aura>();
    }
    private IEnumerator FireDelay()
    {
        yield return new WaitForSeconds(_bullet.reload);

        for (int i = 0; i < 1; i++)
        {
            //yield return new WaitForSeconds(0.2f);
            Shoot();
        }
        
        StartCoroutine(FireDelay());
    }

    private void SpawnBulletWeapon()
    {    
        bullet = (GameObject)Resources.Load("wiz_bullet");
        
        hasBullet = true;
        _bullet = bullet.GetComponent<Projectile>();
        _bullet.LevelUp(1, 5, -1.5f);
        StartCoroutine(FireDelay());
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("xp"))
        {
            xp++;
            onXPgained?.Invoke();
            if (xp >= xp_need) LevelUp();
            Destroy(collision.gameObject);
        }
    }

    private void SetCharacterData()
    {
        _sprite = GetComponent<SpriteRenderer>();
        var gc = GameObject.Find("GameController").GetComponent<GameController>();

        Debug.Log("installing player data");
        int index = 0;
        //CharacterData arr = gc.charactersTypes[index];

        maxHealth = gc.charactersTypes[index].maxHealth;
        health = maxHealth;
        damage_mp = gc.charactersTypes[index].damage_mp;
        regen = gc.charactersTypes[index].regen;
        speed = gc.charactersTypes[index].speed;

        _sprite.sprite = gc.playerSprites[gc.charactersTypes[index].name];

        switch (gc.charactersTypes[index].startWeapon)
        {
            case "bullet":
                SpawnBulletWeapon();
                break;
            case "aura":
                SpawnAura();
                break;
            case "fireballs":
                SpawnFireballs();
                break;
        }
    }
    private void LevelUp()
    {   
        level++;
        xp -= xp_need;
        xp_need = level * 5 + 5;
        onLevelUp?.Invoke();
    }

    private void AddNewWeapon(string new_weapon)
    {
        switch (new_weapon)
        {
            case "Снаряд":
                SpawnBulletWeapon();
                break;
            case "Аура":
                SpawnAura();
                break;
            case "Огненный шар":
                SpawnFireballs();
                break;
        }
    }

    private void UpgradeWeapon(string weapon, string charac, float value)
    {
        switch (weapon) //чо за оружие
        {
            case "Снаряд":
                switch (charac) //чо за улучшение
                {
                    case "Скорость снаряда":
                        _bullet.LevelUp(value,0,0);
                        break;
                    case "Увеличение урона":
                        _bullet.LevelUp(0, value, 0);
                        break;
                    case "Перезарядка":
                        _bullet.LevelUp(0, 0, value);
                        break;
                }
                break;
            case "Аура":
                switch (charac) //чо за улучшение
                {
                    case "Размер":
                        _aura.LevelUp(value, 0, 0);
                        break;
                    case "Частота":
                        _aura.LevelUp(0, value, 0);
                        break;
                    case "Урон":
                        _aura.LevelUp(0, 0, value);
                        break;
                }
                break;
            case "Огненный шар":
                switch (charac) //чо за улучшение
                {
                    case "Количество шаров":
                        _fireball_aura.LevelUp((int)value, 0, 0, 0);
                        break;
                    case "Скорость вращения":
                        _fireball_aura.LevelUp(0, 0, value, 0);
                        break;
                    case "Урон":
                        _fireball_aura.LevelUp(0, 0, 0, value);
                        break;
                    case "Радиус":
                        _fireball_aura.LevelUp(0, value, 0, 0);
                        break;
                }
                break;
        }

        Debug.Log($"У {weapon} улучшено {charac} на {value}");
    }

    private void Die()
    {
        _sprite.material = normalMaterial;
        isAlive = false;
        Time.timeScale = 0;
        Debug.Log("u ded");
        onDeath?.Invoke();
    }
}

