// See https://aka.ms/new-console-template for more information

using EasyConfig;
using EasyConfig.Attributes;

Console.WriteLine("Hello, World!");





// 示例：复杂配置对象
public class MotorConfig
{
    public int MaxSpeed { get; set; } = 3000;
    public double Voltage { get; set; } = 24.0;
}

// 示例：Service类
public class MotorService
{
    [ConfigProperty()] // 键名: MotorService.CanDriveIndex
    public int CanDriveIndex { get; set; } = 0;

    [ConfigProperty()] // 键名: MotorService.PortName
    public string PortName { get; set; } = "COM1";

    [ConfigProperty("Motor.EnableTorque")] // 自定义键名
    public bool EnableTorque { get; set; } = true;

    [ConfigProperty()] // 支持复杂对象
    public MotorConfig MotorConfig { get; set; } = new();

    [ConfigProperty()] // 支持集合
    public List<int> SpeedList { get; set; } = new() { 100, 200, 300 };

    public MotorService()
    {
        // 在构造函数中加载配置
        ConfigManager.LoadConfig(this);
    }
}

// 示例：ViewModel类
public class MainViewModel
{
    [ConfigProperty()]
    public int WindowWidth { get; set; } = 800;

    [ConfigProperty()]
    public int WindowHeight { get; set; } = 600;

    [ConfigProperty("UI.Theme")]
    public string Theme { get; set; } = "Light";

    public MainViewModel()
    {
        ConfigManager.LoadConfig(this);
    }
}


// 测试代码
public class TestProgram
{
    public static void Run()
    {
        Console.WriteLine("========== 配置系统测试 ==========\n");

        // 1. 创建服务实例（会自动加载配置）
        var motorService = new MotorService();
        var viewModel = new MainViewModel();

        Console.WriteLine("\n初始值:");
        Console.WriteLine($"MotorService.CanDriveIndex = {motorService.CanDriveIndex}");
        Console.WriteLine($"MotorService.PortName = {motorService.PortName}");
        Console.WriteLine($"MainViewModel.WindowWidth = {viewModel.WindowWidth}");

        // 2. 修改配置值
        Console.WriteLine("\n修改配置值...");
        motorService.CanDriveIndex = 9;
        motorService.PortName = "COM3";
        motorService.EnableTorque = false;
        motorService.SpeedList.Add(400);
        viewModel.WindowWidth = 1024;
        viewModel.WindowHeight = 768;
        viewModel.Theme = "Dark";

        // 3. 保存配置
        Console.WriteLine("\n保存配置到文件...");
        ConfigManager.SaveAllConfigs();

        // 4. 重新加载验证
        Console.WriteLine("\n重新创建对象并加载配置...");
        var motorService2 = new MotorService();
        var viewModel2 = new MainViewModel();

        Console.WriteLine($"MotorService.CanDriveIndex = {motorService2.CanDriveIndex} (应该是 2)");
        Console.WriteLine($"MotorService.PortName = {motorService2.PortName} (应该是 COM3)");
        Console.WriteLine($"MainViewModel.WindowWidth = {viewModel2.WindowWidth} (应该是 1024)");
        Console.WriteLine($"MainViewModel.Theme = {viewModel2.Theme} (应该是 Dark)");

        Console.WriteLine($"\n已注册对象数量: {ConfigManager.GetRegisteredCount()}");
        Console.WriteLine("\n========== 测试完成 ==========");
    }
}