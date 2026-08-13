using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HidLibrary;

namespace usbhidtest
{
	internal class Program
	{
		static async Task Main(string[] args)
		{
			var task = Task.Run(() =>
			{
				var hidEnum = new HidEnumerator();

				var devices = hidEnum.Enumerate(0x303b, 0x8211);

				Console.WriteLine($"Found {devices.Count()} device(s).");

				foreach (var device in devices)
				{
					Console.WriteLine(device.DevicePath);
					device.OpenDevice();
					while (true)
					{
						device.ReadReport(OnReport);
					}
				}
			});

			Console.WriteLine("Press any key to exit...");
			Console.ReadKey();
		}

		static void OnReport(HidReport report)
{
	if (report.Data.Length > 0)
	{
		Console.WriteLine($"Report received: {BitConverter.ToString(report.Data)}");
	}
	else
	{
		Console.WriteLine("No data received.");
	}
}
	}
}

/*
using HidLibrary;

var hidEnum = new HidEnumerator();

var devices = hidEnum.Enumerate(0x303b, 0x8211);

Console.WriteLine($"Found {devices.Count()} device(s).");

foreach (var device in devices)
{
	Console.WriteLine(device.DevicePath);
	//device.OpenDevice(DeviceMode.NonOverlapped, DeviceMode.NonOverlapped, ShareMode.ShareRead);
	device.OpenDevice();
	device.ReadReport(OnReport);
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();





static void OnReport(HidReport report)
{
	if (report.Data.Length > 0)
	{
		Console.WriteLine($"Report received: {BitConverter.ToString(report.Data)}");
	}
	else
	{
		Console.WriteLine("No data received.");
	}
}
 
 */