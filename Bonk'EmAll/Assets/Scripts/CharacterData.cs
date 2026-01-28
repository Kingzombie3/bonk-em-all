using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CharacterData
{
    public string name;
    public string description;  
    public float maxHealth;
    public float speed;
    public float damage_mp;
    public float regen;
    public string spriteName;
    public string startWeapon;
}

[System.Serializable]
public class CharacterContainer
{
    public List<CharacterData> characters;
}
