using System;

class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        if(args.Length > 0 && int.TryParse(args[0], out int seed))
        {
            random = new Random(seed);
        }

        int failCount = 0;
        string playerJob;
        int playerMaxHP;
        int playerDamage;

        string monsterName;
        int monsterMaxHP;
        int monsterDamage;
        int monsterAttackCount = 0;

        string statusName;
        int statusTurn = 0;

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

        while (true)
        {
            ShowMonsterMenu();
            string? monsterChoice = Console.ReadLine();

            switch (monsterChoice)
            {
                case "1":
                    monsterName = "고블린";
                    statusName = "중독";
                    monsterMaxHP = 80;
                    monsterDamage = 8;
                    break;

                case "2":
                    monsterName = "오크";
                    statusName = "약화";
                    monsterMaxHP = 100;
                    monsterDamage = 10;
                    break;

                case "3":
                    monsterName = "드래곤";
                    statusName = "화상";
                    monsterMaxHP = 120;
                    monsterDamage = 12;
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
        int monsterHP = monsterMaxHP;

        while (CheckBattle(playerHP, monsterHP) == false)
        {
            ShowStatus(playerJob, playerHP, playerMaxHP, monsterName, monsterHP, monsterMaxHP);
            Console.WriteLine($"몬스터의 다음 공격: {monsterAttackCount + 1}회차");
            if(statusTurn > 0)
            {
                Console.WriteLine($"상태이상: {statusName} ({statusTurn}턴 남음)");
            }
            if((monsterAttackCount + 1) % 3 == 0)
            {
                Console.WriteLine($"이번 공격에 {statusName} 효과가 있습니다. 방어하면 막을 수 있습니다.");
            }
            ShowMenu();

            string? choice = Console.ReadLine();
            bool isDefending = false;

            switch (choice)
            {
                case "1":
                    int attackDamage = playerDamage;
                    if(statusTurn > 0 && statusName == "약화")
                    {
                        attackDamage = attackDamage * 2/3;
                    }
                    monsterHP = PlayerAttack(monsterHP, attackDamage, playerJob, random, ref failCount);
                    break;

                case "2":
                    isDefending = true;
                    break;

                case "3":
                    playerHP = Heal(playerHP, playerMaxHP, healAmount);
                    if(statusTurn > 0)
                    {
                        statusTurn = 0;
                        Console.WriteLine($"{statusName} 상태가 해제되었습니다.");
                    }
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

            // 이전에 걸린 상태이상만 처리한다.
            if(statusTurn > 0)
            {
                playerHP = ApplyStatus(playerHP, statusName);
                statusTurn--;
                if(playerHP == 0)
                {
                    break;
                }
                if(statusTurn == 0)
                {
                    Console.WriteLine($"{statusName} 상태가 해제되었습니다.");
                }
            }

            monsterAttackCount++;
            int receivedDamage = MonsterAttack(monsterName, monsterHP, monsterMaxHP, monsterDamage, monsterAttackCount);
            if(isDefending)
            {
                receivedDamage = Defend(receivedDamage);
            }

            Console.WriteLine($"플레이어가 {receivedDamage}의 피해를 받았습니다.");
            playerHP = Attack(playerHP, receivedDamage);

            if(playerHP > 0 && monsterAttackCount % 3 == 0)
            {
                if(isDefending)
                {
                    Console.WriteLine($"{statusName} 효과를 막았습니다.");
                }
                else
                {
                    statusTurn = GetStatusTurn(statusName);
                    Console.WriteLine($"{statusName} 상태가 되었습니다. ({statusTurn}턴)");
                }
            }
        }

        ShowStatus(playerJob, playerHP, playerMaxHP, monsterName, monsterHP, monsterMaxHP);

        if (monsterHP == 0)
        {
            Console.WriteLine("전투 종료! 플레이어 승리");
        }
        else
        {
            Console.WriteLine("전투 종료! 몬스터 승리");
        }
    }

    static int PlayerAttack(int monsterHP, int playerDamage, string playerJob, Random random, ref int failCount)
    {
        switch (playerJob)
        {
            case "전사":
                Console.WriteLine("검으로 공격했습니다.");
                monsterHP = CriticalAttack(monsterHP, playerDamage, random, ref failCount);
                break;

            case "마법사":
                Console.WriteLine("화염구로 공격했습니다.");
                monsterHP = CriticalAttack(monsterHP, playerDamage, random, ref failCount);
                break;

            case "궁수":
                for (int i = 1; i <= 2; i++)
                {
                    Console.WriteLine($"{i}번째 화살을 발사했습니다.");
                    monsterHP = CriticalAttack(monsterHP, playerDamage, random, ref failCount);
                    if(monsterHP == 0)
                    {
                        break;
                    }
                }
                break;
        }
        return monsterHP;
    }

    static int CriticalAttack(int monsterHP, int damage, Random random, ref int failCount)
    {
        // 장기 평균 치명타 확률을 20%로 맞추기 위한 PRD 보정 상수
        const double C = 0.05570404294978186;
        double chance = (failCount + 1) * C;
        if(chance > 1)
        {
            chance = 1;
        }

        if(random.NextDouble() < chance)
        {
            damage *= 2;
            failCount = 0;
            Console.WriteLine("치명타!");
        }
        else
        {
            failCount++;
        }

        Console.WriteLine($"몬스터에게 {damage}의 피해를 입혔습니다.");
        return Attack(monsterHP, damage);
    }

    static int MonsterAttack(string monsterName, int monsterHP, int monsterMaxHP, int damage, int attackCount)
    {
        switch (monsterName)
        {
            case "고블린":
                Console.WriteLine("고블린이 단검으로 공격했습니다.");
                break;

            case "오크":
                if(monsterHP <= monsterMaxHP/2)
                {
                    damage += 4;
                    Console.WriteLine("오크가 분노하여 도끼를 휘둘렀습니다.");
                }
                else
                {
                    Console.WriteLine("오크가 도끼로 공격했습니다.");
                }
                break;

            case "드래곤":
                if(attackCount % 3 == 0)
                {
                    damage += 8;
                    Console.WriteLine("드래곤이 불을 뿜었습니다.");
                }
                else
                {
                    Console.WriteLine("드래곤이 발톱으로 공격했습니다.");
                }
                break;
        }
        return damage;
    }

    static int GetStatusTurn(string statusName)
    {
        if(statusName == "중독")
        {
            return 3;
        }
        return 2;
    }

    static int ApplyStatus(int playerHP, string statusName)
    {
        int damage = 0;
        if(statusName == "중독")
        {
            damage = 3;
        }
        else if(statusName == "화상")
        {
            damage = 6;
        }

        if(damage > 0)
        {
            Console.WriteLine($"{statusName} 피해: {damage}");
            playerHP = Attack(playerHP, damage);
        }
        return playerHP;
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

    static void ShowMonsterMenu()
    {
        Console.WriteLine("상대할 몬스터를 선택하세요.");
        Console.WriteLine("몬스터는 3번째 공격마다 상태이상을 부여합니다.");
        Console.WriteLine("1. 고블린 (단검, 중독 3턴 동안 매 턴 피해 3)");
        Console.WriteLine("2. 오크 (체력이 절반 이하일 때 분노, 약화 2턴 동안 공격력 2/3)");
        Console.WriteLine("3. 드래곤 (3회마다 화염 공격, 화상 2턴 동안 매 턴 피해 6)");
    }

    static void ShowStatus(string playerJob, int playerHP, int playerMaxHP, string monsterName, int monsterHP, int monsterMaxHP)
    {
        Console.WriteLine($"직업: {playerJob}");
        Console.WriteLine($"플레이어 체력: {playerHP}/{playerMaxHP}");
        Console.WriteLine($"몬스터 체력: {monsterHP}/{monsterMaxHP} ({monsterName})");
    }

    static void ShowMenu()
    {
        Console.WriteLine("1. 공격\n2. 방어 (피해 절반, 새 상태이상 방지)\n3. 회복 (체력 +20, 현재 상태이상 해제)");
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
