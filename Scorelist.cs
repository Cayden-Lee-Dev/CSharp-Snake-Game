using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class Scorelist
    {
        List<Points> points;
        public Scorelist()
        {
            points = new List<Points>();
        }
        public int getPoints()
        {
            return points.Count;
        }
        public Points getPoint(int point)
        {
            return points[point];
        }
        public void addPoint(Points point)
        {
            points.Add(point);
        }
    }
}
