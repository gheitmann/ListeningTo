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
using System.IO;
using ListeningTo.Core;
using ListeningTo.Core.Messenger;
using ListeningTo.Core.Network;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
using MediaPortal.Player;

namespace ListeningTo
{
  [PluginIcons("ListeningTo.img.ListeningTo_enabled.png", "ListeningTo.img.ListeningTo_disabled.png")]
  public class ListeningTo : IPlugin, ISetupForm
  {
    #region Action handlers

    void g_Player_PlayBackStarted(g_Player.MediaType type, string filename)
    {
      PlayingInfo info = new PlayingInfo();

      switch (type)
      {
        case g_Player.MediaType.Music:
          {
            if (!Settings.SendMusic) return;

            info = GetMusicInfo(filename);
          }
          break;
        case g_Player.MediaType.Video:
          {
            if (!Settings.SendVideo) return;

            info = GetVideoInfo(filename);
            info.Type = "Video";
          }
          break;
        case g_Player.MediaType.Radio:
          {
            if (!Settings.SendRadio) return;

            info = GetVideoInfo(filename);
            info.Type = "Radio";
          }
          break;
        case g_Player.MediaType.TV:
          {
            if (!Settings.SendTV) return;

            info = GetVideoInfo(filename);
            info.Type = "TV";
          }
          break;
        case g_Player.MediaType.Recording:
          {
            if (!Settings.SendRecording) return;

            info = GetVideoInfo(filename);
            info.Type = "Recording";
          }
          break;
        case g_Player.MediaType.Unknown:
        default:
          return;
      }

      SendInfo(info);
    }

    void g_Player_PlayBackEnded(g_Player.MediaType type, string filename)
    {
      ClearInfo();
    }

    void g_Player_PlayBackStopped(g_Player.MediaType type, int stoptime, string filename)
    {
      ClearInfo();
    }

    #endregion

    #region GetPlayingInfo

    internal static PlayingInfo GetMusicInfo(string file)
    {
      if (String.IsNullOrEmpty(file)) return null;
      Settings.VerboseLog("GetMusicInfo for {0}", file);

      PlayingInfo info = new PlayingInfo();
      info.Playing = true;
      info.Type = "Music";

      try
      {
        // Set the flag to use the standard System Encoding set by the user
        // Otherwise Latin1 is used as default, which causes characters in various languages being displayed wrong
        TagLib.ByteVector.UseBrokenLatin1Behavior = true;
        TagLib.File tag = TagLib.File.Create(file);
        if (tag == null)
        {
          Log.Warn("GetMusicInfo: No tag in file - {0}", file);
          return null;
        }

        info.Title = tag.Tag.Title;
        info.Artist = tag.Tag.FirstPerformer;
        info.Album = tag.Tag.Album;

        info.Year = tag.Tag.Year.ToString();
        info.Genre = tag.Tag.FirstGenre;

        info.TrackNumber = (int)tag.Tag.Track;
        info.Length = tag.Properties.Duration;

        //switch (tag.MimeType)
        //{
        //  case "taglib/mp3":
        //    {
        //      TagLib.Id3v2.Tag id32_tag = tag.GetTag(TagTypes.Id3v2) as TagLib.Id3v2.Tag;
        //      if (id32_tag != null)
        //      {
        //        info.Title = Tag.Title;
        //        info.Artist = id32_tag.FirstPerformer;
        //        info.Album = id32_tag.Album;

        //        info.Year = id32_tag.Year.ToString();
        //        info.Genre = id32_tag.FirstGenre;

        //        info.TrackNumber = (int)id32_tag.Track;
        //        info.Length = (int)tag.Tag.;
        //      }
        //    }
        //    break;

        //  case "taglib/ape":
        //    {
        //      TagLib.Ape.Tag apetag = tag.GetTag(TagTypes.Ape, false) as TagLib.Ape.Tag;
        //      if (apetag != null)
        //      {
        //        info.Title = apetag.Title;
        //        info.Artist = apetag.FirstPerformer;
        //        info.Album = apetag.Album;

        //        info.Year = apetag.Year.ToString();
        //        info.Genre = apetag.FirstGenre;

        //        info.TrackNumber = (int)apetag.Track;
        //        info.Length = (int)tag.Length;
        //      }
        //    }
        //    break;
        //}

        //if (String.IsNullOrEmpty(trackID))
        //{
        //  Log.Warn("GetMusicBrainzTrackID: No MusicBrainzTrackId found in file - {0}", file);
        //  return null;
        //}

        Settings.VerboseLog("GetMusicInfo: {0}", PlayingInfo.GetBufferString(info));
        Settings.VerboseLog("GetMusicInfo: {0}", info.Serialize());
        return info;
      }
      catch (Exception ex)
      {
        Log.Error(ex);
        return null;
      }
    }

    internal static PlayingInfo GetVideoInfo(string file)
    {
      PlayingInfo info = new PlayingInfo();

      info.Title = Path.GetFileNameWithoutExtension(file);

      return info;
    }

    #endregion

    #region SendPlayingInfo

    private void ClearInfo()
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

      if (Settings.SendToOtherPC)
      {
        Client client = new Client(Settings.ServerHost, Settings.ServerPort);
        client.ClearInfo();
      }
    }

    private void SendInfo(PlayingInfo info)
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
        Skype skype = new Skype(Skype.DEFAULT_TEMPLATE);
        skype.SendInfo(info);
      }

      if (Settings.SendToOtherPC)
      {
        Client client = new Client(Settings.ServerHost, Settings.ServerPort);
        client.SendInfo(info);
      }
    }

    #endregion


    #region ISetupForm Members

    /// <summary>
    /// Gets the plugin name.
    /// </summary>
    /// <returns>The plugin name.</returns>
    public string PluginName()
    {
      return "ListeningTo";
    }

    /// <summary>
    /// Gets the description of the plugin.
    /// </summary>
    /// <returns>The plugin description.</returns>
    public string Description()
    {
      return "Send ListeningTo infos from MediaPortal to Miranda.";
    }

    /// <summary>
    /// Gets the plugin author.
    /// </summary>
    /// <returns>The plugin author.</returns>
    public string Author()
    {
      return "chefkoch";
    }

    /// <summary>
    /// Shows the plugin configuration.
    /// </summary>
    public void ShowPlugin()
    {
      new ListeningToConfig().ShowDialog();
    }

    /// <summary>
    /// Determines whether this plugin can be enabled.
    /// </summary>
    /// <returns>
    /// <c>true</c> if this plugin can be enabled; otherwise, <c>false</c>.
    /// </returns>
    public bool CanEnable()
    {
      return true;
    }

    /// <summary>
    /// Gets the window id.
    /// </summary>
    /// <returns>The window id.</returns>
    public int GetWindowId()
    {
      // WindowID of windowplugin belonging to this setup
      // enter your own unique code
      return -1;
    }

    /// <summary>
    /// Defaults enabled.
    /// </summary>
    /// <returns>true if this plugin is enabled by default, otherwise false.</returns>
    public bool DefaultEnabled()
    {
      return true;
    }

    /// <summary>
    /// Determines whether this plugin has setup.
    /// </summary>
    /// <returns>
    /// <c>true</c> if this plugin has setup; otherwise, <c>false</c>.
    /// </returns>
    public bool HasSetup()
    {
      return true;
    }

    /// <summary>
    /// If the plugin should have it's own button on the main menu of Mediaportal then it
    /// should return true to this method, otherwise if it should not be on home
    /// it should return false
    /// </summary>
    /// <param name="strButtonText">text the button should have</param>
    /// <param name="strButtonImage">image for the button, or empty for default</param>
    /// <param name="strButtonImageFocus">image for the button, or empty for default</param>
    /// <param name="strPictureImage">subpicture for the button or empty for none</param>
    /// <returns>true : plugin needs it's own button on home
    /// false : plugin does not need it's own button on home</returns>
    public bool GetHome(out string strButtonText, out string strButtonImage,
                        out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = PluginName();
      strButtonImage = String.Empty;
      strButtonImageFocus = String.Empty;
      strPictureImage = String.Empty;
      return false;
    }

    #endregion

    #region IPlugin Member

    /// <summary>
    /// This method will be called by mediaportal to start your process plugin
    /// </summary>
    public void Start()
    {
      Settings.Load();

      //GUIWindowManager.OnNewAction += new OnActionHandler(GUIWindowManager_OnNewAction);
      g_Player.PlayBackStarted += new g_Player.StartedHandler(g_Player_PlayBackStarted);
      g_Player.PlayBackEnded += new g_Player.EndedHandler(g_Player_PlayBackEnded);
      g_Player.PlayBackStopped += new g_Player.StoppedHandler(g_Player_PlayBackStopped);
    }

    /// <summary>
    /// This method will be called by mediaportal to stop your process plugin
    /// </summary>
    public void Stop()
    {
      //GUIWindowManager.OnNewAction -= new OnActionHandler(GUIWindowManager_OnNewAction);
      g_Player.PlayBackStarted -= new g_Player.StartedHandler(g_Player_PlayBackStarted);
      g_Player.PlayBackEnded -= new g_Player.EndedHandler(g_Player_PlayBackEnded);
      g_Player.PlayBackStopped -= new g_Player.StoppedHandler(g_Player_PlayBackStopped);
    }

    #endregion
  }
}