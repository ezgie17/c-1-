using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace banuhocayazdedi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region derstekiler
            /*  Console.ForegroundColor = ConsoleColor.Cyan;
              Console.WriteLine("=== CONSOLE HESAP MAKİNESİ ===");
              Console.ResetColor();

              Console.Write("ilk sayiyi girin");
              double sayi1=double.Parse(Console.ReadLine());

              Console.Write("ikinci sayiyi girin");
              double sayi2=double.Parse(Console.ReadLine());

              Console.Write("işlem seçiniz(+,-,*,/)");
              char islem = Console.ReadKey().KeyChar;
              Console.WriteLine();

              double sonuc = 0;
              switch (islem)
              {
                  case '+': sonuc = sayi1 + sayi2; break;
                  case '-': sonuc= sayi1 - sayi2; break;
                  case '*': sonuc = sayi1 * sayi2; break;
                  case '/':sonuc = sayi1 / sayi2; break; 
              }

              Console.ForegroundColor= ConsoleColor.Green;
              Console.WriteLine($"sonuç:{sayi1}{islem}{sayi2}={sonuc}");
              Console.ResetColor();   */
            #endregion
            #region degiskenler
            //degiskenler
            string customername;
            string customersurname;
            string customeremail;
            string customerphone;
            string distinct;
            string city;


            customername = "ezgi";
            customersurname = "e";
            customeremail = "ezgi7@gm.com";
            customerphone = "+905555555555";
            distinct = "beyoğlu";
            city = "istanbul";
            Console.WriteLine("***** REZERVASYON BİLGİLERİ *****");
            Console.WriteLine("Müşteri:" + customername + " " + customersurname);
            Console.WriteLine("E-Mail:" + customeremail);
            Console.WriteLine("Telefon numarası:" + customerphone);
            Console.WriteLine("Yer:" + distinct + " " + "Şehir:" + city);
            Console.WriteLine();
         
            #endregion
            #region intdegiskenler
            int hamburgerprice = 300;
            int friesprice = 150;
            int pizzaprice = 350;
            int cokeprice = 60;
            int waterprice = 30;

            Console.WriteLine("***** Restoran Menü Fiyatı *****");
            Console.WriteLine();
            Console.WriteLine("-------Hamburger:" + hamburgerprice);
            Console.WriteLine("-------Patetes Kızartması:" + friesprice);
            Console.WriteLine("-------Pizza:" + pizzaprice);
            Console.WriteLine("-------Kola:" + cokeprice);
            Console.WriteLine("-------Water:" + waterprice);

            Console.WriteLine("**********************************");


            int hamburgercount = 3;
            int friescount = 0;
            int pizzacount = 1;
            int cokecount = 2;
            int watercount = 2;
            int totalprice=hamburgercount*hamburgerprice+friescount*friesprice+pizzacount*pizzaprice+cokecount*cokeprice+watercount+waterprice;
            Console.WriteLine("güncel fiyat:"+totalprice);
            #endregion
            Console.ReadLine() ;    
        }
    }
}
