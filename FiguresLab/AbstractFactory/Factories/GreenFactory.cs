using System.Windows.Media;
using FiguresLab.Models;

namespace FiguresLab.AbstractFactory.Factories
{
    public class GreenFactory : IFigureFactory
    {
        public Circle CreateCircle()
        {
            return new Circle { Color = Colors.Green };
        }

        public Square CreateSquare()
        {
            return new Square { Color = Colors.Green };
        }

        public Triangle CreateTriangle()
        {
            return new Triangle { Color = Colors.Green };
        }
    }
}