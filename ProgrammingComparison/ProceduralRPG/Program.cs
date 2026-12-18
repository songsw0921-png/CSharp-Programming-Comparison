using System;

class Program
{
    static void Main()
    {
        int playerHP = 100;
        int playerMaxHP = 100;
        int playerDamage = 15;

        int monsterHP = 100;
        int monsterDamage = 10;

        int healAmount = 20;

    while (CheckBattle(playerHP, monsterHP) == false)
    {
        ShowStatus(playerHP, monsterHP);
        ShowMenu();

        string? choice = Console.ReadLine();
        int receivedDamage = monsterDamage;

        switch (choice)
        {
            case "1":
                monsterHP = Attack(monsterHP, playerDamage);
                break;

            case "2":
                receivedDamage = Defend(monsterDamage);
                break;

            case "3":
                playerHP = Heal(playerHP, playerMaxHP, healAmount);
                break;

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

    ShowStatus(playerHP, monsterHP);

    if (monsterHP == 0)
    {
        Console.WriteLine("전투 종료! 플레이어 승리");
    }
    else
    {
        Console.WriteLine("전투 종료! 몬스터 승리");
    }
}

    static int Attack(int targetHP, int damage)
    {
        // 공격 처리
        targetHP -= damage;
        if(targetHP < 0)
        {
            targetHP = 0;
        }
        return targetHP;
    }

    static int Defend(int damage)
    {
        // 받는 피해량 감소 처리
        damage = damage/2;
        
        return damage;
    }

    static int Heal(int hp, int maxHP, int healAmount)
    {
        // 체력 회복 처리
        hp += healAmount;
        if(hp > maxHP)
        {
            hp = maxHP;
        }
        return hp;
    }

    static void ShowStatus(int playerHP, int monsterHP)
    {
        // 현재 체력 출력
        Console.WriteLine($"플레이어 체력: {playerHP}");
        Console.WriteLine($"몬스터 체력: {monsterHP}");
    }

    static void ShowMenu()
    {
        // 공격, 방어, 회복 선택지 출력
        Console.WriteLine("1. 공격\n2. 방어\n3. 회복");
    }

    static bool CheckBattle(int playerHP, int monsterHP)
    {
        // 전투 종료 여부 확인
        if(playerHP == 0 || monsterHP == 0)
        {
            return true;
        }
        return false;
    }
}