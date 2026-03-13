using System.Windows;
using System.Windows.Controls;
using FiguresLab.FactoryMethod.Creators;
using FiguresLab.Models;

namespace FiguresLab
{
    public partial class MainWindow : Window
    {
        // Текущие создатели для каждого типа фигур
        private CircleCreator _currentCircleCreator;
        private SquareCreator _currentSquareCreator;
        private TriangleCreator _currentTriangleCreator;

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация с выбранным по умолчанию цветом (Красный)
            UpdateCreators("Красный");
        }

        // Обновление создателей при изменении цвета
        private void UpdateCreators(string color)
        {
            switch (color)
            {
                case "Красный":
                    _currentCircleCreator = new RedCircleCreator();
                    _currentSquareCreator = new RedSquareCreator();
                    _currentTriangleCreator = new RedTriangleCreator();
                    break;

                case "Синий":
                    _currentCircleCreator = new BlueCircleCreator();
                    _currentSquareCreator = new BlueSquareCreator();
                    _currentTriangleCreator = new BlueTriangleCreator();
                    break;

                case "Зелёный":
                    _currentCircleCreator = new GreenCircleCreator();
                    _currentSquareCreator = new GreenSquareCreator();
                    _currentTriangleCreator = new GreenTriangleCreator();
                    break;
            }
        }

        // Обработчик изменения выбора в ComboBox
        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string color = selectedItem.Content.ToString();
                UpdateCreators(color);
            }
        }

        // Добавление круга
        private void AddCircleBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCircleCreator != null)
            {
                Circle circle = _currentCircleCreator.CreateCircle();
                FiguresPanel.Children.Add(circle.CreateUIElement());
            }
        }

        // Добавление квадрата
        private void AddSquareBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentSquareCreator != null)
            {
                Square square = _currentSquareCreator.CreateSquare();
                FiguresPanel.Children.Add(square.CreateUIElement());
            }
        }

        // Добавление треугольника
        private void AddTriangleBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTriangleCreator != null)
            {
                Triangle triangle = _currentTriangleCreator.CreateTriangle();
                FiguresPanel.Children.Add(triangle.CreateUIElement());
            }
        }

        // Очистка панели
        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            FiguresPanel.Children.Clear();
        }
    }
}