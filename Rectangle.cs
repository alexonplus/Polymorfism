using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorfism
{
    public class Rectangle: Shape  // Subklass Rectangle ärver Shape
    {
        public override  double GetArea()
        {
            return 200; //Returnerar ett enkelt värde
        }
    }
}


