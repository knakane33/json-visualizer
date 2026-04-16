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
            LoadJsonTree(document.RootElement);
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

    private void LoadJsonTree(JsonElement rootElement)
    {
        jsonTreeView.BeginUpdate();
        jsonTreeView.Nodes.Clear();

        var rootNode = CreateTreeNode("root", rootElement);
        jsonTreeView.Nodes.Add(rootNode);
        rootNode.Expand();

        jsonTreeView.EndUpdate();
    }

    private static TreeNode CreateTreeNode(string name, JsonElement element)
    {
        var node = new TreeNode(FormatNodeText(name, element));

        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    node.Nodes.Add(CreateTreeNode(property.Name, property.Value));
                }
                break;

            case JsonValueKind.Array:
                var index = 0;
                foreach (var item in element.EnumerateArray())
                {
                    node.Nodes.Add(CreateTreeNode($"[{index}]", item));
                    index++;
                }
                break;
        }

        return node;
    }

    private static string FormatNodeText(string name, JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Object => $"{name}: {{}}",
            JsonValueKind.Array => $"{name}: []",
            JsonValueKind.String => $"{name}: \"{element.GetString()}\"",
            JsonValueKind.Number => $"{name}: {element.GetRawText()}",
            JsonValueKind.True => $"{name}: true",
            JsonValueKind.False => $"{name}: false",
            JsonValueKind.Null => $"{name}: null",
            _ => $"{name}: {element.GetRawText()}"
        };
    }
}
