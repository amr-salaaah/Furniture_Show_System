using AxWMPLib;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using MediaPlayer;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WMPLib;


namespace MultiMonitorImages
{
    //public event System.Windows.Forms.MouseEventHandler? MouseDoubleClick;
    public class ImageDisplayForm : Form
    {

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int LPAR);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        const int WM_NCLBUTTONDOWN = 0xA1;
        const int HT_CAPTION = 0x2;

        private void move_window(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
        
            
        

        private PictureBox pictureBox;
        //private WindowsMediaPlayer player;
        private readonly LibVLC _libVLC;
      //  private readonly LibVLCSharp.Shared.MediaPlayer _mediaPlayer;
        private readonly VideoView _videoView;
        private string videoPath = "";
        private string videostate;
        private bool videoplaying = false;
        //private Panel videopanel;
        Panel videoPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Black,
            Visible = true
        };
        WindowsMediaPlayer Mplayer = new WindowsMediaPlayer
        {
            uiMode = "none",
            // settings.setMode("loop", true),
           // fullScreen = true

        };
        AxWindowsMediaPlayer player = new AxWindowsMediaPlayer
        {
            Visible = true,
            //uiMode  = "full"
           // fullScreen = true,
        };

        //player.Dock = DockStyle.Fill
        public ImageDisplayForm( Rectangle screenBounds)
        {
            Width = 1280;
            Height = 1300;
             StartPosition = FormStartPosition.CenterScreen;
             Bounds = screenBounds;
            TopMost = false;
            //WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;// to be enabled to remove title bar
            WindowState = FormWindowState.Maximized;
            BackColor = Color.Black;
            
          
            //FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = true,
                


            };


           // this.DoubleClick += (_, __) => ToggleFullscreen(this);
            //this.MouseDoubleClick += (_, __) => ToggleFullscreen(this);
            Controls.Add(pictureBox);

            //Core.Initialize();
            // Initialize LibVLC and components
           
            //Controls.Add(videoPanel);

            /*
            _libVLC = new LibVLC("--vout=direct3d11");
            _mediaPlayer = new LibVLCSharp.Shared.MediaPlayer(_libVLC);
            _mediaPlayer.Hwnd = videoPanel.Handle;
            */
            /*
            _videoView = new VideoView
            {
                Dock = DockStyle.Fill,
                MediaPlayer = _mediaPlayer
            };
            Controls.Add(_videoView);
            */

            
            Controls.Add(player);
            Shown += (s, e) =>
            {
                player.Dock = DockStyle.Fill;
                player.settings.autoStart = true;
                player.uiMode = "none"; // hides WMP controls
                player.stretchToFit = true;
                player.settings.enableErrorDialogs = true;
                player.settings.autoStart = true;
                player.stretchToFit = true;
                player.enableContextMenu = false;
                player.uiMode = "none";
                player.settings.mute = false;
               // player.settings.setMode("fullscreen",true) ;
                // Force software rendering
                player.settings.setMode("loop", true);

                pictureBox.Visible = false;
               // WindowState = FormWindowState.;

                // player.URL = "F:\\Furniture Display\\Furniture Display\\bin\\Debug\\net8.0-windows\\data\\images\\1\\0\\Feed.mp4";
                // player.Ctlcontrols.play();
                // player.settings.setMode("showFrames", true);
                // player.URL = @"F:\Furniture Display\Furniture Display\bin\Debug\net8.0-windows\data\images\1\0\Feed.mp4";
                //player.Ctlcontrols.play();
            };


            // Load += VideoForm_Load;
            // player = new WindowsMediaPlayer();
            //player.Dock = DockStyle.Fill;
            // player.uiMode = "none";  // hides controls
            //Controls.Add((Control?)player);
            // player.CreateControl();

            //if (System.IO.File.Exists(imagePath))
            // pictureBox.Image = Image.FromFile(imagePath);
           // WindowState = FormWindowState.Maximized;
        }

        /*
        public void ToggleFullscreen(ImageDisplayForm form)
        {
            if (form.FormBorderStyle == FormBorderStyle.None)
            {
                form.FormBorderStyle = FormBorderStyle.Sizable;
            }
            else
            {
                form.FormBorderStyle = FormBorderStyle.None;
            }


        }
        */

        public void setvideopath(string path)

        {
            videoPath = path;


        }

        public void playmedia(string path)
        {
              string[]  VideoExtensions = { ".mp4", ".avi", ".mov", ".wmv", ".flv", ".mkv", ".webm", ".mpeg", ".mpg" };
            
            if (VideoExtensions.Contains( Path.GetExtension(path).ToLower()))
                
                    PlayVideo(path);
            else
                     SetImage(path);

            


        }
        public void PlayVideo(string path)
        {

            try
            {
               // Mplayer.fullScreen = true;
            }
            catch (COMException)
            {
            }
            if (InvokeRequired)
            {
                Invoke(new Action(() => PlayVideo(path)));
                return;
            }

            try
            {
                //videostate = Convert.ToString(player.IsPlaying);
                
                //if (!_mediaPlayer.IsPlaying)
                // if (player.playState != WMPLib.WMPPlayState.wmppsPlaying)
                if (!videoplaying && path != "")


                {
                    //Console.WriteLine(Convert.ToString(Mplayer.playState));
                    // if (pictureBox.Image != null)
                    pictureBox.Image = null;

                    //_mediaPlayer.Hwnd = videoPanel.Handle;
                    // _mediaPlayer.Play(new Media(_libVLC, path, FromType.FromPath));

                    //Mplayer.openPlayer(path);
                    
                   // Shown += (s, e) =>
                    //{
                        player.URL = path;
                        player.Ctlcontrols.play();

                        videoplaying = true;
                        pictureBox.Visible = false;
                         player.URL = path;
                        player.Ctlcontrols.play();
                   // player.settings.setMode("fullScreen", true);
                    
                    // Console.WriteLine(Convert.ToString(Mplayer.playState));

                    // };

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
               //
               //_mediaPlayer.Stop();
                videoplaying = false;
                Mplayer.controls.stop();
               pictureBox.Visible = true;
                player.close();
                //Mplayer.close();
                var proc = Process.GetProcessesByName("wmplayer");
                if (proc.Length > 0)
                {
                    proc[proc.Length - 1].Kill();
                }
                //player.Ctlcontrols.stop();
                pictureBox.Image = Image.FromFile(newImagePath);
            }
        }
       
    }
}
