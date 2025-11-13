using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using EasyConfig.Attributes;

namespace EasyConfig;

 /// <summary>
    /// 配置管理器 - 负责加载和保存配置
    /// </summary>
    public static class ConfigManager
    {
        public const string DefaultConfigFile = "settings.json";
        private static readonly List<object> _registeredObjects = new();
        private static readonly object _lock = new();
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        /// <summary>
        /// 加载配置并应用到对象的标记属性
        /// </summary>
        public static void LoadConfig(object target, string filePath = DefaultConfigFile)
        {
            lock (_lock)
            {
                // 注册对象
                if (!_registeredObjects.Contains(target))
                {
                    _registeredObjects.Add(target);
                }

                // 加载配置文件
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"[ConfigManager] 配置文件不存在: {filePath}");
                    return;
                }

                try
                {
                    string json = File.ReadAllText(filePath);
                    var configDict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, _jsonOptions);
                    
                    if (configDict == null)
                    {
                        Console.WriteLine($"[ConfigManager] 配置文件为空或格式错误");
                        return;
                    }

                    // 遍历对象的所有属性
                    var properties = target.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    
                    foreach (var property in properties)
                    {
                        var attr = property.GetCustomAttribute<ConfigPropertyAttribute>();
                        if (attr == null) continue;

                        string key = attr.CustomKey ?? $"{target.GetType().Name}.{property.Name}";
                        
                        if (configDict.TryGetValue(key, out var jsonElement))
                        {
                            try
                            {
                                var value = JsonSerializer.Deserialize(jsonElement.GetRawText(), property.PropertyType, _jsonOptions);
                                property.SetValue(target, value);
                                Console.WriteLine($"[ConfigManager] 加载配置: {key} = {value}");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"[ConfigManager] 加载配置失败 {key}: {ex.Message}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"[ConfigManager] 配置键不存在: {key}，使用默认值");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ConfigManager] 加载配置文件失败: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 保存所有已注册对象的配置
        /// </summary>
        public static bool SaveAllConfigs(string filePath = DefaultConfigFile)
        {
            lock (_lock)
            {
                try
                {
                    var configDict = new Dictionary<string, object?>();

                    // 遍历所有注册的对象
                    foreach (var obj in _registeredObjects)
                    {
                        var properties = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        
                        foreach (var property in properties)
                        {
                            var attr = property.GetCustomAttribute<ConfigPropertyAttribute>();
                            if (attr == null) continue;

                            string key = attr.CustomKey ?? $"{obj.GetType().Name}.{property.Name}";
                            var value = property.GetValue(obj);
                            
                            configDict[key] = value;
                            Console.WriteLine($"[ConfigManager] 保存配置: {key} = {value}");
                        }
                    }

                    // 序列化并保存
                    string json = JsonSerializer.Serialize(configDict, _jsonOptions);
                    File.WriteAllText(filePath, json);
                    
                    Console.WriteLine($"[ConfigManager] 配置保存成功: {filePath}");
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ConfigManager] 保存配置失败: {ex.Message}");
                    return false;
                }
            }
        }

        /// <summary>
        /// 获取所有已注册的对象数量
        /// </summary>
        public static int GetRegisteredCount() => _registeredObjects.Count;

        /// <summary>
        /// 清空所有已注册的对象（仅用于测试）
        /// </summary>
        public static void ClearRegistrations()
        {
            lock (_lock)
            {
                _registeredObjects.Clear();
            }
        }
    }