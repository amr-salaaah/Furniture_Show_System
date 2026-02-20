using System;
using System.Management;
using System.Text;

// Add reference: Right-click your project -> Add -> Reference -> Assemblies -> Search for "System.Management" -> Check the box and click OK.
namespace MonitorInfo
{
    public class MonitorInfo
    {
        public static string[] GetMonitorSerialNumbers()
        {
            //string[] property;
            List<string> property = new List<string>() ;
            try
            {
                // Query the WmiMonitorID class in the root\\wmi namespace
                ManagementObjectSearcher searcher = new ManagementObjectSearcher(@"root\wmi", "SELECT * FROM WmiMonitorID");

                foreach (ManagementObject monitor in searcher.Get())
                {
                    string InstanceName = monitor["InstanceName"].ToString();
                    Console.WriteLine($"InstanceName: {InstanceName}");

                    string serialNumber = monitor["SerialNumberID"].ToString();
                    // byte[] manufacturerNameBytes = (byte[])monitor["ManufacturerName"];
                    //string manufacturerName = DecodeEDIDString(manufacturerNameBytes);
                    string manufacturerName = monitor["ManufacturerName"].ToString();

                    //byte[] userFriendlyNameBytes = (byte[])monitor["UserFriendlyName"];
                    // string userFriendlyName = DecodeEDIDString(userFriendlyNameBytes);
                    try
                    {
                        string userFriendlyName = monitor["UserFriendlyName"].ToString();
                        Console.WriteLine($"Model: {userFriendlyName}");
                    }
                    catch(System.NullReferenceException)
                    {
                        Console.WriteLine("userfriendlyname not found");
                    }
                    Console.WriteLine($"Manufacturer: {manufacturerName}");
                    
                    // SerialNumberID property is a byte array, so it needs to be converted to a string
                    //byte[] serialNumberBytes = (byte[])monitor["SerialNumberID"];
                   // string serialNumber = DecodeEDIDString(serialNumberBytes);
                    
                    Console.WriteLine($"Serial Number: {serialNumber}");
                    Console.WriteLine(new string('-', 20));
                    property.Add(InstanceName); // the property which is supposed to be unique for each monitor
                }
            }
            catch (ManagementException e)
            {
                Console.WriteLine("An error occurred while querying WMI: " + e.Message);
            }
            //Console.WriteLine(property);
            string[] Poperty_arr = property.ToArray();
            //string resultWithNewlines = string.Join("\n", Poperty_arr);
            //Console.WriteLine(resultWithNewlines);
            return Poperty_arr;
        }

        /// <summary>
        /// Decodes byte arrays from WMI (EDID data) into a readable ASCII string.
        /// It trims null (0x00) characters which are often used for padding.
        /// </summary>
        private static string DecodeEDIDString(byte[] bytes)
        {
            // Filter out null bytes and convert the remaining bytes to a string
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                if (b != 0x00) // 0x00 is the null terminator/padding
                {
                    sb.Append((char)b);
                }
            }
            return sb.ToString().Trim();
            // A more concise way using LINQ (requires System.Linq):
            // return System.Text.Encoding.ASCII.GetString(bytes.Where(b => b != 0x00).ToArray()).Trim();
        }
    }
}