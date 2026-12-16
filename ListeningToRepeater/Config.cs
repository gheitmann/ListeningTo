using System;
using System.Windows.Forms;
using ListeningTo.Core;
using ListeningTo.Core.Messenger;

namespace ListeningToRepeater
{
  public partial class Config : Form
  {
    TestData _testData = new TestData();

    public Config()
    {
      InitializeComponent();
      Icon = IrssUtils.Win32.GetIconFromFile(Application.ExecutablePath);

      LoadSettings();
    }

    #region Settings

    private void LoadSettings()
    {
      sendToMirandaCheckBox.Checked = Program.Settings.SendToMirandaIM;
      sendToMirandaCheckBox_CheckedChanged(null, null);

      sendToSkypeCheckBox.Checked = Program.Settings.SendToSkype;
      sendToSkypeCheckBox_CheckedChanged(null, null);

      templatePanel.TemplateText = Program.Settings.SkypeMusicTemplate;
    }

    private void SaveSettings()
    {
      Program.Settings.SendToMirandaIM = sendToMirandaCheckBox.Checked;

      Program.Settings.SendToSkype = sendToSkypeCheckBox.Checked;
      Program.Settings.SkypeMusicTemplate = templatePanel.TemplateText;

      Program.Settings.Save(Program.SettingsFile);
    }

    #endregion

    #region bottom buttons

    private void okButton_Click(object sender, EventArgs e)
    {
      SaveSettings();
      Close();
    }

    private void applyButton_Click(object sender, EventArgs e)
    {
      SaveSettings();
    }

    private void cancelButton_Click(object sender, EventArgs e)
    {
      Close();
    }

    #endregion

    #region Miranda settings

    private void sendToMirandaCheckBox_CheckedChanged(object sender, EventArgs e)
    {
      testMirandaButton.Enabled = sendToMirandaCheckBox.Checked;
    }

    private void testMirandaButton_Click(object sender, EventArgs e)
    {
      PlayingInfo info = _testData.GetRandomPlayingInfo();

      MirandaIM mirandaIm = new MirandaIM();
      mirandaIm.SendInfo(info);
    }

    #endregion

    #region Skype settings

    private void sendToSkypeCheckBox_CheckedChanged(object sender, EventArgs e)
    {
      testSkypeButton.Enabled = sendToSkypeCheckBox.Checked;
      skypeGroupBox.Enabled = sendToSkypeCheckBox.Checked;
    }

    private void testSkypeButton_Click(object sender, EventArgs e)
    {
      PlayingInfo info = _testData.GetRandomPlayingInfo();

      Skype skype = new Skype(templatePanel.TemplateText);
      skype.SendInfo(info);
    }

    #endregion
  }
}
