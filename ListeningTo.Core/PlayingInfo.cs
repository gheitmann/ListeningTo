using System;
using System.IO;
using System.Xml.Serialization;
using IrssUtils;

namespace ListeningTo.Core
{
  public class PlayingInfo
  {
    public PlayingInfo()
    {
      Playing = false;
      Type = "Music";

      Length = new TimeSpan(0, 0, 0);
      TrackNumber = 0;

      Title = string.Empty;
      Artist = string.Empty;
      Album = string.Empty;

      Year = string.Empty;
      Genre = string.Empty;

      RadioStationName = string.Empty;

      //strWmContentId = string.Empty;
    }

    #region Public Properties

    //int nCommand;     // 0-stopped, 1-playing
    public bool Playing { get; set; }

    //int nLength;      // Song length
    // Public Property - XmlIgnore as it doesn't serialize anyway
    [XmlIgnore]
    public TimeSpan Length { get; set; }
    // Pretend property for serialization
    [XmlElement("Length")]
    public long LengthTicks
    {
      get { return Length.Ticks; }
      set { Length = new TimeSpan(value); }
    }


    //int nTrackNumber;
    public int TrackNumber { get; set; }

    //QString strType;  // Music, Video, Radio
    public string Type { get; set; }

    //QString strTitle;
    public string Title { get; set; }
    //QString strArtist;
    public string Artist { get; set; }
    //QString strAlbum;
    public string Album { get; set; }

    //QString strYear;
    public string Year { get; set; }
    //QString strGenre;
    public string Genre { get; set; }

    //QString strRadioStationName;
    public string RadioStationName { get; set; }

    //QString strWmContentId; // MSN specific
    //public string strWmContentId { get; set; }

    #endregion

    #region Public Methods

    public string Serialize()
    {
      // Insert code to set properties and fields of the object.
      XmlSerializer mySerializer = new XmlSerializer(typeof (PlayingInfo));
      // To write to a file, create a StreamWriter object.
      StringWriter myWriter = new StringWriter();
      mySerializer.Serialize(myWriter, this);

      string ret = myWriter.ToString();
      myWriter.Close();

      return ret;
    }

    public static PlayingInfo Deserialize(string input)
    {
      try
      {
        // Constructs an instance of the XmlSerializer with the type
        // of object that is being deserialized.
        XmlSerializer mySerializer = new XmlSerializer(typeof(PlayingInfo));
        // To read the file, creates a FileStream.
        StringReader myFileStream = new StringReader(input);

        // Calls the Deserialize method and casts to the object type.
        PlayingInfo playingInfo = (PlayingInfo)mySerializer.Deserialize(myFileStream);
        myFileStream.Close();

        return playingInfo;
      }
      catch (Exception ex)
      {
        return new PlayingInfo() {RadioStationName = ex.ToString()};
      }
    }

    #endregion

    #region Static Methods

    public static string GetBufferString(PlayingInfo songInfo)
    {
      string buffer = string.Empty;

      //if (pSongInfo->nCommand == 1)
      if (songInfo.Playing)
      {
        //StringCbPrintf(strBuffer, sizeof(strBuffer), MirandaMusicStr, 
        //  pSongInfo->nCommand, pSongInfo->strType.GetUnicode(), pSongInfo->strTitle.GetUnicode(), 
        //  pSongInfo->strArtist.GetUnicode(), pSongInfo->strAlbum.GetUnicode(), pSongInfo->nTrackNumber,
        //  pSongInfo->strYear.GetUnicode(), pSongInfo->strGenre.GetUnicode(), pSongInfo->nLength, pSongInfo->strRadioStationName.GetUnicode()
        //  );
        buffer = (songInfo.Playing ? "1" : "0")
                 + "\\0" + Constants.PLAYER_ID
                 + "\\0" + songInfo.Type
                 + "\\0" + songInfo.Title
                 + "\\0" + songInfo.Artist
                 + "\\0" + songInfo.Album
                 + "\\0" + songInfo.TrackNumber
                 + "\\0" + songInfo.Year
                 + "\\0" + songInfo.Genre
                 + "\\0" + (int)songInfo.Length.TotalSeconds
                 + "\\0" + songInfo.RadioStationName
                 + "\\0\\0";
      }
      //else
      else
      {
        //StringCbCopy(strBuffer, sizeof(strBuffer), L"0\\0\\0\\0\\0\\0\\0\\0\\0\\0\\0\\0\\0");
        buffer = Constants.ClearingBuffer;
      }

      return buffer;
    }

    public static string TranslateTemplate(string templateText, PlayingInfo info)
    {
      string newText = templateText;

      newText = newText.Replace(Constants.VARIABLES_ARTIST, info.Artist);
      newText = newText.Replace(Constants.VARIABLES_TITLE, info.Title);
      newText = newText.Replace(Constants.VARIABLES_ALBUM, info.Album);

      newText = newText.Replace(Constants.VARIABLES_GENRE, info.Genre);
      newText = newText.Replace(Constants.VARIABLES_LENGTH,
                                String.Format("{0}:{1:D2}", (int)info.Length.TotalMinutes, info.Length.Seconds));
      newText = newText.Replace(Constants.VARIABLES_TRACK, info.TrackNumber.ToString());
      newText = newText.Replace(Constants.VARIABLES_YEAR, info.Year);

      return newText;
    }

    #endregion
  } 
}
