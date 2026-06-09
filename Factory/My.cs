using SINVOICE.Factory;
using SINVOICE.Helpers;

namespace SINVOICE
{
    public class My
    {

        public static string SapConnectionString
        {
            get
            {
                return Utils.SAPConnect;
            }
        }

        public static ISapFactory SapFactory
        {
            get
            {
                string serverType = AppSettings.ServerTypes;
                if (serverType.StartsWith("HANADB"))
                {
                    return Extensions.GenericSingleton<SapHanaFactory>.GetInstance();
                }
                else if (serverType.StartsWith("MSSQL"))
                {
                    return Extensions.GenericSingleton<SapSqlFactory>.GetInstance();
                }

                return null;
            }
        }
    }
}
