using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Cinemachine.DocumentationSortingAttribute;

public class XPbar : MonoBehaviour
{
    private RawImage experienceBarImage;      // Полоска опыта (визуально видимый компонент)
    private Slider _slider; // 
    public Color defaultColor = new Color(0f, 1f, 0f); // Основной цвет полосы
    public Color filledColor = new Color(1f, 1f, 0f); // Цвет полной полосы

    [SerializeField] private float currentExperience; // Текущий опыт
    [SerializeField] private float maxExperience;     // Максимальное количество опыта до повышения уровня
    [SerializeField] private PlayerController _player;

    void Start()
    {
        PlayerController.onXPgained += UpdateExperience;
        PlayerController.onLevelUp += OnLevelUp;
        experienceBarImage = GetComponent<RawImage>();
        _slider = GetComponent<Slider>();
        currentExperience = _player.xp;
        maxExperience = 5;
        //ResetExperience();
    }


    private void OnDestroy()
    {
        PlayerController.onXPgained -= UpdateExperience;
        PlayerController.onLevelUp -= OnLevelUp;
    }

    private void FixedUpdate()
    {
        /*if (currentExperience >= maxExperience)
        {
            OnLevelUp(); // Уровень повышен — показываем интерфейс улучшений
        }
        else
        {
            FillBar(); // Просто обновляем полоску опыта
        }*/
    }
    public void UpdateExperience()
    {
        currentExperience = _player.xp;

        FillBar(); // Просто обновляем полоску опыта
    }

    /// <summary>
    /// Плавно изменяет длину полоски опыта соответственно накопленному опыту.
    /// </summary>
    private void FillBar()
    {
        float fillAmount = currentExperience / maxExperience;
        //float fillAmount = Mathf.Clamp01(currentExperience / maxExperience);

        _slider.value = fillAmount * 100;

        if (currentExperience >= maxExperience) ResetExperience();
    }

    /// <summary>
    /// Действия при повышении уровня персонажа.
    /// </summary>
    private void OnLevelUp()
    {
        maxExperience = _player.level * 5 + 5;
        currentExperience -= maxExperience; // Убираем избыток опыта
        FillBar();
        ShowUpgradeOptions();              // Показываем игроку выбор улучшений
        //SetFilledColor();                  // Временная смена цвета полосы
        //Invoke("ResetColor", 1f);          // Возвращаем исходный цвет спустя 2 секунды
    }

    /// <summary>
    /// Открывает интерфейс выбора улучшения персонажа.
    /// </summary>
    private void ShowUpgradeOptions()
    {
        Debug.Log("Выберите одно из предложенных улучшений!");
        // Здесь помещаете ваш код для отображения окна выбора улучшений
    }

    /// <summary>
    /// Устанавливает временной цвет полоски опыта.
    /// </summary>
    private void SetFilledColor()
    {
        experienceBarImage.color = filledColor;
    }

    /// <summary>
    /// Восстанавливает изначальный цвет полоски опыта.
    /// </summary>
    private void ResetColor()
    {
        experienceBarImage.color = defaultColor;
    }

    /// <summary>
    /// Сбрасывает начальные значения опыта.
    /// </summary>
    public void ResetExperience()
    {
        currentExperience = 0f;
        //maxExperience = 100f; // Начальная цель опыта
        //experienceBarImage.color = defaultColor;
        _slider.value = 0;
    }
}
