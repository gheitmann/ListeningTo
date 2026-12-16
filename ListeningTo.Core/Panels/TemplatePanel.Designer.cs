namespace ListeningTo.Core.Panels
{
  partial class TemplatePanel
  {
    /// <summary> 
    /// Erforderliche Designervariable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Verwendete Ressourcen bereinigen.
    /// </summary>
    /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Vom Komponenten-Designer generierter Code

    /// <summary> 
    /// Erforderliche Methode für die Designerunterstützung. 
    /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
    /// </summary>
    private void InitializeComponent()
    {
      this.groupBox3 = new System.Windows.Forms.GroupBox();
      this.movieIconButton = new System.Windows.Forms.Button();
      this.musicIconButton = new System.Windows.Forms.Button();
      this.genreButton = new System.Windows.Forms.Button();
      this.lengthButton = new System.Windows.Forms.Button();
      this.trackButton = new System.Windows.Forms.Button();
      this.yearButton = new System.Windows.Forms.Button();
      this.albumButton = new System.Windows.Forms.Button();
      this.titleButton = new System.Windows.Forms.Button();
      this.artistButton = new System.Windows.Forms.Button();
      this.label2 = new System.Windows.Forms.Label();
      this.label1 = new System.Windows.Forms.Label();
      this.previewTextBox = new System.Windows.Forms.TextBox();
      this.templateTextBox = new System.Windows.Forms.TextBox();
      this.groupBox3.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBox3
      // 
      this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.groupBox3.Controls.Add(this.movieIconButton);
      this.groupBox3.Controls.Add(this.musicIconButton);
      this.groupBox3.Controls.Add(this.genreButton);
      this.groupBox3.Controls.Add(this.lengthButton);
      this.groupBox3.Controls.Add(this.trackButton);
      this.groupBox3.Controls.Add(this.yearButton);
      this.groupBox3.Controls.Add(this.albumButton);
      this.groupBox3.Controls.Add(this.titleButton);
      this.groupBox3.Controls.Add(this.artistButton);
      this.groupBox3.Location = new System.Drawing.Point(3, 3);
      this.groupBox3.Name = "groupBox3";
      this.groupBox3.Size = new System.Drawing.Size(425, 83);
      this.groupBox3.TabIndex = 12;
      this.groupBox3.TabStop = false;
      this.groupBox3.Text = "Available variables";
      // 
      // movieIconButton
      // 
      this.movieIconButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.movieIconButton.Location = new System.Drawing.Point(285, 44);
      this.movieIconButton.Name = "movieIconButton";
      this.movieIconButton.Size = new System.Drawing.Size(30, 30);
      this.movieIconButton.TabIndex = 14;
      this.movieIconButton.UseVisualStyleBackColor = true;
      this.movieIconButton.Click += new System.EventHandler(this.InsertVariable);
      // 
      // musicIconButton
      // 
      this.musicIconButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.musicIconButton.Location = new System.Drawing.Point(249, 44);
      this.musicIconButton.Name = "musicIconButton";
      this.musicIconButton.Size = new System.Drawing.Size(30, 30);
      this.musicIconButton.TabIndex = 13;
      this.musicIconButton.UseVisualStyleBackColor = true;
      this.musicIconButton.Click += new System.EventHandler(this.InsertVariable);
      // 
      // genreButton
      // 
      this.genreButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.genreButton.Location = new System.Drawing.Point(168, 48);
      this.genreButton.Name = "genreButton";
      this.genreButton.Size = new System.Drawing.Size(75, 23);
      this.genreButton.TabIndex = 12;
      this.genreButton.Text = "Genre";
      this.genreButton.UseVisualStyleBackColor = true;
      this.genreButton.Click += new System.EventHandler(this.InsertVariable);
      // 
      // lengthButton
      // 
      this.lengthButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.lengthButton.Location = new System.Drawing.Point(87, 48);
      this.lengthButton.Name = "lengthButton";
      this.lengthButton.Size = new System.Drawing.Size(75, 23);
      this.lengthButton.TabIndex = 11;
      this.lengthButton.Text = "Length";
      this.lengthButton.UseVisualStyleBackColor = true;
      this.lengthButton.Click += new System.EventHandler(this.InsertVariable);
      // 
      // trackButton
      // 
      this.trackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.trackButton.Location = new System.Drawing.Point(6, 48);
      this.trackButton.Name = "trackButton";
      this.trackButton.Size = new System.Drawing.Size(75, 23);
      this.trackButton.TabIndex = 10;
      this.trackButton.Text = "Track";
      this.trackButton.UseVisualStyleBackColor = true;
      this.trackButton.Click += new System.EventHandler(this.InsertVariable);
      // 
      // yearButton
      // 
      this.yearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.yearButton.Location = new System.Drawing.Point(249, 19);
      this.yearButton.Name = "yearButton";
      this.yearButton.Size = new System.Drawing.Size(75, 23);
      this.yearButton.TabIndex = 9;
      this.yearButton.Text = "Year";
      this.yearButton.UseVisualStyleBackColor = true;
      this.yearButton.Click += new System.EventHandler(this.InsertVariable);
      // 
      // albumButton
      // 
      this.albumButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.albumButton.Location = new System.Drawing.Point(168, 19);
      this.albumButton.Name = "albumButton";
      this.albumButton.Size = new System.Drawing.Size(75, 23);
      this.albumButton.TabIndex = 8;
      this.albumButton.Text = "Album";
      this.albumButton.UseVisualStyleBackColor = true;
      this.albumButton.Click += new System.EventHandler(this.InsertVariable);
      // 
      // titleButton
      // 
      this.titleButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.titleButton.Location = new System.Drawing.Point(87, 19);
      this.titleButton.Name = "titleButton";
      this.titleButton.Size = new System.Drawing.Size(75, 23);
      this.titleButton.TabIndex = 7;
      this.titleButton.Text = "Title";
      this.titleButton.UseVisualStyleBackColor = true;
      this.titleButton.Click += new System.EventHandler(this.InsertVariable);
      // 
      // artistButton
      // 
      this.artistButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.artistButton.Location = new System.Drawing.Point(6, 19);
      this.artistButton.Name = "artistButton";
      this.artistButton.Size = new System.Drawing.Size(75, 23);
      this.artistButton.TabIndex = 6;
      this.artistButton.Text = "Artist";
      this.artistButton.UseVisualStyleBackColor = true;
      this.artistButton.Click += new System.EventHandler(this.InsertVariable);
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(0, 119);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(48, 13);
      this.label2.TabIndex = 11;
      this.label2.Text = "Preview:";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(0, 93);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(54, 13);
      this.label1.TabIndex = 10;
      this.label1.Text = "Template:";
      // 
      // previewTextBox
      // 
      this.previewTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.previewTextBox.Location = new System.Drawing.Point(60, 116);
      this.previewTextBox.Multiline = true;
      this.previewTextBox.Name = "previewTextBox";
      this.previewTextBox.ReadOnly = true;
      this.previewTextBox.Size = new System.Drawing.Size(368, 42);
      this.previewTextBox.TabIndex = 9;
      // 
      // templateTextBox
      // 
      this.templateTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.templateTextBox.Location = new System.Drawing.Point(60, 90);
      this.templateTextBox.Name = "templateTextBox";
      this.templateTextBox.Size = new System.Drawing.Size(368, 20);
      this.templateTextBox.TabIndex = 8;
      this.templateTextBox.TextChanged += new System.EventHandler(this.templateTextBox_TextChanged);
      // 
      // TemplatePanel
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.groupBox3);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.previewTextBox);
      this.Controls.Add(this.templateTextBox);
      this.Name = "TemplatePanel";
      this.Size = new System.Drawing.Size(431, 162);
      this.groupBox3.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.GroupBox groupBox3;
    private System.Windows.Forms.Button movieIconButton;
    private System.Windows.Forms.Button musicIconButton;
    private System.Windows.Forms.Button genreButton;
    private System.Windows.Forms.Button lengthButton;
    private System.Windows.Forms.Button trackButton;
    private System.Windows.Forms.Button yearButton;
    private System.Windows.Forms.Button albumButton;
    private System.Windows.Forms.Button titleButton;
    private System.Windows.Forms.Button artistButton;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox previewTextBox;
    private System.Windows.Forms.TextBox templateTextBox;
  }
}
