using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ListeningTo.Core
{
  public class Constants
  {
    //
    public const string PLAYER_ID = "MediaPortal";
    public const string ClearingBuffer = "0\\0" + PLAYER_ID + "\\0\\0\\0\\0\\0\\0\\0\\0\\0\\0\\0";

    // generic variables
    public const string VARIABLES_ARTIST = "%artist%";
    public const string VARIABLES_TITLE = "%title%";
    public const string VARIABLES_ALBUM = "%album%";
    
    public const string VARIABLES_YEAR = "%year%";
    public const string VARIABLES_TRACK = "%track%";
    public const string VARIABLES_LENGTH = "%length%";
    public const string VARIABLES_GENRE = "%genre%";

    // skype variables
    public const string SKYPE_MUSIC_ICON = "(music)";
    public const string SKYPE_MOVIE_ICON = "(~)";

    // paths
    public static readonly string LogPath = Path.Combine(
      Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), 
      @"Team MediaPortal\MediaPortal\log\");
  }
}
