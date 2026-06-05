using System.Globalization;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace ConsoleAudioRecorder;

public static class ConsoleAudioRecorder {
    private static void ShowWelcomeMessage() {
        Console.WriteLine("##############################################");
        Console.WriteLine("##    Welcome to Console Audio Recorder     ##");
        Console.WriteLine("##############################################");
    }

    private static void ShowApplicationInstructions() {
        Console.WriteLine("Press ENTER to start Recording");
        Console.WriteLine("Press C to start the Configuration Process");
        Console.WriteLine("Press L to display a list of audio output devices");
        Console.WriteLine("Press ESCAPE to exit the application");
    }

    private static void StartConfigurationProcess() {
        Console.Write("Audio file save path: ");
        var newFolder = Console.ReadLine();
        if (string.IsNullOrEmpty(newFolder)) {
            Console.WriteLine("Save path is invalid or null");
            return;
        }
        
        Console.WriteLine();
        Console.Write("Preferred Device index to use:");
        var newDeviceIndex = Console.ReadLine();
        if (string.IsNullOrEmpty(newDeviceIndex)) {
            Console.WriteLine("Device index is invalid or null");
            return;
        }

        if (!int.TryParse(newDeviceIndex, out var parsedDeviceIndex)) {
            Console.WriteLine("Device index must be a number");
            return;
        }
        
        ConfigurationManager.Populate(newFolder, parsedDeviceIndex);
        ConfigurationManager.Save();
    }
    
    private static void DisplayOutputDevices() {
        var devices = new MMDeviceEnumerator().EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);
        for (var index = 0; index < devices.Count; index++) {
            Console.WriteLine($"{index} => {devices[index].DeviceFriendlyName}");
        }
    }

    private static void PerformRecording() {
        ConfigurationManager.ValidateOutputFolder();
        
        var currentDateAsString = DateTime.Now.ToString("yyyy_MM_dd_HH_mm");
        var outputFileName = $"desktop_audio_{currentDateAsString}.wav";
        var finalFileName = Path.Combine(ConfigurationManager.OutputFolder, outputFileName);
        
        var waveFormat = new WaveFormat(44100, 16, 1);
        
        using var waveFileWriter = new WaveFileWriter(finalFileName, waveFormat);
        
        var devices = new MMDeviceEnumerator().EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);
        
        using var capture = new WasapiLoopbackCapture(devices[ConfigurationManager.DeviceIndex]);
        capture.WaveFormat = waveFormat;

        capture.DataAvailable += (s, e) => {
            waveFileWriter.Write(e.Buffer, 0, e.BytesRecorded);
        };
        
        Console.WriteLine(">>> R E C O R D I N G   A U D I O <<<  (Press ANY key to stop)");
        capture.StartRecording();

        Console.ReadKey();
        capture.StopRecording();
        Console.WriteLine($"Audio Recorded to file: {Path.GetFullPath(finalFileName)}");
        Console.ReadKey();
    }

    private static void HandleUserCommand() {
        while (true) {
            var consoleKey = Console.ReadKey();
            Console.WriteLine();

            if (consoleKey.Key == ConsoleKey.Escape) break;
            if (consoleKey.Key == ConsoleKey.C) { StartConfigurationProcess(); continue; }
            if (consoleKey.Key == ConsoleKey.L) { DisplayOutputDevices(); continue; }
            if (consoleKey.Key == ConsoleKey.Enter) { PerformRecording(); }
            
            break;
        }
    }

    public static void StartApplication() {
        ConfigurationManager.Load();
        ShowWelcomeMessage();
        ShowApplicationInstructions();
        HandleUserCommand();
    }
}