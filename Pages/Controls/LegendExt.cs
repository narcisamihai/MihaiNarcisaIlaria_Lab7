using Syncfusion.Maui.Toolkit.Charts;

namespace MihaiNarcisaIlaria_Lab7.Pages.Controls
{
    public class LegendExt : ChartLegend
    {
        protected override double GetMaximumSizeCoefficient()
        {
            return 0.5;
        }
    }
}
