using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using SciChart.Charting.Visuals;

namespace SciChartLab
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // 公司电脑
            SciChartSurface.SetRuntimeLicenseKey("xc9xL6TAMT/gmM7Fl1kRpDL0yUhtKlz2EYxIWbstAh2Dy5zD+/KdY0iaWtnW53nC/GaBu5H0tL/q3dF3tgHsS+kD4pt06uJ6N3f7jzmlr2VEZpScqB2lGE54zUNrgdNx8/EBNBasHHo9yUeecNofiWZy++zTy1Zz/8brJYoxY1W1cXCdeHSC+bnp0F22DdSV3SIvEBL5W+Q3C4OENFV1SpNSYxQEwG27svH+tNzakHZJBdZtHEVpGlO7st6fQXggTlqTEJDB4FraTyZ+F7JX16GbqgC/HQptvOMvP7Osymu/cxn5YiXPeoJwPnWF0NjEdjdGoLFb6TUfxOVdqk5lDUnVoVA7jKpK9w0GjS9FGVadh710fMkeiDzrr9a+ugHx+yAJZUxOkRozKSk3u2IQkp/Z61ciCR5tGEs6lR0ql5QFn3f6otRLfC9bUapKlUWC6sHnLXnYqapUKUg801ozfP5yba7l+nNfguN1Eob4OAof+Oqld4V3TjzS6aC9j5wnm3VvJcfiugda30JD/XW5zkLOSX2j99AJrz0tKJ0HobMAHsSIPYnDioA0BAg+DMreZTnRElC3LdtYnNKgS8E3Xy8FHWS98oAYxXtXZELmiA==");
        }
    }
}
