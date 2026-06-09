using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace SINVOICE.Factory
{
    public class LogFactory
    {
        public void Writelog(string headding, string LogData)
        {
            string LogPath = Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE"), "Downloads");
            string LogFileName = LogPath + "\\ExportLog" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
            if (!Directory.Exists(LogPath))
            {
                DirectoryInfo di = Directory.CreateDirectory(LogPath);
            }
            if (!File.Exists(@LogFileName))
            {
                //File.Create(@LogFileName);
                using (FileStream fs = File.Create(@LogFileName))
                {
                    Byte[] info = new System.Text.UTF8Encoding(true).GetBytes("File Create." + Environment.NewLine);
                    // Add some information to the file.
                    fs.Write(info, 0, info.Length);
                }
            }
            try //create logs
            {
                if (LogData.Trim() != "")
                {
                    string line = "[" + DateTime.Now.ToString("yyyy/MM/dd") + DateTime.Now.ToString("- HH:mm:ss") + "] : " + headding.ToUpper() + LogData;
                    if (headding == "######")
                    {
                        string oldTxt_null = File.ReadAllText(@LogFileName);
                        TextWriter tw_null = new StreamWriter(@LogFileName);
                        tw_null.WriteLine(oldTxt_null + "");
                        tw_null.WriteLine("");
                        tw_null.Close();
                    }

                    string oldTxt = File.ReadAllText(@LogFileName);
                    TextWriter tw = new StreamWriter(@LogFileName);
                    tw.WriteLine(oldTxt + line);
                    tw.Close();
                }
            }
            catch
            {
            }
        }
    }
}
