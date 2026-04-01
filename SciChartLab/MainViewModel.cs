using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SciChart.Charting.Model.DataSeries;
using SciChart.Data.Model;

namespace SciChartLab
{
    internal class MainViewModel
    {
        public MainViewModel()
        {
            XVisibleRange = new DateRange();
            XVisibleRange.Max = DateTime.Now.AddDays(1);
            XVisibleRange.Min = DateTime.Now.AddDays(-1);
            YVisibleRange = new DoubleRange();
            YVisibleRange.Max = 1000d;
            YVisibleRange.Min = 0d;
            DataSeries = new XyDataSeries<DateTime, double>();
            for (int i = 0; i < 1000; i++)
            {
                DataSeries.Append(DateTime.Now.AddDays(-1).AddMinutes(i), i);
            }
        }

        public IRange<DateTime> XVisibleRange { get; }
        public IRange<double> YVisibleRange { get; }

        public DataSeries<DateTime,double> DataSeries { get; }
    }
}
