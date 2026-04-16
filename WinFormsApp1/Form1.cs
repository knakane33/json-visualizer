using System.Text.Json;

namespace WinFormsApp1;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private async void selectJsonFileButton_Click(object sender, EventArgs e)
    {
        if (openJsonFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var json = await File.ReadAllTextAsync(openJsonFileDialog.FileName);
            using var document = JsonDocument.Parse(json);

            filePathTextBox.Text = openJsonFileDialog.FileName;
            jsonTextBox.Text = JsonSerializer.Serialize(document.RootElement, new JsonSerializerOptions
            {
                WriteIndented = true,
            });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            MessageBox.Show(
                this,
                $"JSONファイルを読み込めませんでした。{Environment.NewLine}{ex.Message}",
                "読み込みエラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
