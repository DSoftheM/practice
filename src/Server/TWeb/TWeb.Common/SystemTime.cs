namespace TWeb.Common;

public static class SystemTime
{
    private static Func<DateTime> _provider;

    static SystemTime()
    {
        _provider = () => DateTime.Now;
    }

    public static DateTime Now => _provider();
    public static DateTime UtcNow => DateTime.UtcNow;

    public static void SetProvider(Func<DateTime> provider)
    {
        _provider = provider;
    }
}