using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;
using System.Net.Http;

namespace WindowsFormsAppLr2TIS
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient client = new HttpClient();
        private string receivedData = "";

        public Form1()
        {
            InitializeComponent();

            button1.Enabled = false;
            labelValidationResult.Text = "Ожидание ввода...";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async Task buttonGetData_Click(object sender, EventArgs e)
        {
            labelValidationResult.ForeColor = Color.Black;
            labelValidationResult.Text = "Загрузка...";
            buttonGetData.Enabled = false;

            try
            {
                string url = string.IsNullOrEmpty(textBoxInput.Text) ? "http://localhost:4444/TransferSimulator/" : textBoxInput.Text;

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                receivedData = await response.Content.ReadAsStringAsync();

                labelValidationResult.ForeColor = Color.Green;
                labelValidationResult.Text = "Данные получены!";
                button1.Enabled = true;
            }
            catch (HttpRequestException ex)
            {
                labelValidationResult.ForeColor = Color.Red;
                labelValidationResult.Text = $"Ошибка сети: {ex.Message}";
                button1.Enabled = false;
            }
            catch (Exception ex)
            {
                labelValidationResult.ForeColor = Color.Red;
                labelValidationResult.Text = $"Ошибка: {ex.Message}";
            }
            finally
            {
                buttonGetData.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateData(receivedData))
            {
                labelValidationResult.ForeColor = Color.Red;
                labelValidationResult.Text = "Ошибка валидации: данные пусты или некорректны.";
                return; 
            }

            try
            {
                WriteToWord(receivedData);
                labelValidationResult.ForeColor = Color.Green;
                labelValidationResult.Text = "Успех: Данные вставлены в Word!";
            }
            catch (Exception ex)
            {
                labelValidationResult.ForeColor = Color.Red;
                labelValidationResult.Text = $"Ошибка Word: {ex.Message}";
            }
        }
        private bool ValidateData(string data)
        {
            return !string.IsNullOrWhiteSpace(data);
        }

        private void WriteToWord(string dataToInsert)
        {
            Word.Application wordApp = new Word.Application();
            wordApp.Visible = true;

            Word.Document doc = wordApp.Documents.Add();

            try
            {
                Word.Paragraph para = doc.Content.Paragraphs.Add();
                para.Range.Text = dataToInsert;
                para.Range.InsertParagraphAfter();

                if (doc.Bookmarks.Exists("Module6Bookmark"))
                {
                    doc.Bookmarks["Module6Bookmark"].Range.Text = dataToInsert;
                }
                else
                {
                    doc.Content.InsertAfter("\n(Закладка не найдена, данные вставлены в конец)");
                }
            }
            catch (Exception ex)
            {
                wordApp.Quit();
                throw new Exception("Не удалось вставить данные в Word: " + ex.Message);
            }
        }

        private void labelValidationResult_Click(object sender, EventArgs e)
        {

        }
    }
}
