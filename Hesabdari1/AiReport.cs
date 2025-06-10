using System;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Hesabdari1.Properties;

namespace Hesabdari1
{
    public partial class AiReport : Form
    {
        private readonly string Details;

        public AiReport(string? details = null)
        {
            InitializeComponent();
            Details = details ?? "";
        }

        private void AiReport_Load(object sender, EventArgs e)
        {
            // Validate Details
            if (string.IsNullOrWhiteSpace(Details))
            {
                MessageBox.Show("اطلاعات تراکنش‌ها در دسترس نیست.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            txtReport.Text = "جهت دریافت گزارش گزینه دریافت را بزنید";
            txtApi.Text = Settings.Default.apiKey ?? "";
        }

        private async void Load_report(string apiKey, TextBox tb)
        {
            tb.Text = "لطفا صبر کنید...";

            // Validate API key format (basic check)
            if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Length < 10)
            {
                tb.Text = "خطا: کلید API نامعتبر است.";
                return;
            }

            string apiUrl = "https://openrouter.ai/api/v1/chat/completions";

            using (var client = new HttpClient())
            {
                var requestBody = new
                {
                    model = Settings.Default.aiModel ?? "deepseek/deepseek-chat-v3-0324:free",
                    messages = new[]
                    {
                        new { role = "user", content = Details }
                    }
                };

                string json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Set headers
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                try
                {
                    var response = await client.PostAsync(apiUrl, content);
                    if (!response.IsSuccessStatusCode)
                    {
                        tb.Text = $"خطا: درخواست API ناموفق بود (کد وضعیت: {response.StatusCode})";
                        return;
                    }

                    string result = await response.Content.ReadAsStringAsync();

                    using (JsonDocument doc = JsonDocument.Parse(result))
                    {
                        JsonElement root = doc.RootElement;
                        if (root.TryGetProperty("choices", out JsonElement choices) && choices.GetArrayLength() > 0 &&
                            choices[0].TryGetProperty("message", out JsonElement message) &&
                            message.TryGetProperty("content", out JsonElement contentElement))
                        {
                            string messageContent = contentElement.GetString();

                            // Format the response
                            string formatted = messageContent.Replace("\n", Environment.NewLine);
                            formatted = Regex.Replace(formatted, @"\*\*(.+?)\*\*", "$1");
                            formatted = Regex.Replace(formatted, @"^[\*\-]\s+", "• ", RegexOptions.Multiline);
                            formatted = formatted.Replace("`", "");

                            tb.Text = formatted;
                        }
                        else
                        {
                            tb.Text = "خطا: پاسخ API نامعتبر است.";
                        }
                    }
                }
                catch (Exception ex)
                {
                    tb.Text = $"خطا: {ex.Message}";
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string apiKey = txtApi.Text;
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                txtReport.Text = "خطا: کلید API وارد نشده است.";
                return;
            }

            Settings.Default.apiKey = apiKey;
            Settings.Default.Save();
            Load_report(apiKey, txtReport);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}