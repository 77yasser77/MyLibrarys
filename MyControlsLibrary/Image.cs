using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyFirstClassLibrary;
using System.Runtime.Remoting.Messaging;

namespace MyControlsLibrary
{
    public partial class UserControl1: UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        OpenFileDialog dialog = new OpenFileDialog();
        string _ImagePath = string.Empty, _OldImagePath = string.Empty;
        public string ImagePath
        {
            get { return _ImagePath; }
            set
            {
                if (value != null)
                {
                    CopyImageToPictureBox(value);
                }
            }
        }
        public string OldImagePath
        {
            get { if (_OldImagePath != string.Empty) { return _OldImagePath; } else { return null; }    }
          
        }
        private void CopyImageToPictureBox(string PahtImage)
        {
            if(pictureBox1.ImageLocation != null)
            {
                _OldImagePath = pictureBox1.ImageLocation;
            }
            pictureBox1.ImageLocation = PahtImage;
            _ImagePath = PahtImage;
           }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CopyImageToPictureBox(MyToolsLibrary.GetPathFromDialog(dialog));

        }




    }
}
