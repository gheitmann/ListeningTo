using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ListeningTo.Core.Panels
{
  public partial class TemplatePanel : UserControl
  {
    readonly TestData _testData = new TestData();

    public TemplatePanel()
    {
      InitializeComponent();

      musicIconButton.Image = Properties.Resources.SkypeMusic;
      movieIconButton.Image = Properties.Resources.SkypeMovie;
    }

    public string TemplateText
    {
      get { return templateTextBox.Text; }
      set { templateTextBox.Text = value; }
    }

    public string PreviewText
    {
      get { return previewTextBox.Text; }
      set { previewTextBox.Text = value; }
    }

    private void InsertVariable(object sender, EventArgs e)
    {
      if (sender == artistButton)
      {
        templateTextBox.Paste(Constants.VARIABLES_ARTIST);
      }
      else if (sender == titleButton)
      {
        templateTextBox.Paste(Constants.VARIABLES_TITLE);
      }
      else if (sender == albumButton)
      {
        templateTextBox.Paste(Constants.VARIABLES_ALBUM);
      }

      else if (sender == yearButton)
      {
        templateTextBox.Paste(Constants.VARIABLES_YEAR);
      }
      else if (sender == trackButton)
      {
        templateTextBox.Paste(Constants.VARIABLES_TRACK);
      }
      else if (sender == lengthButton)
      {
        templateTextBox.Paste(Constants.VARIABLES_LENGTH);
      }
      else if (sender == genreButton)
      {
        templateTextBox.Paste(Constants.VARIABLES_GENRE);
      }

      else if (sender == musicIconButton)
      {
        templateTextBox.Paste(Constants.SKYPE_MUSIC_ICON);
      }
      else if (sender == movieIconButton)
      {
        templateTextBox.Paste(Constants.SKYPE_MOVIE_ICON);
      }
    }

    private void templateTextBox_TextChanged(object sender, EventArgs e)
    {
      previewTextBox.Text = PlayingInfo.TranslateTemplate(templateTextBox.Text, _testData.PlayingInfos[0]);
    }
  }
}
