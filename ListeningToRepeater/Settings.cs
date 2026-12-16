using System;
using System.IO;
using System.Xml.Serialization;
using ListeningTo.Core.Messenger;

namespace ListeningToRepeater
{
  [Serializable]
  public class RepeaterSettings
  {
    #region Public properties
    
    public bool SendToMirandaIM { get; set; }
    public bool SendToMSN { get; set; }
    
    public bool SendToSkype { get; set; }
    public string SkypeMusicTemplate { get; set; }

    public bool SendMusic { get; set; }
    public bool SendMovie { get; set; }

    #endregion

    #region Methods: Save, Load

    /// <summary>
    /// Saves this settings object to desired location
    /// </summary>
    /// <param name="fileName"></param>
    public void Save(string fileName)
    {
      // Insert code to set properties and fields of the object.
      XmlSerializer mySerializer = new XmlSerializer(typeof(RepeaterSettings));
      // To write to a file, create a StreamWriter object.
      StreamWriter myWriter = new StreamWriter(fileName);
      mySerializer.Serialize(myWriter, this);
      myWriter.Close();
    }

    /// <summary>
    /// Returns a clsSettings object, loaded from a specific location
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public static RepeaterSettings Load(string fileName)
    {
      try
      {
        // Constructs an instance of the XmlSerializer with the type
        // of object that is being deserialized.
        XmlSerializer mySerializer = new XmlSerializer(typeof(RepeaterSettings));
        // To read the file, creates a FileStream.
        FileStream myFileStream = new FileStream(fileName, FileMode.Open);
        // Calls the Deserialize method and casts to the object type.
        RepeaterSettings pos = (RepeaterSettings)mySerializer.Deserialize(myFileStream);
        myFileStream.Close();
        return pos;
      }
      catch (Exception)
      {
        return DefaultSettings;
      }
    }

    private static readonly RepeaterSettings DefaultSettings = new RepeaterSettings()
                                                        {
                                                          SendToMirandaIM = true,
                                                          SendToSkype = true,
                                                          SendToMSN = false,
                                                          SkypeMusicTemplate = Skype.DEFAULT_TEMPLATE
                                                        };

    #endregion
  }
}