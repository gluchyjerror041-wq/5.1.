using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace SimpleDrawingApp
{
    public partial class MainWindow : Window
    {
        private Point startPoint;
        private bool isDrawing = false;
        private string currentTool = "Line";
        private Shape currentShape;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LineButton_Click(object sender, RoutedEventArgs e)
        {
            currentTool = "Line";
        }

        private void CircleButton_Click(object sender, RoutedEventArgs e)
        {
            currentTool = "Circle";
        }

        private void RectangleButton_Click(object sender, RoutedEventArgs e)
        {
            currentTool = "Rectangle";
        }

        private void DrawingCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                isDrawing = true;
                startPoint = e.GetPosition(DrawingCanvas);

                // Создаем новую фигуру
                currentShape = CreateNewShape();
                if (currentShape != null)
                {
                    DrawingCanvas.Children.Add(currentShape);
                }
            }
        }

        private void DrawingCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing && currentShape != null)
            {
                Point currentPoint = e.GetPosition(DrawingCanvas);
                UpdateShape(currentShape, currentPoint);
            }
        }

        private void DrawingCanvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            isDrawing = false;
            currentShape = null;
        }

        private Shape CreateNewShape()
        {
            switch (currentTool)
            {
                case "Line":
                    return new Line
                    {
                        Stroke = Brushes.Black,
                        StrokeThickness = 2,
                        X1 = startPoint.X,
                        Y1 = startPoint.Y,
                        X2 = startPoint.X,
                        Y2 = startPoint.Y
                    };

                case "Circle":
                    return new Ellipse
                    {
                        Stroke = Brushes.Black,
                        StrokeThickness = 2,
                        Fill = Brushes.Transparent
                    };

                case "Rectangle":
                    return new Rectangle
                    {
                        Stroke = Brushes.Black,
                        StrokeThickness = 2,
                        Fill = Brushes.Transparent
                    };

                default:
                    return null;
            }
        }

        private void UpdateShape(Shape shape, Point currentPoint)
        {
            switch (currentTool)
            {
                case "Line":
                    Line line = (Line)shape;
                    line.X2 = currentPoint.X;
                    line.Y2 = currentPoint.Y;
                    break;

                case "Circle":
                    Ellipse ellipse = (Ellipse)shape;
                    double diameter = Math.Min(Math.Abs(currentPoint.X - startPoint.X),
                                             Math.Abs(currentPoint.Y - startPoint.Y));
                    ellipse.Width = diameter;
                    ellipse.Height = diameter;

                    if (currentPoint.X < startPoint.X)
                        Canvas.SetLeft(ellipse, startPoint.X - diameter);
                    else
                        Canvas.SetLeft(ellipse, startPoint.X);

                    if (currentPoint.Y < startPoint.Y)
                        Canvas.SetTop(ellipse, startPoint.Y - diameter);
                    else
                        Canvas.SetTop(ellipse, startPoint.Y);
                    break;

                case "Rectangle":
                    Rectangle rect = (Rectangle)shape;
                    double width = Math.Abs(currentPoint.X - startPoint.X);
                    double height = Math.Abs(currentPoint.Y - startPoint.Y);
                    rect.Width = width;
                    rect.Height = height;

                    if (currentPoint.X < startPoint.X)
                        Canvas.SetLeft(rect, currentPoint.X);
                    else
                        Canvas.SetLeft(rect, startPoint.X);

                    if (currentPoint.Y < startPoint.Y)
                        Canvas.SetTop(rect, currentPoint.Y);
                    else
                        Canvas.SetTop(rect, startPoint.Y);
                    break;
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            DrawingCanvas.Children.Clear();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "PNG Image|*.png|JPEG Image|*.jpg|BMP Image|*.bmp",
                    Title = "Сохранить рисунок"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    // Создаем RenderTargetBitmap для сохранения холста
                    RenderTargetBitmap renderBitmap = new RenderTargetBitmap(
                        (int)DrawingCanvas.ActualWidth,
                        (int)DrawingCanvas.ActualHeight,
                        96d, 96d, PixelFormats.Pbgra32);

                    renderBitmap.Render(DrawingCanvas);

                    // Кодируем и сохраняем изображение
                    BitmapEncoder encoder = null;
                    switch (saveDialog.FilterIndex)
                    {
                        case 1:
                            encoder = new PngBitmapEncoder();
                            break;
                        case 2:
                            encoder = new JpegBitmapEncoder();
                            break;
                        case 3:
                            encoder = new BmpBitmapEncoder();
                            break;
                        default:
                            encoder = new PngBitmapEncoder();
                            break;
                    }

                    encoder.Frames.Add(BitmapFrame.Create(renderBitmap));

                    using (FileStream file = File.Create(saveDialog.FileName))
                    {
                        encoder.Save(file);
                    }

                    MessageBox.Show("Рисунок успешно сохранен!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}