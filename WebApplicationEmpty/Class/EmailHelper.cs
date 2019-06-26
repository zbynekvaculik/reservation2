using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;

namespace WebApplicationEmpty.Class
{
    public class EmailHelper
    {
        public static void SendMail(string strTo, string strSubject, string strMsg)
        {
            try
            {
                //string receiverEmailId = "name@exmp.com";
                string receiverEmailId = String.Copy(strTo);
                //string senderName = ConfigurationManager.AppSettings["From"].ToString();
                string senderName = "eastarcheo2018";
                //string mailServer = ConfigurationManager.AppSettings["SMTPServer"].ToString(); ;
                string mailServer = "smtp.gmail.com";
                //string senderEmailId = ConfigurationManager.AppSettings["SMTPUserName"].ToString();
                string senderEmailId = "eastarcheo2018@gmail.com";
                //string password = ConfigurationManager.AppSettings["SMTPPasssword"].ToString();
                string password = "eastarcheo2018";
                var fromAddress = new MailAddress(senderEmailId, senderName);
                var toAddress = new MailAddress(receiverEmailId, receiverEmailId);
                string subject = String.Copy(strSubject); ;
                string body = String.Copy(strMsg);
                using (MailMessage mm = new MailMessage(fromAddress.Address, toAddress.Address))
                {
                    mm.Subject = subject;
                    mm.Body = body;
                    //if (fuAttachment.HasFile)
                    //{
                    //    string FileName = Path.GetFileName(fuAttachment.PostedFile.FileName);
                    //    mm.Attachments.Add(new Attachment(fuAttachment.PostedFile.InputStream, FileName));
                    //}
                    mm.IsBodyHtml = false;
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "smtp.gmail.com";
                    smtp.EnableSsl = true;
                    NetworkCredential NetworkCred = new NetworkCredential(fromAddress.Address, password);
                    smtp.UseDefaultCredentials = true;
                    smtp.Credentials = NetworkCred;
                    smtp.Port = 587;
                    smtp.Send(mm);
                }

            }
            catch (Exception ex)
            {
            }
        }

        public static bool SendMail(string strFrom, string strTo, string strSubject, string strMsg)
        {
            try
            {
                // Create the mail message
                MailMessage objMailMsg = new MailMessage(strFrom, strTo);

                objMailMsg.BodyEncoding = Encoding.UTF8;
                objMailMsg.Subject = strSubject;
                objMailMsg.Body = strMsg;
                //Attachment at = new Attachment(Server.MapPath("~/Uploaded/txt.doc"));
                //objMailMsg.Attachments.Add(at);
                objMailMsg.Priority = MailPriority.High;
                objMailMsg.IsBodyHtml = true;

                //prepare to send mail via SMTP transport
                SmtpClient objSMTPClient = new SmtpClient();
                objSMTPClient.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
                objSMTPClient.Send(objMailMsg);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}