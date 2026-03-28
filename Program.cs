using System;

namespace Modul4_103022400043
{
    internal class Program 
    {
        static void Main(string[] args) 
        {
            Console.WriteLine(" Kode Paket");

            KodePaket paket = new KodePaket();
            Console.WriteLine("Basic : " + paket.getKodePaket("Basic"));
            Console.WriteLine("Standart : " + paket.getKodePaket("Standart"));
            Console.WriteLine("Premium : " + paket.getKodePaket("Premium"));
            Console.WriteLine("Unlimited : " + paket.getKodePaket("Unlimited"));
            Console.WriteLine("Gaming : " + paket.getKodePaket("Gaming"));
            Console.WriteLine("Streaming : " + paket.getKodePaket("Streaming"));
            Console.WriteLine("Family : " + paket.getKodePaket("Family"));
            Console.WriteLine("Business : " + paket.getKodePaket("Business"));
            Console.WriteLine("Student : " + paket.getKodePaket("Student"));
            Console.WriteLine("Traveler : " + paket.getKodePaket("Traveler"));

            Console.WriteLine(" ");

            Console.WriteLine(" Mesin Kopi ");
            MesinKopi mesin = new MesinKopi();

            mesin.PowerOn();
            mesin.StartBrew();
            mesin.FinishBrew();
            mesin.StartMaintenance();
            mesin.FinishMaintenance();
            mesin.PowerOff();

            Console.ReadLine();
        }
    }
}
 
    
