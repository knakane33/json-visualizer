namespace WinFormsApp1;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        selectJsonFileButton = new Button();
        filePathTextBox = new TextBox();
        contentSplitContainer = new SplitContainer();
        searchTextBox = new TextBox();
        excludeTextBox = new TextBox();
        jsonTreeView = new TreeView();
        jsonTextBox = new TextBox();
        openJsonFileDialog = new OpenFileDialog();
        ((System.ComponentModel.ISupportInitialize)contentSplitContainer).BeginInit();
        contentSplitContainer.Panel1.SuspendLayout();
        contentSplitContainer.Panel2.SuspendLayout();
        contentSplitContainer.SuspendLayout();
        SuspendLayout();
        // 
        // selectJsonFileButton
        // 
        selectJsonFileButton.Location = new Point(12, 12);
        selectJsonFileButton.Name = "selectJsonFileButton";
        selectJsonFileButton.Size = new Size(180, 32);
        selectJsonFileButton.TabIndex = 0;
        selectJsonFileButton.Text = "JSONファイルを開く";
        selectJsonFileButton.UseVisualStyleBackColor = true;
        selectJsonFileButton.Click += selectJsonFileButton_Click;
        // 
        // filePathTextBox
        // 
        filePathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        filePathTextBox.Location = new Point(198, 16);
        filePathTextBox.Name = "filePathTextBox";
        filePathTextBox.ReadOnly = true;
        filePathTextBox.Size = new Size(1390, 23);
        filePathTextBox.TabIndex = 1;
        // 
        // contentSplitContainer
        // 
        contentSplitContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        contentSplitContainer.Location = new Point(12, 56);
        contentSplitContainer.Name = "contentSplitContainer";
        // 
        // contentSplitContainer.Panel1
        // 
        contentSplitContainer.Panel1.Controls.Add(jsonTreeView);
        contentSplitContainer.Panel1.Controls.Add(excludeTextBox);
        contentSplitContainer.Panel1.Controls.Add(searchTextBox);
        // 
        // contentSplitContainer.Panel2
        // 
        contentSplitContainer.Panel2.Controls.Add(jsonTextBox);
        contentSplitContainer.Size = new Size(1576, 832);
        contentSplitContainer.SplitterDistance = 520;
        contentSplitContainer.TabIndex = 2;
        // 
        // searchTextBox
        // 
        searchTextBox.Dock = DockStyle.Top;
        searchTextBox.Location = new Point(0, 0);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "検索してフィルタ";
        searchTextBox.Size = new Size(520, 23);
        searchTextBox.TabIndex = 0;
        searchTextBox.TextChanged += searchTextBox_TextChanged;
        // 
        // excludeTextBox
        // 
        excludeTextBox.Dock = DockStyle.Top;
        excludeTextBox.Location = new Point(0, 23);
        excludeTextBox.Name = "excludeTextBox";
        excludeTextBox.PlaceholderText = "除外するプロパティ";
        excludeTextBox.Size = new Size(520, 23);
        excludeTextBox.TabIndex = 1;
        excludeTextBox.TextChanged += excludeTextBox_TextChanged;
        // 
        // jsonTreeView
        // 
        jsonTreeView.Dock = DockStyle.Fill;
        jsonTreeView.Location = new Point(0, 46);
        jsonTreeView.Name = "jsonTreeView";
        jsonTreeView.Size = new Size(520, 786);
        jsonTreeView.TabIndex = 2;
        // 
        // jsonTextBox
        // 
        jsonTextBox.Dock = DockStyle.Fill;
        jsonTextBox.Font = new Font("Cascadia Mono", 10F);
        jsonTextBox.Multiline = true;
        jsonTextBox.Name = "jsonTextBox";
        jsonTextBox.ReadOnly = true;
        jsonTextBox.ScrollBars = ScrollBars.Both;
        jsonTextBox.Size = new Size(1052, 832);
        jsonTextBox.TabIndex = 0;
        jsonTextBox.WordWrap = false;
        // 
        // openJsonFileDialog
        // 
        openJsonFileDialog.DefaultExt = "json";
        openJsonFileDialog.Filter = "JSON ファイル (*.json)|*.json|すべてのファイル (*.*)|*.*";
        openJsonFileDialog.Title = "JSONファイルを選択";
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1600, 900);
        Controls.Add(contentSplitContainer);
        Controls.Add(filePathTextBox);
        Controls.Add(selectJsonFileButton);
        Text = "Form1";
        contentSplitContainer.Panel1.ResumeLayout(false);
        contentSplitContainer.Panel2.ResumeLayout(false);
        contentSplitContainer.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)contentSplitContainer).EndInit();
        contentSplitContainer.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button selectJsonFileButton;
    private TextBox filePathTextBox;
    private SplitContainer contentSplitContainer;
    private TextBox searchTextBox;
    private TextBox excludeTextBox;
    private TreeView jsonTreeView;
    private TextBox jsonTextBox;
    private OpenFileDialog openJsonFileDialog;
}
