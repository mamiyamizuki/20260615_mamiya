namespace RPG1
{
    public class Program
    {
        static void Main()
        {

            Player player = new Player();
            Enemy enemy = new Enemy();


            


            while (true)
            {

                Console.WriteLine("メニュー");
                Console.WriteLine("1:攻撃");
                Console.WriteLine("2:回復");
                Console.WriteLine("3:ステータス確認");
                Console.WriteLine("0:終了");
                int b = int.Parse(Console.ReadLine());

                switch (b)
                {
                    case 1:



                        int PlayerAt = player.Attack();
                        enemy.Reduce(PlayerAt);



                        if (enemy.GetHp() <= 0)
                        {

                            Console.WriteLine("スライムを倒した！");
                            Console.WriteLine("ゲームクリア！");
                            return;

                        }
                       

                        int EnemyAt = enemy.Attack();

                        player.Reduce(EnemyAt);

                        if (player.GetHp() <= 0)
                        {

                            Console.WriteLine("勇者は倒れた...");
                            Console.WriteLine("ゲームオーバー");
                            return;

                        }
                      

                        break;

                    case 2:

                        player.HpUp();
                        Console.WriteLine($"勇者のHPが{player.GetHp()}になった！");

                        break;

                    case 3:

                        Console.WriteLine("【勇者】");
                        int num1 = player.GetHp();
                        Console.WriteLine($"HP:{num1}");

                        Console.WriteLine("【スライム】");
                        int num2 = enemy.GetHp();
                        Console.WriteLine($"HP:{num2}");

                        break;

                    case 0:

                        Console.WriteLine("終了します");
                        return;

                    default:

                        break;
                

                

                }

            }







        }
    }
}
