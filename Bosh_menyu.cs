using C__My_first_project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__My_first_project
{
    internal class Bosh_menyu
    {
        public static void ShowInfo()
        {

            while (true)
            {
                Console.Clear();   // 🔥 HAR SAFAR BO‘LIMNI KO‘RSATISHDAN OLDIN EKRAN TOZALANADI
                string Bosh_menyu =
                    "Harbiy Texnika dasturiga xush kelibsiz!" +
                    "\n=== BO‘LIMLAR ===" +
                    "\n\n1. O‘q otar qurollar :" +
                    "\n0. Dasturdan chiqish";
                Console.WriteLine(Bosh_menyu);
                Console.Write("Tanlov: ");

                if (!int.TryParse(Console.ReadLine(), out int tanlov))
                {
                    Console.WriteLine("Faqat raqam kiriting!");
                    Console.ReadKey();
                    continue;
                }

                switch (tanlov)
                {
                    case 0:
                        Console.WriteLine("Dastur tugadi!");
                        return;

                    case 1:
                        menyu.ShowInfo();
                        break;

                    //case 2:
                    //    proyekt.Ogir_qurollar.ShowList();
                    //    break;

                    //case 3:
                    //    proyekt.Zirhli_texnikalar.ShowList();
                    //    break;

                    //case 4:
                    //    proyekt.Harbiy_aviatsiya.ShowList();
                    //    break;

                    //case 5:
                    //    proyekt.Dengiz_kuchlari.ShowList();
                    //    break;

                    //case 6:
                    //    proyekt.Raketalar_va_havo_mudofaasi.ShowList();
                    //    break;

                    default:
                        Console.WriteLine("Noto‘g‘ri tanlov!");
                        Console.ReadKey();
                        break;
                }
            }

        }
    }
}
