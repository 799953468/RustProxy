namespace RustProxy.Server.Components.Shared;

/// <summary>Formats byte counts consistently across console pages.</summary>
public static class ByteSizeFormatter
{
    private const double Kilobyte = 1024d;
    private const double Megabyte = 1024d * 1024d;
    private const double Gigabyte = 1024d * 1024d * 1024d;

    /// <summary>Formats a non-negative byte count into B, KB, MB, or GB.</summary>
    public static string Format(long bytes)
    {
        if (bytes < 0)
        {
            return "0 B";
        }

        if (bytes < 1024L)
        {
            return $"{bytes} B";
        }

        if (bytes < 1024L * 1024L)
        {
            return $"{bytes / Kilobyte:0.0} KB";
        }

        if (bytes < 1024L * 1024L * 1024L)
        {
            return $"{bytes / Megabyte:0.0} MB";
        }

        return $"{bytes / Gigabyte:0.00} GB";
    }
}
