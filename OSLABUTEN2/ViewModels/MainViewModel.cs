using Microsoft.Win32;
using OSLABUTEN2.Models;
using System.ComponentModel;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace OSLABUTEN2.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string inputText;
        private string reportText;
        private bool saveToFile;
        public string InputText
        {
            get => inputText;
            set
            {
                inputText = value;
                OnPropertyChanged(nameof(InputText));
            }
        }
        public string ReportText
        {
            get => reportText;
            set
            {
                reportText = value;
                OnPropertyChanged(nameof(ReportText));
            }
        }
        public bool SaveToFile
        {
            get => saveToFile;
            set
            {
                saveToFile = value;
                OnPropertyChanged(nameof(SaveToFile));
            }
        }
        public ICommand AnalyzeCommand { get; }
        public MainViewModel()
        {
            AnalyzeCommand = new RelayCommand(async obj =>
            {
                await AnalyzeTextAsync();
            });
        }
        private async Task AnalyzeTextAsync()
        {
            if (string.IsNullOrWhiteSpace(InputText))
            {
                MessageBox.Show("Введите текст!");
                return;
            }
            TextReport report = await Task.Run(() =>
            {
                int sentenceCount =
                    Regex.Matches(InputText, @"[.!?]").Count;
                int symbolCount =
                    InputText.Length;
                int wordCount =
                    Regex.Matches(InputText, @"\b\w+\b").Count;
                int questionCount =
                    Regex.Matches(InputText, @"\?").Count;
                int exclamationCount =
                    Regex.Matches(InputText, @"!").Count;
                return new TextReport
                {
                    SentenceCount = sentenceCount,
                    SymbolCount = symbolCount,
                    WordCount = wordCount,
                    QuestionSentenceCount = questionCount,
                    ExclamationSentenceCount = exclamationCount
                };
            });
            if (SaveToFile)
            {
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "Text files (*.txt)|*.txt";
                if (dialog.ShowDialog() == true)
                {
                    File.WriteAllText(dialog.FileName,
                                      report.ToString());
                    MessageBox.Show("Отчёт сохранён!");
                }
            }
            else
            {
                ReportText = report.ToString();
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}