using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace jarvis_prototype
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine(searchBar.Text);
        }
        private static readonly HttpClient client = new HttpClient();
        private async void searchButton_Click(object sender, EventArgs e)
        {
            // 1. Get the search term from your text box
            string searchTerm = searchBar.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm)) return;

            // 2. Format the URL safely for web requests
            string url = $"https://wikipedia.org{Uri.EscapeDataString(searchTerm)}";

            try
            {
                // Wikipedia requires a User-Agent header or it will block the request (403 Forbidden)
                client.DefaultRequestHeaders.UserAgent.ParseAdd("MyCSharpWikiApp/1.0 (contact@example.com)");

                // 3. Fetch the data from Wikipedia
                string jsonResponse = await client.GetStringAsync(url);

                // 4. Parse the JSON to grab just the "extract" (the summary text)
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);
                string summary = doc.RootElement.GetProperty("extract").GetString();

                // 5. Display the result in your UI
                resultLabel.Text = summary;
            }
            catch (HttpRequestException)
            {
                resultLabel.Text = "Article not found or connection error. Check your spelling!";
            }
        }
    }
}
/*find a place holder for result label, link the code to the the the new  windoe created and please ensure you dot his at home */