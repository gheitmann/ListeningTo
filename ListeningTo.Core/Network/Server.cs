using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ListeningTo.Core.Network
{
  public class Server
  {
    private TcpListener tcpListener;
    private Thread listenThread;

    public delegate void OnDataReceived(string text);
    public event OnDataReceived OnDoSomething;

    public delegate void EventDelegate();
    public event EventDelegate OnServerStarted;
    public event EventDelegate OnServerStopped;

    public Server()
    {
      this.tcpListener = new TcpListener(IPAddress.Any, 3000);
    }

    public bool IsStarted
    {
      get
      {
        if (listenThread == null) return false;

        return listenThread.IsAlive;
      }
    }

    private void ListenForClients()
    {
      this.tcpListener.Start();

      while (true)
      {
        TcpClient client;

        try
        {
          //blocks until a client has connected to the server
          client = this.tcpListener.AcceptTcpClient();
        }
        catch (SocketException)
        {
          break;
        }

        //create a thread to handle communication
        //with connected client
        Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
        clientThread.Start(client);
      }
    }

    private void HandleClientComm(object client)
    {
      TcpClient tcpClient = (TcpClient)client;
      NetworkStream clientStream = tcpClient.GetStream();

      byte[] message = new byte[4096];
      int bytesRead;

      while (true)
      {
        bytesRead = 0;

        try
        {
          //blocks until a client sends a message
          bytesRead = clientStream.Read(message, 0, 4096);
        }
        catch
        {
          //a socket error has occured
          break;
        }

        if (bytesRead == 0)
        {
          //the client has disconnected from the server
          break;
        }

        //message has successfully been received
        UnicodeEncoding encoder = new UnicodeEncoding();
        string newMsg = encoder.GetString(message, 0, bytesRead);
        System.Diagnostics.Debug.WriteLine(newMsg);

        if (OnDoSomething != null)
          OnDoSomething(newMsg);
      }

      tcpClient.Close();
    }

    public void Start()
    {
      if (IsStarted) return;

      this.listenThread = new Thread(new ThreadStart(ListenForClients));
      listenThread.Start();

      if (OnServerStarted != null)
        OnServerStarted();
    }

    public void Stop()
    {
      if (!IsStarted) return;

      tcpListener.Stop();

      if (OnServerStopped != null)
        OnServerStopped();
    }
  }
}
