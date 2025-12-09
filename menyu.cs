using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__My_first_project
{
    internal class menyu
    {
        public static void ShowInfo()
        {
            while (true)
            {
                Console.Clear();   // 🔥 BO‘LIMGA KIRGANDA ESKI EKRAN YO‘QOLADI
                string Oq_otar =
                    "--- O‘qotar qurollar ---" +
                    "\n\n1. Pichoqlar:" +
                    "\n2. To‘pponchalar:" +
                    "\n3. Revolverlar:" +
                    "\n4. Katta Kalibrlar:" +
                    "\n5. Pulemyotlar :" +
                    "\n6. Hujum miltiqlari :" +
                    "\n7. Miltiqlar :" +
                    "\n8. Sochma Miltiqlar" +
                    "\n0. Orqaga qaytish";
                Console.WriteLine(Oq_otar);
                Console.Write("Tanlov: ");

                if (!int.TryParse(Console.ReadLine(), out int tanlov))
                {
                    Console.WriteLine("Faqat raqam kiriting!");
                    Console.ReadKey();
                    continue;
                }

                if (tanlov == 0)
                    break; // dasturdan chiqish

                // Har bir bo‘limga kirishdan oldin eskini tozalaymiz
                Console.Clear();
                switch (tanlov)
                {
                    case 1:
                        Console.Clear();
                        Oq_otar_qurollar.ShowInfo();
                        break;

                    case 2:
                        Console.Clear();
                        toponchalar.ShowInfo();
                        break;

                    case 3:
                        Console.Clear();
                        Revolerlar.ShowInfo();
                        break;

                    case 4:
                        Console.Clear();
                        Katta_Kalibrlar.ShowInfo();
                        break;

                    case 5:
                        Console.Clear();
                        Pulemyotlar.ShowInfo();
                        break;

                    case 6:
                        Console.Clear();
                        Hujum_qurollar.ShowInfo();
                        break;

                    case 7:
                        Console.Clear();
                        MILTIQLAR.ShowInfo();
                        break;

                    case 8:
                        Console.Clear();
                        Sochma_Miltiqlar.ShowInfo();
                        break;

                    default:
                        Console.WriteLine("Noto‘g‘ri tanlov!");
                        break;
                }
                Console.WriteLine("\nDavom etish uchun tugmani bosing...");
                Console.ReadKey();
            }
        }
    }
}
