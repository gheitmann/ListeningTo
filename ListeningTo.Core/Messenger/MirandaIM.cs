using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ListeningTo.Core.Messenger
{
  public class MirandaIM : MessengerBase
  {
    #region Constants

    private const string MIRANDA_WINDOWCLASS = "Miranda.ListeningTo";
    private const int MIRANDA_DW_PROTECTION = 0x8754;

    #endregion

    #region Public Methods

    public void ClearInfo()
    {
      SendToMessenger(MIRANDA_DW_PROTECTION, MIRANDA_WINDOWCLASS, Constants.ClearingBuffer);
    }

    public void SendInfo(string buffer)
    {
      SendToMessenger(MIRANDA_DW_PROTECTION, MIRANDA_WINDOWCLASS, buffer);
    }

    public void SendInfo(PlayingInfo info)
    {
      SendToMessenger(MIRANDA_DW_PROTECTION, MIRANDA_WINDOWCLASS, info);
    }

    #endregion
  }
}
