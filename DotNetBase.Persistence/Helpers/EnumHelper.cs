using System.ComponentModel;

namespace DotNetBase.Persistence.Helpers
{
    public class EnumHelper
    {
        public static T GetEnumValueFrom<T>(string description)
        {
            var fis = typeof(T).GetFields();

            foreach (var fi in fis)
            {
                var attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attributes.Length > 0 && attributes[0].Description == description)
                    return (T)Enum.Parse(typeof(T), fi.Name);
            }

            throw new Exception("Not found");
        }
    }
}
