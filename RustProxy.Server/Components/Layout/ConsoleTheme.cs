using MudBlazor;

namespace RustProxy.Server.Components.Layout;

/// <summary>Defines the shared MudBlazor theme for the RustProxy console and sign-in pages.</summary>
public static class ConsoleTheme
{
    private static readonly string[] SansFontFamily =
    [
        "Segoe UI Variable",
        "Segoe UI",
        "Inter",
        "system-ui",
        "-apple-system",
        "BlinkMacSystemFont",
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
                Primary = "#C85328",
                PrimaryDarken = "#A6411C",
                PrimaryLighten = "#E06B3E",
                Secondary = "#2F6F62",
                SecondaryDarken = "#225349",
                SecondaryLighten = "#438B7D",
                Tertiary = "#3B5561",
                Info = "#2563EB",
                Success = "#1F8A5B",
                Warning = "#D97706",
                Error = "#C8372D",
                Dark = "#182728",
                Background = "#F5F6F4",
                BackgroundGray = "#ECEFEA",
                Surface = "#FFFFFF",
                DrawerBackground = "#162425",
                DrawerText = "#C8D6D3",
                DrawerIcon = "#8CA49F",
                AppbarBackground = "#FFFFFF",
                AppbarText = "#1B2528",
                TextPrimary = "#1B2528",
                TextSecondary = "#5B696E",
                TextDisabled = "#98A4A8",
                ActionDefault = "#5B696E",
                LinesDefault = "#E0E6E3",
                LinesInputs = "#C8D2CE",
                Divider = "#E0E6E3",
                DividerLight = "#EEF2F0",
                TableLines = "#E0E6E3",
                TableHover = "#F5F8F6"
            },
            PaletteDark = new PaletteDark
            {
                Primary = "#E56B3E",
                PrimaryDarken = "#C85328",
                PrimaryLighten = "#F08A63",
                Secondary = "#4BA693",
                SecondaryDarken = "#358574",
                SecondaryLighten = "#69BDA9",
                Tertiary = "#7A99A8",
                Info = "#60A5FA",
                Success = "#34D399",
                Warning = "#FBBF24",
                Error = "#F87171",
                Dark = "#0F1718",
                Background = "#101718",
                BackgroundGray = "#162022",
                Surface = "#172224",
                DrawerBackground = "#111A1B",
                DrawerText = "#C8D6D3",
                DrawerIcon = "#7F9994",
                AppbarBackground = "#151F21",
                AppbarText = "#E7EFEE",
                TextPrimary = "#E7EFEE",
                TextSecondary = "#98ABA8",
                TextDisabled = "#5C6E6B",
                ActionDefault = "#A5B8B4",
                LinesDefault = "rgba(255, 255, 255, 0.10)",
                LinesInputs = "rgba(255, 255, 255, 0.20)",
                Divider = "rgba(255, 255, 255, 0.10)",
                DividerLight = "rgba(255, 255, 255, 0.06)",
                TableLines = "rgba(255, 255, 255, 0.10)",
                TableHover = "rgba(255, 255, 255, 0.04)"
            },
            Typography = new Typography
            {
                Default = new DefaultTypography
                {
                    FontFamily = SansFontFamily,
                    FontSize = "0.875rem",
                    LineHeight = "1.5"
                },
                H4 = new H4Typography
                {
                    FontFamily = SansFontFamily,
                    FontSize = "1.75rem",
                    FontWeight = "700",
                    LineHeight = "1.2",
                    LetterSpacing = "-0.025em"
                },
                H5 = new H5Typography
                {
                    FontFamily = SansFontFamily,
                    FontSize = "1.35rem",
                    FontWeight = "700",
                    LineHeight = "1.25",
                    LetterSpacing = "-0.02em"
                },
                H6 = new H6Typography
                {
                    FontFamily = SansFontFamily,
                    FontSize = "1.05rem",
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
                DefaultBorderRadius = "12px",
                DrawerWidthLeft = "260px",
                AppbarHeight = "64px"
            }
        };
    }
}
