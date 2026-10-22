using DVLDBusinessLayer;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace DVLD.Global_Classes
{
    public class clsGlobal
    {

        public static clsUser CurrentUser;

        public static bool RememberUserNameAndPassword(string UserName, string Password)
        {
            try
            {
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();

                string filePath = currentDirectory + "\\data.txt";

                if (UserName == "" && File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;

                }

                string dataToSave = UserName + "#//#" + Password;

                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine(dataToSave);

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            try
            {
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();

                string filePath = currentDirectory + "\\data.txt";

                if (File.Exists(filePath))
                {

                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

                            Username = result[0];
                            Password = result[1];
                        }
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }


        }


        public static string ComputeHash(string Input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashbyte = sha256.ComputeHash(Encoding.UTF8.GetBytes(Input));
                return BitConverter.ToString(hashbyte).Replace("-", "").ToLower();

            }
        }

        public static void WriteInRegister(string valueName, string valueData)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            try
            {
                Registry.SetValue(keyPath, valueName, valueData, RegistryValueKind.String);
                // Console.WriteLine($"Value {valueName} Saved in Registry Successfully");
            }
            catch (Exception x)
            {

               // Console.WriteLine($"an Error Occur {x.Message}");
            }

        }

        public static void DeleteInRegister(string valueName)
        {
            string keyPath = @"SOFTWARE\DVLD";

            try
            {

                using (RegistryKey basekey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                {
                    using (RegistryKey key = basekey.OpenSubKey(keyPath, true))
                    {
                        if (key != null)
                        {
                            key.DeleteValue(valueName);
                          //  Console.WriteLine($"Successfully deleted value '{valueName}' from registry key '{keyPath}'");

                        }
                        else
                        {
                           // Console.WriteLine($"Registry key '{keyPath}' not found");
                        }

                    }
                }

            }
            catch (Exception ex)
            {
             //   Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public static void CreateEventLogForFailedLogin(string Message)
        {
            string sourceName = "DVLV";

            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");
            }

            EventLog.WriteEntry(sourceName,Message,EventLogEntryType.FailureAudit);

        }

    }
}
