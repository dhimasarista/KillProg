
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
namespace KillProg.Libs;

public class PortKiller
{
    public static void KillByPort(int port)
    {
        string pid = GetPidByPort(port);

        if (string.IsNullOrEmpty(pid))
        {
            Console.WriteLine($"Tidak ditemukan proses di port {port}.");
            return;
        }

        Console.WriteLine($"Menemukan PID: {pid} di port {port}. Menghentikan...");
        
        try
        {
            Process proc = Process.GetProcessById(int.Parse(pid));
            proc.Kill();
            Console.WriteLine("Proses berhasil dihentikan.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Gagal menghentikan proses: {ex.Message}");
        }
    }

    private static string GetPidByPort(int port)
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                // Windows: netstat -ano | findstr :<port>
                return RunCommand("netstat", $"-ano | findstr :{port}", port, 4);
            }
            else
            {
                // Linux/macOS: lsof -t -i:<port>
                return RunCommand("lsof", $"-t -i:{port}", port, 0);
            }
        }
        catch { return null; }
    }

    private static string RunCommand(string cmd, string args, int port, int colIndex)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "cmd.exe" : cmd,
            Arguments = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? $"/c {cmd} {args}" : args,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(startInfo);
        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        // Logika parsing sederhana
        foreach (var line in output.Split(Environment.NewLine))
        {
            if (line.Contains($":{port}") || (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) == false))
            {
                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > colIndex) return parts[colIndex];
            }
        }
        return null;
    }
}