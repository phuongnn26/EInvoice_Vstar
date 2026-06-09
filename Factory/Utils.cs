using Newtonsoft.Json;
using SINVOICE.Models;
using System;
using System.IO;

namespace SINVOICE
{
    public class Utils
    {
        public static string NumberToWords(double number, string CurrencyCode)
        {
            string strReturn = string.Empty;
            string BeforeDot = Math.Abs(Math.Floor(number)).ToString();
            string AfterDot = Math.Round((Math.Abs(number) - Math.Abs(Math.Floor(number))), 2).ToString();
            AfterDot = AfterDot.Replace("0.", "");
            AfterDot = AfterDot.Replace("0,", "");

            BeforeDot = ReadNumberToWords(BeforeDot);
            AfterDot = ReadNumberToWords(AfterDot);

            if (number < 0)
                BeforeDot = "Âm " + BeforeDot;

            string CurrencyName = " đồng chẵn";
            if (CurrencyCode == "VND")
                CurrencyName = " đồng chẵn";
            if (CurrencyCode == "USD")
                CurrencyName = " dollar Mỹ";
            if (CurrencyCode == "EUR")
                CurrencyName = " Euro";
            if (CurrencyCode == "SGD")
                CurrencyName = " dollar Singapore";
            if (CurrencyCode == "AUD")
                CurrencyName = " dollar Úc";
            if (CurrencyCode == "VND")
            {
                strReturn = BeforeDot + CurrencyName ;
            }
            else
            {
                strReturn = BeforeDot + CurrencyName + " và " + AfterDot + " cent";
            }


            string result = strReturn.Trim().Substring(0, 1).ToUpper() + strReturn.Trim().Substring(1) ;
            return result;
        }


        public static string ReadNumberToWords(string number)
        {
            string strReturn = "";
            string s = number;
            while (s.Length > 0 && s.Substring(0, 1) == "0")
            {
                s = s.Substring(1);
            }
            string[] so = new string[] { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string[] hang = new string[] { "", "nghìn", "triệu", "tỷ" };
            int i, j, donvi, chuc, tram;

            //bool booAm = false;
            decimal decS = 0;

            try
            {
                decS = Convert.ToDecimal(s.ToString());
            }
            catch { }

            if (decS < 0)
            {
                decS = -decS;
                //s = decS.ToString();
                //booAm = true;
            }
            i = s.Length;
            if (i == 0)
                strReturn = so[0] + strReturn;
            else
            {
                j = 0;
                while (i > 0)
                {
                    donvi = Convert.ToInt32(s.Substring(i - 1, 1));
                    i--;
                    if (i > 0)
                        chuc = Convert.ToInt32(s.Substring(i - 1, 1));
                    else
                        chuc = -1;
                    i--;
                    if (i > 0)
                        tram = Convert.ToInt32(s.Substring(i - 1, 1));
                    else
                        tram = -1;
                    i--;
                    if ((donvi > 0) || (chuc > 0) || (tram > 0) || (j == 3))
                        strReturn = hang[j] + strReturn;
                    j++;
                    if (j > 3) j = 1;   //Tránh lỗi, nếu dưới 13 số thì không có vấn đề.
                    //Hàm này chỉ dùng để đọc đến 9 số nên không phải bận tâm
                    if ((donvi == 1) && (chuc > 1))
                        strReturn = "mốt " + strReturn;
                    else
                    {
                        if ((donvi == 5) && (chuc > 0))
                            strReturn = "lăm " + strReturn;
                        else if (donvi > 0)
                            strReturn = so[donvi] + " " + strReturn;
                    }
                    if (chuc < 0) break;//Hết số
                    else
                    {
                        if ((chuc == 0) && (donvi > 0)) strReturn = "linh " + strReturn;
                        if (chuc == 1) strReturn = "mười " + strReturn;
                        if (chuc > 1) strReturn = so[chuc] + " mươi " + strReturn;
                    }
                    if (tram < 0) break;//Hết số
                    else
                    {
                        if ((tram > 0) || (chuc > 0) || (donvi > 0)) strReturn = so[tram] + " trăm " + strReturn;
                    }
                    strReturn = " " + strReturn;
                }
            }
            //if (booAm) strReturn = "Âm " + strReturn;

            string result = strReturn.Trim();
            return result;
        }





        public static void SaveBytesToFile(string filename, byte[] bytesToWrite)
        {
            if (filename != null && filename.Length > 0 && bytesToWrite != null)
            {
                if (!Directory.Exists(Path.GetDirectoryName(filename)))
                    Directory.CreateDirectory(Path.GetDirectoryName(filename));
                FileStream file = File.Create(filename);
                file.Write(bytesToWrite, 0, bytesToWrite.Length);
                file.Close();
            }
        }

        public static string GetConfigPath()
        {
            string dirPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Abeo Inc", "SInvoice");
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
            string filePath = Path.Combine(dirPath, "SInvoice.config");
            return filePath;
        }

        public static ConfigModel GetConfig()
        {
            ConfigModel model = new ConfigModel();
            model.IsSyncCreateARInvoice = false;
            model.IsSyncCreateARCreditMemo = false;
            model.IsSyncCancelARInvoice = false;
            model.IsSyncCancelARCreditMemo = false;
            model.AllowIssueBackDate = false;
            model.IsSplitDiscount = false;
            model.IsDarkMode = false;
            model.IsAutoDownloadPDF = true;
            model.SkinName = "Office 2019 Colorful";
            model.TimeSync = 1;

            try
            {
                string filePath = GetConfigPath();
                if (!File.Exists(filePath))
                    return model;
                model = JsonConvert.DeserializeObject<ConfigModel>(File.ReadAllText(filePath));
            }
            catch { }

            if (model.IsDarkMode)
            {
                model.SkinName = "Office 2019 Black";
            }
            else
            {
                model.SkinName = "Office 2019 Colorful";
            }
            return model;
        }
        public static string UserName;

        public static string UserCode;

        public static string SuperUser;

        public static string SAPConnect;

        public static string InvoiceType;

        public static bool isAutoRun;

        public const string PASS_PHRASE = "c+2zsSQ/xwI=";

        public const string ServerTypeKeySql = "dst_MSSQL";

        public const string SapServerTypeKey = "dst_";
    }
}
