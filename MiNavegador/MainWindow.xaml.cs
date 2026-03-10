using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;

namespace NovaBrowser
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeBrowser();
        }

        async void InitializeBrowser()
        {
            await Browser.EnsureCoreWebView2Async(null);
            Browser.Source = new Uri("https://www.google.com");
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            Navigate();
        }

        private void TxtURL_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                Navigate();
        }

        void Navigate()
        {
            if (string.IsNullOrWhiteSpace(TxtURL.Text))
                return;

            try
            {
                Browser.Source = new Uri(TxtURL.Text);
            }
            catch
            {
                Browser.Source = new Uri("https://www.google.com/search?q=" + TxtURL.Text);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (Browser.CanGoBack)
                Browser.GoBack();
        }

        private void BtnForward_Click(object sender, RoutedEventArgs e)
        {
            if (Browser.CanGoForward)
                Browser.GoForward();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            Browser.Reload();
        }

        private void BtnNewTab_Click(object sender, RoutedEventArgs e)
        {
            Browser.Source = new Uri("https://www.google.com");
        }
    }
}