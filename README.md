# bonk-em-all
VS-like game for test-task. Made in 5 days

**Приветствую!**
Чтобы запустить игру, загрузите её с [гугл диска](https://drive.google.com/file/d/1LI8CMWHFOTDkbiS2FEa9onNXadkXBFQA) и откройте BonkEmAll.exe.
Приложение предназначено для ОС Windows x64.

**Архитектура**

Unity 2023.1.14f1

Класс PlayerController реализует перемещение и автоматическую атаку игрока.
Класс GameController отвечает за инициализацию и спавн врагов

Характеристики персонажа игрока и врагов загружаются из PlayerData.json и EnemyData.json соотвественно

Для оружий реализованы отдельные классы Projectile, AuraWeapon и Fireball_aura


**В разработке использовался AI-инструменты для генерации кода.**

Я использовал Gigachat для следующих скриптов:

    UpgradeMenuScript.cs (метод GenerateOptions для генерации текста улучшений и их рандомного выбора)
    PlayerController.cs (для реализации методов Shoot)
    Fireball_aura.cs (метод SpawnFireballs)
    GameController.cs (для подсказок реализации метода LoadEnemies)

Большая часть сгенерированного кода подвергалась правкам.

_Т.к. это геймплей-прототип, в игре отсутствует звуковая система, меню и возможность выйти (используйте сочетание клавиш)_
