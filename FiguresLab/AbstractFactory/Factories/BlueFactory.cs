using System.Windows.Media;
using FiguresLab.Models;

namespace FiguresLab.AbstractFactory.Factories
{
    public class BlueFactory : IFigureFactory
    {
        public Circle CreateCircle()
        {
            return new Circle { Color = Colors.Blue };
        }

        public Square CreateSquare()
        {
            return new Square { Color = Colors.Blue };
        }

        public Triangle CreateTriangle()
        {
            return new Triangle { Color = Colors.Blue };
        }
    }
}