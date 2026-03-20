using Microsoft.Win32;
using Microsoft.WindowsAPICodePack.Dialogs;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace Pr5
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files(.txt)|*.txt|All files (*.*)|*.*";
            var filePath = string.Empty;

            if (openFileDialog.ShowDialog() == true)
            {
                TextRange range = new TextRange(TextRedactor.Document.ContentStart, TextRedactor.Document.ContentEnd);
                using (FileStream fStream = new FileStream(openFileDialog.FileName, FileMode.Open))
                {
                    if (openFileDialog.FilterIndex == 1)
                    {
                        range.Load(fStream, DataFormats.Rtf);
                    }
                    else
                    {
                        range.Load(fStream, DataFormats.Text);
                    }

                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files(.txt)|*.txt|All files (*.*)|*.*";

            if (saveFileDialog.ShowDialog() == true)
            {
                TextRange range = new TextRange(TextRedactor.Document.ContentStart, TextRedactor.Document.ContentEnd);
                using (FileStream fStream = new FileStream(saveFileDialog.FileName, FileMode.Create, FileAccess.Write))
                {
                    if (saveFileDialog.FilterIndex == 1)
                    {
                        range.Save(fStream, dataFormat: DataFormats.Rtf);
                    }
                    else
                    {
                        TextRange plainTextRange = new TextRange(TextRedactor.Document.ContentStart, TextRedactor.Document.ContentEnd);
                        string plainText = plainTextRange.Text;
                        byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

                        fStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                    }
                }
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить всё содержимое текста?", "Confirmation", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes) TextRedactor.Document.Blocks.Clear();
        }
    }
}