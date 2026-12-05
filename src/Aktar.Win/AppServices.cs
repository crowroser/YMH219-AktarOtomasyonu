using Aktar.Core.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Aktar.Win;

public static class AppServices
{
    public static IServiceProvider Provider { get; set; } = null!;
    public static Employee CurrentEmployee { get; set; } = null!;

    public static T Get<T>() where T : notnull => Provider.GetRequiredService<T>();
}
