namespace ListeningTo
{
  partial class ListeningToConfig
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.components = new System.ComponentModel.Container();
      this.cancelButton = new System.Windows.Forms.Button();
      this.okButton = new System.Windows.Forms.Button();
      this.verboseLoggingCheckBox = new System.Windows.Forms.CheckBox();
      this.groupBoxRatings = new System.Windows.Forms.GroupBox();
      this.SendRecording = new System.Windows.Forms.CheckBox();
      this.SendTV = new System.Windows.Forms.CheckBox();
      this.SendRadio = new System.Windows.Forms.CheckBox();
      this.SendVideo = new System.Windows.Forms.CheckBox();
      this.SendMusic = new System.Windows.Forms.CheckBox();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.testOtherPCbutton = new System.Windows.Forms.Button();
      this.comboBox1 = new System.Windows.Forms.ComboBox();
      this.SendToOtherPC = new System.Windows.Forms.CheckBox();
      this.SendToMSN = new System.Windows.Forms.CheckBox();
      this.SendToMiranda = new System.Windows.Forms.CheckBox();
      this.toolTip = new System.Windows.Forms.ToolTip(this.components);
      this.groupBoxRatings.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // cancelButton
      // 
      this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.cancelButton.Location = new System.Drawing.Point(308, 183);
      this.cancelButton.Name = "cancelButton";
      this.cancelButton.Size = new System.Drawing.Size(75, 23);
      this.cancelButton.TabIndex = 58;
      this.cancelButton.Text = "Cancel";
      this.cancelButton.UseVisualStyleBackColor = true;
      this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
      // 
      // okButton
      // 
      this.okButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.okButton.Location = new System.Drawing.Point(227, 183);
      this.okButton.Name = "okButton";
      this.okButton.Size = new System.Drawing.Size(75, 23);
      this.okButton.TabIndex = 59;
      this.okButton.Text = "OK";
      this.okButton.UseVisualStyleBackColor = true;
      this.okButton.Click += new System.EventHandler(this.okButton_Click);
      // 
      // verboseLoggingCheckBox
      // 
      this.verboseLoggingCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.verboseLoggingCheckBox.AutoSize = true;
      this.verboseLoggingCheckBox.Location = new System.Drawing.Point(12, 187);
      this.verboseLoggingCheckBox.Name = "verboseLoggingCheckBox";
      this.verboseLoggingCheckBox.Size = new System.Drawing.Size(106, 17);
      this.verboseLoggingCheckBox.TabIndex = 65;
      this.verboseLoggingCheckBox.Text = "Verbose Logging";
      this.verboseLoggingCheckBox.UseVisualStyleBackColor = true;
      // 
      // groupBoxRatings
      // 
      this.groupBoxRatings.Controls.Add(this.SendRecording);
      this.groupBoxRatings.Controls.Add(this.SendTV);
      this.groupBoxRatings.Controls.Add(this.SendRadio);
      this.groupBoxRatings.Controls.Add(this.SendVideo);
      this.groupBoxRatings.Controls.Add(this.SendMusic);
      this.groupBoxRatings.Location = new System.Drawing.Point(12, 12);
      this.groupBoxRatings.Name = "groupBoxRatings";
      this.groupBoxRatings.Size = new System.Drawing.Size(147, 154);
      this.groupBoxRatings.TabIndex = 67;
      this.groupBoxRatings.TabStop = false;
      this.groupBoxRatings.Text = "Send info when playing...";
      // 
      // SendRecording
      // 
      this.SendRecording.AutoSize = true;
      this.SendRecording.Enabled = false;
      this.SendRecording.Location = new System.Drawing.Point(9, 111);
      this.SendRecording.Name = "SendRecording";
      this.SendRecording.Size = new System.Drawing.Size(75, 17);
      this.SendRecording.TabIndex = 5;
      this.SendRecording.Text = "Recording";
      this.toolTip.SetToolTip(this.SendRecording, "not implemented, yet");
      this.SendRecording.UseVisualStyleBackColor = true;
      // 
      // SendTV
      // 
      this.SendTV.AutoSize = true;
      this.SendTV.Enabled = false;
      this.SendTV.Location = new System.Drawing.Point(9, 88);
      this.SendTV.Name = "SendTV";
      this.SendTV.Size = new System.Drawing.Size(40, 17);
      this.SendTV.TabIndex = 4;
      this.SendTV.Text = "TV";
      this.toolTip.SetToolTip(this.SendTV, "not implemented, yet");
      this.SendTV.UseVisualStyleBackColor = true;
      // 
      // SendRadio
      // 
      this.SendRadio.AutoSize = true;
      this.SendRadio.Enabled = false;
      this.SendRadio.Location = new System.Drawing.Point(9, 65);
      this.SendRadio.Name = "SendRadio";
      this.SendRadio.Size = new System.Drawing.Size(54, 17);
      this.SendRadio.TabIndex = 3;
      this.SendRadio.Text = "Radio";
      this.toolTip.SetToolTip(this.SendRadio, "not implemented, yet");
      this.SendRadio.UseVisualStyleBackColor = true;
      // 
      // SendVideo
      // 
      this.SendVideo.AutoSize = true;
      this.SendVideo.Enabled = false;
      this.SendVideo.Location = new System.Drawing.Point(9, 42);
      this.SendVideo.Name = "SendVideo";
      this.SendVideo.Size = new System.Drawing.Size(53, 17);
      this.SendVideo.TabIndex = 2;
      this.SendVideo.Text = "Video";
      this.toolTip.SetToolTip(this.SendVideo, "not implemented, yet");
      this.SendVideo.UseVisualStyleBackColor = true;
      // 
      // SendMusic
      // 
      this.SendMusic.AutoSize = true;
      this.SendMusic.Location = new System.Drawing.Point(9, 19);
      this.SendMusic.Name = "SendMusic";
      this.SendMusic.Size = new System.Drawing.Size(54, 17);
      this.SendMusic.TabIndex = 0;
      this.SendMusic.Text = "Music";
      this.SendMusic.UseVisualStyleBackColor = true;
      // 
      // groupBox1
      // 
      this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.groupBox1.Controls.Add(this.testOtherPCbutton);
      this.groupBox1.Controls.Add(this.comboBox1);
      this.groupBox1.Controls.Add(this.SendToOtherPC);
      this.groupBox1.Controls.Add(this.SendToMSN);
      this.groupBox1.Controls.Add(this.SendToMiranda);
      this.groupBox1.Location = new System.Drawing.Point(165, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(218, 154);
      this.groupBox1.TabIndex = 68;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Send info to...";
      // 
      // testOtherPCbutton
      // 
      this.testOtherPCbutton.Location = new System.Drawing.Point(167, 61);
      this.testOtherPCbutton.Name = "testOtherPCbutton";
      this.testOtherPCbutton.Size = new System.Drawing.Size(40, 23);
      this.testOtherPCbutton.TabIndex = 5;
      this.testOtherPCbutton.Text = "Test";
      this.testOtherPCbutton.UseVisualStyleBackColor = true;
      this.testOtherPCbutton.Click += new System.EventHandler(this.testOtherPCbutton_Click);
      // 
      // comboBox1
      // 
      this.comboBox1.FormattingEnabled = true;
      this.comboBox1.Location = new System.Drawing.Point(29, 86);
      this.comboBox1.Name = "comboBox1";
      this.comboBox1.Size = new System.Drawing.Size(178, 21);
      this.comboBox1.TabIndex = 4;
      this.toolTip.SetToolTip(this.comboBox1, "Choose the computer\'s name here. If it is not listed, you can type it manually.\r\n" +
              "It is also possible to use the IP address instead of the computer\'s name.");
      // 
      // SendToOtherPC
      // 
      this.SendToOtherPC.AutoSize = true;
      this.SendToOtherPC.Location = new System.Drawing.Point(9, 65);
      this.SendToOtherPC.Name = "SendToOtherPC";
      this.SendToOtherPC.Size = new System.Drawing.Size(152, 17);
      this.SendToOtherPC.TabIndex = 3;
      this.SendToOtherPC.Text = "other computer in network:";
      this.toolTip.SetToolTip(this.SendToOtherPC, "If enabled, the info is sent to an other computer in your local network.\r\nThe \'Li" +
              "steningTo Repeater\' must be running on the other computer.");
      this.SendToOtherPC.UseVisualStyleBackColor = true;
      this.SendToOtherPC.CheckedChanged += new System.EventHandler(this.SendToOtherPC_CheckedChanged);
      // 
      // SendToMSN
      // 
      this.SendToMSN.AutoSize = true;
      this.SendToMSN.Enabled = false;
      this.SendToMSN.Location = new System.Drawing.Point(9, 42);
      this.SendToMSN.Name = "SendToMSN";
      this.SendToMSN.Size = new System.Drawing.Size(50, 17);
      this.SendToMSN.TabIndex = 2;
      this.SendToMSN.Text = "MSN";
      this.toolTip.SetToolTip(this.SendToMSN, "not implemented, yet\r\nIf enabled, the info is sent to MSN Messanger, which is run" +
              "ning on this PC.");
      this.SendToMSN.UseVisualStyleBackColor = true;
      // 
      // SendToMiranda
      // 
      this.SendToMiranda.AutoSize = true;
      this.SendToMiranda.Location = new System.Drawing.Point(9, 19);
      this.SendToMiranda.Name = "SendToMiranda";
      this.SendToMiranda.Size = new System.Drawing.Size(76, 17);
      this.SendToMiranda.TabIndex = 0;
      this.SendToMiranda.Text = "MirandaIM";
      this.toolTip.SetToolTip(this.SendToMiranda, "If enabled, the info is sent to MirandaIM, which is running on this PC.");
      this.SendToMiranda.UseVisualStyleBackColor = true;
      // 
      // MusicBrainzRatingConfig
      // 
      this.AcceptButton = this.okButton;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.cancelButton;
      this.ClientSize = new System.Drawing.Size(395, 214);
      this.Controls.Add(this.groupBox1);
      this.Controls.Add(this.groupBoxRatings);
      this.Controls.Add(this.verboseLoggingCheckBox);
      this.Controls.Add(this.okButton);
      this.Controls.Add(this.cancelButton);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "MusicBrainzRatingConfig";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "ListeningTo configuration";
      this.groupBoxRatings.ResumeLayout(false);
      this.groupBoxRatings.PerformLayout();
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button cancelButton;
    private System.Windows.Forms.Button okButton;
    private System.Windows.Forms.CheckBox verboseLoggingCheckBox;
    private System.Windows.Forms.GroupBox groupBoxRatings;
    private System.Windows.Forms.CheckBox SendMusic;
    private System.Windows.Forms.CheckBox SendRadio;
    private System.Windows.Forms.CheckBox SendVideo;
    private System.Windows.Forms.CheckBox SendTV;
    private System.Windows.Forms.CheckBox SendRecording;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.CheckBox SendToMSN;
    private System.Windows.Forms.CheckBox SendToMiranda;
    private System.Windows.Forms.ComboBox comboBox1;
    private System.Windows.Forms.CheckBox SendToOtherPC;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.Button testOtherPCbutton;
  }
}