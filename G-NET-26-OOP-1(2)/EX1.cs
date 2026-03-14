using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_1
{
    public class EX1
    {
        public class Animal1
        {
            public string Name { get; set; }
            public void MakeSound()
            {
                Console.WriteLine("Sound....");
            }

        }
        public struct Animal2
        {
            public string Name { get; set; }
            public void MakeSound()
            {
                Console.WriteLine("Sound....");
            }
        }
    }
}
