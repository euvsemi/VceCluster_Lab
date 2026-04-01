using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Prism.Commands;

namespace TrayIconLearning
{
    internal class TrayIconViewModel
    {
        public DelegateCommand TestCommand { get; private set; }

        public TrayIconViewModel()
        {
            InitCommand();
        }

        private void InitCommand()
        {
            TestCommand = new DelegateCommand(() =>
            {
                var w = new Window
                {
                    Height = 300,
                    Width = 500,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };
                TextBlock textBlock = new TextBlock
                {
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                w.Content = textBlock;
                textBlock.Text = "Test Command";
                w.Background = System.Windows.Media.Brushes.BlueViolet;
                w.Title = "Test";
                w.ShowDialog();
            });
        }
    }
}