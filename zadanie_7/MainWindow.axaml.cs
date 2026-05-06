using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using zadanie_7.Models;

namespace zadanie_7
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CountButton_Click(object? sender, RoutedEventArgs e)
        {
            // pobierz tekst bezpiecznie
            string input = InputTextBox?.Text ?? string.Empty;

            // usuñ bia³e znaki i ujednoliæ wielkoœæ
            input = Regex.Replace(input, @"\s+", "");
            input = input.ToUpperInvariant();

            if (string.IsNullOrEmpty(input))
            {
                StatusTextBlock!.Text = "WprowadŸ sekwencjê DNA.";
                ResultsListBox!.ItemsSource = System.Array.Empty<KmerCount>();
                return;
            }

            if (!Regex.IsMatch(input, @"\A[ACGT]*\z"))
            {
                StatusTextBlock!.Text = "Sekwencja mo¿e zawieraæ tylko znaki: A, C, G, T.";
                ResultsListBox!.ItemsSource = System.Array.Empty<KmerCount>();
                return;
            }

            StatusTextBlock!.Text = string.Empty;
            const int k = 4;
            if (input.Length < k)
            {
                StatusTextBlock!.Text = $"Sekwencja jest krótsza ni¿ {k} nukleotydy.";
                ResultsListBox!.ItemsSource = System.Array.Empty<KmerCount>();
                return;
            }

            var counts = new Dictionary<string, int>();
            for (int i = 0; i <= input.Length - k; i++)
            {
                var kmer = input.Substring(i, k);
                if (counts.ContainsKey(kmer))
                    counts[kmer]++;
                else
                    counts[kmer] = 1;
            }

            // Posortuj malej¹co po liczbie, potem rosn¹co po nazwie
            var list = counts
                .OrderByDescending(kv => kv.Value)
                .ThenBy(kv => kv.Key)
                .Select(kv => new KmerCount { Kmer = kv.Key, Count = kv.Value })
                .ToList();

            ResultsListBox!.ItemsSource = list;
        }
    }
}