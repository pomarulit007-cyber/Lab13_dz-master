using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;

namespace QuoteApp
{
    public partial class MainWindow : Window
    {
        private List<string> quotes = new List<string>()
        {
            "Когда Стегхем говорит «Hello World», мир отвечает «Простите, сэр».",
            "Чак Норрис не спит. Он ждёт.",
            "Я не промахнусь, я просто проверяю твою реакцию.",
            "Я не ошибся, это фича.",
            "Я не использую отладчик. Отладчик использует меня.",
            "Карты, деньги, два ствола, три банана, огурец, суп, картошка, холодец, кетчуп, яйца, майонез.",
            "Когда меня рожали, собственно тогда я и родился."
        };

        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void NewQuoteButton_Click(object sender, RoutedEventArgs e)
        {
            ShowRandomQuote();
        }

        private void ShowRandomQuote()
        {
            if (quotes.Count > 0)
            {
                int randomIndex = random.Next(quotes.Count);
                QuoteText.Text = quotes[randomIndex];
            }
        }
    }
}