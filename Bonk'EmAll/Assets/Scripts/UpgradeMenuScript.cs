using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class UpgradeMenu : MonoBehaviour
{
    // Оружия и улучшения (можно расширить список по мере необходимости)
    public List<string> weapons = new List<string>() {"Снаряд","Аура","Огненный шар"};
    public List<string> avaibleWeapons;
    public List<string> weapons_descriptions = new List<string>() { "Магическая пуля, летящая прямо во врага", "Защитное поле с хорошим радиусом", "Смертельные горячие штучки, вращающиеся вокруг вас" };
    //public List<List<string>> weaponImprovements = new List<List<string>>();

    private Dictionary<string, List<string>> weapon_data = new Dictionary<string, List<string>>();
    /*{
        {"Скорость снаряда", "Увеличение урона", "Перезарядка"},
        {"Размер", "Частота", "Урон"},
        {"Количество шаров", "Скорость вращения", "Урон"}
    }*/

    // Кнопки улучшайзера
    public UpgradeButton[] upgradeButtons = new UpgradeButton[3];

    [SerializeField] private PlayerController _player;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    void Start()
    {
        UpgradeButton.HideMenu += HideMenu;
        PlayerController.onLevelUp += ShowMenu;
        HideMenu();
        InstantiateLists();        
        //Invoke(nameof(ShowMenu),0.02f);
        
    }

    private void OnDestroy()
    {
        PlayerController.onLevelUp -= ShowMenu;
        UpgradeButton.HideMenu -= HideMenu;
    }
    private void InstantiateLists()
    {
        avaibleWeapons = weapons;

        //weaponImprovements.Add(new List<string>() {"Скорость снаряда", "Увеличение урона", "Перезарядка"}); //
        weapon_data.Add("Снаряд", new List<string> { "Скорость снаряда", "Увеличение урона", "Перезарядка" });
        weapon_data.Add("Аура", new List<string> { "Размер", "Частота", "Урон" });
        weapon_data.Add("Огненный шар", new List<string> { "Количество шаров", "Скорость вращения", "Урон", "Радиус"});
    }

    private void ShowMenu()
    {
        Time.timeScale = 0;
        gameObject.SetActive(true);
        GenerateOptions();
    }

    private void HideMenu()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f; // Продолжаем игру
    }
    public void GenerateOptions()
    {

        // Генерация вариантов улучшений исходя из текущих оружий игрока
        //int numChoices = Mathf.Min(3, avaibleWeapons.Count);
        List<string> avaibleWeapons_n = new List<string>();
        List<string> avaibleDescr_n = new List<string>();

        foreach (string elem in avaibleWeapons)
        {
            avaibleWeapons_n.Add(elem);
        }
        //список оружий для генерации
        foreach (string elem in weapons_descriptions)
        {
            avaibleDescr_n.Add(elem);
        }
        
        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            string choiceTitle;
            string choiceDescription;
            string status;

            var a = Random.Range(0, avaibleWeapons_n.Count); //берем случайное оружие

            if (HasWeapon(avaibleWeapons_n[a])) //если оружие есть у игрока
            {
                List<string> list = weapon_data[avaibleWeapons_n[a]];
                var upgradeIndex = Random.Range(0, list.Count);
                choiceTitle = avaibleWeapons_n[a];
                choiceDescription = list[upgradeIndex];
                status = "";
            }
            else //иначе. если оружия нет
            {

                choiceTitle = avaibleWeapons_n[a];
                choiceDescription = avaibleDescr_n[a];
                status = "Новое!";
                
            }
            avaibleWeapons_n.RemoveAt(a);
            avaibleDescr_n.RemoveAt(a);

            upgradeButtons[i].SetInfo(choiceTitle, choiceDescription, status);
        }

        
        avaibleWeapons_n.Clear();
        //avaibleWeapons_n = null;
        GC.Collect();
    }

    private bool HasWeapon(string weapon)
    {
        bool result = false;
        switch (weapon)
        {
            case "Снаряд":
                result = _player.hasBullet;
                break;
            case "Аура":
                result = _player.hasAura;
                break;
            case "Огненный шар":
                result = _player.hasFireball;
                break;
            default:
                Debug.LogWarning($"{weapon} не найдено... Добавьте в скрипте");
                break;
        }
        return result;
    }

    
}

