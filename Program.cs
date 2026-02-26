//using Furniture_Display;
using Modbus;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;
using MultiMonitorImages;
using System.Reflection;
using MonitorInfo;
using System.Configuration;
using System.Collections.Specialized;
using DisplayConfigHelper;
using System.Runtime.CompilerServices;

// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
//public event System.Windows.Forms.MouseEventHandler? MouseDoubleClick;
class drawer_unit
{
    int current_drawer;

    private string Get_image_path( int unit_index, int drawer_index)
    {
        string directory="";
        string[] files;    
        try
        {
             directory =Environment.CurrentDirectory + "\\data\\images\\" + Convert.ToString(unit_index) + "\\" + Convert.ToString(drawer_index);
            files = Directory.GetFiles(directory);
            return (files[0]);
        }
        catch(DirectoryNotFoundException )
        {
            Console.WriteLine("Directory "  +directory+ " not found");
            return ("");
        }

        catch(IndexOutOfRangeException)
        {

            Console.WriteLine("Directory " + directory + " has no files");
            return ("");
        }



    }
    public  int get_currnt_drawer()
    { return(current_drawer ); }


    public void close_element(int drawer_index)
    {

        //close element
        current_drawer = 0;
    }
      
        public void show_element(ref ImageDisplayForm f1,int drawer_index)
    {
       /* if (current_drawer == drawer_index )
        {

        }
        else 
        { */
            //close current drawer index
        Console.WriteLine("drawer " + drawer_index + " opened");  // to be replaced
                                                                  // open current drawer index
                                                                  //PictureBox pbox = f.Controls.GetType(PictureBox);
        string path = Get_image_path(Convert.ToInt32(f1.Name), drawer_index);
        Console.WriteLine(path);
        f1.playmedia(path);
       
        current_drawer = drawer_index;

        
    //}
    }

    public void show_default(ref ImageDisplayForm f2) 

    {

        //close all drawers
        current_drawer = 0;
        string path = Get_image_path(Convert.ToInt32(f2.Name), current_drawer);
        Console.WriteLine(path);
        //f2.SetImage(path);
        //f2.PlayVideo(path);
        f2.playmedia(path);



        Console.WriteLine("All drawers Closed");
    
    
    
    }




}




class Program
{
    static void ToggleFullscreen(ImageDisplayForm form)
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

    [STAThread]
    static void Main(string[] args)
    {
        bool[] sensor_readings;
        ushort drawers_per_unit = 5;
        ushort num_of_units = 1;
        string[] sorted_connection_of_screens = ["HD15", "Internal", "HDMI"];   //this is the connection of each screen sorted physically at the customer's
        string[] sorted_display_names = new string[num_of_units]; // sorted display names
        var sortedScreens = new Screen[num_of_units]; // sorted screen bounds
        ushort num_readings = ((ushort)(drawers_per_unit * num_of_units));
       drawer_unit[] drawers = new drawer_unit[num_of_units];
        Thread[] formThread = new Thread[num_of_units];
        ImageDisplayForm[] forms = new ImageDisplayForm[num_of_units];
               bool[,] last_reading = new bool[num_of_units, drawers_per_unit];
        ImageDisplayForm[] new_form = new ImageDisplayForm[num_of_units];  // a temporary form used to be passed to function show image .



        for (int i = 0; i < num_of_units; i++) 
        {
            drawers[i] = new drawer_unit();
        }

         


        // Get all connected screens
        var screens = Screen.AllScreens;
        Thread.Sleep(5000);
        while (screens.Length < num_of_units)  // don't start unless all screens are connected
        {
            screens = Screen.AllScreens;
            Console.WriteLine("Not all screens connected");
            Thread.Sleep(3000);

        }
        Thread.Sleep(5000);
        /*
        var mappings = DisplayConfigHelper.DisplayConfigHelper.GetMonitorMappings();

        foreach (var screen in Screen.AllScreens)
        {
           var match = mappings
              .FirstOrDefault(m => m.ScreenDeviceName == screen.DeviceName);

            if (match != null)
            {
              Console.WriteLine($"Screen: {screen.DeviceName}");
               Console.WriteLine($"  Friendly: {match.FriendlyName}");
                Console.WriteLine($"  Connector: {match.Connector}");
            }
        }

        // string[] fixed_property = MonitorInfo.MonitorInfo.GetMonitorSerialNumbers();
        // string resultWithNewlines = string.Join("\n", fixed_property);
        Thread.Sleep(5000);
        */

        //this part is used to rearrange screen bounds according to the array sorted_connection_of_screens
        /*
        var screenWithConnector = screens
    .Select(screen => new
    {
        Screen = screen,
        Connector = mappings
            .FirstOrDefault(m => m.ScreenDeviceName == screen.DeviceName)
            ?.Connector
    })
    .ToList();

        var sortedScreens = screenWithConnector
    .OrderBy(s =>
        Array.IndexOf(sorted_connection_of_screens, s.Connector))
    .Select(s => s.Screen)
    .ToArray();
        */

        /*

        foreach (string s in sorted_connection_of_screens)
        {

            foreach(var m in mappings)
            {
                if (s ==  m.Connector ) // connecor is the unique property for each screen and can be changed

                    sorted_display_names[i] = m.ScreenDeviceName;


            }


        }
        foreach (string s in sorted_display_names)
        {

            for (int i =0; i<num_of_units ; i++)
            {
                if (s == screens[i].DeviceName ) //checking screen names

                    sortedScreens[i] = screens[i];  // reordering screens


            }


        }



        */

        // displaying bounds before and after sorting

        /*
        foreach (var s in screens)
        {
            Console.WriteLine($"{s.DeviceName}  {s.Bounds}");
        }

        for (int i = 0; i < sortedScreens.Length; i++)
        {
            var bounds = sortedScreens[i].Bounds;

            Console.WriteLine($"Screen {i} - {bounds}");
        }

        */



        // Console.WriteLine(resultWithNewlines);


        // Console.WriteLine(screens[1].DeviceName);  

        // Console.WriteLine(screens[0].GetHashCode().ToString());
        // Console.WriteLine(screens[1].GetHashCode().ToString());
        // Console.WriteLine(screens[0].ToString());
        //Console.WriteLine(screens[1].ToString());

        // For each screen, create a new thread and show a form there
        for (int i = 0;  i < num_of_units; i++)
        {
            int screenIndex = i;

            Thread t = new Thread(() =>
            {
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

                /*
                                PictureBox pictureBox = new PictureBox
                                {
                                   //Image = System.Drawing.Image.FromFile("C:\\DSCI0052.JPG"),
                                    Dock = DockStyle.Fill,
                                    SizeMode = PictureBoxSizeMode.Zoom // or StretchImage, CenterImage
                                };

                                */


                // Create the form
                try
                {
                    // ImageDisplayForm form = new(screens[screenIndex].Bounds)
                    string name = "1";
                    if (screens[screenIndex].Bounds.X == 0) name = "1";   // assigning name of form to screen physical location because name uses the assigned folder to locate photos
                    else if (screens[screenIndex].Bounds.X > 0) name = "2";
                    else if (screens[screenIndex].Bounds.X < 0) name = "3";
                                            
                    ImageDisplayForm form = new(screens[screenIndex].Bounds)
                    {
                        
                       //Name = $"{screenIndex + 1}",

                       Name = name,
                        
                        Text = $"Display {screenIndex + 1}",
                       //this.DoubleClick += (_, __) => ToggleFullscreen(this),
                        //this.MouseDoubleClick += (_, __) => ToggleFullscreen(this),
                        //MaximumSize = Screen.PrimaryScreen.WorkingArea.Size,
                        //StartPosition = FormStartPosition.Manual,
                        //WindowState = FormWindowState.Maximized,
                        // Bounds = screens[screenIndex].Bounds // << position form on that monitor

                        //MouseDown += new MouseEventHandler(move_window),
                    };
                    //form.

                    forms[screenIndex] = form;
                   // form.DoubleClick += (_, __) => ToggleFullscreen(form);
                    //form.MouseDoubleClick += (_, __) => ToggleFullscreen(form);

                    System.Windows.Forms.Application.Run(forms[screenIndex]);
                }
                catch (System.IndexOutOfRangeException)
                {
                    Console.WriteLine("screen "+(screenIndex + 1)+ " not connected");
                }
               // form.Controls.Add(pictureBox);
               // form.Tag = pictureBox;
               // form.A



            });

            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        //ModbusDriver Mbus = new ModbusDriver();
        //Mbus.StartModbusTcpSlave();
       

        Thread.Sleep(3000);
        forms[0].DoubleClick += (_, __) => ToggleFullscreen(forms[0]);
        forms[0].MouseDoubleClick += (_, __) => ToggleFullscreen(forms[0]);
        for (int i = 0; i < num_of_units; i++)
        {
            int L = i + 1;
            for (int k = 0; k < num_of_units; k++)
            {
                if (forms[k].Name == L.ToString()) { new_form[i] = forms[k];
                                                     break; } // getting the corresponding form with the name assigned to it
            }
        }
        forms = new_form;

        Thread.Sleep(2000);
        while (true)
        {

            sensor_readings= ModbusDriver.TcpMasterReadInputs(num_readings);

            for (ushort i = 0; i < sensor_readings.Length; i++)
            {
                Console.WriteLine($"Input {(0 + i)}={(sensor_readings[i] ? 1 : 0)}");





            }//

            for (int i = 0; i < num_of_units; i++)

                {
               // int L = i + 1;
                
                bool current_reading;
                /*
                for (int k =0; k < num_of_units; k++ )
                {
                    if (forms[k].Name == L.ToString()) { new_form[i] = forms[k]; break; } // getting the corresponding form with the name assigned to it
                }
                */

                Console.WriteLine("Unit status :" + (i + 1));
                     bool acc = false;
               
                    for (int j =0 ; j < drawers_per_unit; j++)
                    {
                    current_reading = sensor_readings[j + i * drawers_per_unit];
                        if ( current_reading && ((last_reading[i,j] == false)|| drawers[i].get_currnt_drawer()==0))

                        {

                        try
                        {
                           // drawers[i].show_element(ref forms[i], j + 1);
                           drawers[i].show_element(ref forms[i], j + 1); // assigning the new form
                        }
                        catch (System.NullReferenceException)
                        {
                            Console.WriteLine("screen " + (i + 1) + " not connected");
                        }
                            
                            

                        }
                        else if (!current_reading && ((last_reading[i, j] == true)))
                        {

                        try
                        {
                            drawers[i].close_element(j + 1);
                        }
                        catch (System.NullReferenceException)
                        {
                            Console.WriteLine("screen " + (i + 1) + " not connected");
                        }


                    }





                        acc = acc || current_reading;
                       


                    last_reading[i,j] = current_reading;
                    }
                try
                {
                    if (acc == false) { drawers[i].show_default(ref forms[i]); }
                    ;
                }
                catch (System.NullReferenceException)
                {
                    Console.WriteLine("screen " + (i + 1) + " not connected");
                }





            }

            


            Thread.Sleep(1000);



        }
    }

}