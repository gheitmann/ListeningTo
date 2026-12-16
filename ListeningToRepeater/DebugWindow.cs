using System;
using System.Windows.Forms;
using ListeningTo.Core;
using ListeningTo.Core.Network;

namespace ListeningToRepeater
{
  public partial class DebugWindow : Form
  {

    public DebugWindow()
    {
      InitializeComponent();
      Icon = IrssUtils.Win32.GetIconFromFile(Application.ExecutablePath);

      _addStatusLine += new DelegateAddStatusLine(AddStatusLine);
      Program.Server.OnDoSomething += new Server.OnDataReceived(OnDataReceived);
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
      if (e.CloseReason == CloseReason.UserClosing)
      {
        e.Cancel = true;
        this.Hide();
      }
      else
      {
        Application.ThreadException -= Application_ThreadException;
        Program.Server.OnDoSomething -= OnDataReceived;
      }
    }


    void OnDataReceived(string text)
    {
      textBox1.Invoke(_addStatusLine, text);
    }

    #region adding status lines

    void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
    {
      AddStatusLine(e.ToString());
    }

    #region Nested type: DelegateAddStatusLine

    private delegate void DelegateAddStatusLine(string status);

    #endregion
    private event DelegateAddStatusLine _addStatusLine;
    void AddStatusLine(string text)
    {
      textBox1.Text += Environment.NewLine + text + Environment.NewLine + "================================";
      textBox1.SelectionStart = textBox1.Text.Length;
      textBox1.ScrollToCaret();
    }

    #endregion

    #region Control events

    private void DebugWindow_Load(object sender, EventArgs e)
    {
      UpdateControls();
    }

    private void UpdateControls()
    {
      if (Program.Server.IsStarted)
      {
        groupBox1.Text = "Repeater is started.";
        startButton.Enabled = false;
        stopButton.Enabled = true;
      }
      else
      {
        groupBox1.Text = "Repeater is stopped.";
        startButton.Enabled = true;
        stopButton.Enabled = false;
      }
    }

    private void startButton_Click(object sender, EventArgs e)
    {
      Program.Server.Start();
      UpdateControls();
    }

    private void stopButton_Click(object sender, EventArgs e)
    {
      Program.Server.Stop();
      UpdateControls();
    }

    private void updateButton_Click(object sender, EventArgs e)
    {
      UpdateControls();
    }

    private void clearLogButton_Click(object sender, EventArgs e)
    {
      textBox1.Text = string.Empty;
    }

    #endregion
  }
}
