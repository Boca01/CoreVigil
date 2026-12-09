using System.Windows;
using System.Windows.Media;

namespace CoreVigil.Services
{
    /// <summary>
    /// Selecciona un perfil visual apropiado para el HUD
    /// segun el area util y la escala DPI de la pantalla.
    /// </summary>
    public sealed class HudLayoutService
    {
        public HudLayoutProfile GetProfile(
            Window window)
        {
            ArgumentNullException.ThrowIfNull(window);

            Rect workArea =
                SystemParameters.WorkArea;

            DpiScale dpi =
                VisualTreeHelper.GetDpi(window);

            bool requiresCompactLayout =
                workArea.Width < 1200.0 ||
                workArea.Height < 720.0 ||
                dpi.DpiScaleX >= 1.50 ||
                dpi.DpiScaleY >= 1.50;

            if (requiresCompactLayout)
            {
                const double outerMargin = 8.0;
                const double contentWidth = 330.0;
                const double contentHeight = 438.0;

                return new HudLayoutProfile
                {
                    Mode = HudLayoutMode.Compact,
                    WindowWidth =
                        contentWidth + (outerMargin * 2.0),
                    WindowHeight =
                        contentHeight + (outerMargin * 2.0),
                    ContentWidth = contentWidth,
                    ContentHeight = contentHeight,
                    OuterMargin = outerMargin,
                    PanelPadding = 14.0,
                    DpiScale = dpi.DpiScaleX
                };
            }

            bool supportsSpaciousLayout =
                workArea.Width >= 1800.0 &&
                workArea.Height >= 1000.0 &&
                dpi.DpiScaleX <= 1.25 &&
                dpi.DpiScaleY <= 1.25;

            if (supportsSpaciousLayout)
            {
                const double outerMargin = 18.0;
                const double contentWidth = 404.0;
                const double contentHeight = 438.0;

                return new HudLayoutProfile
                {
                    Mode = HudLayoutMode.Spacious,
                    WindowWidth =
                        contentWidth + (outerMargin * 2.0),
                    WindowHeight =
                        contentHeight + (outerMargin * 2.0),
                    ContentWidth = contentWidth,
                    ContentHeight = contentHeight,
                    OuterMargin = outerMargin,
                    PanelPadding = 22.0,
                    DpiScale = dpi.DpiScaleX
                };
            }

            const double standardOuterMargin = 14.0;
            const double standardContentWidth = 404.0;
            const double standardContentHeight = 438.0;

            return new HudLayoutProfile
            {
                Mode = HudLayoutMode.Standard,
                WindowWidth =
                    standardContentWidth +
                    (standardOuterMargin * 2.0),
                WindowHeight =
                    standardContentHeight +
                    (standardOuterMargin * 2.0),
                ContentWidth = standardContentWidth,
                ContentHeight = standardContentHeight,
                OuterMargin = standardOuterMargin,
                PanelPadding = 18.0,
                DpiScale = dpi.DpiScaleX
            };
        }
    }
}