using System;
using System.Collections.Generic;
using System.Text;

namespace RPG1

{




    public class Player
    {

        Random rd = new Random();
        private String name = "勇者";
        private int HP = 100;
        private int attack = 20;


        public int Attack()
        {

            

            int ran = rd.Next(1,attack);


            return ran;

        }

        public void Reduce(int at)
        {
            HP -= at;

        }

        public int GetHp()
        {

            return HP;
        }

        public void HpUp()
        {
            HP += 10;
            
        }
       

    }
}
