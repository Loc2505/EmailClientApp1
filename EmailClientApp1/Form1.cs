using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace EmailClientApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtAttachment.Text = ofd.FileName;
                }
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                using (SmtpClient client = new SmtpClient("smtp.gmail.com", 587))
                {
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(txtFrom.Text.Trim(), txtPassword.Text.Trim());

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(txtFrom.Text.Trim());
                        mail.To.Add(txtTo.Text.Trim());
                        mail.Subject = txtSubject.Text;
                        mail.SubjectEncoding = Encoding.UTF8;
                        mail.Body = rtbBody.Text;
                        mail.BodyEncoding = Encoding.UTF8;
                        mail.IsBodyHtml = false;

                        if (!string.IsNullOrEmpty(txtAttachment.Text))
                        {
                            mail.Attachments.Add(new Attachment(txtAttachment.Text));
                        }

                        client.Send(mail);
                    }
                }
                MessageBox.Show("Gửi email thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e)
        {
            btnSend_Click(sender, e);
        }
    }
}