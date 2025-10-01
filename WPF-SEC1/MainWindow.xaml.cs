using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_SEC1
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Grid grid = new Grid();
            this.Content = grid;
            Button btn = new Button();
            btn.Width = 200;
            btn.Height = 50;
            //grid.Children.Add(btn);
            WrapPanel myWrapPanel = new WrapPanel();

            TextBlock txt = new TextBlock();
            txt.Text = "Hola";
            txt.Foreground = Brushes.Red;
            txt.FontFamily = new FontFamily("sans-serif");
            myWrapPanel.Children.Add(txt);

            TextBlock txt2 = new TextBlock();
            txt2.Text = "Adeu";
            txt2.Foreground = Brushes.Green;
            txt2.FontFamily = new FontFamily("monospace");
            txt2.FontStyle = FontStyles.Italic;
            myWrapPanel.Children.Add(txt2);

            TextBlock txt3 = new TextBlock();
            txt3.Text = "Carlos";
            txt3.Foreground = Brushes.Blue;
            txt3.FontFamily = new FontFamily("fantasy");

            myWrapPanel.Children.Add(txt3);

            btn.Content = myWrapPanel;
            grid.Children.Add(btn);


        }
    }
}
