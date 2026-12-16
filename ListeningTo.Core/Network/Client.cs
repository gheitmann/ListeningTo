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
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using IrssUtils;

namespace ListeningTo.Core.Network
{
  public class Client
  {
    public string ServerHost { get; set; }
    public int ServerPort { get; set; }

    public Client(string serverHost, int serverPort)
    {
      ServerHost = serverHost;
      ServerPort = serverPort;
    }

    private void SendData(object param)
    {
      PlayingInfo info = param as PlayingInfo;
      if (info == null) return;

      try
      {
        string bufferString = info.Serialize();

        TcpClient client = new TcpClient();

        IPAddress serverIp = IrssUtils.Network.GetIPFromName(ServerHost);
        IPEndPoint serverEndPoint = new IPEndPoint(serverIp, ServerPort);

        try
        {
          client.Connect(serverEndPoint);
        }
        catch (Exception ex)
        {
          //Settings.VerboseLog(ex);
        }

        NetworkStream clientStream = client.GetStream();

        UnicodeEncoding encoder = new UnicodeEncoding();
        byte[] buffer = encoder.GetBytes(bufferString);

        clientStream.Write(buffer, 0, buffer.Length);
        clientStream.Flush();
      }
      catch (Exception ex)
      {
        //Settings.VerboseLog(ex);
      }
    }

    public void ClearInfo()
    {
      Thread sendingThread = new Thread(new ParameterizedThreadStart(SendData));

      sendingThread.Start(new PlayingInfo());
    }

    public void SendInfo(PlayingInfo info)
    {
      Thread sendingThread = new Thread(new ParameterizedThreadStart(SendData));
      sendingThread.Start(info);
    }
  }
}
