using System;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using KillProg.Libs;
public class Program
{
    public static void Main(string[] args)
    {
        // Contoh logika sederhana untuk port
        // Catatan: Mendapatkan PID dari port secara cross-platform 
        // lebih kompleks di C# karena OS menangani network stack secara berbeda.
        
        if (args.Length < 2) 
        {
            Console.WriteLine("Usage: -p <port> | -n <name>");
            Console.WriteLine("Example: -p 3000");
            Console.WriteLine("Example: -n code");
            return;
        }

        string flag = args[0];
        string value = args[1];

        if (flag == "-p") PortKiller.KillByPort(int.Parse(value));
        else if (flag == "-n") KillByName(value);
    }

    public static void KillByName(string processName)
    {
        var processes = Process.GetProcessesByName(processName);
        foreach (var proc in processes)
        {
            Console.WriteLine($"Terminating {proc.ProcessName} (PID: {proc.Id})");
            proc.Kill();
        }
    }
}