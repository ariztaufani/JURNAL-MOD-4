using System;
using System.Collections.Generic;
using System.Text;

namespace Modul4_103022400043
{
    internal class MesinKopi
    {
        private string state = "OFF";

        public void PowerOn() 
        {
            if (state == "OFF")
            {
                Console.WriteLine("Mesin Off berubah menjadi Standby");
                state = "STANDBY";
            }
            else
                Invalid();
        }
        public void StartBrew() 
        {
            if (state == "STANDBY")
            {
                Console.WriteLine("Mesin Standby berubah menjadi Brewing");
                state = "BREWING";
            }
            else
                Invalid();
        }
        public void FinishBrew() 
        {
            if (state == "BREWING")
            {
                Console.WriteLine("Mesin Brewing berubah menjadi Standby");
                state = "STANDBY";
            }
            else
                Invalid();
        }
        public void StartMaintenance() 
        {
            if (state == "STANDBY") 
            {
                Console.WriteLine("Mesin Standby berubah menjadi Maintenance");
                state = "MAINTENANCE";
            }
            else
                Invalid();
        }
        public void FinishMaintenance() 
        {
            if (state == "MAINTENANCE") 
            {
                Console.WriteLine("Mesin Maintenance berubah menjadi Standby");
                state = "STANDBY";
            }
            else
                Invalid();
        }
        public void PowerOff() 
        {
            if (state == "STANDBY") 
            {
                Console.WriteLine("Mesin Standby berubah menjadi Off");
                state = "OFF";
            }
            else
                Invalid();
        }
        private void Invalid() 
        {
            Console.WriteLine("Perubahan state tidak valid");
        }
    }
}
