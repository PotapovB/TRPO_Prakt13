using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace TRPO_Prakt12.Converters
{
    public class AvatarConverter : IValueConverter
    {
        const string ORIGIN_PATH = "pack://siteoforigin:,,,";

        readonly string placeholder_path = string.Concat(ORIGIN_PATH, "/Images/placeholder.png");
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            string path = (string)value;

            path = string.Concat(ORIGIN_PATH, path);

            Uri uri = new Uri(path, UriKind.Absolute);

            try
            {
                if (Application.GetRemoteStream(uri) != null)
                {
                    return path;
                }
            }
            catch
            {
                return placeholder_path;
            }
            return null;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
