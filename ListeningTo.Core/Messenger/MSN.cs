using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ListeningTo.Core.Messenger
{
  public class MSN : MessengerBase
  {
    #region Constants

    private const string MSN_WINDOWCLASS = "MsnMsgrUIManager";
    private const int MSN_DW = 0x0547;

    #endregion

    #region Public Methods

    public void ClearInfo()
    {
      SendToMessenger(MSN_DW, MSN_WINDOWCLASS, Constants.ClearingBuffer);
    }

    public void SendInfo(string buffer)
    {
      SendToMessenger(MSN_DW, MSN_WINDOWCLASS, buffer);
    }

    public void SendInfo(PlayingInfo info)
    {
      SendToMessenger(MSN_DW, MSN_WINDOWCLASS, info);
    }

    #endregion
  }
}
