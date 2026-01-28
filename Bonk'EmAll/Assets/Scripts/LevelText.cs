using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class LevelText : MonoBehaviour
{
    private TMP_Text _text;
    [SerializeField] private PlayerController _player;
    void Start()
    {
        PlayerController.onLevelUp += UpdateText;
        _text = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdateText()
    {
        _text.text = $"Уровень {_player.level}";
    }

    private void OnDestroy()
    {
        PlayerController.onLevelUp -= UpdateText;
    }
}
