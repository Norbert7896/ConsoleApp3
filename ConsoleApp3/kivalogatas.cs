using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kivalogatas_
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] szamok = System.IO.File.ReadAllLines("../../szamok.txt", Encoding.UTF8);
            /*for (int j = 0; j <szamok.Length; j++)
                {

              }*/
            //Fájlban lévő számok átlaga mennyi?
            //Összegzés
            double atlag = 0;
            int i = 0;
            while (i < szamok.Length)
            {
                //szumma
                atlag += Convert.ToDouble(szamok[i]);
                i++;
            }
            Console.WriteLine($"A sorozat átlaga:{Math.Round(atlag / szamok.Length, 3)}");
            Console.ReadKey();


            //Valogassuk ki a 20-nál kisebb elemek helyét!
            int[] husznalKisebbek = new int[szamok.Length];
            int indexHusznalKisebbek = -1;
            for (int k = 0; k < szamok.Length; k++)
            {
                if (Convert.ToInt32(szamok[k]) < 20)
                {
                    indexHusznalKisebbek++;
                    husznalKisebbek[indexHusznalKisebbek] = i;
                }
            }
            for (i = 0; i <= indexHusznalKisebbek; i++)
            {
                Console.WriteLine($"A {i + 1}. húsznál kisebb szám a {szamok[husznalKisebbek[i]]} ami a{husznalKisebbek[i] + 1} helyen áll");

            }
            //Szétválogatás tétele




            Console.ReadKey();



        }
    }
}
