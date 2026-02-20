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

// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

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

    [STAThread]
    static void Main(string[] args)
    {
        bool[] sensor_readings;
        ushort drawers_per_unit = 5;
        ushort num_of_units = 3;
        ushort num_readings = ((ushort)(drawers_per_unit * num_of_units));
       drawer_unit[] drawers = new drawer_unit[num_of_units];
        Thread[] formThread = new Thread[num_of_units];
        ImageDisplayForm[] forms = new ImageDisplayForm[num_of_units];
               bool[,] last_reading = new bool[num_of_units, drawers_per_unit];

      

        for (int i = 0; i < num_of_units; i++) 
        {
            drawers[i] = new drawer_unit();
        }











        // Get all connected screens
        var screens = Screen.AllScreens;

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



        while (screens.Length != num_of_units)  // don't start unless all screens are connected
        {
            screens = Screen.AllScreens;
            Console.WriteLine("Not all screens connected");
            Thread.Sleep(2000);

        }
        string[] fixed_property = MonitorInfo.MonitorInfo.GetMonitorSerialNumbers();
        string resultWithNewlines = string.Join("\n", fixed_property);
       // Console.WriteLine(resultWithNewlines);
        

        Console.WriteLine(screens[1].DeviceName);  

       // Console.WriteLine(screens[0].GetHashCode().ToString());
       // Console.WriteLine(screens[1].GetHashCode().ToString());
          Console.WriteLine(screens[0].ToString());
        Console.WriteLine(screens[1].ToString());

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
                    ImageDisplayForm form = new(screens[screenIndex].Bounds)
                    {

                        Name = $"{screenIndex + 1}",
                        Text = $"Display {screenIndex + 1}",

                        //MaximumSize = Screen.PrimaryScreen.WorkingArea.Size,
                        //StartPosition = FormStartPosition.Manual,
                        //WindowState = FormWindowState.Maximized,
                        // Bounds = screens[screenIndex].Bounds // << position form on that monitor

                        //MouseDown += new MouseEventHandler(move_window),
                    };
                    //form.

                    forms[screenIndex] = form;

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
                bool current_reading;
                

                Console.WriteLine("Unit status :" + (i + 1));
                     bool acc = false;
               
                    for (int j =0 ; j < drawers_per_unit; j++)
                    {
                    current_reading = sensor_readings[j + i * drawers_per_unit];
                        if ( current_reading && ((last_reading[i,j] == false)|| drawers[i].get_currnt_drawer()==0))

                        {

                        try
                        {
                            drawers[i].show_element(ref forms[i], j + 1);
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