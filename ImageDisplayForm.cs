using System;
using System.Drawing;
using System.Windows.Forms;

namespace MultiMonitorImages
{
    public class ImageDisplayForm : Form
    {
        private PictureBox pictureBox;

        public ImageDisplayForm( Rectangle screenBounds)
        {
            StartPosition = FormStartPosition.Manual;
            Bounds = screenBounds;
           // FormBorderStyle = FormBorderStyle.None;  to be enabled to remove title bar
            WindowState = FormWindowState.Maximized;
            BackColor = Color.Black;

            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            Controls.Add(pictureBox);

            //if (System.IO.File.Exists(imagePath))
               // pictureBox.Image = Image.FromFile(imagePath);
        }

        // ✅ Function to update the image from anywhere (thread-safe)
        public void SetImage(string newImagePath)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetImage(newImagePath)));
                return;
            }

            if (System.IO.File.Exists(newImagePath))
            {
                // Dispose old image to free memory
                if (pictureBox.Image != null)
                    pictureBox.Image.Dispose();

                pictureBox.Image = Image.FromFile(newImagePath);
            }
        }
    }
}
