using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AuraWeapon : MonoBehaviour
{
    public float size = 1;
    public float rate = 2;
    public float damage = 0;

    public int level = 0;
    void Start()
    {
        LevelUp(1, 2, 2);
    }

    public void LevelUp(float valSize, float valRate, float valDmg)
    {
        size += valSize;
        rate += valRate;
        damage += valDmg;
        level++;

        transform.localScale = new Vector3(size, size, size);
    }
}
