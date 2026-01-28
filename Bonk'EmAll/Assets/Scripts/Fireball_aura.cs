using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fireball_aura : MonoBehaviour
{
    public GameObject fireballPrefab;    
    
    public int numberOfFireballs = 0;         
    public float rotationRadius = 0;            
    public float rotationSpeed = 0;
    public float damage = 0;
    //3, 30, 60, 3
    private int level = 0;
    private List<GameObject> fireballs = new List<GameObject>();
    //private float[] initialAngles;                

    void Start()
    {
        LevelUp(3, 30, 60, 3);
        StartCoroutine(FireballLoop());
    }

    void FixedUpdate()
    {
        transform.RotateAround(transform.position, Vector3.forward, Time.deltaTime * rotationSpeed);

    }

    void SpawnFireballs()
    {
        if (fireballPrefab == null || numberOfFireballs <= 0)
            return;

        //initialAngles = new float[numberOfFireballs];

        for (int i = 0; i < numberOfFireballs; i++)
        {
            // Расчёт начального угла для каждого шарика
            float angleInRadians = (i * Mathf.PI * 2f) / numberOfFireballs;
            //initialAngles[i] = angleInRadians;

            // Подготовка позиции шарика на окружности
            float xPos = transform.position.x + Mathf.Cos(angleInRadians) * rotationRadius;
            float yPos = transform.position.y + Mathf.Sin(angleInRadians) * rotationRadius;

            // Создаем шарик на сцене
            var instance = Instantiate(fireballPrefab, new Vector3(xPos, yPos, 0), Quaternion.Euler(new Vector3(0, 0, (i*(360/ numberOfFireballs)) % 360)), transform);
            fireballs.Add(instance.gameObject);
        }
    }

    private void ClearBalls()
    {
        foreach(var instance in fireballs)
        {
            Destroy(instance.gameObject);
        }

        fireballs.Clear();
    }

    private IEnumerator FireballLoop()
    {
        yield return new WaitForSeconds(4);
        SpawnFireballs();
        yield return new WaitForSeconds(6);
        ClearBalls();
        StartCoroutine(FireballLoop());
    }

    public void LevelUp(int num, float rotRadius, float rotSpeed, float dmg)
    {
        numberOfFireballs += num;
        rotationRadius += rotRadius;
        rotationSpeed += rotSpeed;
        damage += dmg;
        level++;
    }
}
