using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Paint_2.Commands;
using Paint_2.Helpers;
using Paint_2.Models;
using Paint_2.Services;

namespace Paint_2
{
    public partial class MainWindow : Window
    {
        private List<DrawnShape> shapes = new List<DrawnShape>();
        private UndoManager undo = new UndoManager();
        private Brush currentColor = Brushes.Black;
        private Brush currentFill = Brushes.Transparent;
        private bool isFillMode = false;
        private DrawnShape selected = null;
        private Point lastMousePos;
        private bool dragUndoSaved = false;
        private double currentZoom = 1.0;
        private const double MinZoom = 0.1;
        private const double MaxZoom = 5.0;
        private const double ZoomStep = 0.1;

        public MainWindow()
        {
            InitializeComponent();
            cmd.Focus();
        }
        private double CanvasHeight
        {
            get
            {
                if (CanvasForDraw.ActualHeight > 0) return CanvasForDraw.ActualHeight;
                return CanvasForDraw.Height;
            }
        }
        private double CanvasWidth
        {
            get
            {
                if (CanvasForDraw.ActualWidth > 0) return CanvasForDraw.ActualWidth;
                return CanvasForDraw.Width;
            }
        }

        private void cmd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
            {
                return;
            }

            Command parsed = CommandParser.Parse(cmd.Text);
            if (parsed != null)
            {
                ExecuteCommand(parsed);
            }

            cmd.Clear();
        }

        private void ExecuteCommand(Command cm)
        {
            double cw = CanvasWidth;
            double ch = CanvasHeight;

            if (cm is AddRectangleCommand)
            {
                AddRectangleCommand r = (AddRectangleCommand)cm;
                DrawnShape shape = ShapeFactory.CreateRectangle(r.X, r.Y, r.W, r.H, currentColor, currentFill);
                if (!shape.IsInsideCanvas(cw, ch))
                {
                    MessageBox.Show("Фигура не помещается в канвас.", "Ошибка");
                    return;
                }
                SaveUndo();
                AddShape(shape);
            }
            else if (cm is AddCircleCommand)
            {
                AddCircleCommand c = (AddCircleCommand)cm;
                DrawnShape shape = ShapeFactory.CreateCircle(c.X, c.Y, c.W, c.H, currentColor, currentFill);
                if (!shape.IsInsideCanvas(cw, ch))
                {
                    MessageBox.Show("Фигура не помещается в канвас.", "Ошибка");
                    return;
                }
                SaveUndo();
                AddShape(shape);
            }
            else if (cm is AddPolygonCommand)
            {
                AddPolygonCommand p = (AddPolygonCommand)cm;
                DrawnShape shape = ShapeFactory.CreatePolygon(p.N, p.X, p.Y, p.W, p.H, currentColor, currentFill, ch);
                if (!shape.IsInsideCanvas(cw, ch))
                {
                    MessageBox.Show("Фигура не помещается в канвас.", "Ошибка");
                    return;
                }
                SaveUndo();
                AddShape(shape);
            }
            else if (cm is AddLineCommand)
            {
                AddLineCommand l = (AddLineCommand)cm;
                DrawnShape shape = ShapeFactory.CreateLine(l.X1, l.Y1, l.X2, l.Y2, currentColor, ch);
                if (!shape.IsInsideCanvas(cw, ch))
                {
                    MessageBox.Show("Фигура не помещается в канвас.", "Ошибка");
                    return;
                }
                SaveUndo();
                AddShape(shape);
            }
            else if (cm is DeleteCommand)
            {
                DeleteCommand d = (DeleteCommand)cm;
                SaveUndo();
                DeleteByIndex(d.Id);
            }
        }

        private void AddShape(DrawnShape shape)
        {
            shapes.Add(shape);
            CanvasForDraw.Children.Add(shape.Visual);

            if (shape.FormulaBlock != null)
            {
                formulas.Children.Add(shape.FormulaBlock);
            }
        }

        private void RemoveShape(DrawnShape shape)
        {
            shapes.Remove(shape);
            CanvasForDraw.Children.Remove(shape.Visual);

            if (shape.FormulaBlock != null)
            {
                formulas.Children.Remove(shape.FormulaBlock);
            }
        }

        private void DeleteByIndex(int index)
        {
            if (index < 1 || index > shapes.Count)
            {
                return;
            }

            DrawnShape target = shapes[index - 1];
            if (target == selected)
            {
                selected = null;
            }
            RemoveShape(target);
        }

        private void DeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (selected != null)
            {
                SaveUndo();
                RemoveShape(selected);
                selected = null;
            }
        }

        private void SaveUndo()
        {
            undo.Save(shapes);
        }

        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            List<ShapeSnapshot> state = undo.TryUndo();
            if (state == null)
            {
                return;
            }

            CanvasForDraw.Children.Clear();
            formulas.Children.Clear();
            shapes.Clear();
            selected = null;

            foreach (ShapeSnapshot snap in state)
            {
                DrawnShape ds = ShapeFactory.RestoreFromSnapshot(snap, CanvasHeight);
                if (ds != null)
                {
                    shapes.Add(ds);
                    CanvasForDraw.Children.Add(ds.Visual);
                    if (ds.FormulaBlock != null)
                    {
                        formulas.Children.Add(ds.FormulaBlock);
                    }
                }
            }
        }

        private void SetColor(Brush brush)
        {
            if (isFillMode)
            {
                currentFill = brush;
                if (selected != null)
                {
                    SaveUndo();
                    selected.Visual.Fill = brush;
                }
            }
            else
            {
                currentColor = brush;
                if (selected != null)
                {
                    SaveUndo();
                    selected.Visual.Stroke = brush;
                }
            }
        }

        private void Black_Click(object sender, RoutedEventArgs e) { SetColor(Brushes.Black); }
        private void Red_Click(object sender, RoutedEventArgs e) { SetColor(Brushes.Red); }
        private void Blue_Click(object sender, RoutedEventArgs e) { SetColor(Brushes.Blue); }
        private void Green_Click(object sender, RoutedEventArgs e) { SetColor(Brushes.Green); }
        private void Transparent_Click(object sender, RoutedEventArgs e) { SetColor(Brushes.Transparent); }

        private void ModeToggle_Click(object sender, RoutedEventArgs e)
        {
            isFillMode = !isFillMode;
            ModeToggleButton.Content = isFillMode ? "Заливка" : "Обводка";
        }

        private void PickColor_Click(object sender, RoutedEventArgs e)
        {
            using (System.Windows.Forms.ColorDialog dialog = new System.Windows.Forms.ColorDialog())
            {
                if (isFillMode)
                {
                    dialog.Color = ColorHelper.DrawingColorFromBrush(currentFill);
                }
                else
                {
                    dialog.Color = ColorHelper.DrawingColorFromBrush(currentColor);
                }

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    SetColor(ColorHelper.BrushFromDrawingColor(dialog.Color));
                }
            }
        }

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Shape hit = e.Source as Shape;

            if (hit != null)
            {
                if (selected != null && selected.Visual != hit)
                {
                    selected.Visual.StrokeThickness = 2;
                }

                selected = null;
                foreach (DrawnShape s in shapes)
                {
                    if (s.Visual == hit)
                    {
                        selected = s;
                        break;
                    }
                }

                if (selected != null)
                {
                    selected.Visual.StrokeThickness = 4;
                    lastMousePos = e.GetPosition(CanvasForDraw);
                    dragUndoSaved = false;
                }
            }
            else
            {
                if (selected != null)
                {
                    selected.Visual.StrokeThickness = 2;
                    selected = null;
                }
            }
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed)
            {
                return;
            }

            if (selected == null)
            {
                return;
            }

            Point pos = e.GetPosition(CanvasForDraw);
            double dx = pos.X - lastMousePos.X;
            double dy = pos.Y - lastMousePos.Y;

            if (!dragUndoSaved && (dx != 0 || dy != 0))
            {
                SaveUndo();
                dragUndoSaved = true;
            }

            selected.MoveBy(dx, dy, CanvasWidth, CanvasHeight);
            lastMousePos = pos;
        }

        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            dragUndoSaved = false;
        }

        private void ZoomIn_Click(object sender, RoutedEventArgs e)
        {
            ZoomBy(ZoomStep);
        }

        private void ZoomOut_Click(object sender, RoutedEventArgs e)
        {
            ZoomBy(-ZoomStep);
        }

        private void ZoomReset_Click(object sender, RoutedEventArgs e)
        {
            SetZoom(1.0);
        }
        private void Canvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if ((Keyboard.Modifiers & ModifierKeys.Control) == 0)
            {
                return;
            }

            if (e.Delta > 0)
            {
                ZoomBy(ZoomStep);
            }
            else
            {
                ZoomBy(-ZoomStep);
            }

            e.Handled = true;
        }
        private void ZoomBy(double delta)
        {
            Point mouseInScroll = Mouse.GetPosition(CanvasScroll);

            double oldZoom = currentZoom;
            double newZoom = currentZoom + delta;

            if (newZoom < MinZoom) newZoom = MinZoom;
            if (newZoom > MaxZoom) newZoom = MaxZoom;
            if (Math.Abs(newZoom - oldZoom) < 0.0001) return;

            currentZoom = newZoom;
            ApplyZoom();
            double ratio = currentZoom / oldZoom;
            double offsetX = CanvasScroll.HorizontalOffset + mouseInScroll.X;
            double offsetY = CanvasScroll.VerticalOffset + mouseInScroll.Y;

            CanvasScroll.ScrollToHorizontalOffset(offsetX * ratio - mouseInScroll.X);
            CanvasScroll.ScrollToVerticalOffset(offsetY * ratio - mouseInScroll.Y);
        }

        private void SetZoom(double value)
        {
            if (value < MinZoom) value = MinZoom;
            if (value > MaxZoom) value = MaxZoom;
            currentZoom = value;
            ApplyZoom();
        }
        private void ApplyZoom()
        {
            CanvasHost.LayoutTransform = new ScaleTransform(currentZoom, currentZoom);

            int percent = (int)Math.Round(currentZoom * 100);
            ZoomLabel.Text = percent + "%";
        }

        private void ExportSvg_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.SaveFileDialog dialog = new Microsoft.Win32.SaveFileDialog();
            dialog.Filter = "SVG файлы (*.svg)|*.svg";
            dialog.Title = "Сохранить в SVG";
            dialog.FileName = "рисунок.svg";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    SvgExporter.Save(shapes, CanvasWidth, CanvasHeight, dialog.FileName);
                    MessageBox.Show("Готово! Файл сохранён.", "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
                }
            }
        }

        private void ImportSvg_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "SVG файлы (*.svg)|*.svg";
            dialog.Title = "Открыть SVG";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    SaveUndo();

                    CanvasForDraw.Children.Clear();
                    formulas.Children.Clear();
                    shapes.Clear();
                    selected = null;

                    List<DrawnShape> loaded = SvgImporter.Load(dialog.FileName, CanvasWidth, CanvasHeight);

                    foreach (DrawnShape ds in loaded)
                    {
                        shapes.Add(ds);
                        CanvasForDraw.Children.Add(ds.Visual);
                        if (ds.FormulaBlock != null)
                        {
                            formulas.Children.Add(ds.FormulaBlock);
                        }
                    }

                    MessageBox.Show("Загружено фигур: " + loaded.Count, "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
                }
            }
        }
    }
}