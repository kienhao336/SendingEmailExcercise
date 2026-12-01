using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Nút chọn tệp đính kèm
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn tệp đính kèm";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtAttachment.Text = ofd.FileName;
                }
            }
        }

        // Nút gửi Email
        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                string fromEmail = txtFrom.Text.Trim();
                string appPassword = txtPassword.Text.Trim().Replace(" ", "");
                string toEmail = txtTo.Text.Trim();

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromEmail);
                    mail.To.Add(toEmail);

                    // Hỗ trợ tiếng Việt có dấu (UTF-8)
                    mail.Subject = txtSubject.Text;
                    mail.SubjectEncoding = Encoding.UTF8;
                    mail.Body = rtbBody.Text;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.IsBodyHtml = false;

                    // Thêm tệp đính kèm nếu người dùng có chọn
                    if (!string.IsNullOrEmpty(txtAttachment.Text))
                    {
                        mail.Attachments.Add(new Attachment(txtAttachment.Text));
                    }

                    // Cấu hình Gmail SMTP Server
                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
                        smtp.EnableSsl = true; // Bắt buộc dùng STARTTLS/SSL cho Gmail
                        smtp.Send(mail);
                    }
                }

                MessageBox.Show("Gửi email thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gửi thất bại!\nLỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
