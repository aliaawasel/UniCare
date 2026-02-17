using System.Globalization;
using System.Threading;
using Microsoft.Maui.Controls;

namespace UniCareApp.Services
{
    public static class LocalizationService
    {
        public static FlowDirection CurrentFlowDirection { get; private set; } = FlowDirection.LeftToRight;

        public static void SetLanguage(string languageCode)
        {
            var culture = new CultureInfo(languageCode);

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            CurrentFlowDirection = culture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }
    }
}
