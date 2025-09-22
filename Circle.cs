using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorfism
{
    public class Circle : Shape  //Subklass Circle ärver Shape
    {
        public override double GetArea() //Skriver över GetArea
        {
            return 100; //Förenklad area
        }
    }
}
