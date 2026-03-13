using FiguresLab.Models;

namespace FiguresLab.AbstractFactory.Factories
{
    public interface IFigureFactory
    {
        Circle CreateCircle();
        Square CreateSquare();
        Triangle CreateTriangle();
    }
}