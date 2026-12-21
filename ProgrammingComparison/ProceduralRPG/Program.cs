using System;

class Program
{
    static void Main()
    {
        string playerJob;
        int playerMaxHP;
        int playerDamage;

        int monsterHP = 100;
        int monsterDamage = 10;

        int healAmount = 20;

        while (true)
        {
            ShowJobMenu();
            string? jobChoice = Console.ReadLine();

            switch (jobChoice)
            {
                case "1":
                    playerJob = "전사";
                    playerMaxHP = 100;
                    playerDamage = 15;
                    break;

                case "2":
                    playerJob = "마법사";
                    playerMaxHP = 80;
                    playerDamage = 20;
                    break;

                case "3":
                    playerJob = "궁수";
                    playerMaxHP = 90;
                    playerDamage = 9;
                    break;

                case null:
                    return;

                default:
                    Console.WriteLine("잘못된 입력입니다.");
                    continue;
            }
            break;
        }

        int playerHP = playerMaxHP;

        while (CheckBattle(playerHP, monsterHP) == false)
        {
            ShowStatus(playerJob, playerHP, playerMaxHP, monsterHP);
            ShowMenu();

            string? choice = Console.ReadLine();
            int receivedDamage = monsterDamage;

            switch (choice)
            {
                case "1":
                    monsterHP = PlayerAttack(monsterHP, playerDamage, playerJob);
                    break;

                case "2":
                    receivedDamage = Defend(monsterDamage);
                    break;

                case "3":
                    playerHP = Heal(playerHP, playerMaxHP, healAmount);
                    break;

                case null:
                    return;

                default:
                    Console.WriteLine("잘못된 입력입니다.");
                    continue;
            }

            if (monsterHP == 0)
            {
                break;
            }

            playerHP = Attack(playerHP, receivedDamage);
        }

        ShowStatus(playerJob, playerHP, playerMaxHP, monsterHP);

        if (monsterHP == 0)
        {
            Console.WriteLine("전투 종료! 플레이어 승리");
        }
        else
        {
            Console.WriteLine("전투 종료! 몬스터 승리");
        }
    }

    static int PlayerAttack(int monsterHP, int playerDamage, string playerJob)
    {
        switch (playerJob)
        {
            case "전사":
                Console.WriteLine("검으로 공격했습니다.");
                monsterHP = Attack(monsterHP, playerDamage);
                break;

            case "마법사":
                Console.WriteLine("화염구로 공격했습니다.");
                monsterHP = Attack(monsterHP, playerDamage);
                break;
            case "궁수":
                for (int i = 1; i <= 2; i++)
                {
                    Console.WriteLine($"{i}번째 화살을 발사했습니다.");
                    monsterHP = Attack(monsterHP, playerDamage);
                    if(monsterHP == 0)
                    {
                        break;
                    }
                }
                break;
        }
        return monsterHP;
    }

    static int Attack(int targetHP, int damage)
    {
        targetHP -= damage;
        if(targetHP < 0)
        {
            targetHP = 0;
        }
        return targetHP;
    }

    static int Defend(int damage)
    {
        damage = damage/2;

        return damage;
    }

    static int Heal(int hp, int maxHP, int healAmount)
    {
        hp += healAmount;
        if(hp > maxHP)
        {
            hp = maxHP;
        }
        return hp;
    }

    static void ShowJobMenu()
    {
        Console.WriteLine("직업을 선택하세요.");
        Console.WriteLine("1. 전사 (검)\n2. 마법사 (화염구)\n3. 궁수 (화살 2발)");
    }

    static void ShowStatus(string playerJob, int playerHP, int playerMaxHP, int monsterHP)
    {
        Console.WriteLine($"직업: {playerJob}");
        Console.WriteLine($"플레이어 체력: {playerHP}/{playerMaxHP}");
        Console.WriteLine($"몬스터 체력: {monsterHP}");
    }

    static void ShowMenu()
    {
        Console.WriteLine("1. 공격\n2. 방어\n3. 회복");
    }

    static bool CheckBattle(int playerHP, int monsterHP)
    {
        if(playerHP == 0 || monsterHP == 0)
        {
            return true;
        }
        return false;
    }
}
