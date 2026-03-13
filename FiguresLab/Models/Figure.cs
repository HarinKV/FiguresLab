using System.Windows;
using System.Windows.Media;

namespace FiguresLab.Models
{
    public abstract class Figure
    {
        public Color Color { get; set; }

        // Метод, создающий визуальный элемент для отображения
        public abstract UIElement CreateUIElement(double size = 50);
    }
}