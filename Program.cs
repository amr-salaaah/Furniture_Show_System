using Modbus;
using System;
using System.Runtime.InteropServices;

// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

class drawer_unit
{
    int current_drawer;
    public  int get_currnt_drawer()
    { return(current_drawer ); }


    public void close_element(int drawer_index)
    {

        //close element
        current_drawer = 0;
    }

        public void show_element(int drawer_index)
    {
       /* if (current_drawer == drawer_index )
        {

        }
        else 
        { */
            //close current drawer index
        Console.WriteLine("drawer " + drawer_index + " opened");  // to be replaced
            // open current drawer index

        current_drawer = drawer_index;
    //}
    }

    public void show_default() 
    {

        //close all drawers
        current_drawer = 0;
        Console.WriteLine("All drawers Closed");
    
    
    
    }




}
class Program
{
    static void Main(string[] args)
    {
        bool[] sensor_readings;
        ushort drawers_per_unit = 5;
        ushort num_of_units = 3;
        ushort num_readings = ((ushort)(drawers_per_unit * num_of_units));
       drawer_unit[] drawers = new drawer_unit[num_of_units];
        bool[,] last_reading = new bool[num_of_units, drawers_per_unit];

        ushort u_index, d_index;
        void map_coil(ushort coil_number, ushort unit_index, ushort drawer_index  )
        {


        }

        for (int i = 0; i < num_of_units; i++) 
        {
            drawers[i] = new drawer_unit();
        }


        //ModbusDriver Mbus = new ModbusDriver();
        //Mbus.StartModbusTcpSlave();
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
                            drawers[i].show_element(j+1);
                            
                            

                        }
                        else if (!current_reading && ((last_reading[i, j] == true)))
                        {

                        drawers[i].close_element(j + 1);


                    }





                        acc = acc || current_reading;
                       


                    last_reading[i,j] = current_reading;
                    }

                    if (acc == false) {  drawers[i].show_default() ; };

                    



                }

            



            


            





            Thread.Sleep(5000);



        }
    }

}