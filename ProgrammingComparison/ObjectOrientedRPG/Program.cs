using System;

class Character
{
    public int HP { get; protected set; }
    public int MaxHP { get; protected set; }
    public int Damage { get; protected set; }

    public Character(int maxHP, int damage)
    {
        // 초기 능력치 설정
        this.MaxHP = maxHP;
        this.Damage = damage;
        this.HP = maxHP;
    }

    public virtual void Attack(Character target)
    {
        target.TakeDamage(Damage);
    }

    public void TakeDamage(int damage)
    {
        // 자신의 체력 감소 처리
        HP -= damage;
        if(HP < 0)
        {
            HP = 0;
        }
    }

    public bool IsDead()
    {
        // 사망 여부 확인
        if(HP == 0)
        {
            return true;
        }
        return false;
    }
}

abstract class Player : Character
{
    public string Job { get; private set; }

    public Player(string job, int maxHP, int damage)
        : base(maxHP, damage)
    {
        this.Job = job;
    }

    public void Heal(int healAmount)
    {
        // 체력 회복 처리
        HP += healAmount;
        if(HP > MaxHP)
        {
            HP = MaxHP;
        }
    }

    public int Defend(int damage)
    {
        // 받는 피해량 감소 처리
        damage = damage/2;
        return damage;
    }
}

class Warrior : Player
{
    public Warrior() : base("전사", 100, 15)
    {
    }

    public override void Attack(Character target)
    {
        Console.WriteLine("검으로 공격했습니다.");
        base.Attack(target);
    }
}

class Mage : Player
{
    public Mage() : base("마법사", 80, 20)
    {
    }

    public override void Attack(Character target)
    {
        Console.WriteLine("화염구로 공격했습니다.");
        base.Attack(target);
    }
}

class Archer : Player
{
    public Archer() : base("궁수", 90, 9)
    {
    }

    public override void Attack(Character target)
    {
        for (int i = 1; i <= 2; i++)
        {
            Console.WriteLine($"{i}번째 화살을 발사했습니다.");
            base.Attack(target);
            if(target.IsDead())
            {
                break;
            }
        }
    }
}

class Monster : Character
{
    public Monster(int maxHP, int damage)
        : base(maxHP, damage)
    {
    }
}

class Program
{
    static void Main()
    {
        Player player;
        Monster monster = new Monster(100,10);

        int healAmount = 20;

        while (true)
        {
            ShowJobMenu();
            string? jobChoice = Console.ReadLine();

            switch (jobChoice)
            {
                case "1":
                    player = new Warrior();
                    break;

                case "2":
                    player = new Mage();
                    break;

                case "3":
                    player = new Archer();
                    break;

                case null:
                    return;

                default:
                    Console.WriteLine("잘못된 입력입니다.");
                    continue;
            }
            break;
        }

        while (!player.IsDead() && !monster.IsDead())
        {
            ShowStatus(player, monster);
            ShowMenu();

            string? choice = Console.ReadLine();
            int receivedDamage = monster.Damage;

            switch (choice)
            {
                case "1":
                    player.Attack(monster);
                    break;

                case "2":
                    receivedDamage = player.Defend(monster.Damage);
                    break;

                case "3":
                    player.Heal(healAmount);
                    break;

                case null:
                    return;

                default:
                    Console.WriteLine("잘못된 입력입니다.");
                    continue;
            }

            if (monster.IsDead())
            {
                break;
            }

            player.TakeDamage(receivedDamage);
        }

        ShowStatus(player, monster);

        if (monster.IsDead())
        {
            Console.WriteLine("전투 종료! 플레이어 승리");
        }
        else
        {
            Console.WriteLine("전투 종료! 몬스터 승리");
        }
    }

    static void ShowJobMenu()
    {
        Console.WriteLine("직업을 선택하세요.");
        Console.WriteLine("1. 전사 (검)\n2. 마법사 (화염구)\n3. 궁수 (화살 2발)");
    }

    static void ShowStatus(Player player, Monster monster)
    {
        Console.WriteLine($"직업: {player.Job}");
        Console.WriteLine($"플레이어 체력: {player.HP}/{player.MaxHP}");
        Console.WriteLine($"몬스터 체력: {monster.HP}");
    }

    static void ShowMenu()
    {
        Console.WriteLine("1. 공격\n2. 방어\n3. 회복");
    }
}
