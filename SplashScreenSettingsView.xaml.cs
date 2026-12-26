using System;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace SplashScreen
{
    public partial class SplashScreenSettingsView : UserControl
    {
        public SplashScreenSettingsView()
        {
            InitializeComponent();
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            if (e.Uri != null && (e.Uri.Scheme == Uri.UriSchemeHttps || e.Uri.Scheme == Uri.UriSchemeHttp))
            {
                Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            }
            e.Handled = true;
        }
    }
}
