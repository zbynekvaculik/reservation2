using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tamir.SharpSsh;
using WinSCP;

namespace SFTPConnection
{
    public class SFTPConnect
    {
        public ArrayList GetArrayListSFTP(string hostName, string userName, string password, string sshHostKeyFingerprint, int port, string listDir, string filter)
        {
            int counter = 0;
            ArrayList arrList = new ArrayList();
            try
            {
                // --- varianta WinSCP.NET ---
                // Setup session options
                SessionOptions sessionOptions = new SessionOptions
                {
                    Protocol = Protocol.Sftp,
                    HostName = hostName,
                    UserName = userName,
                    Password = password,
                    //SshHostKeyFingerprint = "ssh-rsa 2048 06:06:e4:91:28:fa:bb:c6:82:c1:1f:f6:ba:00:6f:fa"
                    //SshHostKeyFingerprint = sshHostKeyFingerprint
                    GiveUpSecurityAndAcceptAnySshHostKey = true
                };

                using (Session session = new Session())
                {
                    // Connect
                    session.Open(sessionOptions);

                    // Upload files
                    TransferOptions transferOptions = new TransferOptions();
                    transferOptions.TransferMode = TransferMode.Binary;
                    //transferOptions.FileMask = "2_HistoryPotStudies_18-04-11_PDF.pdf";
                    transferOptions.FileMask = filter;

                    TransferOperationResult transferResult;
                    //transferResult = session.GetFiles(@"/data/PANE2/LIBRARY/Source/Sona", "d:\\MPI_VisualStudio_CSharp\\ProjectsWeb\\*", false, transferOptions);
                    //transferResult = session.PutFiles("d:\\MPI_VisualStudio_CSharp\\ProjectsWeb\\*", @"/data/PANE2/LIBRARY/Source/Sona", false, transferOptions);
                    RemoteDirectoryInfo dirInfo = session.ListDirectory(listDir);
                    IEnumerator IEnum = dirInfo.Files.GetEnumerator();
                    while (IEnum.MoveNext())
                    {
                        object item = IEnum.Current;
                        // Perform logic on the item
                        arrList.Add(item);
                    }
                    //RemoteFileInfo fileInfo = session.GetFileInfo("//data//PANE2//LIBRARY//Source//Sona//2_HistoryPotStudies_18-04-11_PDF.pdf");
                    /*
                    //---Part for Get/Put Files
                    // Throw on any error
                    transferResult.Check();

                    // Print results
                    foreach (TransferEventArgs transfer in transferResult.Transfers)
                    {
                        Console.WriteLine("Download of {0} succeeded", transfer.FileName);
                    }
                    */
                    session.Close();
                }

                return arrList;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: {0}", e);
                return arrList;
            }
            /*
            // --- varianta SharpSSH ---
             //ArrayList arrList = new ArrayList();
            string[] arrList;
             hostName = "kosopad.phil.muni.cz";
             userName = "vaculik";
             password = "slu*lumuci";
             port = 22;
             Sftp sftp = new Sftp(hostName, userName, password);
             sftp.Connect();
             //sftp.Put(putFilePath, toDir);
             //sftp.Get("//");
             arrList = sftp.GetFileList("//data//PANE2//LIBRARY//Source//Sona");
             sftp.Close();
             //return arrList;
             return 0;
             */
        }
    }
}
