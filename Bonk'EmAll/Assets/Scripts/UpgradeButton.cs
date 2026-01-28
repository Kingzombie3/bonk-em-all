using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] public TMP_Text title;
    [SerializeField] public TMP_Text description;
    [SerializeField] public TMP_Text status;
    private float value;
    private string desc;
    //[SerializeField] private PlayerController _player;
    private void Start()
    {

    }

    public static Action HideMenu;
    //public static Action<string> HideMenu_GotNew; //какое новое оружие получил
    public static Action<string> NewWeapon;
    public static Action<string, string, float> UpgradeWeapon; //оружие, характеристика, число характеристики
    // Update is called once per frame
    private void Update()
    {
        
    }

    public void SetInfo(string _title, string _desc, string _status)
    {
        title.text = _title;
        description.text = _desc;
        desc = _desc;
        status.text = _status;

        if (_status != "Новое!")
        switch (_title) //чо за оружие
        {
            case "Снаряд":
                switch (description.text) //чо за улучшение
                {
                    case "Скорость снаряда":
                        value = 0.2f;
                        description.text += $" + {value}";
                        break;
                    case "Увеличение урона":
                        value = 2;
                        description.text += $" + {value}";
                        break;
                    case "Перезарядка":
                        value = 0.1f;
                        description.text += $" + {value}";
                        break;
                }
                break;
            case "Аура":
                switch (description.text) //чо за улучшение
                    {
                    case "Размер":
                        value = 0.5f;
                        description.text += $" + {value}";
                        break;
                    case "Частота":
                        value = 0.5f;
                        description.text += $" + {value}";
                        break;
                    case "Урон":
                        value = 1.5f;
                        description.text += $" + {value}";
                        break;
                }
                break;
            case "Огненный шар":
                switch (description.text) //чо за улучшение
                    {
                    case "Количество шаров":
                        value = 1f;
                        description.text += $" + {value}";
                        break;
                    case "Скорость вращения":
                        value = 5f;
                        description.text += $" + {value}";
                        break;
                    case "Урон":
                        value = 2f;
                        description.text += $" + {value}";
                        break;
                    case "Радиус":
                        value = 5f;
                        description.text += $" + {value}";
                        break;
                }
                break;
        } 
    }

    public void DoUpgrade()
    {
        if (status.text == "Новое!")
        {
            NewWeapon?.Invoke(title.text);
        }
        else
        {
            UpgradeWeapon?.Invoke(title.text, desc, value);
        }

        HideMenu?.Invoke();
    }
}
