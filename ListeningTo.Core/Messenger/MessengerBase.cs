using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace ListeningTo.Core.Messenger
{
  public class MessengerBase
  {
    ////const int WM_USER = 0×400;
    //const int WM_COPYDATA = 0x4A;
    
    //const string   INI_SECTION = "MSN-WILT";
    
    //const int    TITLE_LEN     = 100;
    //const int    ALBUM_LEN     = 100;
    //const int    ARTIST_LEN    = 100;
    //const int CONTENTID_LEN = 100;

    #region Win32 API

    private struct COPYDATASTRUCT
    {
      public int dwData;
      public int cbData;
      public int lpData;
    }

    private COPYDATASTRUCT data;
    private const short WM_COPYDATA = 74;

    [DllImport("user32", EntryPoint = "SendMessageA")]
    private static extern int SendMessage(int Hwnd, int wMsg, int wParam, int lParam);

    [DllImport("user32", EntryPoint = "FindWindowExA")]
    private static extern int FindWindowEx(int hWnd1, int hWnd2, string lpsz1, string lpsz2);

    private int VarPtr(object e)
    {
      GCHandle GC = GCHandle.Alloc(e, GCHandleType.Pinned);
      int gc = GC.AddrOfPinnedObject().ToInt32();
      GC.Free();
      return gc;
    }

    #endregion

    protected void SendToMessenger(int dwData, string windowClass, PlayingInfo info)
    {
      string buffer = PlayingInfo.GetBufferString(info);

      SendToMessenger(dwData, windowClass, buffer);
    }

    //BOOL SendToMiranda(PlayingSongInfo* pSongInfo)
    protected void SendToMessenger(int dwData, string windowClass, string buffer)
    {
      //BOOL bReturn = FALSE;
      bool bReturn = false;
      //HWND hwnd = NULL;
      IntPtr hwnd = IntPtr.Zero;
      
      ////hwnd = FindWindowEx(NULL, NULL, MIRANDA_WINDOWCLASS, NULL);
      //hwnd = FindWindowEx(IntPtr.Zero, IntPtr.Zero, windowClass, IntPtr.Zero);
      ////if (hwnd == NULL)
      //if (hwnd == IntPtr.Zero)
      //  //return FALSE;
      //  return false;

      //// Sent to Miranda: 1\0QMP\0Music\0\0\0\0-858993460\0\0\00\0\0\0
      //// Original string: L"<Status>\\0<Player>\\0<Type>\\0<Title>\\0<Artist>\\0<Album>\\0<Track>\\0<Year>\\0<Genre>\\0<Length (secs)>\\0<Radio Station>\\0\\0"
      //static const WCHAR* MirandaMusicStr = L"%d\\0QMP\\0%s\\0%s\\0%s\\0%s\\0%d\\0%s\\0%s\\0%d\\0%s\\0\\0";

      //WCHAR strBuffer[4092];
      //ZeroMemory(&strBuffer, sizeof(strBuffer));
      
      //COPYDATASTRUCT cds;
      //cds.dwData = (IntPtr)100;
      //cds.lpData = MirandaMusicString;
      //cds.cbData = len + 1;
      //result = SendMessage(hWnd, WM_COPYDATA, wParam, ref cds);

      int handle = 0;

      ////// Create copy struct message
      ////COPYDATASTRUCT data;
      //COPYDATASTRUCT data;

      ////data.dwData = MIRANDA_DW_PROTECTION;
      //data.dwData = (IntPtr)MIRANDA_DW_PROTECTION;
      data.dwData = dwData;

      ////data.lpData = &strBuffer;
      //data.lpData = MirandaMusicString;
      data.lpData = VarPtr(buffer);

      ////StringCbLength(strBuffer, sizeof(strBuffer), (size_t*)&(data.cbData));
      //byte[] sarr = System.Text.Encoding.Default.GetBytes(MirandaMusicString);
      //int len = sarr.Length;
      ////data.cbData += 2; // Size in bytes incl. last wide NULL
      //data.cbData = len + 1;
      data.cbData = buffer.Length * 2;

      do
      {
        //SendMessage(hwnd, WM_COPYDATA, NULL, (LPARAM) & data);
        //int i = SendMessage(hwnd, WM_COPYDATA, IntPtr.Zero, ref data);
        //bReturn = TRUE;
        bReturn = true;

        handle = FindWindowEx(0, handle, windowClass, null);
        if ((handle > 0))
        {
          SendMessage(handle, WM_COPYDATA, 0, VarPtr(data));
        }

        //#ifndef _DEBUG
        //if (settings.bDebug) {
        //#endif
        //OutputDebugStringW(L"Sent to Miranda: ");
        //OutputDebugStringW(strBuffer);
        //OutputDebugStringW(L"\n");
        //#ifndef _DEBUG
        //}
        //#endif
      
      //} while (hwnd = FindWindowEx(NULL, hwnd, MIRANDA_WINDOWCLASS, NULL));
      //} while (hwnd == FindWindowEx(IntPtr.Zero, hwnd, MIRANDA_WINDOWCLASS, IntPtr.Zero));
      } while (handle != 0);
      
      //return bReturn;
      //return bReturn;
    }


    //[DllImport("user32.dll", SetLastError = true)]
    //private static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, IntPtr windowTitle);


    ////Used for WM_COPYDATA for string messages
    //private struct COPYDATASTRUCT
    //{
    //  public IntPtr dwData;
    //  public int cbData;
    //  [MarshalAs(UnmanagedType.LPStr)]
    //  public string lpData;
    //}

    ////For use with WM_COPYDATA and COPYDATASTRUCT
    //[DllImport("User32.dll", EntryPoint = "SendMessage")]
    //private static extern int SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, ref COPYDATASTRUCT lParam);





    //[DllImport("user32.dll", CharSet = CharSet.Auto)]
    //static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);



    //[DllImport("user32.dll", CharSet = CharSet.Auto)]
    //static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, StringBuilder lParam);
    ////If you use '[Out] StringBuilder', initialize the string builder with proper length first.

    //[DllImport("user32.dll")]
    //static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, [MarshalAs(UnmanagedType.LPStr)] string lParam);
    ////Also can add 'ref' or 'out' ahead of 'String lParam', don't use CharSet.Auto since we use MarshalAs(..) in this
    ////example.

    ////Works for unicode. One can also use CharSet = CharSet.Unicode instead of [MarshalAs(UnmanagedType.LPWStr)]
    //[DllImport("user32.dll", EntryPoint = "SendMessageW")]
    //static extern IntPtr SendMessageW(IntPtr hWnd, UInt32 Msg, IntPtr wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);







    // //   if (live_activate == true) {
    // //if ((artist == "")  && (title == "")) {
    // // this.sendToImClient("now-playing-x-live-messenger.exe", "\\0Music\\01\\0\\0\\0\\0\\0\\0\\0"); }
    // // else {
    // // if (order == "artist-title") {
    // // this.sendToImClient("now-playing-x-live-messenger.exe", "\\0Music\\01\\0{0} - {1}\\0" + this.toCharRefs(artist) + "\\0" + this.toCharRefs(title) + "\\0\\0\\0");
    // // }
    // // if (order == "title-artist") {
    // // this.sendToImClient("now-playing-x-live-messenger.exe", "\\0Music\\01\\0{0} - {1}\\0" + this.toCharRefs(title) + "\\0" + this.toCharRefs(artist) + "\\0\\0\\0");
    // // }
    // // }
    // // }
      
      
    // // if (skype_activate == true) {
    // // if ((artist == "")  && (title == "")) {
    // // this.sendToImClient("now-playing-x-skype.exe", ""); }
    // // else {
    // // if (order == "artist-title") {
    // // this.sendToImClient("now-playing-x-skype.exe", this.toCharRefs(artist) + " - " + this.toCharRefs(title));
    // // }
    // // if (order == "title-artist") {
    // // this.sendToImClient("now-playing-x-skype.exe", this.toCharRefs(title) + " - " + this.toCharRefs(artist));
    // // }
    // // }
    // // }
      
    // // else {
    // //                   //this.sendToImClient("now-playing-x-live-messenger.exe", "\\0Music\\01\\0\\0\\0\\0\\0\\0\\0");
    // //                   //this.sendToImClient("now-playing-x-skype.exe", "");
    // //           }

  }
}
