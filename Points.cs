using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public class Points
    {
        private String name;
        private int point;
        public Points(String name, int point)
        {
            this.name = name;
            this.point = point;
        }
        public String getName()
        {
            return name;
        }
        public int getPoint()
        {
            return point;
        }
        public void setName(String name)
        {
            this.name = name;
        }
        public void setPoint(int point)
        {
            this.point = point;
        }
    }
}
