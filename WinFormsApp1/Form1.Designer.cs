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
        jsonTextBox = new TextBox();
        openJsonFileDialog = new OpenFileDialog();
        SuspendLayout();
        // 
        // selectJsonFileButton
        // 
        selectJsonFileButton.Location = new Point(12, 12);
        selectJsonFileButton.Name = "selectJsonFileButton";
        selectJsonFileButton.Size = new Size(132, 32);
        selectJsonFileButton.TabIndex = 0;
        selectJsonFileButton.Text = "JSONファイルを開く";
        selectJsonFileButton.UseVisualStyleBackColor = true;
        selectJsonFileButton.Click += selectJsonFileButton_Click;
        // 
        // filePathTextBox
        // 
        filePathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        filePathTextBox.Location = new Point(150, 16);
        filePathTextBox.Name = "filePathTextBox";
        filePathTextBox.ReadOnly = true;
        filePathTextBox.Size = new Size(638, 23);
        filePathTextBox.TabIndex = 1;
        // 
        // jsonTextBox
        // 
        jsonTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        jsonTextBox.Font = new Font("Cascadia Mono", 10F);
        jsonTextBox.Location = new Point(12, 56);
        jsonTextBox.Multiline = true;
        jsonTextBox.Name = "jsonTextBox";
        jsonTextBox.ReadOnly = true;
        jsonTextBox.ScrollBars = ScrollBars.Both;
        jsonTextBox.Size = new Size(776, 382);
        jsonTextBox.TabIndex = 2;
        jsonTextBox.WordWrap = false;
        // 
        // openJsonFileDialog
        // 
        openJsonFileDialog.DefaultExt = "json";
        openJsonFileDialog.Filter = "JSON ファイル (*.json)|*.json|すべてのファイル (*.*)|*.*";
        openJsonFileDialog.Title = "JSONファイルを選択";
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(jsonTextBox);
        Controls.Add(filePathTextBox);
        Controls.Add(selectJsonFileButton);
        Text = "Form1";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button selectJsonFileButton;
    private TextBox filePathTextBox;
    private TextBox jsonTextBox;
    private OpenFileDialog openJsonFileDialog;
}
