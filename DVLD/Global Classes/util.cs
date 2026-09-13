using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Global_Classes
{
    public  class util
    {
        public static string GenerateGUID()
        {
            Guid newGUID = Guid.NewGuid();
            return newGUID.ToString();
        }

        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            string FileName = sourceFile;
            FileInfo fi = new FileInfo(FileName);
            string extn = fi.Extension;
            return GenerateGUID() + extn;
        }

        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {
            if (!Directory.Exists(FolderPath))
            {
                try
                {
                    Directory.CreateDirectory(FolderPath);
                    return true ;
                }
                catch (Exception e)
                {
                    MessageBox.Show("Error creating folder: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

            }
            return true;

        }


        public static bool CopyImageToProjctImageFolder(ref string sourceFile)
        {
            string DestinationFile = @"D:\Visual studio work\HomeWork\C#\Course 19\DVLD-People-Images\";

            if (!CreateFolderIfDoesNotExist(DestinationFile))
            {
                return false;
            }

            string destinationFile = DestinationFile + ReplaceFileNameWithGUID(sourceFile);

            try
            {
                File.Copy(sourceFile,destinationFile,true);
            }
            catch (IOException e)
            {
                MessageBox.Show("Error copying file: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sourceFile = destinationFile;
            return true;
        }

    }
}
