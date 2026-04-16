using System.Text.Json;

namespace WinFormsApp1;

public partial class Form1 : Form
{
    private JsonElement? currentJsonRoot;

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
            currentJsonRoot = document.RootElement.Clone();

            filePathTextBox.Text = openJsonFileDialog.FileName;
            jsonTextBox.Text = JsonSerializer.Serialize(document.RootElement, new JsonSerializerOptions
            {
                WriteIndented = true,
            });
            ApplyTreeFilter();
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

    private void searchTextBox_TextChanged(object sender, EventArgs e)
    {
        ApplyTreeFilter();
    }

    private void excludeTextBox_TextChanged(object sender, EventArgs e)
    {
        ApplyTreeFilter();
    }

    private void ApplyTreeFilter()
    {
        if (!currentJsonRoot.HasValue)
        {
            jsonTreeView.Nodes.Clear();
            return;
        }

        var filterTerms = searchTextBox.Text
            .Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var excludeTerms = excludeTextBox.Text
            .Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        jsonTreeView.BeginUpdate();
        jsonTreeView.Nodes.Clear();

        var rootNode = TryCreateFilteredTreeNode("root", currentJsonRoot.Value, filterTerms, excludeTerms);
        if (rootNode is not null)
        {
            jsonTreeView.Nodes.Add(rootNode);
            if (filterTerms.Length == 0 && excludeTerms.Length == 0)
            {
                rootNode.Expand();
            }
            else
            {
                rootNode.ExpandAll();
            }
        }

        jsonTreeView.EndUpdate();
    }

    private static TreeNode? TryCreateFilteredTreeNode(string name, JsonElement element, string[] filterTerms, string[] excludeTerms, bool includeDescendants = false)
    {
        if (!string.Equals(name, "root", StringComparison.Ordinal) && MatchesPropertyName(name, excludeTerms))
        {
            return null;
        }

        var nodeText = FormatNodeText(name, element);
        var node = new TreeNode(nodeText);
        var matchesCurrentNode = includeDescendants || filterTerms.Length == 0 || MatchesPropertyName(name, filterTerms);
        var includeChildren = includeDescendants || filterTerms.Length == 0 ||
            (matchesCurrentNode && element.ValueKind is JsonValueKind.Object or JsonValueKind.Array);

        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    var childNode = TryCreateFilteredTreeNode(property.Name, property.Value, filterTerms, excludeTerms, includeChildren);
                    if (childNode is not null)
                    {
                        node.Nodes.Add(childNode);
                    }
                }
                break;

            case JsonValueKind.Array:
                var index = 0;
                foreach (var item in element.EnumerateArray())
                {
                    var childNode = TryCreateFilteredTreeNode($"[{index}]", item, filterTerms, excludeTerms, includeChildren);
                    if (childNode is not null)
                    {
                        node.Nodes.Add(childNode);
                    }

                    index++;
                }
                break;
        }

        return matchesCurrentNode || node.Nodes.Count > 0 ? node : null;
    }

    private static bool MatchesPropertyName(string name, string[] filterTerms)
    {
        return filterTerms.Any(term => string.Equals(name, term, StringComparison.CurrentCultureIgnoreCase));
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
