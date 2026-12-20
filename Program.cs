
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("================================");
        Console.WriteLine("       КОСМИЧЕСКИЙ ПАТРУЛЬ");
        Console.WriteLine("================================");
        Console.WriteLine("Добро пожаловать в игру!");
        Console.WriteLine();

        int day = 1;
        int health = 100;
        int energy = 100;
        int ammo = 10;
        int credits = 50;

        bool running = true;

        Random random = new Random();

        while (running)
        {
            ShowState(day, health, energy, ammo, credits);

            Console.WriteLine();
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Патрулировать сектор");
            Console.WriteLine("2. Атаковать врага");
            Console.WriteLine("3. Починить корабль");
            Console.WriteLine("4. Восстановить энергию");
            Console.WriteLine("5. Посмотреть инвентарь");
            Console.WriteLine("6. Посмотреть карту");
            Console.WriteLine("0. Выйти из игры");

            int choice = ReadChoice();

            switch (choice)
            {
                case 1:
                    if (energy >= 10)
                    {
                        energy -= 10;

                        int found = random.Next(5, 21);
                        credits += found;

                        Console.WriteLine("Вы патрулируете сектор.");
                        Console.WriteLine("Найдено кредитов: " + found);

                        // Поиск патронов
                        int chance = random.Next(1, 101);

                        if (chance <= 50)
                        {
                            int foundAmmo = random.Next(1, 6);
                            ammo += foundAmmo;

                            Console.WriteLine("Вы нашли патроны!");
                            Console.WriteLine("Подобрано патронов: " + foundAmmo);
                            Console.WriteLine("Всего патронов: " + ammo);
                        }
                        else
                        {
                            Console.WriteLine("Патроны не найдены.");
                        }

                        int damage = random.Next(0, 16);
                        health -= damage;

                        if (damage > 0)
                        {
                            Console.WriteLine("Враг атаковал ваш корабль!");
                            Console.WriteLine("Получено урона: " + damage);
                        }
                        else
                        {
                            Console.WriteLine("В секторе спокойно.");
                        }

                        day++;
                    }
                    else
                    {
                        Console.WriteLine("Недостаточно энергии!");
                    }
                    break;

                case 2:
                    if (ammo > 0)
                    {
                        ammo--;

                        int damage = random.Next(10, 31);

                        Console.WriteLine("Вы атаковали врага!");
                        Console.WriteLine("Нанесено урона: " + damage);
                        Console.WriteLine("Осталось патронов: " + ammo);

                        day++;
                    }
                    else
                    {
                        Console.WriteLine("У вас закончились патроны!");
                    }
                    break;

                case 3:
                    if (credits >= 20)
                    {
                        credits -= 20;
                        health += 30;

                        health = ClampStat(health, 100);

                        Console.WriteLine("Корабль успешно отремонтирован!");
                        Console.WriteLine("Здоровье: " + health);

                        day++;
                    }
                    else
                    {
                        Console.WriteLine("Недостаточно кредитов для ремонта!");
                    }
                    break;

                case 4:
                    energy += 30;

                    energy = ClampStat(energy, 100);

                    Console.WriteLine("Энергия восстановлена!");
                    Console.WriteLine("Энергия: " + energy);

                    day++;
                    break;

                case 5:
                    ShowInventory(ammo, credits);
                    break;

                case 6:
                    DrawMap();
                    break;

                case 0:
                    running = false;
                    Console.WriteLine("Вы вышли из игры.");
                    break;

                default:
                    Console.WriteLine("Неверный выбор. Попробуйте ещё раз.");
                    break;
            }

            if (health <= 0)
            {
                Console.WriteLine();
                Console.WriteLine("Ваш корабль уничтожен!");
                Console.WriteLine("Игра окончена.");
                running = false;
            }

            if (running)
            {
                Console.WriteLine();
                Console.WriteLine("Нажмите Enter, чтобы продолжить...");
                Console.ReadLine();
            }
        }

        Console.WriteLine();
        Console.WriteLine("Спасибо за игру!");
    }

    static void ShowState(int day, int health, int energy, int ammo, int credits)
    {
        Console.WriteLine();
        Console.WriteLine("---------- СОСТОЯНИЕ ----------");
        Console.WriteLine("День: " + day);
        Console.WriteLine("Здоровье: " + health);
        Console.WriteLine("Энергия: " + energy);
        Console.WriteLine("Патроны: " + ammo);
        Console.WriteLine("Кредиты: " + credits);
        Console.WriteLine("-------------------------------");
    }

    static int ClampStat(int value, int max)
    {
        if (value > max)
        {
            value = max;
        }

        if (value < 0)
        {
            value = 0;
        }

        return value;
    }

    static void ShowInventory(int ammo, int credits)
    {
        string[] inventory =
        {
            "Бластер",
            "Ремонтный набор",
            "Энергетическая батарея"
        };

        Console.WriteLine();
        Console.WriteLine("---------- ИНВЕНТАРЬ ----------");

        for (int i = 0; i < inventory.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + inventory[i]);
        }

        Console.WriteLine("Патроны: " + ammo);
        Console.WriteLine("Кредиты: " + credits);
        Console.WriteLine("-------------------------------");
    }

    static void DrawMap()
    {
        char[,] map =
        {
            { '#', '#', '#', '#', '#' },
            { '#', 'S', '.', '.', '#' },
            { '#', '.', 'E', '.', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };

        Console.WriteLine();
        Console.WriteLine("---------- КАРТА ----------");

        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                Console.Write(map[i, j] + " ");
            }

            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("S - Ваш корабль");
        Console.WriteLine("E - Враг");
        Console.WriteLine(". - Космос");
        Console.WriteLine("# - Граница карты");
    }

    static int ReadChoice()
    {
        Console.Write("Ваш выбор: ");

        int choice;

        while (!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("Введите число!");
            Console.Write("Ваш выбор: ");
        }

        return choice;
    }
}
