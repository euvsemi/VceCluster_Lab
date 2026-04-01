using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MECF.Framework.UI.Client.IndustrialControl
{
	/// <summary>
	/// HslPipeLineThree.xaml 的交互逻辑
	/// </summary>
	public partial class PipeLineCross : UserControl
	{
		public PipeLineCross()
		{
			InitializeComponent();


			offect1DoubleAnimation = new DoubleAnimation(0, 10, TimeSpan.FromMilliseconds(1000));
			offect1DoubleAnimation.RepeatBehavior = RepeatBehavior.Forever;

			BeginAnimation(LineOffect1Property, offect1DoubleAnimation);



			offect2DoubleAnimation = new DoubleAnimation(0, 10, TimeSpan.FromMilliseconds(1000));
			offect2DoubleAnimation.RepeatBehavior = RepeatBehavior.Forever;

			BeginAnimation(LineOffect2Property, offect2DoubleAnimation);


			offect3DoubleAnimation = new DoubleAnimation(0, 10, TimeSpan.FromMilliseconds(1000));
			offect3DoubleAnimation.RepeatBehavior = RepeatBehavior.Forever;

			BeginAnimation(LineOffect3Property, offect3DoubleAnimation);


			offect4DoubleAnimation = new DoubleAnimation(0, 10, TimeSpan.FromMilliseconds(1000));
			offect4DoubleAnimation.RepeatBehavior = RepeatBehavior.Forever;

			BeginAnimation(LineOffect4Property, offect4DoubleAnimation);

			offect5DoubleAnimation = new DoubleAnimation(0, 10, TimeSpan.FromMilliseconds(1000));
			offect5DoubleAnimation.RepeatBehavior = RepeatBehavior.Forever;

			BeginAnimation(LineOffect5Property, offect5DoubleAnimation);

			offect6DoubleAnimation = new DoubleAnimation(0, 10, TimeSpan.FromMilliseconds(1000));
			offect6DoubleAnimation.RepeatBehavior = RepeatBehavior.Forever;

			BeginAnimation(LineOffect6Property, offect6DoubleAnimation);
		}


		/// <summary>
		/// 获取或设置管道控件的边缘颜色
		/// </summary>
		public Color EdgeColor
		{
			get { return (Color)GetValue(EdgeColorProperty); }
			set { SetValue(EdgeColorProperty, value); }
		}

		// Using a DependencyProperty as the backing store for EdgeColor.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty EdgeColorProperty =
			DependencyProperty.Register("EdgeColor", typeof(Color), typeof(PipeLineCross), new PropertyMetadata(Colors.DimGray));

		/// <summary>
		/// 管道的中心颜色
		/// </summary>
		public Color CenterColor
		{
			get { return (Color)GetValue(CenterColorProperty); }
			set { SetValue(CenterColorProperty, value); }
		}

		// Using a DependencyProperty as the backing store for CenterColor.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty CenterColorProperty =
			DependencyProperty.Register("CenterColor", typeof(Color), typeof(PipeLineCross), new PropertyMetadata(Colors.LightGray));

		/// <summary>
		/// 获取或设置管道1号线是否激活液体显示
		/// </summary>
		public bool PipeLineActive1
		{
			get { return (bool)GetValue(PipeLineActive1Property); }
			set { SetValue(PipeLineActive1Property, value); }
		}

		// Using a DependencyProperty as the backing store for PipeLineActive1.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty PipeLineActive1Property =
			DependencyProperty.Register("PipeLineActive1", typeof(bool), typeof(PipeLineCross), new PropertyMetadata(false));

		/// <summary>
		/// 获取或设置管道2号线是否激活液体显示
		/// </summary>
		public bool PipeLineActive2
		{
			get { return (bool)GetValue(PipeLineActive2Property); }
			set { SetValue(PipeLineActive2Property, value); }
		}

		// Using a DependencyProperty as the backing store for PipeLineActive2.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty PipeLineActive2Property =
			DependencyProperty.Register("PipeLineActive2", typeof(bool), typeof(PipeLineCross), new PropertyMetadata(false));

		/// <summary>
		/// 获取或设置管道3号线是否激活液体显示
		/// </summary>
		public bool PipeLineActive3
		{
			get { return (bool)GetValue(PipeLineActive3Property); }
			set { SetValue(PipeLineActive3Property, value); }
		}

		// Using a DependencyProperty as the backing store for PipeLineActive3.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty PipeLineActive3Property =
			DependencyProperty.Register("PipeLineActive3", typeof(bool), typeof(PipeLineCross), new PropertyMetadata(false));

		/// <summary>
		/// 获取或设置管道1号线液体流动的速度，0为静止，正数为正向流动，负数为反向流动   水平方向
		/// </summary>
		public double MoveSpeed_H
		{
			get { return (double)GetValue(MoveSpeed_HProperty); }
			set { SetValue(MoveSpeed_HProperty, value); }
		}

		// Using a DependencyProperty as the backing store for MoveSpeed1.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty MoveSpeed_HProperty =
			DependencyProperty.Register("MoveSpeed_H", typeof(double), typeof(PipeLineCross),
				new PropertyMetadata(0d, new PropertyChangedCallback(MoveSpeed_HPropertyChangedCallback)));

		public static void MoveSpeed_HPropertyChangedCallback(DependencyObject dependency, DependencyPropertyChangedEventArgs e)
		{
			PipeLineCross pipeLine = (PipeLineCross)dependency;
			pipeLine.UpdateMoveSpeed_H();
		}

		private DoubleAnimation offect1DoubleAnimation = null;

		public void UpdateMoveSpeed_H()
		{
			if (MoveSpeed_H > 0)
			{
				path1.Visibility = Visibility.Visible;
				offect1DoubleAnimation.From = 0d;
				offect1DoubleAnimation.To = 10d;
				offect1DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / MoveSpeed_H);
				BeginAnimation(LineOffect1Property, offect1DoubleAnimation);
			}
			else if (MoveSpeed_H < 0)
			{
				path1.Visibility = Visibility.Visible;
				offect1DoubleAnimation.From = 0d;
				offect1DoubleAnimation.To = -10d;
				offect1DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / Math.Abs(MoveSpeed_H));
				BeginAnimation(LineOffect1Property, offect1DoubleAnimation);
			}
			else
			{
				offect1DoubleAnimation.From = 0d;
				offect1DoubleAnimation.To = 0d;
				BeginAnimation(LineOffect1Property, offect1DoubleAnimation);
				path1.Visibility = Visibility.Hidden;
			}
		}

		/// <summary>
		/// 获取或设置管道2号线液体流动的速度，0为静止，正数为正向流动，负数为反向流动
		/// </summary>
		public double MoveSpeed_LD
		{
			get { return (double)GetValue(MoveSpeed_LDProperty); }
			set { SetValue(MoveSpeed_LDProperty, value); }
		}

		// Using a DependencyProperty as the backing store for MoveSpeed2.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty MoveSpeed_LDProperty =
			DependencyProperty.Register("MoveSpeed_LD", typeof(double), typeof(PipeLineCross),
				new PropertyMetadata(0d, new PropertyChangedCallback(MoveSpeed_LDPropertyChangedCallback)));

		public static void MoveSpeed_LDPropertyChangedCallback(DependencyObject dependency, DependencyPropertyChangedEventArgs e)
		{
			PipeLineCross pipeLine = (PipeLineCross)dependency;
			pipeLine.UpdateMoveSpeed_LD();
		}

		private DoubleAnimation offect2DoubleAnimation = null;

		public void UpdateMoveSpeed_LD()
		{
			if (MoveSpeed_LD > 0)
			{
				path2.Visibility = Visibility.Visible;
				offect2DoubleAnimation.From = 0d;
				offect2DoubleAnimation.To = -10d;
				offect2DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / MoveSpeed_LD);
				BeginAnimation(LineOffect2Property, offect2DoubleAnimation);
			}
			else if (MoveSpeed_LD < 0)
			{
				path2.Visibility = Visibility.Visible;
				offect2DoubleAnimation.From = 0d;
				offect2DoubleAnimation.To = 10d;
				offect2DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / Math.Abs(MoveSpeed_LD));
				BeginAnimation(LineOffect2Property, offect2DoubleAnimation);
			}
			else
			{
				offect2DoubleAnimation.From = 0d;
				offect2DoubleAnimation.To = 0d;
				BeginAnimation(LineOffect2Property, offect2DoubleAnimation);
				path2.Visibility = Visibility.Hidden;
			}
		}

		/// <summary>
		/// 获取或设置管道3号线液体流动的速度，0为静止，正数为正向流动，负数为反向流动
		/// </summary>
		public double MoveSpeed_RD
		{
			get { return (double)GetValue(MoveSpeed_RDProperty); }
			set { SetValue(MoveSpeed_RDProperty, value); }
		}

		// Using a DependencyProperty as the backing store for MoveSpeed3.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty MoveSpeed_RDProperty =
			DependencyProperty.Register("MoveSpeed_RD", typeof(double), typeof(PipeLineCross),
				new PropertyMetadata(0d, new PropertyChangedCallback(MoveSpeed_RDPropertyChangedCallback)));

		public static void MoveSpeed_RDPropertyChangedCallback(DependencyObject dependency, DependencyPropertyChangedEventArgs e)
		{
			PipeLineCross pipeLine = (PipeLineCross)dependency;
			pipeLine.UpdateMoveSpeed_RD();
		}

		private DoubleAnimation offect3DoubleAnimation = null;

		public void UpdateMoveSpeed_RD()
		{
			if (MoveSpeed_RD > 0)
			{
				path3.Visibility = Visibility.Visible;
				offect3DoubleAnimation.From = 0d;
				offect3DoubleAnimation.To = -10d;
				offect3DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / MoveSpeed_RD);
				BeginAnimation(LineOffect3Property, offect3DoubleAnimation);
			}
			else if (MoveSpeed_RD < 0)
			{
				path3.Visibility = Visibility.Visible;
				offect3DoubleAnimation.From = 0d;
				offect3DoubleAnimation.To = 10d;
				offect3DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / Math.Abs(MoveSpeed_RD));
				BeginAnimation(LineOffect3Property, offect3DoubleAnimation);
			}
			else
			{
				offect3DoubleAnimation.From = 0d;
				offect3DoubleAnimation.To = 0d;
				BeginAnimation(LineOffect3Property, offect3DoubleAnimation);
				path3.Visibility = Visibility.Hidden;
			}
		}


		/// <summary>
		/// 获取或设置管道2号线液体流动的速度，0为静止，正数为正向流动，负数为反向流动
		/// </summary>
		public double MoveSpeed_V
		{
			get { return (double)GetValue(MoveSpeed_VProperty); }
			set { SetValue(MoveSpeed_VProperty, value); }
		}

		// Using a DependencyProperty as the backing store for MoveSpeed2.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty MoveSpeed_VProperty =
			DependencyProperty.Register("MoveSpeed_V", typeof(double), typeof(PipeLineCross),
				new PropertyMetadata(0d, new PropertyChangedCallback(MoveSpeed_VPropertyChangedCallback)));

		public static void MoveSpeed_VPropertyChangedCallback(DependencyObject dependency, DependencyPropertyChangedEventArgs e)
		{
			PipeLineCross pipeLine = (PipeLineCross)dependency;
			pipeLine.UpdateMoveSpeed_V();
		}
		private DoubleAnimation offect4DoubleAnimation = null;

		public void UpdateMoveSpeed_V()
		{
			if (MoveSpeed_V > 0)
			{
				path6.Visibility = Visibility.Visible;
				offect6DoubleAnimation.From = 0d;
				offect6DoubleAnimation.To = -10d;
				offect6DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / MoveSpeed_V);
				BeginAnimation(LineOffect6Property, offect6DoubleAnimation);
			}
			else if (MoveSpeed_V < 0)
			{
				path6.Visibility = Visibility.Visible;
				offect6DoubleAnimation.From = 0d;
				offect6DoubleAnimation.To = 10d;
				offect6DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / Math.Abs(MoveSpeed_V));
				BeginAnimation(LineOffect6Property, offect6DoubleAnimation);
			}
			else
			{
				offect6DoubleAnimation.From = 0d;
				offect6DoubleAnimation.To = 0d;
				BeginAnimation(LineOffect6Property, offect6DoubleAnimation);
				path6.Visibility = Visibility.Hidden;
			}
		}


		/// <summary>
		/// 获取或设置管道2号线液体流动的速度，0为静止，正数为正向流动，负数为反向流动
		/// </summary>
		public double MoveSpeed_UL
		{
			get { return (double)GetValue(MoveSpeed_ULProperty); }
			set { SetValue(MoveSpeed_ULProperty, value); }
		}

		// Using a DependencyProperty as the backing store for MoveSpeed2.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty MoveSpeed_ULProperty =
			DependencyProperty.Register("MoveSpeed_UL", typeof(double), typeof(PipeLineCross),
				new PropertyMetadata(0d, new PropertyChangedCallback(MoveSpeed_ULPropertyChangedCallback)));

		public static void MoveSpeed_ULPropertyChangedCallback(DependencyObject dependency, DependencyPropertyChangedEventArgs e)
		{
			PipeLineCross pipeLine = (PipeLineCross)dependency;
			pipeLine.UpdateMoveSpeed_UL();
		}
		private DoubleAnimation offect5DoubleAnimation = null;

		public void UpdateMoveSpeed_UL()
		{
			if (MoveSpeed_UL > 0)
			{
				path5.Visibility = Visibility.Visible;
				offect5DoubleAnimation.From = 0d;
				offect5DoubleAnimation.To = 10d;
				offect5DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / MoveSpeed_UL);
				BeginAnimation(LineOffect5Property, offect5DoubleAnimation);
			}
			else if (MoveSpeed_UL < 0)
			{
				path5.Visibility = Visibility.Visible;
				offect5DoubleAnimation.From = 0d;
				offect5DoubleAnimation.To = -10d;
				offect5DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / Math.Abs(MoveSpeed_UL));
				BeginAnimation(LineOffect5Property, offect5DoubleAnimation);
			}
			else
			{
				offect5DoubleAnimation.From = 0d;
				offect5DoubleAnimation.To = 0d;
				BeginAnimation(LineOffect5Property, offect5DoubleAnimation);
				path5.Visibility = Visibility.Hidden;
			}
		}

		/// <summary>
		/// 获取或设置管道2号线液体流动的速度，0为静止，正数为正向流动，负数为反向流动
		/// </summary>
		public double MoveSpeed_UR
		{
			get { return (double)GetValue(MoveSpeed_URProperty); }
			set { SetValue(MoveSpeed_URProperty, value); }
		}


		// Using a DependencyProperty as the backing store for MoveSpeed2.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty MoveSpeed_URProperty =
			DependencyProperty.Register("MoveSpeed_UR", typeof(double), typeof(PipeLineCross),
				new PropertyMetadata(0d, new PropertyChangedCallback(MoveSpeed_URPropertyChangedCallback)));

		public static void MoveSpeed_URPropertyChangedCallback(DependencyObject dependency, DependencyPropertyChangedEventArgs e)
		{
			PipeLineCross pipeLine = (PipeLineCross)dependency;
			pipeLine.UpdateMoveSpeed_UR();
		}
		private DoubleAnimation offect6DoubleAnimation = null;

		public void UpdateMoveSpeed_UR()
		{
			if (MoveSpeed_UR > 0)
			{
				path4.Visibility = Visibility.Visible;
				offect4DoubleAnimation.From = 0d;
				offect4DoubleAnimation.To = 10d;
				offect4DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / MoveSpeed_UR);
				BeginAnimation(LineOffect4Property, offect4DoubleAnimation);
			}
			else if (MoveSpeed_UR < 0)
			{
				path4.Visibility = Visibility.Visible;
				offect4DoubleAnimation.From = 0d;
				offect4DoubleAnimation.To = -10d;
				offect4DoubleAnimation.Duration = TimeSpan.FromMilliseconds(300 / Math.Abs(MoveSpeed_UR));
				BeginAnimation(LineOffect4Property, offect4DoubleAnimation);
			}
			else
			{
				offect4DoubleAnimation.From = 0d;
				offect4DoubleAnimation.To = 0d;
				BeginAnimation(LineOffect4Property, offect4DoubleAnimation);
				path4.Visibility = Visibility.Hidden;
			}
		}



		/// <summary>
		/// 管道1的偏移
		/// </summary>
		public double LineOffect1
		{
			get { return (double)GetValue(LineOffect1Property); }
			set { SetValue(LineOffect1Property, value); }
		}

		// Using a DependencyProperty as the backing store for LineOffect1.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty LineOffect1Property =
			DependencyProperty.Register("LineOffect1", typeof(double), typeof(PipeLineCross), new PropertyMetadata(0d));

		/// <summary>
		/// 管道2的偏移
		/// </summary>
		public double LineOffect2
		{
			get { return (double)GetValue(LineOffect2Property); }
			set { SetValue(LineOffect2Property, value); }
		}

		// Using a DependencyProperty as the backing store for LineOffect2.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty LineOffect2Property =
			DependencyProperty.Register("LineOffect2", typeof(double), typeof(PipeLineCross), new PropertyMetadata(0d));

		/// <summary>
		/// 管道3的偏移
		/// </summary>
		public double LineOffect3
		{
			get { return (double)GetValue(LineOffect3Property); }
			set { SetValue(LineOffect3Property, value); }
		}

		// Using a DependencyProperty as the backing store for LineOffect3.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty LineOffect3Property =
			DependencyProperty.Register("LineOffect3", typeof(double), typeof(PipeLineCross), new PropertyMetadata(0d));

		/// <summary>
		/// 管道4的偏移
		/// </summary>
		public double LineOffect4
		{
			get { return (double)GetValue(LineOffect4Property); }
			set { SetValue(LineOffect4Property, value); }
		}

		// Using a DependencyProperty as the backing store for LineOffect3.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty LineOffect4Property =
			DependencyProperty.Register("LineOffect4", typeof(double), typeof(PipeLineCross), new PropertyMetadata(0d));


		/// <summary>
		/// 管道3的偏移
		/// </summary>
		public double LineOffect5
		{
			get { return (double)GetValue(LineOffect5Property); }
			set { SetValue(LineOffect5Property, value); }
		}

		// Using a DependencyProperty as the backing store for LineOffect3.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty LineOffect5Property =
			DependencyProperty.Register("LineOffect5", typeof(double), typeof(PipeLineCross), new PropertyMetadata(0d));


		/// <summary>
		/// 管道3的偏移
		/// </summary>
		public double LineOffect6
		{
			get { return (double)GetValue(LineOffect6Property); }
			set { SetValue(LineOffect6Property, value); }
		}

		// Using a DependencyProperty as the backing store for LineOffect3.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty LineOffect6Property =
			DependencyProperty.Register("LineOffect6", typeof(double), typeof(PipeLineCross), new PropertyMetadata(0d));




		/// <summary>
		/// 获取或设置中间管道线的宽度信息，默认为3
		/// </summary>
		public int PipeLineWidth
		{
			get { return (int)GetValue(PipeLineWidthProperty); }
			set { SetValue(PipeLineWidthProperty, value); }
		}

		// Using a DependencyProperty as the backing store for PipeLineWidth.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty PipeLineWidthProperty =
			DependencyProperty.Register("PipeLineWidth", typeof(int), typeof(PipeLineCross), new PropertyMetadata(2));

		/// <summary>
		/// 获取或设置流动状态时管道控件的中心颜色
		/// </summary>
		public Color ActiveLineCenterColor
		{
			get { return (Color)GetValue(ActiveLineCenterColorProperty); }
			set { SetValue(ActiveLineCenterColorProperty, value); }
		}

		// Using a DependencyProperty as the backing store for ActiveLineCenterColor.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty ActiveLineCenterColorProperty =
			DependencyProperty.Register("ActiveLineCenterColor", typeof(Color), typeof(PipeLineCross), new PropertyMetadata(Colors.DodgerBlue));

		/// <summary>
		/// 获取或设置管道的宽度，默认为30
		/// </summary>
		public int PipeWidth
		{
			get { return (int)GetValue(PipeWidthProperty); }
			set { SetValue(PipeWidthProperty, value); }
		}

		// Using a DependencyProperty as the backing store for PipeWidth.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty PipeWidthProperty =
			DependencyProperty.Register("PipeWidth", typeof(int), typeof(PipeLineCross),
				new PropertyMetadata(30, new PropertyChangedCallback(PipeWidthPropertyChangedCallback)));


		public static void PipeWidthPropertyChangedCallback(DependencyObject dependency, DependencyPropertyChangedEventArgs e)
		{
			PipeLineCross pipeLine = (PipeLineCross)dependency;
			pipeLine.PipeWidthUpdate();
		}

		public void PipeWidthUpdate()
		{
			UpdatePath();
		}


		protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
		{
			UpdatePath();
			base.OnRenderSizeChanged(sizeInfo);
		}

		public void UpdatePath()
		{
			polygon1.Points = new PointCollection(new Point[]
			{
				new Point(ActualWidth / 2 - PipeWidth / 2d, PipeWidth),
				new Point(ActualWidth / 2, PipeWidth / 2d),
				new Point(ActualWidth / 2 + PipeWidth / 2d, PipeWidth),
				new Point(ActualWidth / 2 + PipeWidth / 2d, ActualHeight),
				new Point(ActualWidth / 2 - PipeWidth / 2d, ActualHeight),
				new Point(ActualWidth / 2 - PipeWidth / 2d, PipeWidth),
			});


			polygon2.Points = new PointCollection(new Point[]
			{
				new Point(ActualWidth / 2 - PipeWidth / 2d, 0),
				new Point(ActualWidth / 2, PipeWidth / 2d),
				new Point(ActualWidth / 2 + PipeWidth / 2d, 0),
				new Point(ActualWidth / 2 + PipeWidth / 2d, -ActualHeight+PipeWidth/2d),
				new Point(ActualWidth / 2 - PipeWidth / 2d, -ActualHeight+PipeWidth/2d),
				new Point(ActualWidth / 2 - PipeWidth / 2d, -PipeWidth),
			});

			var g1 = new StreamGeometry();
			using (StreamGeometryContext context = g1.Open())
			{
				context.BeginFigure(new Point(0, PipeWidth / 2d), false, false);
				context.LineTo(new Point(ActualWidth, PipeWidth / 2d), true, false);
			}
			path1.Data = g1;

			var g6 = new StreamGeometry();
			using (StreamGeometryContext context = g6.Open())
			{
				context.BeginFigure(new Point(ActualWidth/2d, -ActualHeight), false, false);
				context.LineTo(new Point(ActualWidth / 2d, ActualHeight), true, false);
			}
			path6.Data = g6;

			var g2 = new StreamGeometry();
			using (StreamGeometryContext context = g2.Open())
			{
				context.BeginFigure(new Point(0, PipeWidth / 2d), false, false);
				context.LineTo(new Point(ActualWidth / 2 - PipeWidth / 2d, PipeWidth / 2d), true, false);
				context.ArcTo(new Point(ActualWidth / 2, PipeWidth), new Size(PipeWidth / 2d, PipeWidth / 2d), 0, false, SweepDirection.Clockwise, true, false);
				context.LineTo(new Point(ActualWidth / 2, ActualHeight), true, false);
			}
			path2.Data = g2;

			var g3 = new StreamGeometry();
			using (StreamGeometryContext context = g3.Open())
			{
				context.BeginFigure(new Point(ActualWidth, PipeWidth / 2d), false, false);
				context.LineTo(new Point(ActualWidth / 2 + PipeWidth / 2d, PipeWidth / 2d), true, false);
				context.ArcTo(new Point(ActualWidth / 2, PipeWidth), new Size(PipeWidth / 2d, PipeWidth / 2d), 0, false, SweepDirection.Counterclockwise, true, false);
				context.LineTo(new Point(ActualWidth / 2, ActualHeight), true, false);
			}
			path3.Data = g3;


			var g5 = new StreamGeometry();
			using (StreamGeometryContext context = g5.Open())
			{
				context.BeginFigure(new Point(0, PipeWidth / 2d), false, false);
				context.LineTo(new Point(ActualWidth / 2 - PipeWidth / 2d, PipeWidth / 2d), true, false);
				context.ArcTo(new Point(ActualWidth / 2, 0), new Size(PipeWidth / 2d, PipeWidth / 2d), 0, false, SweepDirection.Counterclockwise, true, false);
				context.LineTo(new Point(ActualWidth / 2, -ActualHeight), true, false);
			}
			path5.Data = g5;

			var g4 = new StreamGeometry();
			using (StreamGeometryContext context = g4.Open())
			{
				context.BeginFigure(new Point(ActualWidth, PipeWidth / 2d), false, false);
				context.LineTo(new Point(ActualWidth / 2 + PipeWidth / 2d, PipeWidth / 2d), true, false);
				context.ArcTo(new Point(ActualWidth / 2,0), new Size(PipeWidth / 2d, PipeWidth / 2d), 0, false, SweepDirection.Clockwise, true, false);
				context.LineTo(new Point(ActualWidth / 2, -ActualHeight), true, false);
			}
			path4.Data = g4;


		}
	}
}
