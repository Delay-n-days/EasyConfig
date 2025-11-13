namespace EasyConfig.Attributes;


/// <summary>
/// 配置属性特性 - 标记需要持久化的属性
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class ConfigPropertyAttribute : Attribute
{
    /// <summary>
    /// 自定义键名，如果为空则使用"类名.属性名"
    /// </summary>
    public string? CustomKey { get; }

    public ConfigPropertyAttribute(string? customKey = null)
    {
        CustomKey = customKey;
    }
}
