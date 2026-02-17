using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCareApp.Converters
{
    public class MaintenanceStatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int i)
            {
                //var status = (MaintenanceRequestStatus)i;

                //return status switch
                //{
                //    MaintenanceRequestStatus.CustomerInitiatetherequest => Colors.LightBlue,
                //    MaintenanceRequestStatus.PickupUP => Colors.Orange,
                //    MaintenanceRequestStatus.DeliveredToServiceCenter => Colors.Gold,
                //    MaintenanceRequestStatus.Repaired => Colors.Green,
                //    MaintenanceRequestStatus.Replaced => Colors.Teal,
                //    MaintenanceRequestStatus.Rejected => Colors.Red,
                //    MaintenanceRequestStatus.Dispatched => Colors.Purple,
                //    MaintenanceRequestStatus.DeliveredAndReceived => Colors.DarkGreen,
                //    _ => Colors.Gray
                //};
            }

            return Colors.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
