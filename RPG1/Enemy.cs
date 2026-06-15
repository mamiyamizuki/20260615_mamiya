using System;
using System.Collections.Generic;
using System.Text;

namespace RPG1
{
    public class Enemy
    {

        Random rd = new Random();

        private String name = "スライム";
        private int HP = 50;
        private int attack = 10;

        public int  Attack()
        {


            int ran = rd.Next(1, attack);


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


        



    }
}
