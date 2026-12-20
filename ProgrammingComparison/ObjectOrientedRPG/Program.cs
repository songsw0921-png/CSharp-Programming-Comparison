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

    public void Attack(Character target)
    {
        // 상대 객체 공격
        target.HP -= Damage;
        if(target.HP < 0)
        {
            target.HP = 0;
        }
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

class Player : Character
{
    public Player(int maxHP, int damage)
        : base(maxHP, damage)
    {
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
        Player player = new Player(100,15);
        Monster monster = new Monster(100,10);

        int healAmount = 20;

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

    static void ShowStatus(Player player, Monster monster)
    {
        Console.WriteLine($"플레이어 체력: {player.HP}");
        Console.WriteLine($"몬스터 체력: {monster.HP}");
    }

    static void ShowMenu()
    {
        Console.WriteLine("1. 공격\n2. 방어\n3. 회복");
    }
}