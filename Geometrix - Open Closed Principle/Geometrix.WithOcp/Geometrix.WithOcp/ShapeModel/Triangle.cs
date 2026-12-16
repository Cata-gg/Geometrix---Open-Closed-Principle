using System;

namespace RemoteLearning.Geometrix.WithOcp.ShapeModel
{
    internal class Triangle : IShape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public double CalculateArea()
        {
            if (SideA <= 0 || SideB <= 0 || SideC <= 0)
                throw new ArgumentException("Triangle sides must be positive.");

            if (SideA + SideB <= SideC ||
                SideA + SideC <= SideB ||
                SideB + SideC <= SideA)
            {
                throw new ArgumentException("Invalid triangle sides.");
            }

            double semiPerimeter = (SideA + SideB + SideC) / 2;

            return Math.Sqrt(
                semiPerimeter *
                (semiPerimeter - SideA) *
                (semiPerimeter - SideB) *
                (semiPerimeter - SideC));
        }
    }
}
