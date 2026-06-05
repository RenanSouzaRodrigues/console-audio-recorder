namespace ConsoleAudioRecorder;

public static class ConfigurationManager {
    private static readonly string ConfigPath = Path.Combine(AppContext.BaseDirectory, "configuration.txt");
    public static string OutputFolder { get; private set; } = Path.Combine(AppContext.BaseDirectory, "Recordings");
    public static int DeviceIndex { get; private set; } = 0;

    public static void Load() {
        ValidateOutputFolder();
        if (!File.Exists(ConfigPath)) { Save(); return; }

        var configLines = File.ReadAllLines(ConfigPath);
        if (configLines.Length == 0) { Save(); return; }

       var values = configLines.Select(line => line.Split('=', 2))
                               .ToDictionary(stringArray => stringArray[0].Trim(), stringArray => stringArray[1]);

        if (values.TryGetValue("output_folder", out var outputFolder)) OutputFolder = outputFolder;
        if (values.TryGetValue("device_index", out var deviceIndexText) && int.TryParse(deviceIndexText, out var deviceIndex)) DeviceIndex = deviceIndex;
        
        if (string.IsNullOrEmpty(OutputFolder)) Save();
    }

    public static void Save() {
        var configs = new[] {
            $"output_folder={OutputFolder}", 
            $"device_index={DeviceIndex}"
        };
        
        File.WriteAllLines(ConfigPath, configs);
    }

    public static void Populate(string NewFolder, int NewDeviceIndex) {
        OutputFolder = Path.Combine(NewFolder, "Recordings");
        DeviceIndex = NewDeviceIndex;
    }

    public static void ValidateOutputFolder() {
        if (!Directory.Exists(OutputFolder)) Directory.CreateDirectory(OutputFolder);
    }
}