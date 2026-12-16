using System;
using System.Collections.Generic;

namespace ListeningTo.Core
{
  public class TestData
  {
    #region Private Fields

    private int lastPlayingInfoIndex = -1;

    #endregion

    #region Public Properties

    public List<PlayingInfo> PlayingInfos { get; set; }

    #endregion

    public TestData()
    {
      PlayingInfos = new List<PlayingInfo>
                       {
                         new PlayingInfo
                           {
                             Playing = true,
                             Type = "Music",
                             Title = "What If",
                             Artist = "Coldplay",
                             Album = "X&Y",
                             TrackNumber = 2,
                             Year = "2005",
                             Genre = "Rock",
                             Length = new TimeSpan(0, 0, 297),
                           },
                         new PlayingInfo
                           {
                             Playing = true,
                             Type = "Music",
                             Title = "Shadow of the Day",
                             Artist = "Linkin Park",
                             Album = "Minutes to Midnight",
                             TrackNumber = 5,
                             Year = "2007",
                             Genre = "Rock",
                             Length = new TimeSpan(0, 0, 292)
                           }
                       };
    }

    public PlayingInfo GetRandomPlayingInfo()
    {
      int currentIndex;

      // choose different data from list for testing
      if (lastPlayingInfoIndex == -1)
        currentIndex = 0;
      else if (lastPlayingInfoIndex + 1 >= PlayingInfos.Count)
        currentIndex = 0;
      else
        currentIndex = lastPlayingInfoIndex + 1;

      lastPlayingInfoIndex = currentIndex;

      return PlayingInfos[currentIndex];
    }
  }
}
