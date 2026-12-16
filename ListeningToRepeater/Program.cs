using System;
using System.IO;
using System.Windows.Forms;
using IrssUtils;
using ListeningTo.Core;
using ListeningTo.Core.Messenger;
using ListeningTo.Core.Network;

namespace ListeningToRepeater
{
  static class Program
  {
    #region Variables

    private static NotifyIcon _notifyIcon;
    private static ToolStripMenuItem _autorunBtn;

    private static Server _server;
    private static DebugWindow _debugWindow;

    private static RepeaterSettings _settings;

    #endregion

    #region Properties

    public static string SettingsFile
    {
      get { return Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        @"Team MediaPortal\MediaPortal\ListeningToRepeater.xml"); }
    }

    public static RepeaterSettings Settings
    {
      get { return _settings; }
    }

    public static Server Server
    {
      get { return _server; }
    }

    #endregion

    /// <summary>
    /// Der Haupteinstiegspunkt für die Anwendung.
    /// </summary>
    [STAThread]
    static void Main()
    {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);
      //Application.Run(new DebugWindow());
      //return;

      if (ProcessHelper.IsProcessAlreadyRunning()) return;

      // load settings
      _settings = RepeaterSettings.Load(Program.SettingsFile);

      // setup notify icon
      _notifyIcon = new NotifyIcon();
      _notifyIcon.ContextMenuStrip = new ContextMenuStrip();
      _notifyIcon.ContextMenuStrip.Items.Add(new ToolStripLabel("ListeningTo Repeater"));
      _notifyIcon.ContextMenuStrip.Items.Add(new ToolStripSeparator());

      _notifyIcon.ContextMenuStrip.Items.Add("Open &Configuration", Win32.GetImageFromFile(Application.ExecutablePath), ClickConfig);
      _notifyIcon.ContextMenuStrip.Items.Add("Open &Debug Window", Win32.GetImageFromFile(Application.ExecutablePath), ClickDebug);

      _autorunBtn = new ToolStripMenuItem("Autostart");
      _autorunBtn.ToolTipText = "Automatically start this tool when windows is started.";
      _autorunBtn.CheckOnClick = true;
      _autorunBtn.Checked = SystemRegistry.GetAutoRun("ListeningTo Repeater");
      _autorunBtn.CheckedChanged += new EventHandler(autorunBtn_CheckedChanged);
      _notifyIcon.ContextMenuStrip.Items.Add(_autorunBtn);
      _notifyIcon.ContextMenuStrip.Items.Add(new ToolStripSeparator());

      _notifyIcon.ContextMenuStrip.Items.Add("&Exit", null, ClickExit);
      _notifyIcon.DoubleClick += new EventHandler(ClickDebug);
      _notifyIcon.Icon = Win32.GetIconFromFile(Application.ExecutablePath);
      _notifyIcon.Text = "ListeningTo Repeater";
      _notifyIcon.Visible = true;

      // setup server
      _server = new Server();
      _server.OnDoSomething += new Server.OnDataReceived(OnDataReceived);
      _server.OnServerStopped += new Server.EventDelegate(_server_OnServerStopped);
      _server.Start();

      // setup debug window
      _debugWindow = new DebugWindow();
      _debugWindow.Show();
      _debugWindow.Hide();

      Application.Run();

      // close debug window
      _debugWindow.Close();
      _debugWindow = null;

      // close notify icon
      _notifyIcon.Visible = false;
      _notifyIcon = null;

      // close server
      _server.Stop();

      Application.Exit();
    }

    #region EventHandler

    private static void ClickDebug(object sender, EventArgs e)
    {
      _debugWindow.Show();
    }

    private static void ClickConfig(object sender, EventArgs e)
    {
      Config config = new Config();
      config.Show();
    }

    static void autorunBtn_CheckedChanged(object sender, EventArgs e)
    {
      if (_autorunBtn.Checked)
        SystemRegistry.SetAutoRun("ListeningTo Repeater", Application.ExecutablePath);
      else
        SystemRegistry.RemoveAutoRun("ListeningTo Repeater");
    }

    private static void ClickExit(object sender, EventArgs e)
    {
      Application.Exit();
    }

    private static void OnDataReceived(string text)
    {
      PlayingInfo emptyInfo = new PlayingInfo();
      if (text.Equals(emptyInfo.Serialize()))
      {
        ClearInfo();
        return;
      }

      PlayingInfo info = PlayingInfo.Deserialize(text);

      SendInfo(info);
    }

    static void _server_OnServerStopped()
    {
      ClearInfo();
    }


    private static void ClearInfo()
    {
      if (Settings.SendToMirandaIM)
      {
        MirandaIM mirandaIm = new MirandaIM();
        mirandaIm.ClearInfo();
      }

      if (Settings.SendToMSN)
      {
        MSN msn = new MSN();
        msn.ClearInfo();
      }

      if (Settings.SendToSkype)
      {
        Skype skype = new Skype(Skype.DEFAULT_TEMPLATE);
        skype.ClearInfo();
      }
    }

    private static void SendInfo(PlayingInfo info)
    {
      if (Settings.SendToMirandaIM)
      {
        MirandaIM mirandaIm = new MirandaIM();
        mirandaIm.SendInfo(info);
      }

      if (Settings.SendToMSN)
      {
        MSN msn = new MSN();
        msn.SendInfo(info);
      }

      if (Settings.SendToSkype)
      {
        Skype skype = new Skype(Settings.SkypeMusicTemplate);
        skype.SendInfo(info);
      }
    }

    #endregion
  }
}
