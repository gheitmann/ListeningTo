#region Copyright (C) 2005-2010 Team MediaPortal

// Copyright (C) 2005-2010 Team MediaPortal
// http://www.team-mediaportal.com
// 
// MediaPortal is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// MediaPortal is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with MediaPortal. If not, see <http://www.gnu.org/licenses/>.

#endregion

using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using IrssUtils;
using ListeningTo.Core;
using ListeningTo.Core.Network;
using MediaPortal.GUI.Library;

namespace ListeningTo
{
  public partial class ListeningToConfig : Form
  {
    readonly TestData _testData = new TestData();

    public ListeningToConfig()
    {
      InitializeComponent();
      LoadSettings();

    }

    #region Settings

    private void LoadSettings()
    {
      try
      {
        Settings.Load(); ;

        SendMusic.Checked = Settings.SendMusic;
        SendVideo.Checked = Settings.SendVideo;
        SendRadio.Checked = Settings.SendRadio;
        SendTV.Checked = Settings.SendTV;
        SendRecording.Checked = Settings.SendRecording;

        SendToMiranda.Checked = Settings.SendToMirandaIM;
        SendToMSN.Checked = Settings.SendToMSN;
        SendToOtherPC.Checked = Settings.SendToOtherPC;



        //comboBoxPort.Items.Clear();
        //comboBoxPort.Items.Add("None");
        //comboBoxPort.SelectedIndex = 0;

        comboBox1.Items.Clear();
        comboBox1.Items.Add("localhost");

        List<string> networkPCs = Network.GetComputers(false);
        if (networkPCs != null)
          comboBox1.Items.AddRange(networkPCs.ToArray());

        comboBox1.Text = Settings.ServerHost;





        verboseLoggingCheckBox.Checked = Settings.VerboseLogging;
      }
      catch (Exception ex)
      {
        Log.Error(ex);
      }
    }

    private void SaveSettings()
    {
      Settings.SendMusic = SendMusic.Checked;
      Settings.SendVideo = SendVideo.Checked;
      Settings.SendRadio = SendRadio.Checked;
      Settings.SendTV = SendTV.Checked;
      Settings.SendRecording = SendRecording.Checked;

      Settings.SendToMirandaIM = SendToMiranda.Checked;
      Settings.SendToMSN = SendToMSN.Checked;
      Settings.SendToOtherPC = SendToOtherPC.Checked;

      Settings.ServerHost = comboBox1.Text;

      Settings.VerboseLogging = verboseLoggingCheckBox.Checked;
      Settings.Save();
    }

    #endregion

    #region Windows Forms events

    private void okButton_Click(object sender, EventArgs e)
    {
      SaveSettings();
      Close();
    }

    private void cancelButton_Click(object sender, EventArgs e)
    {
      Close();
    }

    private void SendToOtherPC_CheckedChanged(object sender, EventArgs e)
    {
      comboBox1.Enabled = SendToOtherPC.Checked;
      testOtherPCbutton.Enabled = SendToOtherPC.Checked;
    }

    private void testOtherPCbutton_Click(object sender, EventArgs e)
    {
      PlayingInfo info = _testData.GetRandomPlayingInfo();

      Client client = new Client(comboBox1.Text, Settings.ServerPort);
      client.SendInfo(info);
    }

    #endregion
  }
}