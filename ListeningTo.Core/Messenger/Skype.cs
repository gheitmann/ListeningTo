using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace ListeningTo.Core.Messenger
{
  public class Skype
  {
    public const string DEFAULT_TEMPLATE = @"(music) Ich höre: %artist% - %title% [%length%] aus dem Album: %album% (music)";

    /// <summary>
    /// Delay before info is sent to skype, to prevent sending tracks which are skipped.
    /// </summary>
    private readonly TimeSpan Timeout = new TimeSpan(0, 0, 10);

    private static string newMessage = string.Empty;

    public string Template { get; set; }

    public Skype(string template)
    {
      Template = template;
    }

    #region Private Methods

    private void SetSkypeStatusMessage()
    {
      try
      {
        Type skypeType = Type.GetTypeFromProgID("Skype4COM.Skype");
        if (skypeType == null)
        {
          return;
        }
        object skype = Activator.CreateInstance(skypeType);
        object profile = skypeType.InvokeMember("CurrentUserProfile",
          System.Reflection.BindingFlags.GetProperty, null, skype, null);
        profile.GetType().InvokeMember("MoodText",
          System.Reflection.BindingFlags.SetProperty, null, profile, new object[] { newMessage });
      }
      catch (COMException)
      { }
      catch (Exception)
      { }
    }

    private void SetSkypeStatusMessageDelayed()
    {
      string tmpMessage = newMessage;
      Thread.Sleep(Timeout);

      if (!tmpMessage.Equals(newMessage)) return;

      SetSkypeStatusMessage();
    }

    #endregion

    #region Public Methods

    public void ClearInfo()
    {
      newMessage = string.Empty;
      SetSkypeStatusMessage();
    }

    public void SendInfo(PlayingInfo info)
    {
      newMessage = PlayingInfo.TranslateTemplate(Template, info);

      Thread sendingThread = new Thread(SetSkypeStatusMessageDelayed);
      sendingThread.Start();
    }

    #endregion
  }
}
