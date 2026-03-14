using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_1
{
    public class EX2
    {
        public class MyClass
        {
            private int Number1 { get; set; }
            public int Number2 { get; set; }
            public MyClass(int num1, int num2)
            {
                Number1 = num1;
                Number2 = num2;
            }
            public int Add()
            {
                Number1 += 10;
                return Number1 + Number2;
            }
        }
    }
}
