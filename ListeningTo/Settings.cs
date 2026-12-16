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
using IrssUtils;
using MediaPortal.Configuration;
using Log = MediaPortal.ServiceImplementations.Log;

namespace ListeningTo
{
  internal static class Settings
  {
    #region Properties

    private const string PLUGIN_NAME = "ListeningTo";

    internal static bool SendMusic { get; set; }
    internal static bool SendVideo { get; set; }
    internal static bool SendRadio { get; set; }
    internal static bool SendTV { get; set; }
    internal static bool SendRecording { get; set; }

    internal static bool SendToMirandaIM { get; set; }
    internal static bool SendToMSN { get; set; }
    internal static bool SendToSkype { get; set; }
    internal static bool SendToOtherPC { get; set; }

    public static string ServerHost { get; set; }
    public static int ServerPort { get; set; }

    internal static bool VerboseLogging { get; set; }


    #endregion

    public static void Load()
    {
      Log.Info("{0}: Settings.Load()", PLUGIN_NAME);

      using (
        MediaPortal.Profile.Settings xmlReader =
          new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, PLUGIN_NAME + ".xml")))
      {
        SendMusic = xmlReader.GetValueAsBool(PLUGIN_NAME, "SendMusic", true);
        SendVideo = xmlReader.GetValueAsBool(PLUGIN_NAME, "SendVideo", false);
        SendRadio = xmlReader.GetValueAsBool(PLUGIN_NAME, "SendRadio", false);
        SendTV = xmlReader.GetValueAsBool(PLUGIN_NAME, "SendTV", false);
        SendRecording = xmlReader.GetValueAsBool(PLUGIN_NAME, "SendRecording", false);

        SendToMirandaIM = xmlReader.GetValueAsBool(PLUGIN_NAME, "SendToMirandaIM", true);
        SendToMSN = xmlReader.GetValueAsBool(PLUGIN_NAME, "SendToMSN", false);
        SendToSkype = xmlReader.GetValueAsBool(PLUGIN_NAME, "SendToSkype", false);
        SendToOtherPC = xmlReader.GetValueAsBool(PLUGIN_NAME, "SendToOtherPC", false);

        ServerHost = xmlReader.GetValueAsString(PLUGIN_NAME, "ServerHost", "localhost");
        ServerPort = 3000;

        VerboseLogging = xmlReader.GetValueAsBool(PLUGIN_NAME, "VerboseLogging", true);
      }
    }

    public static void Save()
    {
      Log.Info("{0}: Settings.Save()", PLUGIN_NAME);

      using (
        MediaPortal.Profile.Settings xmlWriter =
          new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, PLUGIN_NAME + ".xml")))
      {
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SendMusic", SendMusic);
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SendVideo", SendVideo);
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SendRadio", SendRadio);
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SendTV", SendTV);
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SendRecording", SendRecording);

        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SendToMirandaIM", SendToMirandaIM);
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SendToMSN", SendToMSN);
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SendToSkype", SendToSkype);
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SendToOtherPC", SendToOtherPC);

        xmlWriter.SetValue(PLUGIN_NAME, "ServerHost", ServerHost);

        xmlWriter.SetValueAsBool(PLUGIN_NAME, "VerboseLogging", VerboseLogging);
      }
    }

    public static void VerboseLog(string format, params object[] arg)
    {
      if (VerboseLogging)
        Log.Debug(PLUGIN_NAME + ": " + format, arg);
    }
    public static void VerboseLog(Exception ex)
    {
      if (VerboseLogging)
        Log.Error(ex);
      else
        Log.Error(PLUGIN_NAME + " ERROR: {0}", ex.Message);
    }
  }
}