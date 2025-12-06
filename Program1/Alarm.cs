using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program1
{
    public class Alarm
    {
        private string _password;

        public Alarm(string password)
        {
            _password = password;
        }

        public void OnDoorOpen()
        {
            Console.WriteLine("Enter code: ");
            string code = Console.ReadLine();

            if (code == _password)
            {
                Console.WriteLine("Welcome home!");
            }
            else
            {
                Console.WriteLine("Calling police!");
                Console.Beep(1400, 2000);
            }
        }
    }
}
