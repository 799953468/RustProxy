using MudBlazor;

namespace RustProxy.Server.Components.Layout;

/// <summary>Defines the shared MudBlazor theme for the RustProxy console and sign-in layouts.</summary>
public static class ConsoleTheme
{
    private static readonly string[] SansFontFamily =
    [
        "Segoe UI Variable",
        "Segoe UI",
        "PingFang SC",
        "Microsoft YaHei UI",
        "system-ui",
        "-apple-system",
        "sans-serif"
    ];

    private static readonly MudTheme SharedTheme = CreateTheme();

    /// <summary>Gets the shared theme instance used across layouts.</summary>
    public static MudTheme Instance
    {
        get
        {
            return SharedTheme;
        }
    }

    private static MudTheme CreateTheme()
    {
        return new MudTheme
        {
            PaletteLight = new PaletteLight
            {
                Primary = "#C44B1E",
                PrimaryDarken = "#A53B14",
                PrimaryLighten = "#DF6638",
                Secondary = "#1A6E5C",
                SecondaryDarken = "#135547",
                SecondaryLighten = "#2C8A76",
                Tertiary = "#4E5B68",
                Info = "#1D4ED8",
                Success = "#15803D",
                Warning = "#B45309",
                Error = "#B91C1C",
                Dark = "#11161B",
                Background = "#F4F5F7",
                BackgroundGray = "#F8F9FB",
                Surface = "#FFFFFF",
                DrawerBackground = "#11161B",
                DrawerText = "#C9D3DC",
                DrawerIcon = "#7D8D9C",
                AppbarBackground = "#FFFFFF",
                AppbarText = "#131920",
                TextPrimary = "#131920",
                TextSecondary = "#4E5B68",
                TextDisabled = "#9AA6B2",
                ActionDefault = "#4E5B68",
                LinesDefault = "#DDE2E8",
                LinesInputs = "#C5CDD6",
                Divider = "#DDE2E8",
                DividerLight = "#E9EDF2",
                TableLines = "#E9EDF2",
                TableHover = "#F1F4F8"
            },
            PaletteDark = new PaletteDark
            {
                Primary = "#E56B3E",
                PrimaryDarken = "#CF592D",
                PrimaryLighten = "#EF7D52",
                Secondary = "#4BA693",
                SecondaryDarken = "#3A8E7C",
                SecondaryLighten = "#6FD3BD",
                Tertiary = "#9FB0C0",
                Info = "#60A5FA",
                Success = "#4ADE80",
                Warning = "#FBBF24",
                Error = "#F87171",
                Dark = "#0B1015",
                Background = "#0D1217",
                BackgroundGray = "#111820",
                Surface = "#141C24",
                DrawerBackground = "#0B1015",
                DrawerText = "#C9D3DC",
                DrawerIcon = "#7D8D9C",
                AppbarBackground = "#141C24",
                AppbarText = "#E8EEF4",
                TextPrimary = "#E8EEF4",
                TextSecondary = "#9FB0C0",
                TextDisabled = "#5C6E7E",
                ActionDefault = "#9FB0C0",
                LinesDefault = "#24303D",
                LinesInputs = "#334354",
                Divider = "#24303D",
                DividerLight = "#1C2630",
                TableLines = "#1C2630",
                TableHover = "#1A242F"
            },
            Typography = new Typography
            {
                Default = new DefaultTypography
                {
                    FontFamily = SansFontFamily,
                    FontSize = "0.84375rem",
                    LineHeight = "1.5"
                },
                H4 = new H4Typography
                {
                    FontFamily = SansFontFamily,
                    FontSize = "1.5rem",
                    FontWeight = "700",
                    LineHeight = "1.2",
                    LetterSpacing = "-0.025em"
                },
                H5 = new H5Typography
                {
                    FontFamily = SansFontFamily,
                    FontSize = "1.25rem",
                    FontWeight = "700",
                    LineHeight = "1.25",
                    LetterSpacing = "-0.02em"
                },
                H6 = new H6Typography
                {
                    FontFamily = SansFontFamily,
                    FontSize = "0.9375rem",
                    FontWeight = "650",
                    LineHeight = "1.35",
                    LetterSpacing = "-0.01em"
                },
                Button = new ButtonTypography
                {
                    FontFamily = SansFontFamily,
                    FontWeight = "600",
                    TextTransform = "none",
                    LetterSpacing = "0"
                }
            },
            LayoutProperties = new LayoutProperties
            {
                DefaultBorderRadius = "10px",
                DrawerWidthLeft = "244px",
                AppbarHeight = "54px"
            }
        };
    }
}
