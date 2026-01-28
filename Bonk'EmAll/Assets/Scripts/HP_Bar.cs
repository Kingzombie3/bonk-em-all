using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HP_Bar : MonoBehaviour
{
    [SerializeField] private PlayerController _player;
    private float maxValue;
    private float value;

    private Slider _slider;
    void Start()
    {
        maxValue = _player.maxHealth;
        value = _player.health;
        _slider = GetComponent<Slider>();
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        float fillAmount = _player.health / _player.maxHealth;
        _slider.value = (fillAmount) * 100;
    }
}
