namespace ListeningToRepeater
{
  partial class Config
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

    #region Vom Windows Form-Designer generierter Code

    /// <summary>
    /// Erforderliche Methode für die Designerunterstützung.
    /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
    /// </summary>
    private void InitializeComponent()
    {
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.skypeGroupBox = new System.Windows.Forms.GroupBox();
      this.sendToSkypeCheckBox = new System.Windows.Forms.CheckBox();
      this.cancelButton = new System.Windows.Forms.Button();
      this.okButton = new System.Windows.Forms.Button();
      this.applyButton = new System.Windows.Forms.Button();
      this.sendToMirandaCheckBox = new System.Windows.Forms.CheckBox();
      this.templatePanel = new ListeningTo.Core.Panels.TemplatePanel();
      this.testMirandaButton = new System.Windows.Forms.Button();
      this.testSkypeButton = new System.Windows.Forms.Button();
      this.skypeGroupBox.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBox1
      // 
      this.groupBox1.Location = new System.Drawing.Point(12, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(127, 207);
      this.groupBox1.TabIndex = 0;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "media types";
      // 
      // skypeGroupBox
      // 
      this.skypeGroupBox.Controls.Add(this.templatePanel);
      this.skypeGroupBox.Location = new System.Drawing.Point(145, 37);
      this.skypeGroupBox.Name = "skypeGroupBox";
      this.skypeGroupBox.Size = new System.Drawing.Size(404, 182);
      this.skypeGroupBox.TabIndex = 1;
      this.skypeGroupBox.TabStop = false;
      // 
      // sendToSkypeCheckBox
      // 
      this.sendToSkypeCheckBox.AutoSize = true;
      this.sendToSkypeCheckBox.Location = new System.Drawing.Point(151, 35);
      this.sendToSkypeCheckBox.Name = "sendToSkypeCheckBox";
      this.sendToSkypeCheckBox.Size = new System.Drawing.Size(116, 17);
      this.sendToSkypeCheckBox.TabIndex = 0;
      this.sendToSkypeCheckBox.Text = "Send info to Skype";
      this.sendToSkypeCheckBox.UseVisualStyleBackColor = true;
      this.sendToSkypeCheckBox.CheckedChanged += new System.EventHandler(this.sendToSkypeCheckBox_CheckedChanged);
      // 
      // cancelButton
      // 
      this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.cancelButton.Location = new System.Drawing.Point(393, 317);
      this.cancelButton.Name = "cancelButton";
      this.cancelButton.Size = new System.Drawing.Size(75, 23);
      this.cancelButton.TabIndex = 2;
      this.cancelButton.Text = "Cancel";
      this.cancelButton.UseVisualStyleBackColor = true;
      this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
      // 
      // okButton
      // 
      this.okButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.okButton.Location = new System.Drawing.Point(312, 317);
      this.okButton.Name = "okButton";
      this.okButton.Size = new System.Drawing.Size(75, 23);
      this.okButton.TabIndex = 3;
      this.okButton.Text = "OK";
      this.okButton.UseVisualStyleBackColor = true;
      this.okButton.Click += new System.EventHandler(this.okButton_Click);
      // 
      // applyButton
      // 
      this.applyButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.applyButton.Location = new System.Drawing.Point(474, 317);
      this.applyButton.Name = "applyButton";
      this.applyButton.Size = new System.Drawing.Size(75, 23);
      this.applyButton.TabIndex = 4;
      this.applyButton.Text = "Apply";
      this.applyButton.UseVisualStyleBackColor = true;
      this.applyButton.Click += new System.EventHandler(this.applyButton_Click);
      // 
      // sendToMirandaCheckBox
      // 
      this.sendToMirandaCheckBox.AutoSize = true;
      this.sendToMirandaCheckBox.Location = new System.Drawing.Point(151, 12);
      this.sendToMirandaCheckBox.Name = "sendToMirandaCheckBox";
      this.sendToMirandaCheckBox.Size = new System.Drawing.Size(124, 17);
      this.sendToMirandaCheckBox.TabIndex = 5;
      this.sendToMirandaCheckBox.Text = "Send info to Miranda";
      this.sendToMirandaCheckBox.UseVisualStyleBackColor = true;
      this.sendToMirandaCheckBox.CheckedChanged += new System.EventHandler(this.sendToMirandaCheckBox_CheckedChanged);
      // 
      // templatePanel
      // 
      this.templatePanel.Dock = System.Windows.Forms.DockStyle.Fill;
      this.templatePanel.Location = new System.Drawing.Point(3, 16);
      this.templatePanel.Name = "templatePanel";
      this.templatePanel.Size = new System.Drawing.Size(398, 163);
      this.templatePanel.TabIndex = 1;
      this.templatePanel.TemplateText = "";
      // 
      // testMirandaButton
      // 
      this.testMirandaButton.Location = new System.Drawing.Point(281, 10);
      this.testMirandaButton.Name = "testMirandaButton";
      this.testMirandaButton.Size = new System.Drawing.Size(75, 19);
      this.testMirandaButton.TabIndex = 2;
      this.testMirandaButton.Text = "Test";
      this.testMirandaButton.UseVisualStyleBackColor = true;
      this.testMirandaButton.Click += new System.EventHandler(this.testMirandaButton_Click);
      // 
      // testSkypeButton
      // 
      this.testSkypeButton.Location = new System.Drawing.Point(281, 33);
      this.testSkypeButton.Name = "testSkypeButton";
      this.testSkypeButton.Size = new System.Drawing.Size(75, 19);
      this.testSkypeButton.TabIndex = 6;
      this.testSkypeButton.Text = "Test";
      this.testSkypeButton.UseVisualStyleBackColor = true;
      this.testSkypeButton.Click += new System.EventHandler(this.testSkypeButton_Click);
      // 
      // Config
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(561, 352);
      this.Controls.Add(this.testSkypeButton);
      this.Controls.Add(this.testMirandaButton);
      this.Controls.Add(this.sendToMirandaCheckBox);
      this.Controls.Add(this.applyButton);
      this.Controls.Add(this.sendToSkypeCheckBox);
      this.Controls.Add(this.okButton);
      this.Controls.Add(this.cancelButton);
      this.Controls.Add(this.skypeGroupBox);
      this.Controls.Add(this.groupBox1);
      this.Name = "Config";
      this.Text = "ListeningTo Configuration";
      this.skypeGroupBox.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.GroupBox skypeGroupBox;
    private System.Windows.Forms.CheckBox sendToSkypeCheckBox;
    private System.Windows.Forms.Button cancelButton;
    private System.Windows.Forms.Button okButton;
    private System.Windows.Forms.Button applyButton;
    private ListeningTo.Core.Panels.TemplatePanel templatePanel;
    private System.Windows.Forms.CheckBox sendToMirandaCheckBox;
    private System.Windows.Forms.Button testMirandaButton;
    private System.Windows.Forms.Button testSkypeButton;

  }
}

