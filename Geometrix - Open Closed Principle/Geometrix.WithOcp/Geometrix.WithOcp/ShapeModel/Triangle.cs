using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteLearning.Geometrix.WithOcp.ShapeModel
{
    internal class Triangle : IShape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public double CalculateArea()
        {
            double semiPerimeter =
                (SideA + SideB + SideC) / 2;

            return Math.Sqrt(
                semiPerimeter *
                (semiPerimeter - SideA) *
                (semiPerimeter - SideB) *
                (semiPerimeter - SideC));
        }
    }
}
