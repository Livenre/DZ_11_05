using System;
using System.Linq;
using System.Reflection;
using System.Text;

[AttributeUsage(AttributeTargets.Class)]
public class PluginInfo : Attribute
{
    public string Info { get; }
    public PluginInfo(string info = "Поле обов’язкове") => Info = info;
}

public interface IPlugin
{
    string Name { get; }
    void Execute();
}

[PluginInfo("Виводить привітання")]
public class HelloPlugin : IPlugin
{
    public string Name => "Hello";
    public void Execute() => Console.WriteLine("Привіт із плагіна!");
}

[PluginInfo("Показує поточний час")]
public class TimePlugin : IPlugin
{
    public string Name => "Time";
    public void Execute() => Console.WriteLine($"Зараз {DateTime.Now}");
}

[PluginInfo("Дуже класно рахує")]
public class SuperMath : IPlugin
{
    public string Name => "SuperMath";
    public void Execute() => Console.WriteLine($"1 + 1 = {1+1}");
}

public class Void : IPlugin
{
    public string Name => "Void";
    public void Execute() => Console.WriteLine($"Void");
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Assembly asm = Assembly.GetExecutingAssembly();

        var plugins = asm.GetTypes()
            .Where(t => typeof(IPlugin).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract);

        foreach (var pt in plugins)
        {
            var plugin = (IPlugin?)Activator.CreateInstance(pt);
            Console.WriteLine($"Плагін: {plugin?.Name}");
            plugin?.Execute();

            var info = pt.GetCustomAttribute<PluginInfo>();
            if (info != null)
                Console.WriteLine($"Опис: {info.Info}\n");
            else
                Console.WriteLine("Опис відсутній\n");
        }

    }
}
