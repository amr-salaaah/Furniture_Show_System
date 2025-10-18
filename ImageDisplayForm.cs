using AxWMPLib;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using MediaPlayer;
using System;
using System.Drawing;
using System.Numerics;
using System.Windows.Forms;
using WMPLib;

namespace MultiMonitorImages
{
    public class ImageDisplayForm : Form
    {
        private PictureBox pictureBox;
        //private WindowsMediaPlayer player;
        private readonly LibVLC _libVLC;
        private readonly LibVLCSharp.Shared.MediaPlayer _mediaPlayer;
        private readonly VideoView _videoView;
        private string videoPath="";
        private string videostate;
        //private Panel videopanel;
        Panel videoPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Black
        };
        AxWindowsMediaPlayer player = new AxWindowsMediaPlayer();
        //player.Dock = DockStyle.Fill;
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

            Core.Initialize();
            // Initialize LibVLC and components
           
            Controls.Add(videoPanel);


            _libVLC = new LibVLC("--vout=direct3d11");
            _mediaPlayer = new LibVLCSharp.Shared.MediaPlayer(_libVLC);
            _mediaPlayer.Hwnd = videoPanel.Handle;


            _videoView = new VideoView
            {
                Dock = DockStyle.Fill,
                MediaPlayer = _mediaPlayer
            };
            Controls.Add(_videoView);


            
            Controls.Add(player);

            

            // Load += VideoForm_Load;
            // player = new WindowsMediaPlayer();
            //player.Dock = DockStyle.Fill;
            // player.uiMode = "none";  // hides controls
            //Controls.Add((Control?)player);
            // player.CreateControl();

            //if (System.IO.File.Exists(imagePath))
            // pictureBox.Image = Image.FromFile(imagePath);
        }
        public void setvideopath(string path)

        {
            videoPath = path;


        }
        public void PlayVideo(string path)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => PlayVideo(path)));
                return;
            }

            try
            {
                videostate = Convert.ToString(_mediaPlayer.IsPlaying);
                //if (!_mediaPlayer.IsPlaying)
                    if (player.playState != WMPLib.WMPPlayState.wmppsPlaying)


                    {
                    // if (pictureBox.Image != null)
                    pictureBox.Image = null;
                    
                //_mediaPlayer.Hwnd = videoPanel.Handle;
                    // _mediaPlayer.Play(new Media(_libVLC, path, FromType.FromPath));
                    player.URL = path;
                    player.Ctlcontrols.play();

                }
                // Console.WriteLine(_mediaPlayer.State);
            }
            catch (System.ArgumentNullException)

            {
                Console.WriteLine("video not found");
            }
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
                //PlayVideo("");
                _mediaPlayer.Stop();
                player.Ctlcontrols.stop();
                pictureBox.Image = Image.FromFile(newImagePath);
            }
        }
        /*
        public void PlayVideo(string path)
        {
            SetImage("");
            if (System.IO.File.Exists(path))
            {
                player.URL = path;
                player.openPlayer(path);
            }
        }
        */
    }
}
