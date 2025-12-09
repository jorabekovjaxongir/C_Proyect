using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__My_first_project
{
    internal class Oq_otar_qurollar
    {
        public static void ShowInfo()
        {
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("\n--- Harbiy pichoqlar ---");
                    Console.WriteLine("1. KA-BAR USMC Fighting Knife: ");
                    Console.WriteLine("2. M9 Bayonet (M16/M4 uchun): ");
                    Console.WriteLine("3. Glock 78 va Glock 81 Field Knife: ");
                    Console.WriteLine("4. SOG SEAL Team Knife: ");
                    Console.WriteLine("5. Cold Steel SRK (Survival Rescue Knife): ");
                    Console.WriteLine("6. Spetsnaz NR-40: ");
                    Console.WriteLine("7. Fairbairn–Sykes Fighting Knife: ");
                    Console.WriteLine("0. Orqaga qaytish");
                    Console.Write("Tanlov: ");

                    if (!int.TryParse(Console.ReadLine(), out int tanlov))
                    {
                        Console.WriteLine("Faqat raqam kiriting!");
                        Console.ReadKey();
                        continue;
                    }

                    if (tanlov == 0) break; // orqaga qaytish
                    Console.Clear();

                    switch (tanlov)
                    {

                        case 1:
                            Console.Clear();
                            string KA_BAR =
                                "\n--- KA-BAR USMC Fighting Knife ---" +
                                "\nTo‘liq nomi : KA-BAR USMC Fighting/Utility Knife" +
                                "\nIshlab chiqaruvchi : KA-BAR Knives Inc. (Olean, New York, USA)" +
                                "\nModel turi : Jangovar + ko‘p funksiyali harbiy pichoq" +
                                "\nXizmatga qabul qilingan : 1942-yil (USMC – United States Marine Corps)" +
                                "\nIshlatilgan urushlar : II Jahon urushi, Koreya urushi, Vyetnam urushi, zamonaviy operatsiyalar" +
                                "\nPichoq materiali : 1095 Cro-Van karbon po‘lat" +
                                "\nQotishma qattiqligi : ~56–58 HRC" +
                                "\nPichoq shakli : Clip-Point" +
                                "\nPichoq uzunligi : 7 dyuym (178 mm)" +
                                "\nUmumiy uzunlik : 11.875 dyuym (302 mm)" +
                                "\nPichoq qalinligi : ~4.1 mm" +
                                "\nOg‘irligi : Taxm. 300 – 320 g" +
                                "\nDastak materiali : Presslangan teri (Stacked Leather Handle)" +
                                "\nTizma (guard) : Po‘lat" +
                                "\nQin (sheath) : Teri yoki zamonaviy polimer" +
                                "\nAsosiy vazifasi : Jangovar, kesish, qirqish, kundalik harbiy vazifalar" +
                                "\nQirralari : Bir tomonlama o‘tkirlangan (ba’zan qisman serrated versiya)" +
                                "\nMashhurligi : USMC ramziy pichog‘i, ishonchliligi va mustahkamligi bilan mashhur";
                            Console.WriteLine(KA_BAR);
                            break;

                        case 2:
                            Console.Clear();
                            string M9 =
                            "\n--- M9 Bayonet (M16/M4 uchun) ---" +
                            "\nTo‘liq nomi : M9 Multipurpose Bayonet Knife" +
                            "\nIshlab chiqaruvchi : Phrobis III (asl dizayner), LanCay, Buck Knives, Ontario Knife Company" +
                            "\nXizmatga kiritilgan : 1986-yil, AQSH armiyasi" +
                            "\nAsosiy qo‘llanilishi : Shtik (bayonet) + ko‘p funksiyali jangovar pichoq" +
                            "\nMos keladigan qurol : M16A2, M4A1, M4A4, AR-15 platformasi" +
                            "\nPichoq materiali : 420 Mod Stainless Steel" +
                            "\nPichoq shakli : Clip Point" +
                            "\nPichoq uzunligi : 7 dyuym (178 mm)" +
                            "\nUmumiy uzunlik : 12.125 dyuym (308 mm)" +
                            "\nPichoq qalinligi : ~4.5 mm" +
                            "\nOg‘irligi (faqat pichoq) : 305–325 g" +
                            "\nOg‘irligi (qin bilan) : ~0.5 kg" +
                            "\nMaxsus imkoniyatlar : Sim kesgich tizimi (sheath bilan birga)" +
                            "\nQirralari : Bir tomonlama o‘tkirlangan, orqa tarafda serrated tishlar" +
                            "\nDastak materiali : Polimer (Fiberglass reinforced polymer)" +
                            "\nQin (Sheath) : Ko‘p funksiyali – sim kesish, qaytarma, vint ochish" +
                            "\nRang variantlari : Qora, OG (Olive Green), Desert Tan" +
                            "\nVazifasi : Jangovar, foydali pichoq, shtik sifatida avtomatga o‘rnatish" +
                            "\nUrushlarda qo‘llanilgan : Fors ko‘rfazi urushi, Afg‘oniston, Iroq" +
                            "\nMashhurligi : AQSH armiyasidagi eng mashhur bayonetlardan biri";
                            Console.WriteLine(M9);
                            break;


                        case 3:
                            Console.Clear();
                            string Glock =
                                "\n--- Glock 78 va Glock 81 Field Knife ---" +
                                "\nAsosiy maqsad : Harbiy dala pichog‘i (combat/utility knife)" + "\t|| Universal dala pichog‘i, survival uchun kuchaytirilgan" +
                                "\nPichoqlanish turi : Oddiy silliq (plain edge)" + "\t|| Tishli (sawback) – orqa tomonda arra tishlari bor" +
                                "\nMaterial : Spring Steel (prujinali po‘lat)" + "\t|| Spring Steel" +
                                "\nPichoq uzunligi : ~165 mm" + "\t|| ~165 mm" +
                                "\nUmumiy uzunligi : ~290 mm" + "\t|| ~290 mm" +
                                "\nQin (qopqoq) : Polimer, Glock qurol tizimiga mos klipli" + "\t|| Shu kabi polimer qin" +
                                "\nVazni : ~202 g" + "\t|| ~202 g" +
                                "\nTutqich materiali : Polimer (Glock frame materialiga o‘xshash)" + "\t|| Polimer" +
                                "\nRangi : Oliv, qora, qum rang" + "\t|| Oliv, qora, qum rang" +
                                "\nAfzalligi : Yengil, soddaroq, jangovar va kundalik dala ishlari uchun ideal" + "\t|| Ko‘p funksiyali: arra tishi bilan yog‘och kesish, survival vazifalari uchun qulay" +
                                "\nKamchiligi : Orqa qismida arra yo‘q" + "\t|| Arra tishlari ba’zan keraksiz bo‘lishi mumkin" +
                                "\nKimga mos : Harbiylar, kolleksionerlar, oddiy foydalanuvchilar" + "\t|| Survivalchi, ovchilar, dala ishlarida ko‘p vaqt o‘tkazuvchilar";
                            Console.WriteLine(Glock);
                            break;

                        case 4:
                            Console.Clear();
                            string SOG =
                                "\n--- SOG SEAL Team Knife ---" +
                                "\nPichoq turi : Fixed‑blade (doimiy, katlanmaydigan)" +
                                "\nPichoq uzunligi (blade length) : ~ 7.0 inch (≈ 17.78 cm)" +
                                "\nUmumiy uzunlik (overall length) : ~ 12.3 inch (≈ 31.2 cm)" +
                                "\nVazn (knife only) : ~ 10.3 oz (≈ 292 g)" +
                                "\nPichoq materiali (steel) : AUS‑8 stainless steel" +
                                "\nQattiqlik (hardness) : RC 57‑58" +
                                "\nPichoq shakli (blade shape) : Clip point (clip point tip / clip point blade)" +
                                "\nQirrasi (edge type) : Partially serrated (qisman tishli) — ya’ni kesuvchi qism silliq + qisman tishli kombinatsiya" +
                                "\nTutqich materiali (handle) : GRN — glass‑reinforced nylon (mustahkam polimer)" +
                                "\nQin / qop (sheath) : Kydex yoki MOLLE‑mos keluvchi nylon qopi bilan (holatga qarab)" +
                                "\nMa’lumot/maksad : Tactical / survival / combat & field tasks — ya’ni jangovar va dala / tabiat sharoitida foydalanishga mos.";
                            Console.WriteLine(SOG);
                            break;

                        case 5:
                            Console.Clear();
                            string Cold =
                                "\n--- Cold Steel SRK (Survival Rescue Knife) ---" +
                                "\nPichoq turi : Fixed-blade (katlanmaydigan, mustahkam)" +
                                "\nUmumiy uzunlik (Overall length) : ≈ 10.75 in (≈ 27.3 cm)" +
                                "\nPichoq (blade) uzunligi : 6.0 in (≈ 15.2-15.3 cm)" +
                                "\nPichoq qalinligi (spine / thickness) : ≈ 5 mm" +
                                "\nPichoq materiali (steel) : Variantlarga ko‘ra:\r\n- SK-5 high-carbon po‘lat (Tuff-Ex qoplamasi bilan) \r\nCold Steel - Anytime. Anywhere.\r\n+2\r\nOso Grande Knives\r\n+2\r\n\r\n- CPM 3V powdered high-carbon po‘lat (satin finishli) \r\nCold Steel - Anytime. Anywhere.\r\n+1\r\n\r\n- Ayrim versiyalarda VG-1 / San Mai laminatlangan po‘lat ham uchraydi." +
                                "\nTutqich materiali (handle) : Kray-Ex™ (glass-reinforced polimer / grippy handle)" +
                                "\nQin / qop (sheath / scabbard) : Secure-Ex® plastik / polimer qin bilan — polga, kamar / MOLLE tizimiga osib yurish uchun mos." +
                                "\nVazni (knife only) : ≈ 8.2 oz (≈ 232-233 g) — po‘lat varianti uchun." +
                                "\nPichoq shakli (blade shape) : Clip-point (clip point tip) / drop-point — kesish va nayzaga scientik tip uchun mos" +
                                "\nMaqsad / ishlatish : Survival, outdoor (camping / bushcraft), rescue / tactical foydalanish, general utility / camp jobs, hatto combat / self-defence holatlarida ham.";
                            Console.WriteLine(Cold);
                            break;

                        case 6:
                            Console.Clear();
                            string Spetsnaz =
                                "\n--- Spetsnaz NR-40 ---" +
                                "\nNom / to‘liq nomi : NR-40 (НR-40, “нож разведчика / scout’s knife / razvedka pichoği”)" +
                                "\nTashqi paydo bo‘lishi / joriy etilishi : 1940 yilda SSSR Qurolli Kuchlari tomonidan rasman qabul qilingan." +
                                "\nMaqsad / asosiy vazifasi : Harbiy pichoq — ya’ni yaqin jang (combat), razvedka, yaqin masofada jang, hamda umumiy utilitar / dala vazifalari (survival, kamping, teri/arsenal ishlari) uchun mo‘ljallangan." +
                                "\nPichoq turi : Fixed-blade (katlanmaydigan) cold-blade (sovuq qurolli), ya’ni klassik jangovar pichoq." +
                                "\nKlin (blade) uzunligi : ≈ 152 mm" +
                                "\nUmumiy uzunlik : ≈ 262–263 mm (ba’zi manbalarda 263 mm)" +
                                "\nKlin kengligi (yoki kenglik maksimal) : ≈ 22 mm" +
                                "\nKlin qalinligi (obuh / spine thickness) : ≈ 2.4–2.6 mm" +
                                "\nKlin shakli (blade shape / profile) : Clip-point (klip-nuqta / “щучкой” deb atalgan), ya’ni uchga yo‘nalgan, nuqtali; bu dizayn tikan kesish va chaqish uchun mos." +
                                "\nQirrasi (edge) : Bitta kesuvchi qirrali (single-edge)." +
                                "\nGarda / qo‘lni himoya qiluvchi element : S-shaklli gard — va u “inverted” shaklda: oddiy gardalardan farqli, u kesuvchi qirraga tomon egilgan. Bu, sovet qo‘shinlarida pichoqni “edge-up” uslubida ushlash uchun yaratilgan." +
                                "\nRuko‘x (tutqich) materiali (originalda) : Dastlab daraxt (yog‘och), keyinchalik ba’zi versiyalarida karbolit / tekstolit / plastmassa tutilgan." +
                                "\nQin / qop (sheath / scabbard) materiali : Tabiiy teri (leather) — oddiy o‘ziga xos qin bilan." +
                                "\nVazni (original versiyada, taxminan) : Ba’zi manbalarga ko‘ra — taxminan 98–100 gram atrofida.";
                            Console.WriteLine(Spetsnaz);
                            break;

                        case 7:
                            Console.Clear();
                            string Fairbairn =
                               "\n--- Fairbairn–Sykes Fighting Knife ---" +
                               "\nNom / to‘liq nomi : Fairbairn–Sykes Fighting Knife (F-S Knife / Commando Dagger)" +
                               "\nDizaynerlar : William Ewart Fairbairn va Eric Anthony Sykes" +
                               "\nIlk ishlab chiqarilgan yili : 1941-yil" +
                               "\nAsosiy maqsadi / foydalanish : Yaqin masofadagi jang — silent thrust / surprise attack, special forces / commando operatsiyalari uchun." +
                               "\nPichoq turi (blade type) : Dagger / double-edged fighting blade (ikki qirrali qirqiç) — stiletto / poignard uslubida." +
                               "\nPichoq (blade) uzunligi : Odatda 6–7 inch (~15–18 cm); keng tarqalgan versiyada ~7 in (~18 cm)" +
                               "\nUmumiy uzunlik (overall length) : Taxminan 11.5 inch (~29–30 cm)" +
                               "\nOg‘irligi : Taxminan 225–260 g (versiyaga qarab)" +
                               "\nTutqich (handle) materiali : Boshlanishida — mis/brass yoki metall; keyingi versiyalarda alyuminiy yoki oddiy metall qatlamlari ishlatilgan. Grip (qo‘l ushlash) uchun maxsus shakl berilgan, ko‘p hollarda oldingi va ortidagi ekstremumlar bilan." +
                               "\nQin / qop (sheath / scabbard) : Odatda charm (leather) qin bilan." +
                               "\nBlade shakli / dizayn xususiyati : Ikkala tomoni qirrali, uchga yo‘naltirilgan, tokiya nuqtali (needle-point) stiletto usulida — chuqur zarba berish uchun optimallashtirilgan." +
                               "\nVarianti / versiyalari (patterns) : Bir nechta pattern: 1st Pattern (1941), 2nd Pattern (1941–1943), 3rd Pattern (1943–keyin) — shakl, tutqich, qo‘l ushlash va ishlab chiqarish usuli jihatlarida farqlar bor.";
                            Console.WriteLine(Fairbairn);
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
    public static class toponchalar
    {
        public static void ShowInfo()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n--- Toponchalar ---");
                Console.WriteLine("1. SIG P320: ");
                Console.WriteLine("2. GSH-18: ");
                Console.WriteLine("3. PYA: ");
                Console.WriteLine("4. FN Five-seveN: ");
                Console.WriteLine("5. Walther P99: ");
                Console.WriteLine("6. HK USP: ");
                Console.WriteLine("7. TEC-9: ");
                Console.WriteLine("8. SIG P226: ");
                Console.WriteLine("9. PSS \"Vul\": ");
                Console.WriteLine("10. Desert Eagle: ");
                Console.WriteLine("11. Glock-17: ");
                Console.WriteLine("12. Beretta 92: ");
                Console.WriteLine("13. CZ 75B: ");
                Console.WriteLine("14. APB: ");
                Console.WriteLine("15. Spp-1: ");
                Console.WriteLine("16. PB: ");
                Console.WriteLine("17. Rugger MARK 2: ");
                Console.WriteLine("18. APS: ");
                Console.WriteLine("19. PM: ");
                Console.WriteLine("20. Margolin: ");
                Console.WriteLine("21. Walther P38: ");
                Console.WriteLine("22. Browning Hi-Power: ");
                Console.WriteLine("23. Walther PPK: ");
                Console.WriteLine("24. TT: ");
                Console.WriteLine("25. Nambu Type 14: ");
                Console.WriteLine("26. M1911-A1: ");
                Console.WriteLine("27. Schwarzlose 1908: ");
                Console.WriteLine("28. Luger P08: ");
                Console.WriteLine("29. Mauser C96: ");
                Console.WriteLine("0. Orqaga qaytish");
                Console.Write("Tanlov: ");

                if (!int.TryParse(Console.ReadLine(), out int tanlov))
                {
                    Console.WriteLine("Faqat raqam kiriting!");
                    Console.ReadKey();
                    continue;
                }

                if (tanlov == 0) break; // orqaga qaytish
                Console.Clear();
                switch (tanlov)
                {
                    case 1:
                        Console.Clear();
                        string SIG_P320 =
                            "\n--- SIg P320 ---" +
                            "\nToliq nomi :\tSIG Sauer P320" +
                            "\nIshlab chiqaruvchi :\tSIG Sauer (Germaniya–AQSh qo‘shma kompaniyasi)" +
                            "\nIshlab chiqarilgan yili :\t2014-yil" +
                            "\nTuri :\tYarim avtomatik xizmat pistoleti" +
                            "\nKalibr :\t9×19mm Parabellum (9mm Luger)" +
                            "\nMagazin hajmi :\t17 ta o'q" +
                            "\nOlov tezligi :\tYarim avtomatik (har bir o‘q uchun tetikni alohida bosish kerak)" +
                            "\nOg'irligi (magazini bilan) :\t~1.050–1.100 g" +
                            "\nOqning boshlang'ich tezligi :\t≈ 350–380 m/s" +
                            "\nOqning boshlang'ich energiyasi :\t≈ 450–520 J";
                        Console.WriteLine(SIG_P320);
                        break;

                    case 2:
                        Console.Clear();
                        string GSh_18 =
                            "\n--- GSH-18 ---" +
                            "\nTo‘liq nomi :\tGSh‑18 (Gryazev–Shipunov 18-shot pistol)" +
                            "\nIshlab chiqaruvchi davlat :\tRossiya" +
                            "\nIshlab chiqaruvchi :\tKBP Instrument Design Bureau" +
                            "\nYaratilgan yili :\tDastlab 1998–2000 yillarda ishlab chiqilgan, 2001 yildan xizmatga kirgan" +
                            "\nTuri :\tYarim avtomatik xizmat pistoleti" +
                            "\nMexanizmi :\tStriker-fired, aylanuvchi blokirovka tizimi (rotating barrel)" +
                            "\nKalibr :\t9×19 mm Parabellum va 9×19 mm +P+ (7N31) uchun moslangan" +
                            "\nMagazin hajmi :\t18 ta o‘q" +
                            "\nOlov tezligi :\tYarim avtomatik (faqat bitta o‘q – bitta tetik bosishga)" +
                            "\nOg‘irligi (magazin bilan) :\t~700–750 g (18 ta 9mm o‘q bilan)" +
                            "\nO‘qning boshlang‘ich tezligi :\t~600 m/s gacha (barrelga qarab)" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~550–650 J (o‘q juda yengil va tez bo‘lgani uchun)";
                        Console.WriteLine(GSh_18);
                        break;

                    case 3:
                        Console.Clear();
                        string PYa =
                            "\n--- Pya ---" +
                            "\nTo'liq nomi :\tPYa — Pistolet Yarygina (ruscha: Пистолет Ярыгина)" +
                            "\nBoshqa nomlari :\tMP‑443 “Grach” (ruscha: МП‑443 «Грач»)" +
                            "\nIshlab chiqaruvchi davlat :\tRossiya" +
                            "\nIshlab chiqaruvchi :\tIzhevsk Mechanical Plant" +
                            "\nYaratilgan yili :\t1993–2003 yillarda ishlab chiqilgan, 2003-yildan xizmatda" +
                            "\nTuri :\tYarim avtomatik xizmat pistoleti" +
                            "\nMexanizmi :\tStriker-fired emas — double-action/single-action (DA/SA)" +
                            "\nKalibri :\t9×19 mm Parabellum" +
                            "\nMagazin hajmi :\t17 ta o‘q" +
                            "\nolov tezligi :\tYarim avtomatik (bitta bosishda bitta o‘q)" +
                            "\nOg‘irligi (magazin bilan) :\t~1.150–1.200 g (17 ta 9 mm o‘q bilan)" +
                            "\nO‘qning boshlang‘ich tezligi :\t~330–360 m/s" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~450 J atrofida";
                        Console.WriteLine(PYa);
                        break;

                    case 4:
                        Console.Clear();
                        string FN_Five_seveN =
                            "\n--- FN Five -seveN ---" +
                            "\nTo‘liq nomi :\tFN Five-seveN" +
                            "\nIshlab chiqaruvchi :\tFN Herstal (Belgiya)" +
                            "\nIshlab chiqarilgan davlat :\tBelgiya" +
                            "\nIshlab chiqarilgan yillari :\t1998-yildan hozirgacha" +
                            "\nTuri :\tYarim avtomatik xizmat pistoleti" +
                            "\nMexanizmi :\tStriker-fired (zarbdor igna), blowback" +
                            "\nKalibri :\t5.7×28 mm" +
                            "\nMagazin hajmi :\t20 ta o‘q" +
                            "\nolov tezligi :\tYarim avtomatik" +
                            "\nOg‘irligi (magazin bilan) :\t~820–850 g (20 ta 5.7×28 mm o‘q bilan)" +
                            "\nO‘qning boshlang‘ich tezligi :\t≈ 715 m/s (ochiq manbalardagi umumiy ko‘rsatkich)" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~500–550 J";
                        Console.WriteLine(FN_Five_seveN);
                        break;

                    case 5:
                        Console.Clear();
                        string Walther_P99 =
                            "\n--- Walther P99 ---" +
                            "\nTo‘liq nomi :\tWalther P99" +
                            "\nIshlab chiqarilgan davlat :\tGermaniya" +
                            "\nIshlab chiqaruvchi :\tCarl Walther GmbH" +
                            "\nIshlab chiqarilgan yili :\t1997-yildan" +
                            "\nTuri :\tYarim avtomatik xizmat pistoleti" +
                            "\nMexanizmi :\tStriker-fired (zarbdor igna), polimer ramka" +
                            "\nKalibri :\t9×19 mm Parabellum" +
                            "\nMagazin hajmi :\t15 ta" +
                            "\nOlov tezligi :\tYarim avtomatik" +
                            "\nOg‘irligi (magazin bilan) :\t~800–850 g" +
                            "\nO‘qning boshlang‘ich tezligi :\t≈ 330–350 m/s" +
                            "\nO‘qning boshlang‘ich energiyasi :\t≈ 420–500 J";
                        Console.WriteLine(Walther_P99);
                        break;

                    case 6:
                        Console.Clear();
                        string HK_USP =
                            "\n--- HK USP ---" +
                            "\nTo‘liq nomi :\tHeckler & Koch USP (Universal Self-loading Pistol)" +
                            "\nIshlab chiqarilgan davlat :\tGermaniya" +
                            "\nIshlab chiqaruvchi :\tHeckler & Koch GmbH" +
                            "\nIshlab chiqarila boshlangan yil :\t1993-yildan" +
                            "\nKalibr variantlari :\t9×19 mm, .40 S&W, .45 ACP" +
                            "\nMagazin sig‘imi :\t9 mm – 15 o‘q; 40 S&W – 13 o‘q; 45 ACP – 12 o‘q" +
                            "\nOlov tezligi :\tYarim avtomatik (faqat bitta o‘q chiqaradi) – aniq RPM ko‘rsatilmaydi" +
                            "\nOg‘irligi (to‘liq magazin bilan) :\n~805–850 g (kalibrga qarab)" +
                            "\nO‘qning boshlang‘ich tezligi (9×19 mm) :\t~350–360 m/s" +
                            "\nO‘qning boshlang‘ich energiyasi (9×19 mm) :\t~480–520 J" +
                            "\nMexanizmi :\tShort-recoil, modified Browning locking";
                        Console.WriteLine(HK_USP);
                        break;

                    case 7:
                        string Tec_9 =
                            "\n--- TEC-9 ---" +
                            "\nTo‘liq nomi :\tIntratec TEC-9 (Tech-9 deb ham ataladi)" +
                            "\nIshlab chiqarilgan davlat :\tAQSh" +
                            "\nIshlab chiqarilgan yillar :\t1985 — 2001" +
                            "\nQurol turi :\tYarim avtomatik pistolet-pulemyot (SMG style)" +
                            "\nKalibr :\t9×19 mm Parabellum" +
                            "\nMagazin sig‘imi :\t10, 20, 32 o‘qli (standart 32-round)" +
                            "\nOlov tezligi :\tYarim avtomat — faqat bitta o‘q. (To‘liq avtomat versiyalari noqonuniy bo‘lgan)" +
                            "\nUzunligi :\t317 mm" +
                            "\nBarrel uzunligi :\t127 mm" +
                            "\nOg‘irligi (to‘liq magazin bilan) :\t~1.5 kg (32 o‘qli bilan)" +
                            "\nO‘qning boshlang‘ich tezligi :\t~380 m/s" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~520–600 J (9×19 mm o‘qqa qarab)" +
                            "\nIshlash mexanizmi :\tBlowback, open bolt (ilk modellari); keyinchalik closed-bolt";
                        Console.WriteLine(Tec_9);
                        break;


                    case 8:
                        Console.Clear();
                        string SIG_P226 =
                            "\n--- SIG P226 ---" +
                            "\nTo‘liq nomi :\tSIG Sauer P226" +
                            "\nIshlab chiqarilgan davlat :\tShveysariya & Germaniya" +
                            "\nIshlab chiqaruvchi :\tSIG Sauer" +
                            "\nIshlab chiqarila boshlangan yil :\t1984" +
                            "\nQurol turi :\tXizmat (service) pistoleti" +
                            "\nKalibr variantlari :\t9×19 mm, .40 S&W, .357 SIG" +
                            "\nMagazin sig‘imi :\t9 mm — 15/17 o‘q; .40 S&W — 12 o‘q; .357 SIG — 12 o‘q" +
                            "\nOlov rejimi :\tYarim avtomatik (DA/SA yoki SAO versiyalari bor)" +
                            "\nBarrel uzunligi :\t112 mm" +
                            "\nUmumiy uzunlik :\t196 mm" +
                            "\nBo‘sh og‘irligi :\t~870 g" +
                            "\nTo‘liq magazin bilan og‘irligi :\t~1.05–1.1 kg (kalibrga qarab)" +
                            "\nO‘qning boshlang‘ich tezligi (9mm) :\t~350–380 m/s" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~480–600 J" +
                            "\nIshlash mexanizmi :\tShort-recoil, locked breech, tilting barrel" +
                            "\nMaterial :\tMetall slayd + alyuminiy ramka" +
                            "\nMaxsus xususiyatlar :\tJuda ishonchli, dengiz maxsus kuchlari (Navy SEAL)ning tarixiy standarti bo‘lgan (P226 MK25)";
                        Console.WriteLine(SIG_P226);
                        break;

                    case 9:
                        Console.Clear();
                        string PSS_Vul =
                            "\n--- PSS \"Vul\" ---" +
                            "\nTo‘liq nomi :\tPSS “Vul” (Пистолет Самозарядный Специальный «Вул»)" +
                            "\nIshlab chiqarilgan davlat :\tSSSR / Rossiya" +
                            "\nIshlab chiqaruvchi :\tTula KBP (КБП Тула)" +
                            "\nIshlab chiqarilgan yili :\t1983" +
                            "\nQurol turi :\tMaxsus ovozsiz yarim avtomatik pistolet" +
                            "\nKalibr :\t7.62×42 mm SP-4 (maxsus ovozsiz patron)" +
                            "\nMagazin sig‘imi :\t6 o‘q" +
                            "\nOlov rejimi :\tYarim avtomatik" +
                            "\nBarrel uzunligi :\t~120 mm" +
                            "\nUmumiy uzunlik :\t165 mm" +
                            "\nBo‘sh og‘irligi :\t~700 g" +
                            "\nTo‘liq magazin bilan og‘irligi :\t~800 g atrofida" +
                            "\nO‘qning boshlang‘ich tezligi :\t~200 m/s" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~130–150 J" +
                            "\nIshlash mexanizmi :\tMaxsus SP-4 patroni ichidagi ichki piston bosimni to‘liq ushlab qoladi (tovush yo‘q)" +
                            "\nShovqin darajasi :\tJuda past — deyarli hech qanday ovoz chiqarmaydi, s nurta «klik» eshitiladi" +
                            "\nU kimlar uchun mo‘ljallangan :\tKGB, GRU, spetsnazning yashirin operatsiyalari";
                        Console.WriteLine(PSS_Vul);
                        break;

                    case 10:
                        Console.Clear();
                        string Desert_Eagle =
                            "\n--- Desert Eagle ---" +
                            "\nTo‘liq nomi :\tMagnum Research / IMI Desert Eagle" +
                            "\nIshlab chiqarilgan davlat :\tAQSh (Magnum Research), Isroil (IMI/IWI)" +
                            "\nIshlab chiqaruvchi :\tMagnum Research Inc. & Israel Weapon Industries" +
                            "\nIshlab chiqarila boshlangan yil :\t1983" +
                            "\nQurol turi :\tYarim avtomatik magnum pistolet" +
                            "\nAsosiy kalibrlar :\t.50 AE, .44 Magnum, .357 Magnum, .429 DE" +
                            "\nMagazin sig‘imi :\t.50 AE – 7 o‘q; .44 Magnum – 8 o‘q; .357 Magnum – 9 o‘q" +
                            "\nOlov tezligi :\tYarim avtomatik (faqat 1 o‘q bir bosishda)" +
                            "\nBarrel uzunligi :\t152 mm (6″), ba’zan 254 mm (10″)" +
                            "\nUmumiy uzunlik :\t~273 mm (6″ barrel bilan)" +
                            "\nBo‘sh og‘irligi :\t~1.99 kg (standart .50 AE)" +
                            "\nTo‘liq magazin bilan og‘irligi :\t~2.2 kg atrofida" +
                            "\nO‘qning boshlang‘ich tezligi (.50 AE) :\t~470 m/s" +
                            "\nO‘qning boshlang‘ich energiyasi (.50 AE) :\t~1,600–1,900 J" +
                            "\nIshlash mexanizmi :\tGas-operated, rotating bolt (yarim avtomatik)" +
                            "\nMaterial :\tPo‘lat + og‘ir metall konstruksiya" +
                            "\nE’tiborli xususiyat :\tDunyoning eng kuchli seriyaviy yarim avtomatik pistollaridan biri";
                        Console.WriteLine(Desert_Eagle);
                        break;

                    case 11:
                        Console.Clear();
                        string Glock_17 =
                            "\n--- Glock-17 ---" +
                            "\nTo‘liq nomi :\tGlock 17 (G17)" +
                            "\nIshlab chiqarilgan davlat :\tAvstriya" +
                            "\nIshlab chiqaruvchi :\tGlock Ges.m.b.H" +
                            "\nIshlab chiqarilgan yili :\t1982" +
                            "\nQurol turi :\tYarim avtomatik xizmat pistoleti" +
                            "\nKalibr :\t9×19 mm Parabellum" +
                            "\nMagazin sig‘imi :\tStandart — 17 o‘q; Uzaytirilgan — 19 / 24 / 31 / 33 o‘q" +
                            "\nOlov rejimi :\tYarim avtomatik" +
                            "\nTetik tizimi :\t“Safe Action” striker-fired (uch bosqichli xavfsizlik)" +
                            "\nBarrel uzunligi :\t114 mm" +
                            "\nUmumiy uzunlik :\t204 mm" +
                            "\nBo‘sh og‘irligi :\t625 g" +
                            "\nTo‘liq magazin bilan og‘irligi :\t~905 g (17 o‘qli 9mm bilan)" +
                            "\nO‘qning boshlang‘ich tezligi :\t~360–375 m/s (9×19 mm)" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~450–520 J (o‘q turiga qarab)" +
                            "\nIshlash mexanizmi :\tShort-recoil, locked breech" +
                            "\nMaterial :\tPolimer ramka + po‘lat slayd" +
                            "\nMashhur qo‘llanuvchilar :\tNATO, AQSh politsiyasi, Yevropa maxsus bo‘linmalari va boshqalar";
                        Console.WriteLine(Glock_17);
                        break;

                    case 12:
                        Console.Clear();
                        string Baretta_92 =
                            "\n--- Baretta 92 ---" +
                            "\nTo‘liq nomi :\tBeretta 92 (92FS / 92F)" +
                            "\nIshlab chiqarilgan davlat :\tItaliya" +
                            "\nIshlab chiqaruvchi :\tFabbrica d'Armi Pietro Beretta" +
                            "\nIshlab chiqarila boshlangan yil :\t1975" +
                            "\nQurol turi :\tYarim avtomatik xizmat pistoleti" +
                            "\nKalibr :\t9×19 mm Parabellum" +
                            "\nMagazin sig‘imi :\tStandart: 15 o‘q; Yangi versiyalar: 17/18/20 o‘qli magazinlar" +
                            "\nOlov rejimi :\tYarim avtomatik" +
                            "\nTetik tizimi :\tDA/SA (Double Action / Single Action)" +
                            "\nBarrel uzunligi: \t125 mm" +
                            "\nUmumiy uzunlik :\t217 mm" +
                            "\nBo‘sh og‘irligi :\t~945 g" +
                            "\nTo‘liq magazin bilan og‘irligi :\t~1.15 kg" +
                            "\nO‘qning boshlang‘ich tezligi :\t~360–390 m/s" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~450–600 J (o‘q turiga qarab)" +
                            "\nIshlash mexanizmi :\tShort recoil, falling locking block" +
                            "\nMaterial :\tAlyuminiy ramka + po‘lat slayd" +
                            "\nMashhur versiyasi :\tM9 — AQSh armiyasining 1985–2017-yillardagi rasmiy xizmat pistoletti";
                        Console.WriteLine(Baretta_92);
                        break;

                    case 13:
                        Console.Clear();
                        string CZ_75B =
                            "\n---  CZ 75B ---" +
                            "\nTo‘liq nomi :\tČeská Zbrojovka CZ 75B" +
                            "\nIshlab chiqaruvchi davlat :\tChexiya (Czech Republic)" +
                            "\nIshlab chiqaruvchi kompaniya :Česká Zbrojovka Uherský Brod (CZUB)" +
                            "\nIshlab chiqarilgan yili :\t1993-yildan boshlab (asl CZ 75 — 1975-yil, B varianti — 1993)" +
                            "\nKalibr :\t9×19mm Parabellum" +
                            "\nMagazin sig‘imi :\t16 ta patron (standart)" +
                            "\nOlov tezligi :\tPistoletlarning olov tezligi rasmiy ko‘rsatilmaydi, ammo yarim avtomat sifatida o‘rtacha 40–50 o‘q/min" +
                            "\nOg‘irligi (to‘la magazin bilan) :\ttaxm. 1.1–1.15 kg" +
                            "\nO‘qning boshlang‘ich tezligi :\t≈ 340–350 m/s (9×19 patroniga qarab)" +
                            "\nO‘qning boshlang‘ich energiyasi :\t≈ 480–520 Joule";
                        Console.WriteLine(CZ_75B);
                        break;

                    case 14:
                        Console.Clear();
                        string APB =
                            "\n--- APB ---" +
                            "\nTo‘liq nomi :\tAPB — Avtomaticheskiy Pistolet Besshumnyy (ba’zan APSB deb yuritiladi)" +
                            "\nAsosi :\tAPS — Stechkin avtomatik pistoleti (modernizatsiya)" +
                            "\nIshlab chiqarilgan davlat :\tSSSR (Rossiya)" +
                            "\nIshlab chiqaruvchi :\tTula Arms Plant (TOZ)" +
                            "\nIshlab chiqarilgan yili :\t1972-yil (APSning ovozsiz modifikatsiyasi sifatida)" +
                            "\nKalibr :\t9×18mm Makarov" +
                            "\nMagazin sig‘imi :\t20 ta patron" +
                            "\nOlov rejimlari :\tYarim avtomat / To‘liq avtomat" +
                            "\nOlov tezligi :\t≈ 700–750 o‘q/min" +
                            "\nO‘qning boshlang‘ich tezligi :\t≈ 290 m/s" +
                            "\nO‘qning energiyasi :\t≈ 290–310 Joule" +
                            "\nOg‘irligi (supressor + magazin bilan) :\t≈ 1.7–1.9 kg" +
                            "\nSupressor :\tAjraladigan ovozsizlantiruvchi qurilma" +
                            "\nMaxsus qo‘llanishi :\tGRU, KGB, spetsnaz maxfiy operatsiyalari";
                        Console.WriteLine(APB);
                        break;
                    case 15:
                        Console.Clear();
                        string Spp_1 =
                            "\n---  Spp-1 ---" +
                            "\nTo‘liq nomi :\tSPP-1 (Специальный Подводный Пистолет-1 — “Special Underwater Pistol-1”)" +
                            "\nIshlab chiqarilgan davlat :\tSSSR (hozir Rossiya)" +
                            "\nIshlab chiqaruvchi :\tishlab chiqaruvchi — Tula Arms Plant (TOZ) / TsNIITochMash" +
                            "\nServisga qabul qilingan / ishlab chiqarilgan yili :\t1971-yildan xizmatda; ishlab chiqish 1960-yillarning oxiri." +
                            "\nQurol turi / maqsadi :\tSuv osti pistoleti — suzuvchilar / frogmen (suv osti operatsiyalari uchun)" +
                            "\nKalibr / Patron :\t4.5 mm, patron turi 4.5×40 mmR (SPS) — maxsus dardo tipidagi suzuvchi o‘q otish uchun." +
                            "\nMagazin / o‘q sig‘imi :\n4 ta o‘q (to‘rt barrel / asosan 4 o‘qli “clip” bilan)" +
                            "\nOg‘irligi :\tBo‘shida ~ 950 g; yuklangan (o‘qlar bilan) ~ 1.03 kg" +
                            "\nUzunligi :\t~ 244 mm" +
                            "\nIshlash mexanizmi :\tDouble-action, har bir tetik bosishda navbatdagi barrel o‘q otadi (barrelar aylanuvchi / ketma-ketidan ishlaydi)." +
                            "\nO‘qning boshlang‘ich tezligi (air / havoda) :\t~ 240–250 m/s" +
                            "\nSuv ostidagi samarali nishon masofasi :\t~ 17 m (5 m chuqurlikda); chuqurlik oshishi bilan masofa qisqaradi — 20 m chuqurlikda ~11 m, 40 m chuqurlikda ~6 m etsa ham etkazishi mumkin deb ko‘rsatiladi.";
                        Console.WriteLine(Spp_1);
                        break;

                    case 16:
                        Console.Clear();
                        string PB =
                            "\n--- PB ---" +
                            "\nTo‘liq nomi :\tPB — Besshumnyy Pistolet (Ovozsiz pistolet)" +
                            "\nIshlab chiqarilgan davlat :\tSSSR (hozir Rossiya)" +
                            "\nIshlab chiqaruvchi :\tTsNIITochMash" +
                            "\nIshlab chiqarilgan yili :\t1967-yil" +
                            "\nQurol turi :\tMaxsus operatsiyalar uchun ovozsiz pistolet" +
                            "\nKalibr :\t9×18mm Makarov" +
                            "\nMagazin sig‘imi :\t8 ta patron" +
                            "\nOlov rejimi :\tYarim avtomat" +
                            "\nOlov tezligi :\tTaxm. 30–40 o‘q/min (pistoletlar uchun odatiy)" +
                            "\nOg‘irligi :\t950 g (supressor bilan)" +
                            "\nUzunligi :\t310 mm (supressor bilan), 170 mm (supressorsiz)" +
                            "\nBoshlang‘ich tezlik :\t290–300 m/s" +
                            "\nO‘qning energiyasi :\t290–310 Joule" +
                            "\nMaxsus xususiyati :\t- Ikkita bosqichli ovozsizlantirish tizimi: ichki va tashqi supressor";
                        Console.WriteLine(PB);
                        break;

                    case 17:
                        Console.Clear();
                        string Rugger_MARK_2 =
                            "\n--- Rugger MARK II ---" +
                            "\nTo‘liq nomi :\tSturm, Ruger & Co. – Ruger Mark II" +
                            "\nIshlab chiqarilgan davlat :\tAQSH" +
                            "\nIshlab chiqaruvchi :\tSturm, Ruger & Co." +
                            "\nIshlab chiqarilgan davri :\t1982–2005" +
                            "\nQurol turi :\tYarim avtomat sport pistoleti" +
                            "\nAsl maqsadi :\tSport otish, trenirovka, plinking" +
                            "\nKalibr :\t.22 Long Rifle (.22 LR)" +
                            "\nMagazin sig‘imi :\t10 ta patron (standart)" +
                            "\nOg‘irligi :\tModellariga qarab ~ 960–1100 g" +
                            "\nUzunligi :\tBarrel uzunligiga qarab 240–300 mm" +
                            "\nOtish mexanizmi :\tBlowback, yarim avtomat" +
                            "\nBoshlang‘ich tezlik (umumiy .22LR) :\tTaxm. 300–390 m/s (patron turiga qarab)" +
                            "\nO‘q energiyasi (umumiy .22LR) :\tOdatda 90–160 Joule diapazonida" +
                            "\nMaxsus xususiyatlari :\tJuda aniq otadi, qaytish kuchi past, boshlovchilar va sportchilar orasida mashhur";
                        Console.WriteLine(Rugger_MARK_2);
                        break;

                    case 18:
                        Console.Clear();
                        string APS =
                            "\n--- APS ---" +
                            "\nTo‘liq nomi :\tAPS — Avtomaticheskiy Pistolet Stechkina" +
                            "\nIshlab chiqarilgan davlat :\tSSSR (Rossiya)" +
                            "\nIshlab chiqaruvchi :\tIzhevsk Mechanical Plant (IzhMash)" +
                            "\nIshlab chiqarilgan yili :\t1951-yildan" +
                            "\nQurol turi :\tYarim avtomat / to‘liq avtomat pistolet" +
                            "\nKalibr :\t9×18mm Makarov" +
                            "\nMagazin sig‘imi :\t20 ta patron" +
                            "\nOlov rejimlari :\t• Yarim avtomat\t• To‘liq avtomat" +
                            "\nOlov tezligi :~750 o‘q/min (to‘liq avtomat rejimida)" +
                            "\nOg‘irligi (magazin bilan) :\t~1.22 kg" +
                            "\nOg‘irligi (aylanadigan qopqoqli fonar - butstock bilan) :\t~1.7 kg" +
                            "\nUzunligi :\t225 mm" +
                            "\nBoshlang‘ich o‘q tezligi :\t~340 m/s" +
                            "\nO‘qning energiyasi :\t~300–330 Joule" +
                            "\nMaxsus xususiyatlari :\t- Yog‘ochdan yasalgan qopqoq-butstok (taktik tayanish uchun)";
                        Console.WriteLine(APS);
                        break;

                    case 19:
                        Console.Clear();
                        string PM =
                            "\n--- PM ---" +
                            "\nTo‘liq nomi :\tPM — Pistolet Makarova" +
                            "\nIshlab chiqarilgan davlat :\tSSSR (Rossiya)" +
                            "\nIshlab chiqaruvchi :\tIzhevsk Mechanical Plant (IzhMash)" +
                            "\nXizmatga qabul qilingan yili :\t1951-yil" +
                            "\nQurol turi :\tYarim avtomat pistolet" +
                            "\nKalibr :\t9×18mm Makarov" +
                            "\nMagazin sig‘imi :\t8 ta patron" +
                            "\nOlov rejimi :\tYarim avtomat" +
                            "\nOlov tezligi :\tTaxminiy 30–40 o‘q/min (pistoletlar uchun umumiy ko‘rsatkich)" +
                            "\nOg‘irligi (magazin bilan) :\t~810–820 g" +
                            "\nBo‘yi / Uzunligi :\t161 mm" +
                            "\nBarrel uzunligi :\t93 mm" +
                            "\nBoshlang‘ich o‘q tezligi :\t~315 m/s" +
                            "\nO‘qning energiyasi :\t~300–310 Joule" +
                            "\nMaxsus xususiyatlari :\t- Juda ishonchli, oddiy konstruktsiya";
                        Console.WriteLine(PM);
                        break;

                    case 20:
                        Console.Clear();
                        string Margolin =
                            "\n--- Margolin ---" +
                            "\nTo‘liq nomi :\tMCM — Margolin Sport Pistoleti" +
                            "\nTo‘liq nomi (ruscha) :\tМЦМ — Малокалиберный Целевой Марголина" +
                            "\nLoyiha muallifi :\tMargarita Vladimirovna Margolina (M. V. Margolin)" +
                            "\nIshlab chiqarilgan davlat :\tSSSR (Rossiya)" +
                            "\nIshlab chiqarilgan joyi :\tIzhevsk Mechanical Plant (IzhMash)" +
                            "\nIshlab chiqarilgan yili :\t1948-yildan" +
                            "\nQurol turi :\tSport va trenirovka uchun yarim avtomat .22 LR pistoleti" +
                            "\nKalibr :\t.22 Long Rifle (.22 LR)" +
                            "\nMagazin sig‘imi ;\t10 ta patron" +
                            "\nOlov rejimi :\tYarim avtomat" +
                            "\nOlov tezligi :\tSport pistoletlari uchun odatiy 30–40 o‘q/min" +
                            "\nOg‘irligi :\t~ 0.9 kg (modelga qarab 880–930 g)" +
                            "\nUzunligi :\t240–270 mm (barrel uzunligiga qarab)" +
                            "\nBarrel uzunligi :\t130 mm atrofida" +
                            "\nBoshlang‘ich tezlik :\t~ 280–320 m/s (standart .22LR patroniga qarab)" +
                            "\nO‘qning energiyasi :\tOdatiy 90–160 Joule (sport patroni bo‘yicha)" +
                            "\nMaxsus xususiyatlari :\t- Juda aniq sport pistoleti";
                        Console.WriteLine(Margolin);
                        break;

                    case 21:
                        Console.Clear();
                        string Walther_P38 =
                            "\n---  Walther P38 ---" +
                            "\nTo‘liq nomi :\tTo‘liq nomi" +
                            "\nIshlab chiqarilgan davlat :\tGermaniya (Nazi Germany)" +
                            "\nIshlab chiqaruvchi :\tCarl Walther GmbH" +
                            "\nIshlab chiqarilgan yili :\t1938–1945 (asosiy ishlab chiqarish)" +
                            "\nQurol turi :\tYarim avtomat xizmat pistoleti" +
                            "\nKalibr :\t9×19mm Parabellum" +
                            "\nMagazin sig‘imi :\t8 ta patron" +
                            "\nOlov rejimi :\tYarim avtomat" +
                            "\nOtish mexanizmi :\tDA/SA (double-action / single-action) — zamonasi uchun juda innovatsion" +
                            "\nOg‘irligi :\t~ 800–865 g (modeliga qarab)" +
                            "\nUzunligi :\t216 mm" +
                            "\nBarrel uzunligi :\t125 mm" +
                            "\nBoshlang‘ich o‘q tezligi :~ 350–365 m/s" +
                            "\nO‘qning energiyasi :\tOdatdagi 9×19 mm uchun ~ 480–600 Joule diapazonida" +
                            "\nMaxsus xususiyatlari :- O‘z davrida birinchi ommaviy DA/SA pistolet";
                        Console.WriteLine(Walther_P38);
                        break;

                    case 22:
                        Console.Clear();
                        string Browning_Hi_Power =
                            "\n--- Browning Hi-Power ---" +
                            "\nTo‘liq nomi :\tBrowning Hi-Power (P35, GP-35)" +
                            "\nIshlab chiqarilgan davlat :\t🇧🇪 Belgiya (FN Herstal) — keyinchalik Kanada (Inglis), Argentina, Vengriya, Turkiya va boshqalar" +
                            "\nIshlab chiqarilgan yili :\t1935 (rasman qabul qilingan)" +
                            "\nKalibr :\t9×19 mm Parabellum (asosiy), 7.65×21mm, .40 S&W versiyalari ham mavjud" +
                            "\nMagazin sig‘imi :\t13 ta (standart), keyinchalik 15–20 o‘qli magazinlar" +
                            "\nOlov tezligi :\tYarim avtomat (faqat single-fire)" +
                            "\nOg‘irligi :\t~1.0 kg (to‘la yuklangan holda 1.1 kg ga yaqin)" +
                            "\nO‘qning boshlang‘ich tezligi :\t~335–350 m/s (9×19 mm)" +
                            "\nO‘q energiyasi :\t~450–500 J" +
                            "\nUzluksiz ishlab chiqarish :\t1935–2017 (FN tomonidan), hozir modern klonlari ishlab chiqariladi";
                        Console.WriteLine(Browning_Hi_Power);
                        break;

                    case 23:
                        Console.Clear();
                        string Walther_PPK =
                            "\n--- Walther PPK ---" +
                            "\nTo‘liq nomi :\tWalther PPK (Polizei Pistole Kriminalmodell)" +
                            "\nIshlab chiqarilgan davlat \t🇩🇪 Germaniya (Carl Walther GmbH)" +
                            "\nIshlab chiqarila boshlagan yili :\t1931" +
                            "\nKalibr :\t• 7.65×17mm (.32 ACP) — eng mashhur\t• 9×17mm (.380 ACP / 9mm Kurz)\t• .22 LR varianti ham mavjud" +
                            "\nMagazin sig‘imi :\t• 7+1 (.32 ACP)\t• 6+1 (.380 ACP)\t• 10+1 (.22 LR)" +
                            "\nOlov rejimi :\tYarim avtomat (single-action / double-action)" +
                            "\nOg‘irligi :\t~590 g (bo‘sh holat)" +
                            "\nUmumiy uzunligi :\t~155 mm" +
                            "\nO‘qning boshlang‘ich tezligi :\t• ~280 m/s (.32 ACP)\t• ~290 m/s (.380 ACP)" +
                            "\nO‘q energiyasi :\t~150–200 J" +
                            "\nMaxsus :\tMaxfiy xizmatlar, politsiya uchun ishlab chiqilgan; eng mashhur film qurollaridan biri (James Bond)";
                        Console.WriteLine(Walther_PPK);
                        break;

                    case 24:
                        Console.Clear();
                        string TT =
                            "\n--- TT ---" +
                            "\nTo‘liq nomi :\tTT-33 (Tokarev Tula, 1933 modeli)" +
                            "\nIshlab chiqarilgan davlat :\t🇷🇺 Sovet Ittifoqi" +
                            "\nIshlab chiqarila boshlagan yili :\t1933" +
                            "\nKalibr :\t7.62×25mm Tokarev" +
                            "\nMagazin sig‘imi :\t8 o‘q" +
                            "\nOlov rejimi :\tYarim avtomat" +
                            "\nOg‘irligi :\t~940 g (bo‘sh)\r" +
                            "\nUmumiy uzunligi :\t195 mm" +
                            "\nBarrel uzunligi :\t116 mm" +
                            "\nO‘qning boshlang‘ich tezligi :\t~420–450 m/s (o‘q turiga qarab)" +
                            "\nO‘q energiyasi :\t~500–600 J" +
                            "\nPenetratsiya :\tJuda yuqori — 7.62×25 o‘qi po‘lat dubulg‘alarni, 1 mm qalin po‘lat plitalarni teshib o‘tishi bilan mashhur" +
                            "\nMaxsus :\tPM (Makarov) chiqmaguncha SSSRning asosiy pistoleтi bo‘lgan";
                        Console.WriteLine(TT);
                        break;

                    case 25:
                        Console.Clear();
                        string Nambu_Type_14 =
                            "\n--- Nambu Type 14 ---" +
                            "\nTo‘liq nomi :\tType 14 Nambu Pistol" +
                            "\nIshlab chiqarilgan davlat :\t🇯🇵 Yaponiya (Imperial Japan)" +
                            "\nIshlab chiqarila boshlagan yili :\t1925" +
                            "\nKalibr :\t8×22mm Nambu" +
                            "\nMagazin sig‘imi :\t8 o‘q" +
                            "\nOlov rejimi :\tYarim avtomat" +
                            "\nOg‘irligi :\t~900 g" +
                            "\nUmumiy uzunligi :\t230 mm" +
                            "\nBarrel uzunligi ;\t117 mm" +
                            "\nO‘qning boshlang‘ich tezligi :\t~290–320 m/s" +
                            "\nO‘q energiyasi :\t~220–250 J" +
                            "\nIshlanish davri :\tIkkinchi jahon urushi davrida eng ko‘p qo‘llanilgan yapon pistoleтi" +
                            "\nKamchiliklari :\tPast kuchli patron (zaif), sovuqda ishonchsiz bo‘lishi, noqulay qo‘l tutqichi" +
                            "\nAfzalliklari :\tYengil, soddaroq konstruksiya, oson ishlab chiqariladigan";
                        Console.WriteLine(Nambu_Type_14);
                        break;
                    case 26:
                        Console.Clear();
                        string M1911_A1 =
                            "\n--- M1911-A1 ---" +
                            "\nTo‘liq nomi :\tColt M1911A1 Government Model" +
                            "\nIshlab chiqarilgan davlat :\t🇺🇸 AQSh" +
                            "\nIshlab chiqarila boshlagan yili :\t1926 (M1911 modernizatsiya qilingan versiyasi — A1 modeli)" +
                            "\nAsl M1911 yaratilgan yili :\t1911" +
                            "\nKalibr :\t.45 ACP (11.43×23mm)" +
                            "\nMagazin sig‘imi :\t7 o‘q (standart), keyinchalik 8 o‘qli ham mavjud" +
                            "\nOlov rejimi :\tYarim avtomat" +
                            "\nOg‘irligi :\t~1.1 kg (magazin bilan)" +
                            "\nUmumiy uzunligi :\t218 mm" +
                            "\nBarrel uzunligi :\t127 mm (5 inch)" +
                            "\nO‘qning boshlang‘ich tezligi :\t~250–260 m/s" +
                            "\nO‘q energiyasi :\t~470–500 J" +
                            "\nMateriali :\tTo‘liq po‘lat" +
                            "\nQaysi armiya ishlatgan :\tAQSh armiyasi, dengiz piyodalari, ayniqsa Ikkinchi jahon urushi, Koreya urushi va Vetnam urushida" +
                            "\nAfzalliklari :\tKuchli zarba (stopping power), ishonchlilik, mustahkamlik" +
                            "\nKamchiliklari :\tOg‘ir, magazin sig‘imi kam";
                        Console.WriteLine(M1911_A1);
                        break;

                    case 27:
                        Console.Clear();
                        string Schwarzlose_1908 =
                            "\n--- Schwarzlose 1908 ---" +
                            "\nTo‘liq nomi :\tSchwarzlose Selbstladepistole Modell 1908" +
                            "\nIshlab chiqarilgan davlat :\t🇩🇪 Germaniya (Deutsches Reich)" +
                            "\nIshlab chiqarila boshlagan yili :\t1908" +
                            "\nKonstruktor :\tAndreas Wilhelm Schwarzlose" +
                            "\nKalibr :\t7.63×25mm Mauser yoki 9mm Browning Long (modellariga qarab)" +
                            "\nMagazin sig‘imi :\t6 o‘q" +
                            "\nOlov rejimi :\tYarim avtomat" +
                            "\nQurol turi :\tBlow-forward (nodir, kam uchraydigan mexanizm)" +
                            "\nOg‘irligi :\t~850–900 g" +
                            "\nUmumiy uzunligi :\t~260 mm" +
                            "\nBarrel uzunligi :\t~150 mm" +
                            "\nO‘qning boshlang‘ich tezligi :\t~330–360 m/s" +
                            "\nO‘q energiyasi :\t~450–500 J (7.63×25 uchun)" +
                            "\nXususiyati :\tBarrel orqaga emas, oldinga siljiydi — juda kam uchraydigan konstruktsiya" +
                            "\nKamchiliklari :\tIshonchliligi pastroq, mexanizmi murakkab, ishlab chiqarish qimmat" +
                            "\nAfzalliklari :\tAniqligi yaxshi, juda noodatiy texnik yechim";
                        Console.WriteLine(Schwarzlose_1908);
                        break;
                    case 28:
                        Console.Clear();
                        string Luger_P08 =
                            "\n--- Luger P08 ---" +
                            "\nTo‘liq nomi :\tPistole Parabellum P08 (Luger P08)" +
                            "\nIshlab chiqarilgan davlat :\t🇩🇪 Germaniya (Deutsches Reich)" +
                            "\nIshlab chiqarila boshlagan yili :\t1908" +
                            "\nAsl variant yaratilgan yili :\t1898 (Georg Luger tomonidan)" +
                            "\nKalibr :\t9×19mm Parabellum (asosiy)\tBa’zi 7.65×21mm Luger versiyalari ham bo‘lgan" +
                            "\nMagazin sig‘imi :\t8 o‘q" +
                            "\nOlov rejimi :\tYarim avtomat" +
                            "\nIshlash mexanizmi :\tToggle-lock (o‘ziga xos “tiz cho‘kish” mexanizmi)" +
                            "\nOg‘irligi :\t~871 g" +
                            "\nUmumiy uzunligi :\t222 mm" +
                            "\nBarrel uzunligi :\t100 mm (standart), boshqa uzun modellari ham mavjud" +
                            "\nO‘qning boshlang‘ich tezligi :\t~320–350 m/s" +
                            "\nO‘q energiyasi :\t~450–500 J" +
                            "\nXizmatda bo‘lgan davri :\t1908–1945 (Germaniya armiyasi, I va II jahon urushlarida)" +
                            "\nAfzalliklari :\tJuda aniq, ergonomik, yuqori sifatli ishlangan" +
                            "\nKamchiliklari :\tIshlab chiqarish qiyin va qimmat, ifloslikka sezgir";
                        Console.WriteLine(Luger_P08);
                        break;

                    case 29:
                        Console.Clear();
                        string Mauser_C96 =
                            "\n---  Mauser C96 ---" +
                            "\nTo‘liq nomi :\tMauser Selbstladepistole C96" +
                            "\nLaqab(lar) :\t“Broomhandle” (supa-sopol sopiga o‘xshagani uchun)" +
                            "\nIshlab chiqarilgan davlat :\t🇩🇪 Germaniya" +
                            "\nIshlab chiqarila boshlagan yili :\t1896" +
                            "\nIshlangan davri :\t1896–1937" +
                            "\nKalibr :\tAsosiy: 7.63×25mm Mauser\tBa’zi variantlar: 9×19mm, 9×25mm" +
                            "\nMagazin sig‘imi :\t10 o‘q (ichki magazin, tepadan klip bilan to‘ldiriladi)" +
                            "\nOlov rejimi :\tYarim avtomat (ba’zi M712 Schnellfeuer modeli – avtomat)" +
                            "\nOg‘irligi :\t~1.13 kg" +
                            "\nUmumiy uzunligi :\t288 mm" +
                            "\nBarrel uzunligi :\t140 mm" +
                            "\nO‘qning boshlang‘ich tezligi :\t~430–440 m/s (7.63×25mm uchun)" +
                            "\nO‘q energiyasi :\t~600–700 J" +
                            "\nMaxsus xususiyati :\tYog‘och kabzasi qurol g‘ilofi/so‘mka va butt-stock sifatida ishlatiladi (karabinga o‘xshab qoladi)" +
                            "\nMashhurligi :\tImperator Xitoy, Rossiya, Germaniya va boshqa ko‘plab mamlakatlarda keng qo‘llangan" +
                            "\nAfzalliklari :\tJuda kuchli patron, uzoq masofa uchun aniq, juda ishonchli" +
                            "\nKamchiliklari :\tOg‘ir, magazin ichki (magazin almashtirib bo‘lmaydi), temir qismlar ko‘p — ishlab chiqarish qimmat";
                        Console.WriteLine(Mauser_C96);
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
    public static class Revolerlar
    {
        public static void ShowInfo()
        {
            while (true)
            {
                Console.Clear();
                string revolerlar =
                    "--- Revoverlar ---" +
                    "\n\n1. Chiappa Rhino" +
                    "\n2. Colt Python" +
                    "\n3. Smith & Wesson Model 36" +
                    "\n4. Landstad 1900" +
                    "\n5. Colt New Service" +
                    "\n6. Webley-Fosbery" +
                    "\n7. Nagant" +
                    "\n8. Webley Mk.4.38" +
                    "\n9.Colt Peacemaker" +
                    "\n0. Orqaga";
                Console.WriteLine(revolerlar);
                Console.WriteLine("Tanlov: ");

                if (!int.TryParse(Console.ReadLine(), out int tanlov))
                {
                    Console.WriteLine("Faqat raqam kiriting!");
                    Console.ReadKey();
                    continue;
                }

                if (tanlov == 0) break; // orqaga qaytish
                Console.Clear();
                switch (tanlov)
                {
                    case 1:
                        Console.Clear();
                        string Chiappa_Rhino =
                            "--- Chiappa Rhino ---" +
                            "\n\nTo‘liq nomi :\tChiappa Rhino Revolver" +
                            "\nIshlab chiqaruvchi davlat :\tItaliya" +
                            "\nIshlab chiqaruvchi kompaniya :\tChiappa Firearms" +
                            "\nIshlab chiqarilgan yili :\t2010-yilda taqdim etilgan" +
                            "\nKalibr :\t.357 Magnum / .38 Special (asosiy modeli)\tBa’zi versiyalari: 9×19mm, .40 S&W" +
                            "\nBaraban (magazin) hajmi :\t6 ta patron" +
                            "\nOlov tezligi :\tYarim avtomatik emas — double action / single action revolver (aniq “olov tezligi” bo‘lmaydi, otuvchi tezligiga bog‘liq)" +
                            "\nOg‘irligi :\t700–950 g (modeliga qarab)" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 390–450 m/s (.357 Magnum bilan)" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~ 750–900 J (.357 Magnum bilan)" +
                            "\nUnikal xususiyati :\tBarrel pastki kameradan o‘q uzadi, bu esa tepish (recoil)ni keskin kamaytiradi";
                        Console.WriteLine(Chiappa_Rhino);
                        break;

                    case 2:
                        Console.Clear();
                        string Colt_Python =
                            "--- Colt Python ---" +
                            "\n\nTo‘liq nomi :\tColt Python .357 Magnum Revolver" +
                            "\nIshlab chiqaruvchi davlat :\tAQSH" +
                            "\nIshlab chiqaruvchi kompaniya :\tColt’s Manufacturing Company" +
                            "\nIshlab chiqarilgan yili :\t1955-yilda ishlab chiqarila boshlagan\t1999-yilgacha klassik\t2020-yildan qayta ishlab chiqarilmoqda" +
                            "\nKalibr :\t.357 Magnum (shuningdek .38 Special patronlarini ham qabul qiladi)" +
                            "\nMagazin / Baraban hajmi :\t6 ta patron" +
                            "\nOlov tezligi :\tRevolver — double action / single action (aniq o‘q otish tezligi otuvchiga bog‘liq)" +
                            "\nOg‘irligi :\t1 230–1 380 g (barrel uzunligiga qarab, klassik 6 modeli: 1.28 kg)" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 430–480 m/s (.357 Magnum)" +
                            "\nO‘qning boshlang‘ich energiyasiv :\t~ 800–900 J" +
                            "\nBarrel uzunligi variantlari :\t2.5\", 3\", 4\", 6\", 8\"" +
                            "\nMaxsus xususiyatlari :\tJuda aniq, premium sifat, juda yumshoq spusk (trigger), “Revolverlarning Rolls-Royce’i” deb ataladi";
                        Console.WriteLine(Colt_Python);
                        break;

                    case 3:
                        Console.Clear();
                        string Smith_Wesson_Model_36 =
                            "--- Smith & Wesson Model 36 ---" +
                            "\n\nTo‘liq nomi :\tSmith & Wesson Model 36 “Chief’s Special”" +
                            "\nIshlab chiqaruvchi davlat :\tAQSH" +
                            "\nIshlab chiqaruvchi kompaniya :\tSmith & Wesson" +
                            "\nIshlab chiqarilgan yili :\t1950-yilda taqdim etilgan" +
                            "\nKalibr :\t.38 Special" +
                            "\nBaraban (magazin) hajmi :\t5 ta patron" +
                            "\nOlov turi / tezligi :\tRevolver — double action / single action (otish tezligi otuvchiga bog‘liq)" +
                            "\nOg‘irligi :\t~ 620 g (klassik po‘lat modeli)" +
                            "\nBarrel uzunligi :\t2.0\" (asosiy modeli)" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 230–250 m/s (.38 Special standart)" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~ 200–260 J (patronga qarab)" +
                            "\nRama o‘lchami :\tJ-Frame (eng kichik Smith & Wesson ramasi)" +
                            "\nMaxsus xususiyati :\tJuda ixcham, yashirin ko‘tarish (concealed carry) uchun yaratilgan, politsiya orasida mashhur bo‘lgan model";
                        Console.WriteLine(Smith_Wesson_Model_36);
                        break;

                    case 4:
                        Console.Clear();
                        string Landstad_1900 =
                            "--- Landstad 1900 ---" +
                            "\n\nTo‘liq nomi :\tLandstad 1900 Automatic Revolver" +
                            "\nIshlab chiqaruvchi davlat :\tNorvegiya" +
                            "\nDizayner :\tHalvard Landstad" +
                            "\nIshlab chiqarilgan yili :\t1900 (faqat prototip)" +
                            "\nIshlab chiqarilgan soni :\t1–2 dona prototip (seriyali ishlab chiqarilmagan)" +
                            "\nQurol turi:\tGibrid yarim-avtomat + revolver (unikal mexanizm)" +
                            "\nKalibr :\t7.5 mm Nagant (ba’zan 7.63 mm deb ko‘rsatiladi)" +
                            "\nMagazin / baraban sig‘imi :\tRevolver barabani: 6 ta patron + ichki jurnali (magazin): 3 dona (jami 9)" +
                            "\nAvtomatika turi :\tBlowback asosida o‘ziga xos gibrid tizim" +
                            "\nOlov rejimi :\tSingle-action / yarim-avtomatik gibrid" +
                            "\nBarrel uzunligi :\t~100 mm (taxminiy)" +
                            "\nUmumiy uzunligi :\t~220 mm (taxminiy)" +
                            "\nOg‘irligic :\tAniq ma’lumot yo‘q, ammo baholanishi bo‘yicha 900–1100 g" +
                            "\nBoshlang‘ich tezlik :\t≈ 220–260 m/s (Nagant patroniga xos)" +
                            "\nEnergiya :\t≈ 150–200 J" +
                            "\nMaxsus xususiyat :\tDunyo tarixidagi birinchi va yagona “semi-automatic revolver with internal magazine”" +
                            "\nHolati :\tNorvegiya Harbiy Muzeyida saqlanadi";
                        Console.WriteLine(Landstad_1900);
                        break;

                    case 5:
                        Console.Clear();
                        string Colt_New_Service =
                            "--- Colt New Service ---" +
                            "\n\nTo‘liq nomi\tColt New Service Revolver\r\nIshlab chiqaruvchi\tColt’s Manufacturing Company\r\nDavlat\tAQSH\r\nIshlab chiqarilgan yili\t1898–1941\r\nIshlab chiqarilgan soni\t~356,000 dona\r\nQurol turi\tKatta ramkali double-action revolver\r\nKalibr(lar)\tEng mashhurlari:\r\n• .45 Colt\r\n• .38-40 Winchester\r\n• .44-40 Winchester\r\n• .44 Russian / .44 Special\r\n• .455 Webley\r\n• .45 ACP (M1917 versiyasi)\r\nBaraban sig‘imi\t6 ta patron\r\nOlov rejimi\tDouble-action / Single-action\r\nBarrel uzunligi variantlari\t4\", 4.5\", 5\", 5.5\", 6\", 7.5\"\r\nUmumiy uzunlik\tBarrelga bog‘liq (5.5\" barrel: taxm. 29 sm)\r\nOg‘irligi\t1.0–1.15 kg (kalibr va barrelga qarab)\r\nBoshlang‘ich tezlik\tTaxminan 220–270 m/s (kalibrga qarab .45 Colt, .44 Special va .455 Webley uchun)\r\nO‘q energiyasi\t350–500 J (patron turiga ko‘ra)\r\nMateriali\tPo‘lat ramka, yog‘och yoki bakelit dastak\r\nXizmat tarixi\tAQSH armiyasi, Kanada armiyasi, Britaniya qo‘shinlari (WW1), politsiya birliklari\r\nMashhur versiyasi\tColt M1917 – .45 ACP uchun moslashtirilgan harbiy versiya";
                        Console.WriteLine(Colt_New_Service);
                        break;

                    case 6:
                        Console.Clear();
                        string Webley_Fosbery =
                            "--- Webley-Fosbery ---" +
                            "\n\nTo‘liq nomi\tWebley–Fosbery Automatic Revolver\r\nIshlab chiqaruvchi\tWebley & Scott (Birmingham, UK)\r\nDavlat\tBuyuk Britaniya\r\nIxtirochi\tMayor George Vincent Fosbery (Victoria Cross olgan)\r\nDizayn yili\t1895\r\nIshlab chiqarilgan yillar\t1901–1924\r\nIshlab chiqarilgan soni\t~4,000 dona (juda kam)\r\nQurol turi\tAvtomatik revolver (slide–driven cylinder)\r\nKalibrlari\t• .455 Webley (asosiy)\r\n• .38 ACP (kam ishlab chiqarilgan)\r\nBaraban sig‘imi\t6 ta (.455 Webley)\r\n8 ta (.38 ACP)\r\nOlov rejimi\tAvtomatik double-action (har bir zarbdan keyin o‘zi qayta kuraklanadi)\r\nBarrel uzunligi\t6\" yoki 7.5\" variantlar\r\nUmumiy uzunlik\t28–32 sm (barrelga bog‘liq)\r\nOg‘irligi\t≈ 1.1–1.3 kg\r\nBoshlang‘ich tezlik\t~ 190–230 m/s\r\nO‘q energiyasi\t~ 300–450 J\r\nMateriali\tPo‘lat ramka, ebonit / yog‘och dastak\r\nMexanizm xususiyati\tÜstki slayd orqaga qaytganda barabanni avtomatik aylantiradi — revolver bo‘lsa ham yarim avtomat kabi ishlaydi\r\nMashhurligi\t“The Maltese Falcon” filmida Sam Spade quroli sifatida mashhur\r\nKamchiliklari\tLoy, changda oson ishdan chiqadi (juda murakkab mexanizm)\r\nKimlar ishlatgan\tBritaniya ofitserlari, sport otuvchilar, duelchilar";
                        Console.WriteLine(Webley_Fosbery);
                        break;

                    case 7:
                        Console.Clear();
                        string Nagant =
                            "--- Nagant ---" +
                            "\n\nTo‘liq nomi :\tRevolver Nagana obr. 1895 g. (Nagant M1895)\r" +
                            "\nIshlab chiqarilgan davlat :\tRossiya Imperiyasi / keyinchalik SSSR\r" +
                            "\nIshlab chiqarilgan yillari :\t1895–1950-yillar\r" +
                            "\nQurol turi :\tRevolver\r" +
                            "\nKalibr :\t7.62×38mmR Nagant\r" +
                            "\nMagazin (baraban) sig‘imi :\t7 ta o‘q\r" +
                            "\nOlov tezligi (praktik) :\t~10–15 o‘q/min (qo‘lda qayta tortish bilan)\r" +
                            "\nTez otilish rejimi :\tSingle-Action va Double-Action (BA'ZI versiyalarda faqat SA)\r" +
                            "\nUmumiy uzunligi :\t234 mm\r" +
                            "\nBarrel uzunligi :\t114 mm\r" +
                            "\nOg‘irligi (bo‘sh) :\t~0.75 kg (750 g)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t270–290 m/s (patronga qarab)\r" +
                            "\nO‘q energiyasi :\t~200–220 J\r" +
                            "\nMateriali :\tPo‘lat\r" +
                            "\nMaxsus xususiyat :\tBaraban otish vaqtida barrelga yaqinlashib, gaz muhrlanishi yaratadi";
                        Console.WriteLine(Nagant);
                        break;

                    case 8:
                        Console.Clear();
                        string Webley_Mk =
                            "--- Webley Mk.4.38 ---" +
                            "\n\nTo‘liq nomi :\tWebley Revolver Mk IV (.38/200)\r" +
                            "\nIshlab chiqarilgan davlat :\tBuyuk Britaniya\r" +
                            "\nIshlab chiqarilgan yili :\t1927-yildan boshlab (asosiy ishlab chiqarish 1930–1963)\r" +
                            "\nQurol turi :\tRevolver\r" +
                            "\nKalibr :\t.38/200 Webley (9×20mmR)\r" +
                            "\nMagazin (baraban) sig‘imi :\t6 ta o‘q\r" +
                            "\nOlov tezligi (praktik) :\t~12–18 o‘q/min\r" +
                            "\nTez otilish rejimi :\tDouble-Action / Single-Action\r" +
                            "\nUzunligi :\t260 mm (o‘rtacha)\r" +
                            "\nBarrel uzunligi :\t102 mm (4 inch)\r" +
                            "\nOg‘irligi :\t~0.76 kg (760 g)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t190–200 m/s\r" +
                            "\nO‘q energiyasi :\t~250 J\r" +
                            "\nMexanizmi :\tTop-break (qurol yuqoriga ochiladi, barcha g‘iloflarni bir vaqtning o‘zida chiqaradi)\r" +
                            "\nIshlab chiqaruvchi :\tWebley & Scott\r" +
                            "\nXizmatda :\tBritaniya politsiyasi va harbiylari (1930–1980-yillar)";
                        Console.WriteLine(Webley_Mk);
                        break;

                    case 9:
                        Console.Clear();
                        string Colt_Peacemaker =
                            "--- Colt Peacemaker ---" +
                            "\n\nTo‘liq nomi :\tColt Single Action Army (SAA) Revolver — “Colt Peacemaker”\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSH\r" +
                            "\nIshlab chiqarilgan yili :\t1873 (hozirgacha turli seriyalar ishlab chiqariladi)\r" +
                            "\nQurol turi :\tRevolver\r" +
                            "\nKalibr (asosiy) :\t.45 Colt (eng mashhur)\r" +
                            "\nQo‘shimcha kalibr variantlari :\t.44-40, .38-40, .32-20, .357 Magnum, .22LR va boshqa\r" +
                            "\nBaraban sig‘imi :\t6 ta o‘q\r\nOlov tezligi\t~ 10–12 o‘q/min (qo‘lda qayta kaklash talab qilinadi)\r" +
                            "\nOq otish rejimi :\tSingle-Action (har bir otishda barabanni kaklash kerak)\r" +
                            "\nUmumiy uzunligi :\t~ 275–290 mm (barrel uzunligiga qarab)\r" +
                            "\nBarrel uzunligi variantlari :\t4.75\", 5.5\", 7.5\" (klassik)\r" +
                            "\nOg‘irligi :\t~ 1.0–1.1 kg\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t250–270 m/s (kalibrga qarab farq qiladi)\r" +
                            "\nO‘qning boshlang‘ich energiyasi :\t~ 450–600 J\r" +
                            "\nIshlab chiqaruvchi :\tColt’s Manufacturing Company\r" +
                            "\nMashhurligi :\tVayld Vest, kovboylar, AQSH armiyasi va ko‘plab filmlarda";
                        Console.WriteLine(Colt_Peacemaker);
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
    public static class Katta_Kalibrlar
    {
        public static void ShowInfo()
        {
            while (true)
            {
                Console.Clear();   // 🔥 BO‘LIMGA KIRGANDA ESKI EKRAN YO‘QOLADI
                string Katta_Kalibrlar =
                    "--- Katta Kalibrlar ---" +
                    "\n\n1. Chey Tac M200" +
                    "\n2. OSV-96" +
                    "\n3. Barrett MB2" +
                    "\n4. RPG-7" +
                    "\n5. PTRS" +
                    "\n6. PTRD" +
                    "\n0. Ortga";
                Console.WriteLine(Katta_Kalibrlar);
                Console.Write("Tanlov: ");

                if (!int.TryParse(Console.ReadLine(), out int tanlov))
                {
                    Console.WriteLine("Faqat raqam kiriting!");
                    Console.ReadKey();
                    continue;
                }

                if (tanlov == 0) break; // orqaga qaytish
                Console.Clear();
                switch (tanlov)
                {
                    case 1:
                        Console.Clear();
                        string Chey_Tac_M200 =
                            "--- Chey Tac M200 ---" +
                            "\n\nTo‘liq nomi :\tCheyTac M200 Intervention\r" +
                            "\nIshlab chiqaruvchi davlat :\tAQSH\r" +
                            "\nYaratilgan yili :\t2001–2002 yillarda ishlab chiqilgan\r" +
                            "\nQurol turi :\tUzun masofali yuqori aniqlikdagi (snayper) karabin\r" +
                            "\nKalibr :\t.408 CheyTac (maxsus uzoq masofa patroni)\r" +
                            "\nO‘q otish mexanizmi :\tBolt-action (qo‘lda qayta zaryadlanadigan)\r" +
                            "\nMagazin sig‘imi :\t5 ta patron\r" +
                            "\nOg‘irligi :\t~ 12–13 kg (uskunalar bilan birga)\r" +
                            "\nBarrel uzunligi :\t~ 29–30 dyuym (modeliga qarab)\r" +
                            "\nEng samarali masofa :\t1,500 – 2,000+ metr (sharoitga qarab)\r" +
                            "\nMaksimal nazariy masofa :\t2,500 metr va undan ko‘p (ilmiy testlarda)\r" +
                            "\nMateriali :\tAviatsion alyuminiy, yuqori sifatli po‘lat\r" +
                            "\nAsosiy qo‘llanilishi :\tMaxsus kuchlar, uzoq masofadagi nishonlarga aniqlik bilan otish";
                        Console.WriteLine(Chey_Tac_M200);
                        break;

                    case 2:
                        Console.Clear();
                        string OSV_96 =
                            "--- OSV-96 ---" +
                            "\n\nTo‘liq nomi :\tOSV-96 “Vzlomshchik” (ОСВ-96 «Взломщик»)\r" +
                            "\nIshlab chiqaruvchi davlat :\tRossiya\r" +
                            "\nIshlab chiqaruvchi :\tKBP Instrument Design Bureau\r" +
                            "\nIshlab chiqarish boshlangan :\tTaxminan 1990-yillar o‘rtasi\r" +
                            "\nQurol turi :\tKatta kalibrli uzoq masofali snayper karabini\r" +
                            "\nKalibr :\t12.7×108 mm\r" +
                            "\nO‘q otish mexanizmi :\tGazli avtomatika (avtomatik qayta zaryad)\r" +
                            "\nMagazin sig‘imi :\t5 ta patron\r" +
                            "\nBarrel uzunligi :\t~ 1000 mm atrofida (katta kalibr uchun mos)\r" +
                            "\nUmumiy uzunligi :\tTaxminan 1700 mm (yig‘ilganda qisqaradi)\r" +
                            "\nOg‘irligi :\t~ 12–13 kg\r" +
                            "\nEng samarali masofa :\t~ 1500–1800 m\r" +
                            "\nAsosiy vazifasi :\tUzoq masofada: texnika, yengil zirhli nishonlar, transport, pozitsiyalarni yo‘q qilish\r" +
                            "\nMaxsus xususiyatlari :\tKatlanadigan (buklanadigan) dizayn — tashish osonroq";
                        Console.WriteLine(OSV_96);
                        break;

                    case 3:
                        Console.Clear();
                        string Barrett_MB2 =
                            "--- Barrett MB2 ---" +
                            "\n\nTo‘liq nomi :\tBarrett M82 Anti-Materiel Rifle (M82A1 / M107)\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSH\r" +
                            "\nIshlab chiqaruvchi :\tBarrett Firearms Manufacturing\r" +
                            "\nIshlab chiqarilgan yili :\t1982 (ishlab chiqarish boshlanishi)\r" +
                            "\nQurol turi ;\tKattakalibrli snayper karabini (Anti-materiel rifle)\r" +
                            "\nKalibr :\t12.7×99 mm NATO (.50 BMG)\r" +
                            "\nMexanizm :\tRecoil-operated, semi-automatic (yarim avtomatik)\r" +
                            "\nMagazin sig‘imi :\t10 ta patron\r" +
                            "\nUmumiy uzunligi :\t~ 1450 mm\r" +
                            "\nBarrel uzunligi :\t737 mm (29)\r" +
                            "\nOg‘irligi :\t~ 12–14 kg (variantga qarab)\r" +
                            "\nEng samarali masofa :\t~ 1500–1800 m\r" +
                            "\nMaksimal nazariy masofa :\t2000+ m\r" +
                            "\nAsosiy vazifa :\tTexnika, transport, engil zirhli nishonlarni uzoq masofadan yo‘q qilish\r" +
                            "\nXususiyati :\tKuchli muzlov hukmi bilan mashhur, AQSH armiyasining asosiy .50 BMG snayperi";
                        Console.WriteLine(Barrett_MB2);
                        break;

                    case 4:
                        Console.Clear();
                        string RPG_7 =
                            "--- RPG-7 ---" +
                            "\n\nTo‘liq nomi :\tRPG-7 — Ruchnoy Protivotankoviy Granatomyot (Qo‘lga o‘rnatiladigan tankka qarshi granatomyot)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqaruvchi :\tBazalt (Moskva)\r" +
                            "\nIshlab chiqarishni boshlanishi :\t1961-yil\r" +
                            "\nQurol turi :\tTankka qarshi granatomyot (raketa-granata otar)\r" +
                            "\nOlov tizimi :\tReaktiv granata\r" +
                            "\nO‘q-dorisi :\tPG-7 seriyasi (turli variantlar)\r" +
                            "\nGranata diametri :\t40 mm / 70–93 mm (kalibr granata turiga qarab)\r" +
                            "\nOg‘irligi (qurol o‘zi) :\t~ 7 kg\r" +
                            "\nGranata og‘irligi :\t~ 2–4.5 kg (turiga qarab)\r" +
                            "\nUrtacha samarali masofa :\t150–300 m (tanklarga qarshi)\r" +
                            "\nMaksimal masofa :\t500–900 m (piyodaga qarshi turlari bilan)\r" +
                            "\nAsosiy vazifasi :\tYengil va o‘rta zirhli texnikani yo‘q qilish\r" +
                            "\nXususiyatlari :\tSoddaligi, arzonligi va ishonchliligi bilan mashhur; dunyoda eng ko‘p tarqalgan granatomyotlardan biri";
                        Console.WriteLine(RPG_7);
                        break;

                    case 5:
                        Console.Clear();
                        string PTRS =
                            "--- PTRS ---" +
                            "\n\nTo‘liq nomi :\tPTRS-41 — Protivotankovoye Ruzhyo Simonova (Simonovning tankka qarshi miltig‘i)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nDizayner\tSergey Gavrilovich Simonov\r" +
                            "\nIshlab chiqarishni boshlanishi :\t1941-yil\r" +
                            "\nQurol turi :\tTankka qarshi miltiq (PT rifle)\r" +
                            "\nKalibr :\t14.5×114 mm\r" +
                            "\nO‘q-dorisi :\tBS-41, B-32 kabi zirhteshar patronlar\r" +
                            "\nMagazin hajmi :\t5 patronlik yarimyig‘ma magazin\r" +
                            "\nOlov rejimi :\tYarimavtomatik (self-loading)\r" +
                            "\nOlov tezligi (praktik) :\t~15 ta o‘q/min\r" +
                            "\nBo‘sh og‘irligi :\t~ 20–20.3 kg\r" +
                            "\nUmumiy uzunligi :\t~ 2100 mm\r" +
                            "\nStvol uzunligi :\t~ 1219 mm\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 1000 m/s\r" +
                            "\nO‘q energiyasi :\t~ 31 000 J (14.5 mm patron)\r" +
                            "\nSamarali masofa :\t300–500 m (zirhli nishonlarga qarshi)\r" +
                            "\nMaksimal masofa :\t1500–2000 m (umumiy)\r" +
                            "\nAsosiy maqsadi :\tII Jahon urushida yengil va o‘rta zirhli texnikalarga qarshi kurash";
                        Console.WriteLine(PTRS);
                        break;

                    case 6:
                        Console.Clear();
                        string PTRD =
                            "--- PTRD ---" +
                            "\n\nTo‘liq nomi :\tPTRD-41 — Protivotankovoye Ruzhyo Degtyaryova (Degtyaryovning tankka qarshi miltig‘i)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nDizayner :\tVasiliy Alekseyevich Degtyaryov\r" +
                            "\nIshlab chiqarilgani :\t1941-yil\r" +
                            "\nQurol turi :\tTankga qarshi miltiq (PT rifle)\r" +
                            "\nKalibr :\t14.5×114 mm\r" +
                            "\nO‘q-dorisi :\tB-32, BS-41, MDZ, MDZ-3\r" +
                            "\nMagazin hajmi :\tMagazin yo‘q — 1 o‘qlik, bir martalik zaryadlanadi\r" +
                            "\nOlov rejimi :\tBolt-action, single-shot (har bir o‘q uchun qayta zaryadlash)\r" +
                            "\nOlov tezligi (praktik) :\t~ 8–10 o‘q/min (tezkor askar qo‘lida 12 taga yetadi)\r" +
                            "\nOg‘irligi :\t~ 17.3 kg\r" +
                            "\nUmumiy uzunligi :\t~ 2000 mm\r" +
                            "\nStvol uzunligi :\t~ 1350 mm\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 1012 m/s\r" +
                            "\nO‘q energiyasi :\t~ 31 000 J\r" +
                            "\nSamarali masofa :\t300–450 m (zirhli texnika uchun)\r" +
                            "\nMaksimal masofa :\t1500–2000 m (umumiy)\r" +
                            "\nAsosiy maqsadi :\tII Jahon urushida yengil va o‘rta zirhli texnikalarni yo‘q qilish";
                        Console.WriteLine(PTRD);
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
    public static class Pulemyotlar
    {
        public static void ShowInfo()
        {
            while (true)
            {
                Console.Clear();   // 🔥 BO‘LIMGA KIRGANDA ESKI EKRAN YO‘QOLADI
                string Pulemyotlar =
                    "--- Pulemyotlar ---" +
                    "\n\n1. M240" +
                    "\n2. M249" +
                    "\n3. PKM" +
                    "\n4. M60" +
                    "\n5. RPD" +
                    "\n6. MG-42" +
                    "\n7. BrEn" +
                    "\n8. DP-27" +
                    "\n9. BAR M1918A2" +
                    "\n10. Chauchat" +
                    "\n11. Lewis gun" +
                    "\n12. Madsen" +
                    "\n0. Ortga qaytish";
                Console.WriteLine(Pulemyotlar);
                Console.WriteLine("Tanlov: ");

                if (!int.TryParse(Console.ReadLine(), out int tanlov))
                {
                    Console.WriteLine("Faqat raqam kiriting!");
                    Console.ReadKey();
                    continue;
                }

                if (tanlov == 0) break; // orqaga qaytish
                Console.Clear();
                switch (tanlov)
                {
                    case 1:
                        Console.Clear();
                        string M240 =
                            "--- M240 ---" +
                            "\n\nTo‘liq nomi :\tFN MAG (M240 — AQSh versiyasi)\r" +
                            "\nIshlab chiqarilgan davlat :\tBelgiya (FN Herstal)\r" +
                            "\nIshlab chiqarilgan yili :\t1958 yildan hozirgacha\r" +
                            "\nKalibr :\t7.62×51 mm NATO\r" +
                            "\nMagazin hajmi :\tLenta (belt-fed)\r" +
                            "\nOlov tezligi :\t650–950 o‘q/min (modelga ko‘ra)\r" +
                            "\nOg‘irligi :\t12.5 kg (M240B)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~840 m/s\r" +
                            "\nO‘q energiyasi :\tTaxm. 3,400 J";
                        Console.WriteLine(M240);
                        break;

                    case 2:
                        Console.Clear();
                        string M249 =
                            "--- M249 ---" +
                            "\n\nTo‘liq nomi :\tM249 SAW (Squad Automatic Weapon) — FN Minimi asosida\r" +
                            "\nIshlab chiqarilgan davlat :\tBelgiya (FN Herstal)\r" +
                            "\nAQShda qabul qilingan yili :\t1984\r" +
                            "\nAsl ishlab chiqarilgan yili (FN Minimi) :\t1974\r" +
                            "\nKalibr :\t5.56×45 mm NATO\r" +
                            "\nMagazin hajmi :\t200/100 o‘qli lenta yoki 30 o‘qli STANAG magazin\r" +
                            "\nOlov tezligi :\t750–1000 o‘q/min\r" +
                            "\nOg‘irligi :\t7.5 kg (M249)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~915 m/s\r" +
                            "\nO‘q energiyasi :\t~1,700–1,800 J";
                        Console.WriteLine(M249);
                        break;

                    case 3:
                        Console.Clear();
                        string PKM =
                            "--- PKM ---" +
                            "\n\nTo‘liq nomi :\tPKM — Pulemyot Kalashnikova Modernizirovanniy\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR (Rossiya)\r" +
                            "\nIshlab chiqarilgan yili :\t1969 (PK modernizatsiyasi), PK — 1961\r" +
                            "\nKalibr :\t7.62×54 mm R\r" +
                            "\nMagazin (lenta) hajmi :\t100, 200 yoki 250 o‘qli metall lenta\r" +
                            "\nOlov tezligi :\t650–750 o‘q/min\r" +
                            "\nOg‘irligi :\t7.5 kg (stvol apparatisiz)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t825–855 m/s\r" +
                            "\nO‘q energiyasi :\t~3,300–3,600 J";
                        Console.WriteLine(PKM);
                        break;

                    case 4:
                        Console.Clear();
                        string M60 =
                            "--- M60 ---" +
                            "\n\nTo‘liq nomi :\tM60 General-Purpose Machine Gun\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqarilgan yili :\t1957\r" +
                            "\nKalibr :\t7.62×51 mm NATO\r" +
                            "\nMagazin (lenta) hajmi :\t100 yoki 200 o‘qli NATO standartli lenta\r" +
                            "\nOlov tezligi :\t500–650 o‘q/min\r" +
                            "\nOg‘irligi :\t10.5 kg (asosiy versiya M60)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t853 m/s\r" +
                            "\nO‘q energiyasi :\t~3,400 J";
                        Console.WriteLine(M60);
                        break;

                    case 5:
                        Console.Clear();
                        string RPD =
                            "--- RPD ---" +
                            "\n\nTo‘liq nomi :\tRPD — Ruchnoy Pulemyot Degtyaryova\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqarilgan yili :\t1944\r" +
                            "\nKalibr :\t7.62×39 mm (M43)\r" +
                            "\nMagazin (lenta) hajmi :\t100 o‘qli baraban ichidagi lenta\r" +
                            "\nOlov tezligi :\t650 o‘q/min\r" +
                            "\nOg‘irligi :\t7.4 kg\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t735 m/s\r" +
                            "\nO‘q energiyasi :\t~2,000 J";
                        Console.WriteLine(RPD);
                        break;

                    case 6:
                        Console.Clear();
                        string MG_42 =
                            "--- MG-42 ---" +
                            "\n\nTo‘liq nomi :\tMG‑42 — Maschinengewehr 42\r" +
                            "\nIshlab chiqarilgan davlat :\tGermaniya (Natsi Germaniyasi)\r" +
                            "\nIshlab chiqarilgan yili :\t1942\r" +
                            "\nKalibr :\t7.92×57 mm Mauser\r" +
                            "\nMagazin (lenta) hajmi :\t50, 100 yoki 250 o‘qli metall lenta\r" +
                            "\nOlov tezligi :\t1,200–1,500 o‘q/min (dunyodagi eng yuqori tezliklardan biri)\r" +
                            "\nOg‘irligi :\t11.5 kg (stansiya va o‘q-dorilarsiz)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~820 m/s\r" +
                            "\nO‘q energiyasi :\t~3,300–3,600 J";
                        Console.WriteLine(MG_42);
                        break;

                    case 7:
                        Console.Clear();
                        string BrEn =
                            "--- BrEn ---" +
                            "\n\nTo‘liq nomi :\tBREN Light Machine Gun (Brno + Enfield nomlaridan)\r" +
                            "\nIshlab chiqarilgan davlat :\tBuyuk Britaniya (asl dizayn – Chexoslovakiya, ZB vz.26 asosida)\r" +
                            "\nIshlab chiqarilgan yili :\t1937\r" +
                            "\nKalibr :\t7.7×56 mm R (.303 British) — 1–3 versiyalar\r\n7.62×51 mm NATO — Bren L4 versiyasi\r" +
                            "\nMagazin hajmi :\t30 o‘qli (standart), ba'zida 100 o‘qli doira-magazin (drum)\r" +
                            "\nOlov tezligi :\t480–540 o‘q/min\r" +
                            "\nOg‘irligi :\t10.15 kg (LMG, magazinsiz)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t744 m/s (.303 British)\r" +
                            "\nO‘q energiyasi :\t~3,000 J";
                        Console.WriteLine(BrEn);
                        break;

                    case 8:
                        Console.Clear();
                        string DP_27 =
                            "--- DP-27 ---" +
                            "\n\nTo‘liq nomi :\tDP‑27 — Degtyaryov Pehotniy Pulemyoti\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqarilgan yili :\t1927\r" +
                            "\nKalibr :\t7.62×54 mm R\r" +
                            "\nMagazin hajmi :\t47 o‘qli “disk” magazin\r" +
                            "\nOlov tezligi :\t550–600 o‘q/min\r" +
                            "\nOg‘irligi :\t8.4 kg (magazinsiz)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t840 m/s\r" +
                            "\nO‘q energiyasi :\t~3,600 J";
                        Console.WriteLine(DP_27);
                        break;

                    case 9:
                        Console.Clear();
                        string BAR_M1918A2 =
                            "--- BAR M1918A2 ---" +
                            "\n\nTo‘liq nomi :\tM1918A2 Browning Automatic Rifle (BAR)\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqarilgan yili :\t1938 (asl BAR — 1918, A2 modernizatsiya versiyasi 1938)\r" +
                            "\nKalibr :\t7.62×63 mm (.30-06 Springfield)\r" +
                            "\nMagazin hajmi :\t20 o‘qli quti-magazin\r" +
                            "\nOlov tezligi :\t300–450 o‘q/min (Low), 500–650 o‘q/min (High)\r" +
                            "\nOg‘irligi :\t8.8 kg (qurol + bo‘sh magazin)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~850 m/s\r" +
                            "\nO‘q energiyasi :\t~3,500–4,000 J";
                        Console.WriteLine(BAR_M1918A2);
                        break;

                    case 10:
                        Console.Clear();
                        string Chauchat =
                        "--- Chauchat ---" +
                        "\n\nTo‘liq nomi :\tFusil Mitrailleur Modèle 1915 CSRG (Chauchat)\r" +
                        "\nIshlab chiqarilgan davlat :\tFransiya\r" +
                        "\nIshlab chiqarilgan yili :\t1915\r" +
                        "\nKalibr :\t8×50 mmR Lebel (asosiy versiya)\r\n.30-06 Springfield (AQSh versiyasi — juda nosoz)\r" +
                        "\nMagazin hajmi :\t20 o‘qli yarim oy (sektor) magazin\r" +
                        "\nOlov tezligi :\t240–300 o‘q/min\r" +
                        "\nOg‘irligi :\t9.0 kg\r" +
                        "\nO‘qning boshlang‘ich tezligi :\t~700 m/s\r" +
                        "\nO‘q energiyasi :\t~2,300–2,600 J";
                        Console.WriteLine(Chauchat);
                        break;

                    case 11:
                        Console.Clear();
                        string Lewis_gun =
                            "--- Lewis gun ---" +
                            "\n\nTo‘liq nomi :\tLewis Automatic Machine Gun\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh (dizayn) / Buyuk Britaniya (asosiy ishlab chiqarish)\r" +
                            "\nIshlab chiqarilgan yili :\t1914\r" +
                            "\nKalibr :\t7.7×56 mm R (.303 British)\r\n7.62×63 mm (.30‑06 Springfield) — AQSh versiyasi\r" +
                            "\nMagazin hajmi :\t47 o‘qli yoki 97 o‘qli disk-magazin\r" +
                            "\nOlov tezligi :\t500–600 o‘q/min\r" +
                            "\nOg‘irligi :\t12.7 kg (piyoda versiyasi)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~744 m/s (.303 British)\r" +
                            "\nO‘q energiyasi :\t~3,000 J";
                        Console.WriteLine(Lewis_gun);
                        break;

                    case 12:
                        Console.Clear();
                        string Madsen =
                            "--- Madsen ---" +
                            "\n\nTo‘liq nomi :\tMadsen M1902 Light Machine Gun\r" +
                            "\nIshlab chiqarilgan davlat :\tDaniya\r" +
                            "\nIshlab chiqarilgan yili :\t1902 (dunyodagi birinchi haqiqiy yengil pulemyot)\r" +
                            "\nKalibr :\tJuda ko‘p variantlar:\r\n6.5×55 mm Swedish, 7×57 mm Mauser, 7.92×57 mm Mauser, .303 British, 7.62×51 NATO, va boshqalar\r" +
                            "\nMagazin hajmi :\t25–30 o‘qli quti-magazin (kalibrga qarab)\r" +
                            "\nOlov tezligi :\t450–500 o‘q/min\r" +
                            "\nOg‘irligi :\t8.9 – 9.3 kg (variantlarga qarab)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~730–800 m/s (kalibrga qarab)\r" +
                            "\nO‘q energiyasi :\t~2,500–3,200 J";
                        Console.WriteLine(Madsen);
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
    public static class Hujum_qurollar
    {
        public static void ShowInfo()
        {
            while (true)
            {
                Console.Clear();
                string Hujum_qurollar =
                    "--- Hujum_qurollar ---" +
                    "\n\n1. SIG MCX" +
                    "\n2. AK-12" +
                    "\n3. Desert Tech MDR" +
                    "\n4. SIG 516" +
                    "\n5. FN SCAR-L" +
                    "\n6. HK416" +
                    "\n7. TAR-21" +
                    "\n8. FN F2000" +
                    "\n9. AK-107" +
                    "\n10. HK G36" +
                    "\n11. SR-3m" +
                    "\n12. OC-14" +
                    "\n13. 9A-91" +
                    "\n14. QBZ-95" +
                    "\n15. AN-94" +
                    "\n16. Daewoo K2" +
                    "\n17. M4A1" +
                    "\n18. SABD L85A2" +
                    "\n19. SIG 5G 551" +
                    "\n20. Tyupe 81" +
                    "\n21. AKS-74u" +
                    "\n22. AUG" +
                    "\n23. APS" +
                    "\n24. AK-74m" +
                    "\n25. Beretta AR70" +
                    "\n26. FAMAS F1" +
                    "\n27. Sa vz.58" +
                    "\n28. AK" +
                    "\n29. StG-44" +
                    "\n30. Fyodrov Avtomat" +
                    "\n31. M3 \"Grease Gun\"" +
                    "\n32. PPS-42" +
                    "\n33. PPS-43" +
                    "\n34. PPK-42" +
                    "\n35. Sten Mk.II" +
                    "\n36. PPSH" +
                    "\n37. PPD-40" +
                    "\n38.Suomi KP/-31" +
                    "\n39. Thompson submachine gun";
                Console.WriteLine(Hujum_qurollar);
                Console.Write("Tanlov: ");

                if (!int.TryParse(Console.ReadLine(), out int tanlov))
                {
                    Console.WriteLine("Faqat raqam kiriting!");
                    Console.ReadKey();
                    continue;
                }

                if (tanlov == 0) break; // orqaga qaytish
                Console.Clear();
                switch (tanlov)
                {
                    
                    case 1:
                        Console.Clear();
                        string SIG_MCX =
                            "---  SIG MCX ---" +
                            "\n\nTo‘liq nomi :\tSIG Sauer MCX (Modular Carbine X-series)\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSH / Germaniya (SIG Sauer)\r" +
                            "\nIshlab chiqarilgan yil :\t2015-yildan hozirgacha\r" +
                            "\nKalibrlar :\t5.56×45mm NATO, .300 AAC Blackout, 7.62×39mm\r" +
                            "\nMagazin sig‘imi :\t30 ta (STANAG), boshqa variantlar ham mavjud\r" +
                            "\nOlov tezligi :\t~850 zarba/min\r" +
                            "\nOg‘irligi :\t~2.7–3.0 kg (konfiguratsiyaga qarab)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t900 m/s (5.56mm), .300 BLK subsonic: 300–320 m/s\r" +
                            "\nO‘q energiyasi :\t~1,300–1,700 J (kalibrga qarab)\r" +
                            "\nUzunligi :\t640–885 mm (buttstockga qarab)\r" +
                            "\nStvol uzunligi :\t9 in, 11.5 in, 14.5 in, 16 in variantlar\r" +
                            "\nUlov rejimlari :\tSingle, full-auto / select-fire (harbiy versiya)\r" +
                            "\nPlatforma :\tAR-15 asosida, ammo pistonli (gaz-piston) tizimi\r" +
                            "\nButtstock :\tKatlanadigan yoki o‘rnatilmaydigan variantlar\r" +
                            "\nXususiyati :\tJuda modulli, stvol, kalibr va buttstock tez almashtiriladi";
                        Console.WriteLine(SIG_MCX);
                        break;

                    case 2:
                        Console.Clear();
                        string AK_12 =
                            "--- AK-12 ---" +
                            "\n\nTo‘liq nomi :\tAK-12 (Автомат Калашникова 2012)\r" +
                            "\nIshlab chiqarilgan davlat :\tRossiya\r" +
                            "\nIshlab chiqaruvchi :\tKalashnikov Concern\r" +
                            "\nIshlab chiqarilgan yil :\t2012 (ilkin), 2018-yildan rasmiy xizmatda\r" +
                            "\nKalibr :\t5.45×39 mm (asosiy), 7.62×39 mm — AK-15 versiyasi\r" +
                            "\nMagazin sig‘imi :\t30 ta patron (standart), 60 ta (ikkinchi avlod magazin)\r" +
                            "\nOlov tezligi :\t~650 zarba/min\r" +
                            "\nOg‘irligi :\t3.3 kg (bo‘sh), 3.5 kg (magazin bilan)\r" +
                            "\nBoshlang‘ich tezlik (muzzle velocity) :\t900 m/s (5.45mm)\r" +
                            "\nO‘q energiyasi :\t≈ 1,350–1,400 J\r" +
                            "\nUmumiy uzunlik :\t880 mm (buttstock ochiq), 690 mm (yig‘ilgan)\r" +
                            "\nStvol uzunligi :\t415 mm\r" +
                            "\nUlov rejimlari :\tYakka, to‘liq avtomat, 2-lik burst\r" +
                            "\nRel’slar :\tPicatinny + M-Lok tizimi (AK-12 2023)\r" +
                            "\nQo‘shimcha :\tYaxshilangan ergonomika, teleskopik buttstock, yangi diopter nishonlar";
                        Console.WriteLine(AK_12);
                        break;

                    case 3:
                        Console.Clear();
                        string Desert_Tech_MDR =
                           "--- Desert Tech MDR ---" +
                           "\n\nTo‘liq nomi:\tDesert Tech MDR (Micro Dynamic Rifle)" +
                           "\nPlatforma :\tBullpup (qurol uzun bo‘lmaydi, ammo o‘q uzunligi uzun bo‘lishi mumkin)\r" +
                           "\n\r\nKalibr variantlari:\r\n\r\n5.56×45mm NATO\r\n\r\n7.62×51mm NATO\r\n\r\n.300 BLK\r\n\r\n.308 Win\r" +
                           "\nO‘q chiqarish tizimi :\tGazli piston (short-stroke piston)\r" +
                           "\nO‘ng-chap qo‘llar uchun mos :\tEjection portni almashtirish mumkin\r" +
                           "\nBarrel uzunligi :\t406–508 mm (modelga qarab)\r" +
                           "\nOg‘irligi :\tTaxminan 3.5–4 kg\r" +
                           "\nAfzalligi :\tJuda ixcham, taktik vazifalar uchun qulay, modulli dizayn";
                        Console.WriteLine(Desert_Tech_MDR);
                        break;

                    case 4:
                        Console.Clear();
                        string SIG_516 =
                            "--- SIG 516 ---" +
                            "\n\nTo‘liq nomi :\tSIG Sauer SIG 516\r" +
                            "\nIshlab chiqaruvchi davlat :\tAQSH / Shveytsariya (SIG Sauer)\r" +
                            "\nIshlab chiqarilgan yillar :\t2009 yildan\r" +
                            "\nPlatforma :\tAR-15 asosida\r" +
                            "\nGaz tizimi :\tShort-stroke piston\r" +
                            "\nVersiyalari :\tPatrol, Precision, CQB, DMR\r" +
                            "\nMaterial :\tYengil alyuminiy (7075-T6) qotishmasi, polimer qismlar\r" +
                            "\nFoydalanish maqsadi :\tHarbiy, politsiya, sport va taktik qo‘llanmalarda";
                        Console.WriteLine(SIG_516);
                        break;

                    case 5:
                        Console.Clear();
                        string FN_SCAR_L =
                            "--- FN SCAR-L ---" +
                            "\n\nTo‘liq nomi :\tFN SCAR-L (Special Operations Forces Combat Assault Rifle – Light)\r" +
                            "\nIshlab chiqaruvchi :\tFN Herstal\r" +
                            "\nDavlati :\tBelgiya\r" +
                            "\nDastlab ishlab chiqarilgan yili :\t2004–2005 (rasman 2009 yildan xizmatda)\r" +
                            "\nPlatforma turi :\tModulli shturm miltig‘i\r" +
                            "\nGaz tizimi :\tShort-stroke gas piston\r" +
                            "\nMateriali :\tPolimer + aviatsiya alyuminiy qotishmasi\r" +
                            "\nStvol uzunligi variantlari :\tCQC, Standard, LB (uzun barreli)\r" +
                            "\nMoslashuvchanlik :\tTez almashtiriladigan stvol, sozlanadigan gaz bloki, universal relslar\r" +
                            "\nQaysi bo‘linmalar qo‘llaydi :\tAQSH maxsus kuchlari, ko‘plab NATO davlatlari, Yevropa va Yaqin Sharq armiyalari\r" +
                            "\nVazifasi :\tShturm, taktik operatsiya, o‘rta masofali jang\r" +
                            "\nMagazin turi :\tStandart NATO 5.56 mm AR-15 magazini bilan mos (hajmi variantlari turlicha)\r" +
                            "\nAfzalliklari :\tEngil vazn, yuqori ishonchlilik, modullilik, past qaytish kuchi";
                        Console.WriteLine(FN_SCAR_L);
                        break;

                    case 6:
                        Console.Clear();
                        string HK416 =
                            "--- HK416 ---" +
                            "\n\nTo‘liq nomi :\tHeckler & Koch HK416\r" +
                            "\nIshlab chiqarilgan davlat :\tGermaniya\r" +
                            "\nIshlab chiqaruvchi :\tHeckler & Koch (H&K)\r" +
                            "\nIshlab chiqarilgan yili :\t2004 (rasman 2005-yildan)\r" +
                            "\nPlatforma turi :\tShturm miltig‘i (assault rifle)\r" +
                            "\nGaz tizimi :\tShort-stroke gas piston (AR-15 ning takomillashtirilgan varianti)\r" +
                            "\nKalibr :\t5.56×45 mm NATO (asosiy), ba’zi maxsus variantlari mavjud\r" +
                            "\nMagazin hajmi :\tStandart 30 o‘qli NATO/AR-15 magazini bilan mos\r" +
                            "\nVazni (bo‘sh) :\tKonfiguratsiyaga qarab ~3.1–3.6 kg\r" +
                            "\nStvol uzunligi variantlari :\t10.4\", 14.5\", 16.5\", 20\"\r" +
                            "\nMateriali :\tYuqori sifatli alyuminiy qotishmasi + polimer\r" +
                            "\nAfzalliklari :\tJuda ishonchli piston tizimi, past ifloslanish, yuqori chidamlilik, taktik moslashuvchanlik\r" +
                            "\nKimlar foydalanadi :\tAQSH maxsus kuchlari (Delta Force), Germaniya KSK, Fransiya GIGN, ko‘plab NATO bo‘linmalari\r" +
                            "\nAsosiy vazifasi :\tShturm, har qanday muhitda uzoq muddat ishlash, maxsus operatsiyalar";
                        Console.WriteLine(HK416);
                        break;

                    case 7:
                        Console.Clear();
                        string TAR_21 =
                            "--- TAR-21 ---" +
                            "\n\nTo‘liq nomi :\tIMI / IWI TAR-21 — Tavor Assault Rifle-21\r" +
                            "\nIshlab chiqarilgan davlat :\tIsroil\r" +
                            "\nIshlab chiqaruvchi :\tIMI (Israel Military Industries), keyinchalik IWI (Israel Weapon Industries)\r" +
                            "\nIshlab chiqarilgan yili :\t2001-yilda xizmatga qabul qilingan\r" +
                            "\nPlatforma :\tBullpup shturm miltig‘i\r" +
                            "\nKalibr :\t5.56×45 mm NATO (asosiy), 9×19 mm Parabellum konversiya varianti ham bor\r" +
                            "\nMagazin hajmi :\t30 o‘q (STANAG NATO magazini bilan mos)\r" +
                            "\nVazni (bo‘sh) :\t~3.3 kg\r" +
                            "\nStvol uzunligi :\t460 mm\r" +
                            "\nUzunligi (umumiy) :\t725 mm\r" +
                            "\nMateriali :\tKuchli polimer + po‘lat ichki mexanizmlar\r" +
                            "\nAfzalliklari :\tKompakt bullpup dizayn, baland aniqlik, chang/issiqda ishonchlilik, ikki qo‘lga mos\r" +
                            "\nKimlar foydalanadi :\tIsroil mudofaa kuchlari (IDF), Hindiston maxsus bo‘linmalari, Ukraina, Tailand va boshqalar\r" +
                            "\nAsosiy vazifasi :\tShturm, shahar janglari, maxsus operatsiyalar";
                        Console.WriteLine(TAR_21);
                        break;

                    case 8:
                        Console.Clear();
                        string FN_F2000 =
                            "--- FN F2000 ---" +
                            "\n\nTo‘liq nomi :\tFN F2000" +
                            "\nIshlab chiqarilgan davlat (manba) :\tFN Herstal — Belgiyadan" +
                            "\nIshlab chiqarishni boshlagan yil / ommaga taqdim etilgan yil :\t2001" +
                            "\nKalibr (patron) :\t5.56×45 mm NATO" +
                            "\nMagazin hajmi (standart) :\t30 patron (STANAG / NATO)" +
                            "\nO‘q otish tezligi (cyclic) :\t~ 850 o‘q/daq" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t~ 3.6 kg" +
                            "\nO‘qning boshlang‘ich tezligi (muzzle velocity) :\t~ 900 m/s" +
                            "\nO‘q energiyasi (muzzle energy) — tahminiy :\t~ 1,600–1,700 J (taxmin)";
                        Console.WriteLine(FN_F2000);
                        break;

                    case 9:
                        Console.Clear();
                        string AK_107 =
                            "--- AK-107 ---" +
                            "\n\nTo‘liq nomi :\tAK-107 \r" +
                            "\nIshlab chiqarilgan davlat :\tRossiya (Russian Federation)\r" +
                            "\nIshlab chiqarishni boshlagan / dizayn yili :\t1990‑yillarda dizayn qilingan; ishlab chiqarish 1994‑yildan boshlangan\r" +
                            "\nKalibr / Patronga mosligi :\t5.45×39 mm (ASOSIY — AK‑107 uchun)\r" +
                            "\nMagazin hajmi (standart) :\t30 ta o‘qli — 30‑round detachable box magazine\r" +
                            "\nO‘q otish tezligi (cyclic) :\t~ 850 ta o‘q/daq\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t~ 3.8 kg\r" +
                            "\nMuzzle (boshlang‘ich) tezligi :\t~ 900 m/s\r" +
                            "\nEffective / mo‘ljal olov diapazoni :\t~ 500 m\r" +
                            "\n(Qo‘shimcha) Bariy uzunligi / Umumiy uzunlik :\tBarrel length: 415 mm; Overall length: 943 mm (stock ochiq), 700 mm (folded)";
                        Console.WriteLine(AK_107);
                        break;

                    case 10:
                        Console.Clear();
                        string HK_G36 =
                            "--- HK G36 ---" +
                            "\n\nToʻliq nomi :\tHK G36 (Gewehr 36)\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tGermaniya — Heckler & Koch\r" +
                            "\nDizayn yillari / Xizmatga qabul qilingan yil :\tDizayn: 1991–1995\r\nXizmatga qabul qilingan :1997‑yildan boshlab\r" +
                            "\nKalibr (patron) :\t5.56 × 45 mm NATO\r" +
                            "\nMagazin hajmi (standart) :\t30 patronli odstranib oluvchi magazin\t(shuningdek baʼzi variantlar 100 patronli C‑Mag tamonidan foydalanadi)\r" +
                            "\nOʻq otish tezligi (cyclic rate) :\t~ 750 oʻq/daq\r" +
                            "\nOgʻirligi (boʻsh, magazinsiz) :\ttaxminan 3.63 kg\r" +
                            "\nMuzzle (boshlangʻich) tezligi :\t~ 920 m/s\r" +
                            "\nOʻqning boshlangʻich energiyasi (muzzle energy) :\t~ 1700 J";
                        Console.WriteLine(HK_G36);
                        break;

                    case 11:
                        Console.Clear();
                        string SR_3m =
                            "--- SR-3m ---" +
                            "\n\nTo‘liq nomi :\tSR‑3M Vikhr (СР‑3М «Вихрь»)\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tRossiya, ishlab chiqaruvchi: Tula Arms Plant (dastlab — TsNIITochMash tomonidan loyihalangan)\r" +
                            "\nIshlab chiqarishni boshlagan / xizmatga qabul qilingan yil (yoki loyihalangan yil) :\tAsl model (SR‑3) loyihasi 1989–1994 yillarda, ishlab chiqarish 1995‑yildan; SR‑3M — modernizatsiyalangan versiya, 2000–yildan boshlab ishlab chiqariladi.\r" +
                            "\nKalibr / Patronga mosligi :\t9×39 mm (SP‑5 sniper, SP‑6 armor‑piercing; ba’zida PAB‑9)\r" +
                            "\nMagazin hajmi (standart) :\t10, 20 yoki 30 o‘qli avtoulovchi magazinlar (SR‑3M yangi 30 patrondan foydalanadi)\r" +
                            "\nO‘q otish tezligi (cyclic rate) :\t~ 900 oʻq/daq\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t~ 2.2 kg\r" +
                            "\nO‘qning boshlang‘ich tezligi (muzzle velocity) :\t~ 295 m/s\r" +
                            "\nO‘q energiyasi (muzzle energy) :\t~ 627–659 J (SP‑6 ~627 J, SP‑5 ~659 J)\r" +
                            "\nUmumiy uzunligi (stock holatiga ko‘ra) :\tStock ochiq: ~ 675 mm; Stock katlangan: ~ 410 mm";
                        Console.WriteLine(SR_3m);
                        break;

                    default:
                        Console.WriteLine("Noto‘g‘ri tanlov!");
                        Console.ReadKey();
                        break;

                    case 12:
                        Console.Clear();
                        string OC_14 =
                            "--- OC-14 ---" +
                            "\n\nToʻliq nomi :\tOC-14 “Groza” (ОЦ-14 «Гроза»)\r" +
                            "\nAcademic Dictionaries and Encyclopedias\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tRossiya Federatsiyasi — ishlab chiqaruvchi TsKIB SOO\r" +
                            "\nLoyiha va ishlab chiqarishni boshlagan yil :\tLoyiha: 1992–1993; Ishlab chiqarish: 1994-yildan\r" +
                            "\nKalibr / Patron :\t9×39 mm (asosiy versiya — “Groza-4”) yoki 7.62×39 mm (versiya “Groza-1”)\r" +
                            "\nMagazin hajmi (standart) :\t20 patron (9×39 mm versiyasi) yoki 30 patron (7.62×39 mm versiyasi)\r" +
                            "\nOʻq otish tezligi (cyclic) :\tTaxminan 700–750 o‘q/daq (versiyaga qarab)\r" +
                            "\nOgʻirligi (boʻsh, magazinsiz) :\tTaxminan 3.0–3.2 kg (bazaviy versiyalar uchun); 3.8–4.0 kg — ba’zi konfiguratsiyalarda (masalan, granata uloyuvchi bilan)\r" +
                            "\nBarrel (chanoq) uzunligi :\t240 mm (9×39 mm versiya)\r" +
                            "\nUmumiy uzunlik :" +
                            "\t610 mm (bazaviy versiya)\r" +
                            "\nMuzzle / boshlangʻich o‘q tezligi :\t~ 300 m/s (9×39 mm versiya)\r" +
                            "\nEffective / mo‘ljal o‘q otish masofasi :\t~ 200 m (9×39 mm versiya) / ~ 300 m (7.62×39 mm versiya)";
                        Console.WriteLine(OC_14);
                        break;

                    case 13:
                        Console.Clear();
                        string A_91 =
                            "--- 9A-91 ---" +
                            "\n\nToʻliq nomi :\t9A-91 (compact assault rifle)\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tRossiya, KBP Instrument Design Bureau (Tula)\r" +
                            "\nIshlab chiqarishni boshlangan yil / Xizmatga qabul qilingan yil :\tDizayn: 1991\r\nIshlab chiqarish / xizmat: 1994-dan hozirgacha\r" +
                            "\nKalibr / Patronga mosligi :\t9×39 mm (SP-5, SP-6, PAB-9)\r" +
                            "\nMagazin hajmi (standart) :\t20 patronli (detachable box magazine)\r" +
                            "\nO‘q otish tezligi (cyclic rate) :\t600-800 ta o‘q/daq (ba’zi manbalarda 700-900 rds/min)\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t≈ 1.8-2.1 kg (bo‘sh) — odatda 2.1 kg deb ko‘rsatiladi\r" +
                            "\nOg‘irligi (magazinsiz + magazin bilan, 20 patronli) :\t~ 2.5 kg\r" +
                            "\nUmumiy uzunlik :\tStock ochilgan holatda ~ 594-605 mm; katlangan (butt folded) holatda ~ 373-383 mm\r" +
                            "\nBarrel (chanoq) uzunligi :\t~ 200 mm (ba’zi manbalarda)\r" +
                            "\nMuzzle (boshlang‘ich) tezligi :\t~ 270 m/s\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 200 m (oddiy), maksimal bilan optik sight: ~ 400 m\r" +
                            "\n(Taxminiy) O‘q energiyasi (muzzle energy) :\t~ 650-700 J (9×39 mm SP-5 / SP-6 patronlari bilan)";
                        Console.WriteLine(A_91);
                        break;

                    case 14:
                        Console.Clear();
                        string QBZ_95 =
                            "--- QBZ-95 ---" +
                            "\n\nToʻliq nomi :\tQBZ-95 (Type 95 Automatic Rifle)\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tXitoy — Norinco (va/turli filiallari)\r" +
                            "\nIshlab chiqarishni boshlagan / xizmatga qabul qilingan yil :\t1995-yildan ishlab chiqariladi; xizmatga qabul qilingan — 1990-yillardan, keng joriy etilishi ≈1997-yildan\r" +
                            "\nKalibr / Patronga mosligi :\t5.8×42 mm DBP87 (standart)\r" +
                            "\nMagazin hajmi (standart) :\t30 ta o‘q (detachable box magazine)\r" +
                            "\nOʻq otish tezligi (cyclic rate) :\t~ 650 o‘q/daq\r" +
                            "\nOgʻirligi (boʻsh, magazinsiz) :\t~ 3.25 kg\r" +
                            "\nUmumiy uzunlik :\t~ 745–760 mm (versiyaga bog‘liq)\r" +
                            "\nChanoq (barrel) uzunligi :\t≈ 463 mm\r" +
                            "\nMuzzle (boshlang‘ich) tezligi :\t~ 930 m/s (standart yuklama)\r" +
                            "\nO‘q energiyasi (muzle energiya) :\t≈ 1,795–1,900 J (5.8×42 mm DBP87 / DBP88 yuklamalariga bog‘liq)\r" +
                            "\nEffektiv o‘q otish masofasi (mo‘ljal) :\t~ 400 m (nuqta nishonga), ~ 600 m (maydon / guruh nishonlar)";
                        Console.WriteLine(QBZ_95);
                        break;

                    case 15:
                        Console.Clear();
                        string AN_94 =
                            "--- AN-94 ---" +
                            "\n\nToʻliq nomi :\tAvtomat Nikonova 1994 (AN-94 “Abakan”)\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tRossiya (manufacturer: Kalashnikov Concern — avvalgi nomi Izhmash)\r" +
                            "\nDizayn yillari / Xizmatga qabul qilingan / Ishlab chiqarilgan yillari :\tDizayn: 1980–1994, Xizmatga qabul qilingan: 1990-yillarda (rasmiy qabul 1997), Ishlab chiqarish: 1994–2006\r" +
                            "\nKalibr / Patronga mosligi :\t5.45 × 39 mm\r" +
                            "\nMagazin hajmi (standart / imkoniyatlari) :\tStandart 30 ta o‘q; shuningdek 45 va 60 patronli magazinlar bilan ham ishlaydi\r" +
                            "\nO‘q otish tezligi (cyclic / burst) :\t• 2-o‘qli “hyper-burst”: ~ 1,800 oʻq/daq \r\n• Uzluksiz avtomatik: ~ 600 oʻq/daq\r" +
                            "\nOgʻirligi (bo‘sh, magazinsiz) :\t~ 3.85 kg\r" +
                            "\nBarrel (chanoq) uzunligi :\t405 mm\r" +
                            "\nUmumiy uzunlik (stock kengaytirilgan / katlangan) :\t943 mm (stock kengaytirilgan), 728 mm (stock katlangan)\r" +
                            "\nMuzzle (boshlang‘ich) o‘q tezligi :\t~ 900 m/s\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 400 m (oddiy, ironsights bilan)";
                        Console.WriteLine(AN_94);
                        break;

                    case 16:
                        Console.Clear();
                        string Daewoo_K2 =
                            "--- Daewoo K2 ---" +
                            "\n\nToʻliq nomi :\tDaewoo Precision Industries K2\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tJanubiy Koreya — Daewoo Precision Industries (hozirgi S&T Motiv / Dasan Machineries)\r" +
                            "\nIshlab chiqarishni boshlagan / xizmatga qabul qilingan yil :\t1982– ; xizmatga qabul: taxminan 1984–1985 dan\r" +
                            "\nKalibr / Patronga mosligi :\t5.56 × 45 mm NATO (shuningdek .223 Remington mosligi ko‘zda tutilgan)\r" +
                            "\nMagazin hajmi (standart) :\t30 ta o‘qli STANAG indikatorli magazin (ba’zida 20 o‘qli magazin ham bo‘lishi mumkin)\r" +
                            "\nOʻq otish tezligi (cyclic / olov tezligi) :\t~ 700–900 oʻq/daq\r" +
                            "\nOgʻirligi (boʻsh, magazinsiz) :\t~ 3.26–3.4 kg (magazinsiz)\r" +
                            "\nUmumiy uzunlik :\t~ 980 mm (stock kengaytirilgan), stock katlanganda ~ 730 mm\r" +
                            "\nBarrel (chanoq) uzunligi :\t~ 465 mm\r" +
                            "\nMuzzle (boshlangʻich) o‘q tezligi :\tTaxminan ~ 915–964 m/s (patron turiga bog‘liq: K100 — 915 m/s; KM193 — 964 m/s)\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 500–600 m (standart patronda, SS109 / K100)";
                        Console.WriteLine(Daewoo_K2);
                        break;

                    case 17:
                        Console.Clear();
                        string M4A1 =
                            "--- M4A1 ---" +
                            "\n\nToʻliq nomi :\tM4A1 Carbine\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tColt Defence — AQSh\r" +
                            "\nKalibr / Patronga mosligi :\t5.56 × 45 mm NATO\r" +
                            "\nMagazin hajmi (standart) :\t30 ta o‘q (STANAG)\r" +
                            "\nO‘q otish tezligi (cyclic) :\t~ 700-950 oʻq/daq\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t~ 2.9–3.0 kg (bo‘sh)\r" +
                            "\nUmumiy uzunlik :\t~ 33 in (≈ 838 mm) — buttstock kengaytirilgan holatda; ~ 29.75–30 in (≈ 756 mm) — buttstock katlanganda\r." +
                            "\nChanoq (barrel) uzunligi :\t14.5 in (≈ 368 mm)\r" +
                            "\nMuzzle (boshlang‘ich) o‘q tezligi :\t~ 2,970 ft/s ≈ 905–910 m/s\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 500 m (individual / point target) — ko‘pgina holatlar uchun standart qiymat";
                        Console.WriteLine(M4A1);
                        break;

                    case 18:
                        Console.Clear();
                        string SABD_L85A2 =
                            "--- SABD L85A2 ---" +
                            "\n\nToʻliq nomi / Oilasi :\tL85A2 (SA80) assault rifle\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tBirlashgan Qirollik (United Kingdom) — dastlab RSAF Enfield (keyin modernizatsiya qilingan)\r" +
                            "\nChiqish / xizmatga qabul qilingan yil :\tSA80 loyihasi 1970-1980-yillarda; L85A2 varianti sifatida — 2000-yillardan keyingi modernizatsiya; SA80 odatda 1985-yildan xizmatda.\r" +
                            "\nKalibr / Patronga mosligi :\t5.56×45 mm NATO\r" +
                            "\nMagazin hajmi (standart) :\t30 ta o‘qli detachable STANAG / 30-round box magazine\r" +
                            "\nO‘q otish tezligi (cyclic rate) :\t610–775 oʻq/daq\r" +
                            "\nOg‘irligi (bo‘sh yoki sight + magazinsiz) :\t~ 4.98 kg (sight va 30-patron magazin bilan)\r" +
                            "\nUmumiy uzunlik :\t~ 785 mm\r" +
                            "\nChanoq (barrel) uzunligi :\t518 mm\r" +
                            "\nMuzzle (boshlang‘ich) o‘q tezligi :\t~ 930–940 m/s\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 300–400 m (rapid/individual fire), ~ 600 m (section / guruh otish) ";
                        Console.WriteLine(SABD_L85A2);
                        break;

                    case 19:
                        Console.Clear();
                        string SIG_5G_551 =
                            "--- SIG 5G 551 ---" +
                            "\n\nToʻliq nomi / Model :\tSIG 551 — wersiyasi of the “SIG 500-seriya” avtomatlari\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tShveytsariya / SIG Sauer (ilgari — Schweizerische Industrie Gesellschaft)\r" +
                            "\nKalibr / Patronga mosligi :\t5.56×45 mm NATO\r" +
                            "\nMagazin hajmi (standart) :\t20 yoki 30 ta o‘q — STANAG / detachable box magazine\r" +
                            "\nBarrel (chanoq) uzunligi :\t≈ 418 mm (ba’zi manbalar bo‘yicha ~415 mm)\r" +
                            "\nUmumiy uzunlik :\tStock kengaytirilgan holatda ~ 960 mm, katlanganda ~ 720 mm (katlanadigan stock bilan)\r" +
                            "r\nOg‘irligi (bo‘sh, magazinsiz) :\t≈ 3.6–3.7 kg\r" +
                            "\nO‘q otish tezligi (cyclic) :\t~ 700–750 o‘q/daq (taxminiy umumiy qiymat)\r" +
                            "\nMuzzle (boshlang‘ich) o‘q tezligi :\t~ 920–940 m/s (5.56×45 mm patronda)\r" +
                            "\nEfektiv / mo‘ljal o‘q otish masofasi ;\tOddiy nuqta nishonga (~300–400 m), guruh / maydon nishonlari uchun (~500–600 m) — bu qiymatlar 5.56 mm bo‘yicha umumiy avtomatlar diapazoniga mos keladi";
                        Console.WriteLine(SIG_5G_551);
                        break;

                    case 20:
                        Console.Clear();
                        string Tyupe_81 =
                            "--- Tyupe 81 ---" +
                            "\n\nToʻliq nomi / Model :\tType 81 assault rifle\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tXitoy (Chinese), ishlab chiqaruvchi — norasmiy ma’lumotlarga ko‘ra Xitoy qurol-yigʻuvchi sanoatiga oid zavodlar\r" +
                            "\nKalibr / Patronga mosligi :\t7.62×39 mm (asosiy versiya)\r" +
                            "\nMagazin hajmi (standart) :\t30 ta o‘qli detachable box-magazin (7.62×39 mm uchun)\r" +
                            "\nBarrel (chanoq) uzunligi :\t~ 415 mm (ba’zi manbalar)\r" +
                            "\nUmumiy uzunlik :\t~ 940 mm (stock kengaytirilgan holatda)\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t~ 3.8–4.0 kg (taxminiy)\r" +
                            "\nO‘q otish tezligi (cyclic) :\t~ 600–650 oʻq/daq (close to AK-type rifles)\r" +
                            "\nMuzzle (boshlang‘ich) o‘q tezligi :\t~ 720-730 m/s (7.62×39 mm standart ballistik patronda) — odatda bu patronda shunday diapazon bo‘ladi; lekin aniq Type 81 uchun manbada doimiy qiymat topilmadi.\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 300–400 m (individual nishon), ~ 500 m dan yuqorida — guruh/maydon nishonlari uchun (7.62×39 mm ballistikasiga mos)";
                        Console.WriteLine(Tyupe_81);
                        break;

                    case 21:
                        Console.Clear();
                        string AKS_74u =
                            "--- AKS-74u ---" +
                            "\n\nToʻliq nomi / Model :\tAKS-74U (АKС-74У) — “shortened / compact” versiya\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tRossiya / eski Sovet / ROSSiya qurol-sanoat makonida ishlab chiqarilgan\r" +
                            "\nKalibr / Patronga mosligi :\t5.45 × 39 mm (asl AK-74 patronga)\r" +
                            "\nMagazin hajmi (standart) :\t30 ta o‘qli detachable box magazin (STANAG-tip emas, standarti sovet/Rossiya 30-o‘qli)\r" +
                            "\nBarrel (chanoq) uzunligi :\t~ 206 mm (taxminiy, chunki AKS-74U — “qisqa barrel”li karabin)\r" +
                            "\nUmumiy uzunlik :\tStock kengaytirilgan holatda ~ 735 mm; stock katlangan holatda — ~ 490 mm (stok orqa/katlanadigan kolba tufayli)\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t~ 2.7 kg (magazinsiz / standart konfiguratsiyada)\r" +
                            "\nO‘q otish tezligi (cyclic rate) :\t~ 600–650 oʻq/daq (taxminiy, AK-74 / 5.45 mm guruhiga yaqin)\r" +
                            "\nMuzzle (boshlangʻich) o‘q tezligi :\t~ 730–760 m/s (5.45×39 mm patronda, barrel uzunligi qisqaroq bo‘lganligi sababli — standartdan biroz pastroq)\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 200–300 m (individual / qisqa masofa); guruh/maydon nishonlarida — ~400–500 m (patronga va holatga bog‘liq)";
                        Console.WriteLine(AKS_74u); 
                        break;

                    case 22:
                        Console.Clear();
                        string AUG =
                            "--- AUG ---" +
                            "\n\nToʻliq nomi / Model :\tSteyr AUG (Armee-Universal-Gewehr) — avtomatik puska / karabin\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tAvstriya — ishlab chiqaruvchi: Steyr Mannlicher / Steyr (ilgari Steyr-Daimler-Puch)\r" +
                            "\nKalibr / Patronga mosligi :\t5.56 × 45 mm NATO (ko‘p ishlatiladigan versiya)\r" +
                            "\nMagazin hajmi (standart) :\t30 ta o‘qli detachable box magazin (ba’zan 42 o‘qli yuqori sig‘imli versiyalari ham mavjud)\r" +
                            "\nBarrel (chanoq) uzunligi :\t≈ 490 mm (standart uzun barrelli versiyalarda)\r" +
                            "\nUmumiy uzunlik :\t≈ 790 mm (standart versiya; bullpup dizayni tufayli kompakt)\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t≈ 3.6 kg (bo‘sh qurol)\r" +
                            "\nO‘q otish tezligi (cyclic / cyclic rate) :\tTaxminan ~ 600–650 oʻq/daq\r" +
                            "\nMuzzle (boshlangʻich) o‘q tezligi :\t≈ 940 m/s (5.56×45 mm patronda)\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 400–500 m (individual nishonlar uchun), guruh / yirik nishonlar uchun uzoqroq masofalar ham — patronga va holatga bog‘liq.";
                        Console.WriteLine(AUG);
                        break;

                    case 23:
                        Console.Clear();
                        string APS =
                            "--- APS ---" +
                            "\n\nToʻliq nomi / Model :\tAPS (АPС — Avtomat Podvodny Spetsial’ny) — «Underwater Assault Rifle APS»\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tSovet Ittifoqi / Rossiya (Sovet — spetsial qurollar ishlab chiqaruvchi zavodlari)\r" +
                            "\nKalibr / Patronga mosligi :\t5.66 mm (maxsus suyak-patron; standart NATO yoki sovet quruq(o)q patronlardan farq qiladi)\r" +
                            "\nMagazin hajmi (standart) :\t26 ta o‘qli patron magazini (suv osti patronlariga mos)\r" +
                            "\nBarrel (chanoq) uzunligi :\tTaxminan 418 mm (lekin suyak-special barrel dizayni bilan)\r" +
                            "\nUmumiy uzunlik :\tTaxminiy: ~ 900–950 mm (stok / konfiguratsiyaga qarab farq bo‘lishi mumkin)\r" +
                            "\nOg‘irligi (boʻsh, magazinsiz) :\t~ 4.9 kg (taxminiy, chunki suyak konstruksiya bilan va suyak patronlar bilan ishlash uchun)\r" +
                            "\nO‘q otish tezligi (cyclic rate) :\t~ 700 oʻq/daq (standart suv osti mexanizmi sharoitida)\r" +
                            "\nMuzzle (boshlangʻich) o‘q tezligi :\t~ 240–250 m/s (suv osti patronlari bilan — patron turi, suv sharoitlari va barrel dizayniga bogʻliq)\r" +
                            "\nEffektiv / moʻljal o‘q otish masofasi ;\tSuv ostida ~ 20–50 m (nishon va patron tipiga bogʻliq) / Suv ustida — standart qisqa masofali bo‘lishi mumkin (~100–150 m)";
                        Console.WriteLine(APS);
                        break;

                    case 24:
                        Console.Clear();
                        string AK_74m =
                            "--- AK-74m ---" +
                            "\n\nToʻliq nomi / Model :\tAK-74M (Автомат Калашникова – 74M)\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tRossiya / Izhmash (hozirgi Kalashnikov Concern) va sobiq SSSR davrida ishlab chiqilgan bazaviy model\r" +
                            "\nKalibr / Patronga mosligi :\t5.45 × 39 mm (standart)\r" +
                            "\nMagazin hajmi (standart) :\t30 ta o‘q, detachable box magazine (sovet/Rossiya 5.45×39 mm magazin)\r" +
                            "\nChanoq (barrel) uzunligi :\t~ 415 mm (asosiy chanoq uzunligi)\r" +
                            "\nUmumiy uzunlik :\t~ 940 mm (stok kengaytirilgan holatda)\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t~ 3.3 kg (taxminan, konfiguratsiyaga bog‘liq)\r" +
                            "\nO‘q otish tezligi (cyclic rate) :\t~ 600–650 oʻq/daq (chakl / tsiklik zichlik)\r" +
                            "\nMuzzle (boshlangʻich) o‘q tezligi :\t~ 880–900 m/s (5.45×39 mm patron uchun — standart ballistik qiymatlar doirasida)\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 400–500 m (individual / nuqta nishon) — standart qiymatlar asosida";
                        Console.WriteLine(AK_74m);
                        break;

                    case 25:
                        Console.Clear();
                        string Beretta_AR70 =
                            "--- Beretta AR70 ---" +
                            "\n\nToʻliq nomi / Model :\tBeretta AR70 (shuningdek AR70/223 va AR70/90 oilasining bazaviy versiyasi)\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tItaliya — Beretta kompaniyasi\r" +
                            "\nKalibr / Patronga mosligi :\t5.56 × 45 mm NATO\r" +
                            "\nMagazin hajmi (standart) :\t20 yoki 30 ta o‘qli detachable magazin (standart STANAG-tipli)\r" +
                            "\nBarrel (chanoq) uzunligi :\t≈ 460 mm (ba’zi manbalar)\r" +
                            "\nUmumiy uzunlik :\t≈ 960 mm (stok kengaytirilgan holatda)\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\t≈ 3.9–4.0 kg\r" +
                            "\nO‘q otish tezligi (cyclic rate) :\t≈ 700–750 oʻq/daq (times per minute)\r" +
                            "\nMuzzle (boshlangʻich) o‘q tezligi :\t≈ 920–940 m/s (5.56×45 mm patron bilan)\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 400–500 m (individual / nuqta nishonlari uchun)";
                        Console.WriteLine(Beretta_AR70);
                        break;

                    case 26:
                        Console.Clear();
                        string FAMAS_F1 =
                            "--- FAMAS F1 ---" +
                            "\n\nToʻliq nomi / Model :\tFAMAS F1 (Fusil d'Assaut de la Manufacture d'Armes de Saint-Étienne, birinchi versiya)\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tFransiya — Manufacture d’Armes de Saint-Étienne (MAS) / davlat qurol-sanoati instituti / zavodi\r" +
                            "\nKalibr / Patronga mosligi :\t5.56 × 45 mm NATO\r" +
                            "\nMagazin hajmi (standart) :\t25 ta o‘q (detachable box-magazin)\r" +
                            "\nBarrel (chanoq) uzunligi :\ttaxminan ~ 488 mm (standard barrel)\r" +
                            "\nUmumiy uzunlik :\ttaxminan ~ 757 mm (stock kengaytirilgan holatda)\r" +
                            "\nOg‘irligi (bo‘sh, magazinsiz) :\ttaxminan ~ 3.8 kg\r" +
                            "\nO‘q otish tezligi (cyclic / rate of fire) :\t~ 900–1,100 oʻq/daq (sikl tezligi variantiga bog‘liq)\r" +
                            "\nMuzzle (boshlangʻich) o‘q tezligi :\t~ 940 m/s (5.56 mm NATO patronda)\r" +
                            "\nEffektiv / mo‘ljal o‘q otish masofasi :\t~ 300–400 m (individual / nuqta nishonlari), guruh nishonlarida biroz yuqoriroq";
                        Console.WriteLine(FAMAS_F1);
                        break;

                    case 27:
                        Console.Clear();
                        string Sa_vz_58 =
                            "--- Sa vz.58 ---" +
                            "\n\nTo‘liq nomi :\tSa vz.58 (Samopal vzor 58)\r" +
                            "\nIshlab chiqarilgan davlat :\tChexoslovakiya (Czech Republic / Slovakia boʻlinishidan oldin)\r" +
                            "\nIshlab chiqaruvchi :\tČeská zbrojovka Uherský Brod (CZ UB)\r" +
                            "\nIshlab chiqarilgan yili :\t1958 yildan (seriyali ishlab chiqarish boshlanishi)\r" +
                            "\nKalibr :\t7.62×39 mm (AK patroni bilan bir xil kalibr, ammo boshqa konstruktsiya)\r" +
                            "\nMagazin sig‘imi :\t30 ta o‘q (standart), 10/20-li variantlari ham bor\r" +
                            "\nAvtomatika turi :\tGas-operated, short-stroke piston (AK-47 bilan bir xil emas!)\r" +
                            "\nO‘q otish rejimlari :\tYagona / to‘liq avtomatik\r" +
                            "\nO‘q otish tezligi (ROF) :\t~750 o‘q/daq\r" +
                            "\nBoshlang‘ich o‘q tezligi :\t~705 m/s\r" +
                            "\nEffektiv masofa :\t~300–400 m\r" +
                            "\nUmumiy uzunlik :\t845 mm (buttstock ochiq) / 640 mm (buttstock yig‘iq, folder versiya)\r" +
                            "\nBarrel uzunligi :\t390 mm\r" +
                            "\nOg‘irligi :\t~2.9–3.1 kg (magazinsiz)\r" +
                            "\nO‘q energiyasi :\t~2010 J (7.62×39 mm patronga xos)";
                        Console.WriteLine(Sa_vz_58);
                        break;

                    case 28:
                        Console.Clear();
                        string AK =
                            "--- AK ---" +
                            "\n\nTo‘liq nomi :\tAvtomat Kalashnikova obraztsa 1947 goda (AK-47)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqaruvchi :\tIzhmash (hozirgi Kalashnikov Concern)\r" +
                            "\nIshlab chiqarila boshlagan yili :\t1949 (1947 – prototip)\r" +
                            "\nKalibr :\t7.62×39 mm\r" +
                            "\nMagazin sig‘imi :\t30 ta o‘q (standart)\r" +
                            "\nO‘q otish rejimlari :\tYakka / Avtomatik\r" +
                            "\nO‘q otish tezligi (ROF) :\t~600 o‘q/daq\r" +
                            "\nBoshlang‘ich o‘q tezligi :\t~715 m/s\r" +
                            "\nO‘q energiyasi :\t~2000–2100 J\r" +
                            "\nEffektiv masofa :\t~300–400 m\r" +
                            "\nBarrel uzunligi :\t415 mm\r" +
                            "\nUmumiy uzunligi :\t870 mm\r" +
                            "\nOg‘irligi (magazinsiz) :\t~4.1 kg (AK-47)\r" +
                            "\nOg‘irligi (AKM) :\t~3.1 kg (yengil varianti)";
                        Console.WriteLine(AK);
                        break;

                    case 29:
                        Console.Clear();
                        string StG_44 =
                            "--- StG-44 ---" +
                            "\n\nTo‘liq nomi :\tSturmgewehr 44 (StG-44)\r" +
                            "\nBoshqa nomlari :\tMP-43, MP-44 (oldingi versiya nomlari)\r" +
                            "\nIshlab chiqarilgan davlat :\tNazi Germany (Germaniya)\r" +
                            "\nIshlab chiqaruvchi :\tHaenel, Walther, va boshqa sub-pudratchilar\r" +
                            "\nIshlab chiqarila boshlagan yili :\t1943–1944\r" +
                            "\nKalibr :\t7.92×33mm Kurz\r" +
                            "\nMagazin sig‘imi :\t30 ta o‘q\r" +
                            "\nAvtomatika prinsipi :\tGas-operated, tilting bolt\r" +
                            "\nO‘q otish rejimlari :\tYakka / Avtomatik\r" +
                            "\nO‘q otish tezligi (ROF) :\t~500–600 o‘q/daq\r" +
                            "\nBoshlang‘ich o‘q tezligi :\t~685 m/s\r" +
                            "\nO‘q energiyasi :\t~1,900 J\r" +
                            "\nEffektiv masofa :\t300–500 m\r" +
                            "\nBarrel uzunligi :\t419 mm\r" +
                            "\nUmumiy uzunligi :\t940 mm\r" +
                            "\nOg‘irligi (bo‘sh) :\t~5.22 kg\r" +
                            "\nOg‘irligi (to‘la, o‘q bilan) :\t~5.88 kg";
                        Console.WriteLine(StG_44);
                        break;

                    case 30:
                        Console.Clear();
                        string Fyodrov_Avtomat =
                            "--- Fyodrov Avtomat ---" +
                            "\n\nTo‘liq nomi :\tАвтомат Фёдорова (Fyodorov Avtomat)\r" +
                            "\nIshlab chiqarilgan davlat :\tRossiya imperiyasi / keyinchalik SSSR\r" +
                            "\nKonstruktor :\tVladimir Grigoryevich Fyodorov\r" +
                            "\nIshlab chiqarilgan yili (birinchi) :\t1915 (1916 yilda rasman qabul qilingan)\r" +
                            "\nKalibr :\t6.5×50 mm Arisaka (yapon patroni — oraliq kuchga yaqin)\r" +
                            "\nMagazin sig‘imi :\t25 ta o‘q (detachable box magazine)\r" +
                            "\nAvtomatika prinsipi :\tShort-recoil operated\r" +
                            "\nO‘q otish rejimlari :\tYakka / Avtomatik\r" +
                            "\nO‘q otish tezligi (ROF) :\t~600 o‘q/daq\r" +
                            "\nBoshlang‘ich o‘q tezligi :\t~655 m/s\r" +
                            "\nO‘q energiyasi :\t~1,700–1,800 J (patron turiga qarab)\r" +
                            "\nEffektiv masofa :\t~300–400 m\r" +
                            "\nUmumiy uzunligi :\t1,045 mm\r" +
                            "\nBarrel uzunligi :\t520 mm\r" +
                            "\nOg‘irligi :\t~4.4 kg (magazinsiz)";
                        Console.WriteLine(Fyodrov_Avtomat);
                        break;

                    case 31:
                        Console.Clear();
                        string M3_Grease_Gun =
                            "--- M3 \"Grease Gun\"" +
                            "\n\nTo‘liq nomi :\tSubmachine Gun, Cal. .45, M3\r" +
                            "\nLaqab :\t“Grease Gun” (moy quroliga o‘xshagani uchun)\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqaruvchi :\tGeneral Motors – Guide Lamp Division\r" +
                            "\nIshlab chiqarilgan yili :\t1943 (M3), 1944–45 (M3A1)\r" +
                            "\nKalibr :\t.45 ACP (11.43×23 mm)\r" +
                            "\nMagazin sig‘imi :\t30 ta o‘q\r" +
                            "\nOtish rejimi :\tFaqat avtomatik (single yo‘q)\r" +
                            "\nO‘q otish tezligi (ROF) :\t~450 o‘q/daq (juda past – nazorat oson)\r" +
                            "\nBoshlang‘ich o‘q tezligi :\t~280 m/s\r" +
                            "\nO‘q energiyasi :\t~470–500 J\r" +
                            "\nEffektiv masofa :\t~50–100 m\r" +
                            "\nMax. masofa :\t~200 m\r" +
                            "\nBarrel uzunligi :\t203 mm\r" +
                            "\nUmumiy uzunligi :\t740 mm (buttstock ochiq) / 556 mm (yig‘iq)\r" +
                            "\nOg‘irligi :\t~3.7 kg (bo‘sh, o‘qsiz)\r" +
                            "\nMateriali :\tKo‘proq shtamplangan metall, arzon va tez ishlab chiqarish uchun";
                        Console.WriteLine(M3_Grease_Gun);
                        break;

                    case 32:
                        Console.Clear();
                        string PPS_42 =
                            "--- PPS-42. PPS-43 ---" +
                            "\n\nTo‘liq nomi :\tPistolet-Pulemyot Sudaeva obr. 1942 g. (PPS-42)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nKonstruktor :\tA. I. Sudayev\r" +
                            "\nIshlab chiqarilgan yili :\t1942\r" +
                            "\nKalibr :\t7.62×25 mm Tokarev\r" +
                            "\nMagazin sig‘imi :\t35 ta o‘q (PPSh magazinlari bilan qisman mos)\r" +
                            "\nOtish rejimi :\tAvtomatik (yakka ushlash qiyin, ammo mumkin)\r" +
                            "\nO‘q otish tezligi :\t~500–600 o‘q/daq\r" +
                            "\nBoshlang‘ich o‘q tezligi :\t~490 m/s\r" +
                            "\nEffektiv masofa :\t100–200 m\r" +
                            "\nBarrel uzunligi :\t250 mm\r" +
                            "\nUmumiy uzunligi :\t900 mm (buttstock ochiq)\r" +
                            "\nOg‘irligi :\t~3.0 kg";
                        Console.WriteLine(PPS_42);
                        break;

                    case 33:
                        Console.Clear();
                        string PPS_43 =
                            "--- PPS-43 ---" +
                            "\n\nTo‘liq nomi :\tPistolet-Pulemyot Sudaeva obr. 1943 g. (PPS-43)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nKonstruktor :\tSudayev\r" +
                            "\nIshlab chiqarilgan yili :\t1943\r" +
                            "\nKalibr :\t7.62×25 mm Tokarev\r" +
                            "\nMagazin sig‘imi :\t35 ta o‘q\r" +
                            "\nOtish rejimi :\tAvtomatik\r" +
                            "\nO‘q otish tezligi :\t~600 o‘q/daq\r" +
                            "\nBoshlang‘ich o‘q tezligi :\t~500 m/s\r" +
                            "\nEffektiv masofa :\t150–200 m\r" +
                            "\nBarrel uzunligi :\t250 mm\r" +
                            "\nUmumiy uzunligi :\t820 mm (buttstock ochiq)\r" +
                            "\nOg‘irligi :\t~3.04 kg";
                        Console.WriteLine(PPS_43);
                        break;

                    case 34:
                        Console.Clear();
                        string PPK_42 =
                            "--- PPK-42 ---" +
                            "\n\nTo‘liq nomi :\tPistolet‑Pulemyot Kalashnikova obr. 1942 g. (PPK‑42)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nKonstruktor :\tMikhail Timofeevich Kalashnikov\r" +
                            "\nYaratilgan yili :\t1942\r" +
                            "\nQurol turi :\tSubmachine Gun (SMG) — tajriba prototipi\r" +
                            "\nKalibr :\t7.62×25 mm Tokarev\r" +
                            "\nMagazin sig‘imi :\t30 ta o‘q (PPSh magazini asosida)\r" +
                            "\nOtish rejimi :\tTo‘liq avtomatik / yakka otish\r" +
                            "\nO‘q otish tezligi (ROF) :\t~600 o‘q/daq (taxminiy, prototip bo‘lgan)\r" +
                            "\nBoshlang‘ich o‘q tezligi :\t~480–500 m/s\r" +
                            "\nO‘q energiyasi :\t~500–600 J (Tokarev patroniga xos)\r" +
                            "\nBarrel uzunligi :\t~250 mm (PPSh asosida)\r" +
                            "\nUmumiy uzunligi :\t~800–900 mm (aniq raqam hujjatlashtirilmagan)\r" +
                            "\nOg‘irligi :\t~3.2–3.4 kg (prototiplar bo‘yicha taxminiy)\r" +
                            "\nMaterial :\tAsosan shtamplangan metall\r" +
                            "\nMaxsus xususiyatlar :\tJuda soddalashtirilgan konstruktsiya, PPShga nisbatan yengil, ishlab chiqarishga moslashgan dizayn";
                        Console.WriteLine(PPK_42);
                        break;

                    case 35:
                        string Sten_Mk_2 =
                            "--- Sten Mk.II ---" +
                            "\n\nTo‘liq nomi :\tSten Submachine Gun Mk II\r" +
                            "\nIshlab chiqarilgan davlat :\tBuyuk Britaniya\r" +
                            "\nIshlab chiqarilgan yili :\t1941–1945\r" +
                            "\nKalibr :\t9×19 mm Parabellum\r" +
                            "\nMagazin sig‘imi :\t32 ta patron (standart), 50 ta Patron Lanchester magazini bilan mos\r" +
                            "\nOlov tezligi :\t~500–550 o‘q/min\r" +
                            "\nOg‘irligi :\t3.2 kg (bo‘sh)\r" +
                            "\nBoshlang‘ich tezlik :\t~365 m/s\r" +
                            "\nO‘q energiyasi :\tTaxminan 500–600 J (9×19 mm bo‘yicha)\r" +
                            "\nUmumiy uzunligi :\t760 mm\r" +
                            "\nIshlash prinsipi :\tFree-blowback, open-bolt\r" +
                            "\nYaratuvchisi :\tReginald Shepherd & Harold Turpin";
                        Console.WriteLine(Sten_Mk_2);
                        break;

                    case 36:
                        Console.Clear();
                        string PPSH =
                            "--- PPSH ---" +
                            "\n\nTo‘liq nomi :\tPistolet-Pulemyot Shpagina obr. 1941 g. (PPSh-41)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqarilgan yili :\t1941–1947\r" +
                            "\nKalibr :\t7.62×25 mm Tokarev\r" +
                            "\nMagazin sig‘imi :\t71 o‘qli baraban magazin, 35 o‘qli sektor magazin\r" +
                            "\nOlov tezligi :\t~900 o‘q/min\r" +
                            "\nOg‘irligi :\t3.63 kg (bo‘sh), 5.45 kg (71-o‘q baraban bilan)\r" +
                            "\nBoshlang‘ich tezlik :\t~488 m/s\r" +
                            "\nO‘q energiyasi :\t~740–760 J\r" +
                            "\nUmumiy uzunligi :\t842 mm\r" +
                            "\nStvol uzunligi :\t269 mm\r" +
                            "\nIshlash prinsipi :\tBlowback, open-bolt\r" +
                            "\nYaratuvchisi:\tGeorgiy Shpagin";
                        Console.WriteLine(PPSH);
                        break;

                    case 37:
                        Console.Clear();
                        string PPD_40 =
                            "--- PPD-40 ---" +
                            "\n\nTo‘liq nomi :\tPistolet-Pulemyot Degtyaryova obr. 1940 g. (PPD-40)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqarilgan yili :\t1940–1941\r" +
                            "\nKalibr :\t7.62×25 mm Tokarev\r" +
                            "\nMagazin sig‘imi :\t71 o‘qli baraban (PPSh bilan mos), 25 o‘qli sektor magazin\r" +
                            "\nOlov tezligi :\t~800–1000 o‘q/min\r" +
                            "\nOg‘irligi :\t3.63 kg (bo‘sh), ~5 kg (baraban magazin bilan)\r" +
                            "\nBoshlang‘ich tezlik :\t~490 m/s\r" +
                            "\nO‘q energiyasi :\t~740–760 J\r" +
                            "\nUmumiy uzunligi :\t788 mm\r" +
                            "\nStvol uzunligi :\t273 mm\r" +
                            "\nIshlash prinsipi :\tBlowback, open-bolt\r" +
                            "\nYaratuvchisi :\tVasiliy Degtyaryov";
                        Console.WriteLine(PPD_40);
                        break;

                    case 38:
                        Console.Clear();
                        string Suomi_KP_31 =
                            "--- Suomi KP/-31 ---" +
                            "\n\nTo‘liq nomi :\tSuomi-konepistooli m/31 (Suomi KP/-31)\r" +
                            "\nIshlab chiqarilgan davlat :\tFinlyandiya\r" +
                            "\nIshlab chiqarilgan yili :\t1931–1953\r" +
                            "\nKalibr ;\t9×19 mm Parabellum\r" +
                            "\nMagazin sig‘imi :\t20 o‘qli quti magazin, 40 o‘qli quti, 50 o‘qli “coffin” magazin, 71 o‘qli baraban\r" +
                            "\nOlov tezligi :\t~750–900 o‘q/min\r" +
                            "\nOg‘irligi :\t4.6 kg (bo‘sh), 5.0+ kg (baraban bilan)\r" +
                            "\nBoshlang‘ich tezligi :\t~390–400 m/s\r" +
                            "\nO‘q energiyasi :\t~600–650 J (9×19 mm bo‘yicha)\r" +
                            "\nUmumiy uzunligi :\t870 mm\r" +
                            "\nStvol uzunligi :\t314 mm\r" +
                            "\nIshlash prinsipi :\tBlowback, open-bolt\r" +
                            "\nYaratuvchisi :\tAimo Lahti";
                        Console.WriteLine(Suomi_KP_31);
                        break;

                    case 39:
                        Console.Clear();
                        string Thompson_submachine_gun =
                            "--- Thompson submachine gun ---" +
                            "\n\nTo‘liq nomi :\tThompson Submachine Gun (Model 1921 / 1928 / M1 / M1A1)\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqarilgan yili :\t1919–1944\r" +
                            "\nKalibr :\t.45 ACP (11.43×23 mm)\r" +
                            "\nMagazin sig‘imi :\t20 o‘qli quti magazin, 30 o‘qli quti magazin, 50/100 o‘qli baraban magazin (M1921/M1928)\r" +
                            "\nOlov tezligi :\t600–725 o‘q/min (modelga qarab)\r" +
                            "\nOg‘irligi :\t4.9–5.3 kg (modelga qarab)\r" +
                            "\nBoshlang‘ich tezligi :\t~280–285 m/s\r" +
                            "\nO‘q energiyasi :\t~560–600 J (.45 ACP bo‘yicha)\r" +
                            "\nUmumiy uzunligi :\t808–850 mm\r" +
                            "\nStvol uzunligi :\t267 mm\r" +
                            "\nIshlash prinsipi :\tBlowback (M1/M1A1), Delayed blowback (M1921/1928 Blish lock)\r" +
                            "\nYaratuvchisi :\tJohn T. Thompson";
                        Console.WriteLine(Thompson_submachine_gun);
                        break;

                    //default:
                    //    Console.WriteLine("Noto‘g‘ri tanlov!");
                    //    break;
                }

                Console.WriteLine("\nDavom etish uchun tugmani bosing...");
                Console.ReadKey();
            }
        }
    }
    public static class MILTIQLAR
    {
        public static void ShowInfo()
        {
            while (true)
            {
                Console.Clear();
                string MILTIQLAR =
                    "--- Miltiqlar ---" +
                    "\n\n1. Ruger Precision Rifle" +
                    "\n2. SV-98" +
                    "\n3. Steyr Scout" +
                    "\n4. VSS Vintorez" +
                    "\n5. Remington 700" +
                    "\n6. HK G3" +
                    "\n7. SVD" +
                    "\n8. M14" +
                    "\n9. FN FAL" +
                    "\n10. SKS" +
                    "\n11. FG-42" +
                    "\n12. M1 Carbine" +
                    "\n13. SVT-40" +
                    "\n14. AVS-36" +
                    "\n15. Swiss K31" +
                    "\n16. M1 Garand" +
                    "\n17. Arisaka Tyupe38" +
                    "\n18. Lee-Enfield rifle" +
                    "\n19. Springfield Mauser" +
                    "\n20. Mauser kar98k" +
                    "\n21. Marlin M1894" +
                    "\n22. Mosin" +
                    "\n23. Carcano" +
                    "\n24. Krag - Jorgensen" +
                    "\n25. Lebel 1886" +
                    "\n26. Winchester M1873" +
                    "\n27. Spencer";
                Console.WriteLine(MILTIQLAR);
                Console.WriteLine("Tanlov :");

                if (!int.TryParse(Console.ReadLine(), out int tanlov))
                {
                    Console.WriteLine("Faqat raqam kiriting!");
                    Console.ReadKey();
                    continue;
                }

                if (tanlov == 0) break; // orqaga qaytish
                switch (tanlov)
                {
                    
                    case 1:
                        Console.Clear();
                        string Ruger_Precision_Rifle =
                            "---Ruger Precision Rifle ---" +
                            "\n\nToʻliq nomi :\tRuger Precision Rifle\r" +
                            "\nIshlab chiqarilgan davlat / Ishlab chiqaruvchi :\tAQSh — Ruger\r" +
                            "\nKalibr / Patronga mosligi :\tBir nechta varianti mavjud: masalan, 6.5 Creedmoor, .308 Winchester, va boshqalar (variantga bogʻliq)\r" +
                            "\nBarrel uzunligi :\tTaxminan 24–26 dyuym (variantga bogʻliq) — standart “long-range” konfiguratsiyasi\r" +
                            "\nUmumiy uzunlik :\tVariantga bogʻliq, odatda uzun barrel va teleskopik stok bilan uzunroq bo‘ladi\r" +
                            "\nOg‘irligi :\tBo‘sh holatda ~ 7.7–8.2 kg (barrel, variant va aksessuarlar holatiga bogʻliq)\r" +
                            "\nMagazin sigʻimi :\tOdatda 10–20 ta o‘q (detachable box magazin, variantga bogʻliq)\r" +
                            "\nOtish rejimi :\tYakka otish (bolt-action / single-shot — precisian typidagi snayper karabini)\r" +
                            "\nMaqsad / mo‘ljal masofa :\tUzun masofaga nishon olish uchun — “long-range” rifle";
                        Console.WriteLine(Ruger_Precision_Rifle);
                        break;

                    case 2:
                        Console.Clear();
                        string SV_98 =
                            "--- SV-98 ---" +
                            "\n\nTo‘liq nomi :\tSnayperskaya Vintovka SV-98\r" +
                            "\nIshlab chiqarilgan davlat :\tRossiya\r" +
                            "\nIshlab chiqaruvchi :\tIzhmash (Kalashnikov Concern)\r" +
                            "\nXizmatga qabul qilingan yil :\t1998\r" +
                            "\nKalibr :\t7.62×54 mmR\r" +
                            "\nMagazin sig‘imi :\t10 o‘qli ajraladigan magazin\r" +
                            "\nOtish rejimi :\tBolt-action (o‘qni qo‘l bilan surib yuklash)\r" +
                            "\nAniqlik :\t1 MOA yoki undan yaxshi\r" +
                            "\nOlov tezligi :\tSnayper miltig‘i — avtomatik emas, ~10–15 otish/min (qo‘lda yuklash tezligiga bog‘liq)\r" +
                            "\nOg‘irligi :\t~5.2 kg (optikasiz), ~6–6.5 kg (optika bilan)\r" +
                            "\nBoshlang‘ich tezlik :\t~820–840 m/s (7N1, 7N14 snayper o‘qlari bilan)\r" +
                            "\nO‘q energiyasi :\t~3500–3600 J\r" +
                            "\nUmumiy uzunligi :\t1200 mm atrofida\r" +
                            "\nStvol uzunligi :\t650 mm\r" +
                            "\nMax samarali masofa :\t1000 m gacha\r" +
                            "\nStvol materiali :\tSovuq zarb bilan yasalgan, yuqori aniqlikda\r" +
                            "\nStok :\tSSK-98 skleti (moslashuvchan, sozlanadigan)\r" +
                            "\nQo‘shimcha jihozlar :\tBipod, suppressor, zamonaviy optikalar bilan mos";
                        Console.WriteLine(SV_98);
                        break;

                    case 3:
                        Console.Clear();
                        string Steyr_Scout =
                            "--- Steyr Scout ---" +
                            "\n\nTo‘liq nomi :\tSteyr Scout Rifle\r" +
                            "\nIshlab chiqarilgan davlat :\tAvstriya\r" +
                            "\nIshlab chiqaruvchi :\tSteyr Mannlicher\r" +
                            "\nIshlab chiqarilgan yili :\t1997-yildan hozirgacha\r" +
                            "\nKalibr :\tAsosiy: .308 Winchester (7.62×51 mm)\r" +
                            "\nQo‘shimcha variantlari: .223 Remington, .243 Win, 6.5 Creedmoor, 7mm-08\r" +
                            "\nMagazin sig‘imi :\t5 o‘qli (standart) + qo‘shimcha 5 o‘qli zapas magazin (stokka joylashtirilgan), 10 o‘qli kengaytirilgan magazin\r" +
                            "\nOtish rejimi :\tBolt-action\r" +
                            "\nOlov tezligi :\tSnayper bolt-action — ~10–15 o‘q/min (qo‘l bilan yuklashga qarab)\r" +
                            "\nOg‘irligi :\t~3.0–3.3 kg (juda yengil “scout rifle”)\r" +
                            "\nBoshlang‘ich tezlik :\t~820–840 m/s (.308 Win bilan)\r" +
                            "\nO‘q energiyasi :\t~3200–3400 J (.308 Win bo‘yicha)\r" +
                            "\nUmumiy uzunligi :\t1000 mm\r" +
                            "\nStvol uzunligi :\t482 mm (19 inch)\r" +
                            "\nMaterial :\tYengil alyuminiy shassi, polimer stok\r" +
                            "\nOptika :\tScout tizimi — oldinga surilgan long-eye-relief optikasi uchun rels, ustiga qo‘shimcha Picatinny\r" +
                            "\nXususiyati :\tIkki magazinli stok, bipod stok ichida, juda yengil va portativ “universal scout rifle” konsepti";
                        Console.WriteLine(Steyr_Scout);
                        break;

                    case 4:
                        Console.Clear();
                        string VSS_Vintorez =
                            "--- VSS Vintorez ---" +
                            "\n\nTo‘liq nomi :\tVSS – Vintovka Snayperskaya Spetsialnaya\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR / Rossiya\r" +
                            "\nIshlab chiqaruvchi :\tTsNIITochMash\r" +
                            "\nXizmatga kiritilgan :\t1987\r" +
                            "\nKalibr :\t9×39 mm (SP-5 – snayper, SP-6 – zirh teshuvchi)\r" +
                            "\nMagazin sig‘imi :\t10 o‘qli yoki 20 o‘qli magazin (AS Val bilan bir xil)\r" +
                            "\nOtish rejimi :\tYakka va avtomatik\r" +
                            "\nOlov tezligi :\t~700–900 o‘q/min\r" +
                            "\nOg‘irligi :\t~2.6 kg (optikasiz), ~3.0 kg (PSO-1-1 optikasi bilan)\r" +
                            "\nBoshlang‘ich tezlik :\t~290 m/s (subsonic – tovushdan past)\r" +
                            "\nO‘q energiyasi :\t~650–750 J (o‘qqa qarab)\r" +
                            "\nUmumiy uzunligi :\t894 mm\r" +
                            "\nStvol uzunligi :\t200 mm (suppressor ichida joylashgan)\r" +
                            "\nSuppressor :\tDoimiy integratsiyalashgan (ajralmaydi)\r" +
                            "\nMaksimal samarali masofa :\t300–400 m (SP-5), 100–150 m zirhli nishonlarga (SP-6)\r" +
                            "\nIshlash prinsipi :\tGaz bilan qaytarma, aylanuvchi zatvor\r" +
                            "\nAsosiy vazifasi :\tMaxfiy, jim snayper otish, maxsus operatsiyalar, ichki qo‘shinlar";
                        Console.WriteLine(VSS_Vintorez);
                        break;

                    case 5:
                        string Remington_700 =
                            "--- Remington 700 ---" +
                            "\n\nTo‘liq nomi :\tRemington Model 700\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqaruvchi :\tRemington Arms\r" +
                            "\nIshlab chiqarilgan yili :\t1962 — hozirgacha\r" +
                            "\nKalibrlari :\tJuda ko‘p variantlar:\r" +
                            "\nEng keng tarqalganlari: .308 Win, .30-06, .300 Win Mag, 6.5 Creedmoor, .223 Rem\r" +
                            "\nMagazin sig‘imi :\t3–5 o‘q (ichki magazin), ba’zi variantlar: 10 o‘q DBM (detachable box magazine)\r" +
                            "\nOtish rejimi :\tBolt-action (qo‘l bilan yuklanadigan)\r" +
                            "\nOlov tezligi :\t~10–15 otish/min (qurolni qayta yuklash tezligiga bog‘liq)\r" +
                            "\nOg‘irligi :\t3.0 — 4.3 kg (variant va stvolga qarab)\r" +
                            "\nBoshlang‘ich tezlik :\tKalibrga qarab:\r" +
                            "\n• .308 Win: ~820–840 m/s\r" +
                            "\n• .300 Win Mag: ~900–950 m/s\r" +
                            "\n• .223 Rem: ~900–1000 m/s\r" +
                            "\nO‘q energiyasi :\tKalibrga qarab:\r" +
                            "\n• .308 Win: ~3300 J\r" +
                            "\n• .300 Win Mag: ~4500+ J\r" +
                            "\nStvol uzunligi :\t20–26 dyuym (508–660 mm), modelga qarab\r" +
                            "\nUmumiy uzunlik :\t1050–1130 mm (variantga qarab)\r" +
                            "\nAniqlik :\t1 MOA va undan yaxshi (snayper variantlari bilan)\r" +
                            "\nMashhur variantlari :\t700 SPS, 700 ADL, 700 BDL, 700 Police (700P), 700 Sendero, 700 Tactical, 700 AAC-SD\r" +
                            "\nQo‘llanilishi :\tHarbiy snayperlik, politsiya snayperi, ovchilik, sport “precision shooting”";
                        Console.WriteLine(Remington_700);
                        break;

                    case 6:
                        Console.Clear();
                        string HK_G3 =
                            "--- HK G3 ---" +
                            "\n\nTo‘liq nomi :\tHeckler & Koch G3 (Gewehr 3)\r" +
                            "\nIshlab chiqarilgan davlat :\tGermaniya (GFR)\r" +
                            "\nIshlab chiqaruvchi :\tHeckler & Koch, Rheinmetall\r" +
                            "\nIshlab chiqarilgan yili :\t1959 — hozirgacha (turli davlatlarda litsenziyali ishlab chiqarish)\r" +
                            "\nKalibr :\t7.62×51 mm NATO\r" +
                            "\nMagazin sig‘imi :\t20 o‘qli (standart), 30 o‘qli (kam uchraydi)\r" +
                            "\nOtish rejimi :\tYakka / To‘liq avtomat\r" +
                            "\nOlov tezligi :\t~500–600 o‘q/min\r" +
                            "\nBoshlang‘ich tezlik :\t~745–780 m/s (patron turiga qarab)\r" +
                            "\nO‘q energiyasi :\t~3000–3200 J\r" +
                            "\nOg‘irligi :\t~4.4–4.7 kg (bo‘sh)\r" +
                            "\nUmumiy uzunligi :\t1025 mm\r" +
                            "\nStvol uzunligi :\t450 mm\r" +
                            "\nIshlash prinsipi :\tRoller-delayed blowback (HK mashhurligi)\r" +
                            "\nSamarali masofa :\t400–600 m (ziyod optika bilan 800 m gacha)\r" +
                            "\nQo‘llanilishi :\tNATO, Yaqin Sharq, Osiyo, Afrika davlatlarida keng tarqalgan";
                        Console.WriteLine(HK_G3);
                        break;

                    case 7:
                        Console.Clear();
                        string SVD =
                            "--- SVD ---" +
                            "\n\nTo‘liq nomi :\tSnaiperskaya Vintovka Dragunova (SVD)\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqaruvchi :\tIzhmash (hozirgi Kalashnikov Concern)\r" +
                            "\nXizmatga qabul qilingan :\t1963\r" +
                            "\nKalibr :\t7.62×54 mmR\r" +
                            "\nMagazin sig‘imi :\t10 o‘qli ajraladigan magazin\r" +
                            "\nOtish rejimi :\tYakka (semi-auto)\r" +
                            "\nOlov tezligi :\t~30 otish/min (amaliy), ~100 otish/min (nazariy)\r" +
                            "\nIshlash prinsipi :\tGaz bilan qaytarma, aylanuvchi zatvor\r" +
                            "\nBoshlang‘ich tezlik :\t~830–840 m/s\r" +
                            "\nO‘q energiyasi :\t~3500+ J\r" +
                            "\nOg‘irligi :\t4.3 kg (optikasiz)\r" +
                            "\n4.7 kg (PSO-1 optik ko‘ri bilan)\t" +
                            "\r\nUmumiy uzunligi :\t1225 mm\r" +
                            "\nStvol uzunligi :\t620 mm\r" +
                            "\nOptikasi :\tPSO-1 (4× zoom), IR filtrli\r" +
                            "\nSamarali masofa :\t600–800 m (optika bilan), 1300 m (maksimal)\r" +
                            "\nRol :\tHarbiy yarimavtomat snayper miltig‘i (DMR)";
                        Console.WriteLine(SVD);
                        break;

                    case 8:
                        Console.Clear();
                        string M14 =
                            "--- M14 ---" +
                            "\n\nTo‘liq nomi :\tUnited States Rifle, 7.62 mm, M14\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqaruvchilar :\tSpringfield Armory, Winchester, Harrington & Richardson, TRW\r" +
                            "\nXizmatga qabul qilingan :\t1959\r" +
                            "\nKalibr :\t7.62×51 mm NATO\r" +
                            "\nMagazin sig‘imi :\t20 o‘qli ajraladigan magazin\r" +
                            "\nOtish rejimi :\tYakka va to‘liq avtomatik (keyinchalik ko‘pchiligi faqat yarimavtomat)\r" +
                            "\nOlov tezligi (nazariy) :\t~700–750 otish/min\r" +
                            "\nOlov tezligi (amaliy) :\t40–60 otish/min\r" +
                            "\nIshlash prinsipi :\tGaz bilan ishlovchi, aylanuvchi zatvor (M1 Garand asosida)\r" +
                            "\nBoshlang‘ich tezlik :\t~850 m/s\r" +
                            "\nO‘q energiyasi :\t~3500–3600 J\r" +
                            "\nOg‘irligi :\t4.1–5.2 kg (variantga qarab)\r" +
                            "\nUmumiy uzunligi :\t1120 mm\r" +
                            "\nStvol uzunligi :\t559 mm\r" +
                            "\nSamarali masofa :\t500–800 m\r" +
                            "\nRol :\tBattle rifle / DMR (Designated Marksman Rifle)";
                        Console.WriteLine(M14);
                        break;

                    case 9:
                        Console.Clear();
                        string FN_FAL =
                            "--- FN FAL ---" +
                            "\n\nTo‘liq nomi :\tFabrique Nationale Fusil Automatique Léger\r" +
                            "\nIshlab chiqarilgan davlat :\tBelgiya (FN Herstal)\r" +
                            "\nIshlab chiqarilgan yili :\t1953-yilda ishlab chiqarila boshlangan\r" +
                            "\nKalibr :\t7.62×51 mm NATO\r" +
                            "\nMagazin hajmi :\t20 ta o‘q (standart), ayrim variantlarda 30 ta\r" +
                            "\nOlov tezligi (RPM) :\t650–700 o‘q/min\r" +
                            "\nOg‘irligi :\t~4.3 kg (magazinsiz)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~840 m/s\r" +
                            "\nO‘q energiyasi :\t~3,500 J (7.62×51 mm NATO o‘qi bo‘yicha)";
                        Console.WriteLine(FN_FAL);
                        break;

                    case 10:
                        Console.Clear();
                        string SKS =
                            "--- SKS ---" +
                            "\n\nTo‘liq nomi :\tSKS — Samozaryadny Karabin Simonova obr. 1945 g.\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqarilgan yili :\t1945-yilda ishlab chiqilgan, 1949-yildan ommaviy ishlab chiqarilgan\r" +
                            "\nKalibr :\t7.62×39 mm\r" +
                            "\nMagazin hajmi :\t10 ta o‘q (ichki, doimiy magazin)\r" +
                            "\nOlov tezligi (RPM) :\t~ 35–40 o‘q/min (amaliy); texnik jihatdan ~ 40–45 o‘q/min\r" +
                            "\nOg‘irligi :\t~ 3.85–4.0 kg (bo‘sh)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 735 m/s\r" +
                            "\nO‘q energiyasi :\t~ 2,000 J";
                        Console.WriteLine(SKS);
                        break;

                    case 11:
                        Console.Clear();
                        string FG_42 =
                            "--- FG-42 ---" +
                            "\n\nTo‘liq nomi :\tFG-42 — Fallschirmjägergewehr 42\r" +
                            "\nIshlab chiqarilgan davlat :\tNatsist Germaniyasi (Wehrmacht / Luftwaffe)\r" +
                            "\nIshlab chiqarilgan yili :\t1942 (ishlab chiqilgan), 1943–1945 (ishlab chiqarilgan)\r" +
                            "\nKalibr :\t7.92×57 mm Mauser (8mm Mauser)\r" +
                            "\nMagazin hajmi :\t10 yoki 20 o‘q (ajraladigan magazin)\r" +
                            "\nOlov tezligi (RPM) :\t600–900 o‘q/min (modeliga qarab: Erta model — 900 rpm, Kech model — 750 rpm)\r" +
                            "\nOg‘irligi :\t4.2 – 4.95 kg (modelga qarab)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 760–785 m/s\r" +
                            "\nO‘q energiyasi :\t~ 3,500 – 3,700 J\r" +
                            "\nUzunligi :\t937 – 975 mm\r" +
                            "\nStvol uzunligi :\t500 mm";
                        Console.WriteLine(FG_42);
                        break;

                    case 12:
                        Console.Clear();
                        string M1_Carbine =
                            "--- M1 Carbine ---" +
                            "\n\nTo‘liq nomi :\tU.S. Carbine, Caliber .30, M1\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqarilgan yili :\t1941 (ishlab chiqilgan), 1942–1945 (asosiy ishlab chiqarish)\r" +
                            "\nKalibr :\t.30 Carbine (7.62×33 mm)\r" +
                            "\nMagazin hajmi :\t15 o‘q (standart), 30 o‘q (M2 magazini bilan)\r" +
                            "\nOlov tezligi (RPM) :\t~ 750–775 o‘q/min (M2 Carbine avtomatik versiyada)\r" +
                            "\nAmaliy otish tezligi :\t~ 40–50 o‘q/min (M1, yarimavtomat)\r" +
                            "\nOg‘irligi :\t~ 2.36 kg (bo‘sh)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 600 m/s\r" +
                            "\nO‘q energiyasi :\t~ 950 – 1,000 J\r" +
                            "\nUmumiy uzunligi :\t904 mm\r" +
                            "\nStvol uzunligi :\t457 mm";
                        Console.WriteLine(M1_Carbine);
                        break;

                    case 13:
                        Console.Clear();
                        string SVT_40 =
                            "--- SVT-40 ---" +
                            "\n\nTo‘liq nomi :\tSVT-40 — Samozaryadnaya Vintovka Tokareva obr. 1940 g.\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqarilgan yili :\t1938–1940 (ishlab chiqilgan), 1940–1945 (ishlab chiqarilgan)\r" +
                            "\nKalibr :\t7.62×54 mmR\r" +
                            "\nMagazin hajmi :\t10 o‘q (ajraladigan magazin)\r" +
                            "\nOlov tezligi (RPM) :\tTexnik: ~ 600 o‘q/min (yarimavtomat, shunchaki mexanik limit)\r" +
                            "\nAmaliy otish tezligi :\t25–30 o‘q/min\r" +
                            "\nOg‘irligi :\t~ 3.85 – 4.3 kg (model va komplektga qarab)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 830 m/s\r" +
                            "\nO‘q energiyasi :\t~ 3,600 – 3,800 J\r" +
                            "\nUmumiy uzunligi :\t1,226 mm\r" +
                            "\nStvol uzunligi :\t625 mm";
                        Console.WriteLine(SVT_40);
                        break;

                    case 14:
                        string AVS_36 =
                            "--- AVS-36 ---" +
                            "\n\nTo‘liq nomi :\tAVS-36 — Avtomaticheskaya Vintovka Simonova obr. 1936 g.\r" +
                            "\nIshlab chiqarilgan davlat :\tSSSR\r" +
                            "\nIshlab chiqarilgan yili :\t1936 (qabul qilingan), 1936–1940 (ishlab chiqarilgan)\r" +
                            "\nKalibr :\t7.62×54 mmR\r" +
                            "\nMagazin hajmi :\t15 o‘q (ajraladigan magazin)\r" +
                            "\nOlov tezligi (RPM) :\t~ 800–900 o‘q/min (to‘liq avtomatda)\r" +
                            "\nAmaliy otish tezligi :\t40–50 o‘q/min\r" +
                            "\nOg‘irligi :\t~ 4.3 kg\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 840 m/s\r" +
                            "\nO‘q energiyasi :\t~ 3,500 – 3,900 J\r" +
                            "\nUmumiy uzunligi :\t1,260 mm\r" +
                            "\nStvol uzunligi :\t600 mm";
                        Console.WriteLine(AVS_36);
                        break;

                    case 15:
                        Console.Clear();
                        string Swiss_K31 =
                            "--- Swiss K31 ---" +
                            "\n\nTo‘liq nomi :\tKarabiner Modell 1931 (Schmidt–Rubin K31)\r" +
                            "\nIshlab chiqarilgan davlat :\tShveysariya\r" +
                            "\nIshlab chiqarilgan yili :\t1931–1958\r" +
                            "\nKalibr :\t7.5×55 mm Swiss (GP11)\r" +
                            "\nMagazin hajmi :\t6 o‘q (ajraladigan magazin)\r" +
                            "\nOlov tezligi (RPM) :\tBoltli miltiq — avtomatik emas; amaliy ~ 15 o‘q/min\r" +
                            "\nOg‘irligi :\t~ 4.0 kg\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 780–790 m/s\r" +
                            "\nO‘q energiyasi :\t~ 3,500 – 3,700 J\r" +
                            "\nUmumiy uzunligi :\t1,100 mm\r" +
                            "\nStvol uzunligi :\t652 mm\r" +
                            "\nMexanizm turi :\tStraight-pull bolt-action (to‘g‘ri tortma)";
                        Console.WriteLine(Swiss_K31);
                        break;

                    case 16:
                        Console.Clear();
                        string M1_Garand =
                            "--- M1 Garand ---" +
                            "\n\nTo‘liq nomi :\tU.S. Rifle, Caliber .30, M1 (Garand)\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqarilgan yili :\t1936 (qabul qilingan), 1936–1957 (ishlab chiqarilgan)\r" +
                            "\nKalibr :\t.30-06 Springfield (7.62×63 mm)\r" +
                            "\nMagazin hajmi :\t8 o‘q (en-bloc clip)\r" +
                            "\nOlov tezligi (RPM) :\tTexnik ~ 300–400 o‘q/min (yarimavtomat, mexanik limit)\r" +
                            "\nAmaliy otish tezligi :\t40–50 o‘q/min\r" +
                            "\nOg‘irligi :\t4.3 – 4.5 kg\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~ 853 m/s\r" +
                            "\nO‘q energiyasi :\t~ 3,300 – 3,600 J\r" +
                            "\nUmumiy uzunligi :\t1,100 mm\r" +
                            "\nStvol uzunligi :\t610 mm\r" +
                            "\nMexanizm turi :\tYarimavtomat, gaz tizimli";
                        Console.WriteLine(M1_Garand);
                        break;

                    case 17:
                        Console.Clear();
                        string Arisaka_Tyupe38 =
                            "--- Arisaka Tyupe38 ---" +
                            "\n\nTo‘liq nomi :\tType 38 Rifle (Arisaka Shiki 38)\r" +
                            "\nIshlab chiqarilgan davlat :\tYaponiya\r" +
                            "\nIshlab chiqarilgan yili :\t1905–1945\r" +
                            "\nKalibr :\t6.5×50 mm Arisaka\r" +
                            "\nMagazin hajmi :\t5 o‘q (internal, stripper clip bilan to‘ldiriladi)\r" +
                            "\nOlov tezligi (RPM) :\tBolt-action — amaliy ~15 o‘q/min\r" +
                            "\nOg‘irligi :\t~3.95–4.0 kg\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~765 m/s\r" +
                            "\nO‘q energiyasi :\t~2,200–2,400 J\r" +
                            "\nUmumiy uzunligi :\t1,270 mm\r" +
                            "\nStvol uzunligi :\t797 mm\r" +
                            "\nMexanizm turi :\tBolt-action (Arisaka bolt)";
                        Console.WriteLine(Arisaka_Tyupe38);
                        break;

                    case 18:
                        Console.Clear();
                        string Lee_Enfield_rifle =
                            "--- Lee-Enfield rifle ---" +
                            "\n\nTo‘liq nomi :\tShort Magazine Lee–Enfield Rifle Mk III\r" +
                            "\nIshlab chiqarilgan davlat :\tBuyuk Britaniya\r" +
                            "\nIshlab chiqarilgan yili :\t1907 (Mk III), umumiy ishlab chiqarish 1895–1950 yillar\r" +
                            "\nKalibr :\t.303 British (7.7×56 mmR)\r" +
                            "\nMagazin hajmi :\t10 o‘q (ajraladigan magazin, ko‘pincha stripper clip bilan to‘ldiriladi)\r" +
                            "\nOlov tezligi (RPM) :\tBolt-action — juda yuqori tezlik: amaliy 20–30 o‘q/min\r" +
                            "\nOg‘irligi :\t~3.9–4.1 kg\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t~744 m/s\r" +
                            "\nO‘q energiyasi :\t~3,200 J\r" +
                            "\nUmumiy uzunligi :\t1,130 mm\r" +
                            "\nStvol uzunligi :\t640 mm\r" +
                            "\nMexanizm turi :\tBolt-action (rear‑locking, juda tez bolt mexanizmi)";
                        Console.WriteLine(Lee_Enfield_rifle);
                        break;

                    case 19:
                        Console.Clear();
                        string Springfield_Mauser =
                            "--- Springfield Mauser ---" +
                            "\n\nTo‘liq nomi :\tSpringfield Armory M1903 (asosan “Mauser-type”)\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh (asl dizayn Mauserdan olingan)\r" +
                            "\nIshlab chiqarilgan yili :\t1903\r" +
                            "\nKalibr :\t.30-06 Springfield (7.62×63 mm)\r" +
                            "\nMagazин hajmi :\t5 o‘qchi, ichki magazin\r" +
                            "\nO‘q tezligi :\t853 m/s (o‘rtacha)\r" +
                            "\nOg‘irligi :\t4.0 kg (bo‘sh)\r" +
                            "\nO‘qning boshlang‘ich tezligi :\t823 m/s (o‘rtacha)\r" +
                            "\nO‘q energiyasi :\t~3600 J";
                        Console.WriteLine(Springfield_Mauser);
                        break;

                    case 20:
                        Console.Clear();
                        string Mauser_kar98k =
                            "--- Mauser kar98k ---" +
                            "\n\nTo‘liq nomi :\tMauser Karabiner 98 Kurz\r" +
                            "\nIshlab chiqarilgan davlat :\tGermaniya (Nazi Germany)\r" +
                            "\nIshlab chiqarilgan yillari :\t1935–1945\r" +
                            "\nKalibr :\t7.92×57mm Mauser (8mm Mauser)\r" +
                            "\nMagazin hajmi :\t5 o‘q (ichki magazin)\r" +
                            "\nOtish tezligi :\t~15 ta o‘q/min (qo‘l bilan qayta tortish tufayli)\r" +
                            "\nOg‘irligi :\t3.7 – 4.1 kg (modeliga qarab)\r" +
                            "\nBo‘sh o‘qning boshlang‘ich tezligi :\t760 – 820 m/s\r" +
                            "\nO‘q energiyasi :\t~3500 – 3600 Joule\r" +
                            "\nUmumiy uzunligi :\t1,110 mm\r" +
                            "\nStvol uzunligi :\t600 mm\r" +
                            "\nMexanizm :\tBolt-action (qo‘l bilan bolt qaytarish)\r" +
                            "\nIshlab chiqarilgan soni :\t~14.6 million dona";
                        Console.WriteLine(Mauser_kar98k);
                        break;

                    case 21:
                        Console.Clear();
                        string Marlin_M1894 =
                            "--- Marlin M1894 ---" +
                            "\n\nTo‘liq nomi :\tMarlin Model 1894 Lever-Action Rifle\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqarilgan yili :\t1894 – hozirgacha (turli variantlarda)\r" +
                            "\nKalibrlar :\t.44 Magnum / .44 Special, .357 Magnum / .38 Special, .45 Colt, .218 Bee, .32-20 va boshqalar\r" +
                            "\nMagazin hajmi :\t9–10 o‘q (kalibr va stvol uzunligiga qarab)\r" +
                            "\nOlov tezligi :\t~20–30 ta o‘q/min (lever-action)\r" +
                            "\nOg‘irligi :\t2.8 – 3.3 kg\r" +
                            "\nBoshlang‘ich tezlik :\t400 – 550 m/s (kalibrga qarab farq qiladi)\r" +
                            "\nO‘q energiyasi :\t700 – 1500 Joule (kalibrga qarab)\r" +
                            "\nMexanizm :\tLever-action (qo‘l bilan pastga tortiladigan tutqich)\r" +
                            "\nMateriali :\tPo‘lat quti, yog‘och o‘qdon\r" +
                            "\nMaxsus jihatlari :\tJuda tez qayta zaryadlanishi, cowboy-action va ovda mashhur";
                        Console.WriteLine(Marlin_M1894);
                        break;

                    case 22:
                        Console.Clear();
                        string Mosin =
                            "--- Mosin ---" +
                            "\n\nTo‘liq nomi :\t3-line Rifle M1891 (Mosin–Nagant)\r" +
                            "\nIshlab chiqarilgan davlat :\tRossiya Imperiyasi → SSSR\r" +
                            "\nIshlab chiqarilgan yili :\t1891 – 1960-yillar (turli variantlar)\r" +
                            "\nKalibr :\t7.62×54mmR\r" +
                            "\nMagazin hajmi :\t5 o‘q (ichki magazin)\r" +
                            "\nOlov tezligi :\t~10–15 o‘q/min (bolt-action)\r" +
                            "\nOg‘irligi :\t4.0 – 4.5 kg (modeliga qarab)\r" +
                            "\nBoshlang‘ich tezlik :\t865 m/s (o‘rtacha)\r" +
                            "\nO‘q energiyasi :\t~3600 – 4000 Joule\r" +
                            "\nMexanizm :\tBolt-action\r" +
                            "\nStvol uzunligi :\t730 mm (M91/30 varianti)\r" +
                            "\nUmumiy uzunligi :\t1230 mm\r" +
                            "\nAniqligi :\t~500–800 metr samarali\r" +
                            "\nIshlab chiqarilgan soni :\t~37 million+ dona";
                        Console.WriteLine(Mosin);
                        break;

                    case 23:
                        Console.Clear();
                        string Carcano =
                            "--- Carcano ---" +
                            "\n\nTo‘liq nomi :\tFucile Modello 1891 (Carcano M91)\r" +
                            "\nIshlab chiqarilgan davlat :\tItaliya\r" +
                            "\nIshlab chiqarilgan yili :\t1891 – 1945\r" +
                            "\nKalibr :\t6.5×52mm Carcano (ba'zi modellar 7.35×51mm Carcano)\r" +
                            "\nMagazin hajmi ;\t6 o‘q (en-bloc clip)\r" +
                            "\nOlov tezligi :\t~10–15 o‘q/min (bolt-action)\r" +
                            "\nOg‘irligi :\t3.4 – 4.1 kg (modelga qarab)\r" +
                            "\nBoshlang‘ich tezlik :\t700 – 730 m/s\r" +
                            "\nO‘q energiyasi :\t~1800 – 2000 Joule (6.5mm varianti)\r" +
                            "\nMexanizm :\tBolt-action\r" +
                            "\nStvol uzunligi :\t780 mm (standart M91)\r" +
                            "\nUmumiy uzunlik :\t1,280 mm\r" +
                            "\nMaxsus jihati :\tEn‑bloc klip bilan zaryadlanadi (Mosin va Kar98k dan farqli o‘laroq)";
                        Console.WriteLine(Carcano);
                        break;

                    case 24:
                        Console.Clear();
                        string Krag_Jorgensen =
                            "--- Krag - Jorgensen ---" +
                            "\n\nTo‘liq nomi :\tKrag–Jørgensen Bolt-Action Rifle\r" +
                            "\nIshlab chiqarilgan davlat :\tNorvegiya va AQSh (lisenzya ostida)\r" +
                            "\nIshlab chiqarilgan yillari :\t1894–1920 (Norvegiya), 1892–1903 (AQSh)\r" +
                            "\nAsosiy kalibrlar :\t6.5×55mm Krag (Norvegiya), .30-40 Krag (AQSh)\r" +
                            "\nMagazin hajmi :\t5 o‘q (yon tomondan ochiladigan noyob magazin)\r" +
                            "\nMexanizm :\tBolt-action\r" +
                            "\nOlov tezligi :\t~10–12 o‘q/min\r" +
                            "\nOg‘irligi :\t4.0 – 4.3 kg\r" +
                            "\nBoshlang‘ich tezlik :\t700–820 m/s (kalibrga qarab)\r" +
                            "\nO‘q energiyasi :\t2200 – 3100 Joule\r" +
                            "\nStvol uzunligi :\t760 mm (modelga qarab)\r" +
                            "\nUmumiy uzunlik :\t1,250 mm atrofida\r" +
                            "\nMaxsus jihatlari :\tO‘ziga xos yon-magazin (side-loading) bilan eng oson qayta zaryadlanadigan bolt-action miltiqlardan biri";
                        Console.WriteLine(Krag_Jorgensen);
                        break;

                    case 25:
                        Console.Clear();
                        string Lebel_1886 =
                            "--- Lebel 1886 ---" +
                            "\n\nTo‘liq nomi :\tFusil Modèle 1886 M93 Lebel\r" +
                            "\nIshlab chiqarilgan davlat :\tFransiya\r" +
                            "\nIshlab chiqarilgan yili :\t1886–1920-yillar\r" +
                            "\nKalibr :\t8×50mmR Lebel\r" +
                            "\nMagazin hajmi :\t8 o‘q (trubkali magazin + 1 patron stvolda = jami 9)\r" +
                            "\nMexanizm :\tBolt-action\r" +
                            "\nOlov tezligi :\t~10–12 o‘q/min\r" +
                            "\nOg‘irligi :\t4.2 kg\r" +
                            "\nBoshlang‘ich tezlik :\t700–740 m/s\r" +
                            "\nO‘q energiyasi :\t~2600–2700 Joule\r" +
                            "\nStvol uzunligi :\t800 mm\r" +
                            "\nUmumiy uzunligi :\t1300 mm\r" +
                            "\nMaxsus jihati :\tDunyo tarixidagi birinchi smokeless powder (be tutun porox) ishlatgan miltiq";
                        Console.WriteLine(Lebel_1886);
                        break;

                    case 26:
                        Console.Clear();
                        string Winchester_M1873 =
                            "--- Winchester M1873 ---" +
                            "\n\nTo‘liq nomi :\tWinchester Model 1873 Lever-Action Rifle\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqarilgan yillari :\t1873–1919\r" +
                            "\nKalibrlar :\t.44-40 Winchester (asosiy), .38-40, .32-20\r" +
                            "\nMagazin hajmi :\t12–15 o‘q (stvol osti trubkali magazin, uzunlikka qarab)\r" +
                            "\nMexanizm :\tLever-action\r" +
                            "\nOlov tezligi :\t~20–30 o‘q/min\r" +
                            "\nOg‘irligi :\t3.6 – 4.0 kg\r" +
                            "\nBoshlang‘ich tezlik :\t360–400 m/s (kalibrga qarab)\r" +
                            "\nO‘q energiyasi :\t~600–800 Joule\r" +
                            "\nStvol uzunligi :\t19\"–24\" (483–610 mm)\r" +
                            "\nUmumiy uzunlik :\t1000–1150 mm\r" +
                            "\nMaxsus jihatlari :\t“The Gun that Won the West” — G‘arb tarixida eng mashhur qurollardan biri";
                        Console.WriteLine(Winchester_M1873);
                        break;

                    case 27:
                        Console.Clear();
                        string Spencer =
                            "--- Spencer ---" +
                            "\n\nTo‘liq nomi :\tSpencer Repeating Rifle / Spencer Carbine\r" +
                            "\nIshlab chiqarilgan davlat :\tAQSh\r" +
                            "\nIshlab chiqarilgan yillari :\t1860–1869\r" +
                            "\nKalibr :\t.56-56 Spencer (asl), keyinchalik .56-52, .56-50\r" +
                            "\nMagazin hajmi :\t7 o‘q (stvol ortidagi quvur magazin)\r" +
                            "\nMexanizm :\tLever-action + falling breechblock\r" +
                            "\nOlov tezligi :\t14–20 o‘q/min\r" +
                            "\nOg‘irligi :\t4.0–5.0 kg (rifle), 3.2–3.6 kg (carbine)\r" +
                            "\nBoshlang‘ich tezlik :\t~370–400 m/s\r" +
                            "\nO‘q energiyasi :\t~700–900 Joule\r" +
                            "\nUmumiy uzunlik :\t1220 mm (rifle), ~1000 mm (carbine)\r" +
                            "\nMaxsus jihati :\tDunyodagi birinchi muvaffaqiyatli magazinli qayta zaryadlanadigan harbiy miltiqlardan biri";
                        Console.WriteLine(Spencer);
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

    public static class Sochma_Miltiqlar
    {
        public static void ShowInfo()
        {
            while (true)
            {
                Console.Clear();
                string sochma_oq =
                    "--- Sochma Miltiqlar ---" +
                    "\n\n1. Benellim4" +
                    "\n2. Saiga-12K" +
                    "\n3. MC 255" +
                    "\n4. USAS-12" +
                    "\n5. SPAS-12" +
                    "\n6. IZh-27" +
                    "\n7. Boomstick" +
                    "\n8. Mossberg 500" +
                    "\n9. Remington 870" +
                    "\n10. Winchester M1912" +
                    "\n11. Winchester M1887";
                Console.WriteLine(sochma_oq);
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
                        string Benellim4 =
                            "--- Benellim4 ---" +
                            "\n\nTo‘liq nomi :\tBenelli M4 Super 90 / M1014 Joint Service Combat Shotgun\r" +
                            "\nIshlab chiqarilgan davlat :\tItaliya\r" +
                            "\nIshlab chiqarilgan yili :\t1998 – hozirgacha\r" +
                            "\nKalibr :\t12 Gauge (12×70mm yoki 12×76mm Magnum)\r" +
                            "\nMagazin hajmi :\t5+1, 6+1 yoki 7+1 (modelga va quvur uzunligiga qarab)\r" +
                            "\nMexanizm :\tGas-operated (Auto-Regulating Gas-Operated – ARGO)\r" +
                            "\nOlov tezligi :\t~100 o‘q/min (yarim avtomat, real tezlik 40–60 o‘q/min)\r" +
                            "\nOg‘irligi :\t3.8 – 4.0 kg\r" +
                            "\nBoshlang‘ich tezlik :\t360–450 m/s (patron turiga qarab)\r" +
                            "\nO‘q energiyasi :\t2500 – 3500 Joule (slugs bilan)\r" +
                            "\nStvol uzunligi :\t470 mm (18.5\")\r" +
                            "\nUmumiy uzunligi :\t1010 – 1030 mm\r" +
                            "\nMaxsus jihatlari :\tARGO gaz tizimi, juda ishonchli, AQSh dengiz piyodalari standart quroli (M1014)";
                        Console.WriteLine(Benellim4);
                        break;

                    case 2:
                        Console.Clear();
                        string Saiga_12K =
                            "--- Saiga-12K ---" +
                            "\n\nTo‘liq nomi :\tSaiga‑12K (Сайга‑12К)\r" +
                            "\nIshlab chiqarilgan davlat :\tRossiya (Izhmash / Kalashnikov Concern)\r" +
                            "\nIshlab chiqarilgan yili :\t1998 – hozirgacha\r" +
                            "\nKalibr :\t12 Gauge (12×70 yoki 12×76 Magnum)\r" +
                            "\nMagazin hajmi :\t5, 7, 8, 10 o‘q (ba’zan 20 o‘qli baraban magazinlar ham bor)\r" +
                            "\nMexanizm :\tGas‑operated, rotating bolt (AK‑47 asosida)\r" +
                            "\nOlov tezligi :\t~40–60 o‘q/min (yarim avtomat)\r" +
                            "\nOg‘irligi :\t3.4 – 3.7 kg\r" +
                            "\nBoshlang‘ich tezlik :\t350–450 m/s (patron turiga qarab)\r" +
                            "\nO‘q energiyasi :\t2500–3500 Joule (slugs bilan)\r" +
                            "\nStvol uzunligi :\t430 mm (K – qisqa model)\r" +
                            "\nUmumiy uzunlik :\t910 mm (buklangan qo‘stock bilan ~670 mm)\r" +
                            "\nMaxsus jihatlari :\tAK mexanizmi tufayli juda ishonchli, qisqa stvolli taktik versiya";
                        Console.WriteLine(Saiga_12K);
                        break;

                    case 3:
                        Console.Clear();
                        string MC_255 =
                            "--- MC 255 ---" +
                            "\n\nTo‘liq nomi :\tMC‑255 (МЦ‑255)\r" +
                            "\nDavlat :\tRossiya\r" +
                            "\nIshlab chiqaruvchi :\tTsKIB SOO (Tula)\r" +
                            "\nIshlab chiqarilgan yili :\t1990‑yillar o‘rtalari\r" +
                            "\nQurol turi :\tPump‑action (pompovik)\r" +
                            "\nMagazin turi :\tRevolver baraban\r" +
                            "\nMagazin sig‘imi :\t5 ta patron\r" +
                            "\nKalibrlari :\t12, 20, 28, 32, .410\r" +
                            "\nBarrel uzunligi :\t510 mm yoki 610 mm\r" +
                            "\nOlov tezligi (texnik) :\t~25–35 o‘q/min\r" +
                            "\nOg‘irligi :\t2.9 – 3.2 kg\r" +
                            "\nMateriali :\tPo‘lat + yog‘och (ko‘pincha)\r" +
                            "\nQo‘llanishi :\tOv, sport, o‘zini himoya";
                        Console.WriteLine(MC_255);
                        break;

                    case 4:
                        Console.Clear();
                        string USAS_12 =
                            "--- USAS-12 ---" +
                            "\n\nTo‘liq nomi :\tUSAS‑12 (Universal Sporting Automatic Shotgun 12‑gauge)\r" +
                            "\nDavlat :\tJanubiy Koreya\r" +
                            "\nIshlab chiqaruvchi :\tDaewoo Precision Industries (keyinchalik RAMO Defense, AQSH)\r" +
                            "\nIshlab chiqarilgan yillar :\t1989 – 1994\r" +
                            "\nQurol turi :\tAvtomatik & yarim avtomatik to‘pponchali miltiq\r" +
                            "\nKalibri :\t12×70 mm (12 gauge)\r" +
                            "\nMagazin turi :\t10 o‘qli quti magazin yoki 20 o‘qli baraban magazin\r" +
                            "\nOlov tezligi :\t~360 o‘q/min\r" +
                            "\nBoshlang‘ich tezlik :\t~380 m/s\r" +
                            "\nOg‘irligi (bo‘sh) :\t5.9 kg\r" +
                            "\nUzunligi :\t960 mm\r" +
                            "\nBarrel uzunligi :\t460 mm\r" +
                            "\nMateriali :\tPo‘lat + polimer\r" +
                            "\nAfzalligi :\tYuqori o‘t ochish sur’ati, katta magazin, ishonchlilik\r" +
                            "\nKamchiligi :\tOg‘ir, AQSHda “noqonuniy avtomatik to‘pponcha” sifatida cheklangan";
                        Console.WriteLine(USAS_12);
                        break;

                    case 5:
                        Console.Clear();
                        string SPAS_12 =
                            "--- SPAS-12 ---" +
                            "\n\nDavlat :\tItaliya\r" +
                            "\nIshlab chiqaruvchi :\tLuigi Franchi S.p.A\r" +
                            "\nIshlab chiqarilgan yillar :\t1979 – 2000\r" +
                            "\nQurol turi :\tGibrid: Pompalash + Yarim avtomatik rejim\r" +
                            "\nKalibri :\t12 gauge (12×70 mm)\r" +
                            "\nMagazin turi :\tTrubali magazin\r" +
                            "\nMagazin sig‘imi :\t6+1, 7+1 yoki 8+1 (modelga qarab)\r" +
                            "\nOlov tezligi :\tYarim avtomatik rejimda tez (aniq rasmiy ko‘rsatkich berilmagan)\r" +
                            "\nBoshlang‘ich tezlik :\t~ 380 m/s\r" +
                            "\nOg‘irligi :\t4.4 – 4.8 kg\r" +
                            "\nUzunligi :\t1040 mm (qo‘llanuvchi stokga qarab)\r" +
                            "\nBarrel uzunligi :\t546 mm\r" +
                            "\nMateriallari :\tPo‘lat, polimer, alyuminiy\r" +
                            "\nAfzalligi :\tIkki rejimli otish, ishonchli, harbiy/politsiya uchun mos\r" +
                            "\nKamchiligi :\tOg‘ir, ichki mexanizm murakkab, otish tezda qiziydi";
                        Console.WriteLine(SPAS_12);
                        break;

                    case 6:
                        Console.Clear();
                        string IZh_27 =
                            "--- IZh-27 ---" +
                            "\n\nTo‘liq nomi :\tIZh‑27 (ИЖ‑27)\r" +
                            "\nYangi nomi :\tMP‑27 (hozirgi eksport nomi)\r" +
                            "\nDavlat :\tRossiya (SSSR davrida ishlab chiqarilgan)\r" +
                            "\nIshlab chiqaruvchi :\tIzhevsk Mechanical Plant (IzhMash)\r" +
                            "\nIshlab chiqarilgan yillar :\t1970 — hozirgacha (modern variantlari)\r" +
                            "\nQurol turi :\tVertikal ikki barrel (over‑under) ov miltig‘i\r" +
                            "\nKalibrlar :\t12, 16, 20, 28, 32 kalibrlar\r" +
                            "\nPatron uzunligi :\t70 mm yoki 76 mm (Magnum)\r" +
                            "\nBarrel uzunligi :\t675 – 750 mm (variantga qarab)\r" +
                            "\nMagazin sig‘imi :\tMagazin yo‘q — 2 ta barrel\r" +
                            "\nOlov tezligi :\tFaqat birma‑bir otish (manual)\r" +
                            "\nOg‘irligi :\t3.2 – 3.6 kg\r" +
                            "\nBoshlang‘ich tezlik :\t380 – 420 m/s (patron turiga qarab)\r" +
                            "\nO‘q energiyasi :\t~ 2500 – 3000 J\r" +
                            "\nMexanizmi :\tQo‘lda qayta yuklanadigan, bikaliber, ikki tetikli yoki bitta selektorli\r" +
                            "\nO‘ziga xosliklari :\tJuda ishonchli, arzon, Rossiya va MDH bozoridagi eng mashhur ov miltig‘i";
                        Console.WriteLine(IZh_27);
                        break;

                    case 7:
                        Console.Clear();
                        string Boomstick =
                            "--- Boomstick ---" +
                            "\n\nTo‘liq nomi :\tStoeger Coach Gun\r" +
                            "\nDavlat :\tBraziliya / Turkiya\r" +
                            "\nQurol turi :\tDouble‑barrel shotgun (2 barrel)\r" +
                            "\nKalibr :\t12 gauge\r" +
                            "\nBarrel uzunligi :\t510 mm\r" +
                            "\nUzunligi :\t950 mm\r" +
                            "\nOg‘irligi :\t~3 kg\r" +
                            "\nPatron sig‘imi :\t2 dona (barrelga 1 tadan)\r" +
                            "\nMexanizmi :\tBreak‑action\r" +
                            "\nBoshlang‘ich tezlik :\t360–410 m/s\r" +
                            "\nO‘q energiyasi :\t2500–3000 J\r" +
                            "\nOlov tezligi :\tFaqat qo‘lda qayta yuklanadi\r" +
                            "\nIshlatilishi :\tO‘yinlar, filmlar (“Evil Dead”), sport va ov";
                        Console.WriteLine(Boomstick);
                        break;

                    case 8:
                        Console.Clear();
                        string Mossberg_500 =
                            "--- Mossberg 500 ---" +
                            "\n\nTo‘liq nomi :\tMossberg 500 Pump-Action Shotgun\r" +
                            "\nDavlat :\tAQSh\r" +
                            "\nIshlab chiqaruvchi :\tO.F. Mossberg & Sons\r" +
                            "\nIshlab chiqarilgan yili :\t1960–hozirgacha\r" +
                            "\nQurol turi :\tPompalı shotgun\r" +
                            "\nKalibr :\t12 gauge, 20 gauge, .410 bore\r" +
                            "\nBarrel uzunligi :\t350 mm – 760 mm (modellarga qarab)\r" +
                            "\nUmumiy uzunlik :\t1020–1250 mm\r" +
                            "\nMagazin sig‘imi :\t5+1, 6+1, 7+1 (modellarga qarab)\r" +
                            "\nOlov tezligi :\tQo‘lda (pump-action), ~40–60 rpm\r" +
                            "\nOg‘irligi :\t3.0 – 3.4 kg\r" +
                            "\nBoshlang‘ich tezlik :\t360–450 m/s (patron turiga qarab)\r" +
                            "\nO‘q energiyasi :\t2500–3500 J\r" +
                            "\nMaterial :\tAlyuminiy receiver, po‘lat barrel\r" +
                            "\nMaxsus funksiyalar :\tJuda ishonchli, politsiya va armiyada keng qo‘llanadi";
                        Console.WriteLine(Mossberg_500);
                        break;

                    case 9:
                        Console.Clear();
                        string Remington_870 =
                            "--- Remington 870 ---" +
                            "\n\nTo‘liq nomi :\tRemington Model 870\r" +
                            "\nDavlat :\tAQSh\r" +
                            "\nIshlab chiqaruvchi :\tRemington Arms\r" +
                            "\nIshlab chiqarilgan yili :\t1950 – hozirgacha\r" +
                            "\nQurol turi :\tPump‑action shotgun\r" +
                            "\nKalibr :\t12 gauge, 16 gauge, 20 gauge, 28 gauge, .410 bore\r" +
                            "\nBarrel uzunligi :\t457–760 mm (modellarga qarab)\r" +
                            "\nUmumiy uzunlik :\t946–1270 mm\r" +
                            "\nMagazin sig‘imi :\t4+1, 6+1, 7+1 (ba’zi taktik modellar 8+1)\r" +
                            "\nOlov tezligi :\t40–60 rpm (qo‘lda, pump-action)\r" +
                            "\nOg‘irligi :\t3.4 – 3.9 kg\r" +
                            "\nBoshlang‘ich tezlik :\t360–450 m/s (patron turiga qarab)\r" +
                            "\nO‘q energiyasi :\t2500–3500 J\r" +
                            "\nMaterial :\tPo‘lat receiver, po‘lat barrel\r" +
                            "\nMaxsus xususiyatlari :\tJuda ishonchli, politsiya + harbiy + ov uchun eng mashhur pompalı qurol";
                        Console.WriteLine(Remington_870);
                        break;

                    case 10:
                        Console.Clear();
                        string Winchester_M1912 =
                            "--- Winchester M1912 ---" +
                            "\n\nTo‘liq nomi :\tWinchester Model 1912 (Winchester M12)\r" +
                            "\nDavlat :\tAQSh\r" +
                            "\nIshlab chiqaruvchi :\tWinchester Repeating Arms Company\r" +
                            "\nIshlab chiqarilgan yillar :\t1912–1964 (rivojlangan davri), keyin cheklangan qayta chiqarishlar\r" +
                            "\nQurol turi :\tPump‑action (pompalı) shotgun\r" +
                            "\nKalibr :\t12 gauge, 16 gauge, 20 gauge, 28 gauge\r" +
                            "\nBarrel uzunligi :\t508 mm – 762 mm (modellarga qarab)\r" +
                            "\nUmumiy uzunlik :\t~1050–1250 mm\r" +
                            "\nMagazin sig‘imi :\t5+1 (standart), ba’zi harbiy variantlarda 6+1\r" +
                            "\nOlov tezligi :\t~40–60 rpm (qo‘lda)\r" +
                            "\nOg‘irligi :\t3.0 – 3.6 kg\r" +
                            "\nBoshlang‘ich tezlik :\t~360–430 m/s (patron turiga qarab)\r" +
                            "\nO‘q energiyasi :\t~2500–3500 J\r" +
                            "\nMexanizmi :\tHammerless pump‑action (tashqi kuraksiz)\r" +
                            "\nMaterial :\tPo‘lat receiver va barrel, yog‘och qoplamalar\r" +
                            "\nHarbiydan foydalanilganmi? :\tHa — WW1, WW2, Koreya urushi (trench gun varianti)\r" +
                            "\nO‘ziga xos xususiyati :\tJuda silliq mexanizmi, yuqori ishonchlilik, “Trench Gun” versiyasi mashhur";
                        Console.WriteLine(Winchester_M1912);
                        break;

                    case 11:
                        Console.Clear();
                        string Winchester_M1887 =
                            "--- Winchester M1887 ---" +
                            "\n\nTo‘liq nomi :\tWinchester Model 1887 Lever‑Action Shotgun\r" +
                            "\nDavlat :\tAQSh\r" +
                            "\nIshlab chiqaruvchi :\tWinchester Repeating Arms Company\r" +
                            "\nIshlab chiqarilgan yillar :\t1887–1901 (keyinchalik M1901 yangilangan versiyasi)\r" +
                            "\nQurol turi :\tLever‑action shotgun (qo‘l tirgakli)\r" +
                            "\nKalibr :\t12 gauge (M1887), 10 gauge (yanada kuchli M1901 versiyasi)\r" +
                            "\nBarrel uzunligi :\t508–762 mm (modellarga qarab)\r" +
                            "\nUmumiy uzunlik :\t970–1250 mm\r" +
                            "\nMagazin sig‘imi :\t5+1 yoki 6+1 (trubali magazin)\r" +
                            "\nOlov tezligi :\t~30–40 rpm (lever-action)\r" +
                            "\nOg‘irligi :\t3.4 – 4.1 kg\r" +
                            "\nBoshlang‘ich tezlik :\t360–420 m/s (patron turiga qarab)\r" +
                            "\nO‘q energiyasi :\t2500–3500 J\r" +
                            "\nMaterial :\tPo‘lat receiver, yog‘och qoplamalar\r" +
                            "\nMexanizmi :\tLever‑action, trubali magazin\r" +
                            "\nMashhurligi :\tTerminator 2 filmida mashhur bo‘lgan (Sarah Connor & T‑800)\r" +
                            "\nO‘ziga xos xususiyati :\tBirinchi muvaffaqiyatli lever‑action shotgun, tarixiy model";
                        Console.WriteLine(Winchester_M1887);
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
