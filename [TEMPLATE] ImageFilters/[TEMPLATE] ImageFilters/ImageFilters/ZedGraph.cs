using System;
using System.Collections.Generic;
using System.Text;
using ZedGraph;
using System.Drawing;
using System.Windows.Forms;

namespace ImageFilters
{
    class GraphManager
    {
        ZedGraphControl _zedObject;
        GraphPane myPane;
        Random ClrRnd;

        public GraphManager(ZedGraphControl ZedObject, string GraphTitle, string XAxisTitle, string YAxisTitle)
        {
            _zedObject = ZedObject;
            ClrRnd = new Random(System.Environment.TickCount);

            myPane = _zedObject.GraphPane;

            // Set the titles and axis labels
            myPane.Title.Text = GraphTitle;
            myPane.XAxis.Title.Text = XAxisTitle;
            myPane.YAxis.Title.Text = YAxisTitle;
                     
        }
        public void DrawGraph()
        {
            _zedObject.AxisChange();
            _zedObject.Invalidate();
        }

        public void AddNewCurve(string CurveName, double[] CurveData_X, double[] CurveData_Y)
        {
            // Make up some data points from the Sine function
            int NumofPoints = CurveData_X.Length;
            PointPairList list = new PointPairList();

            for (int x = 0; x < NumofPoints; x++)
            {
                list.Add(CurveData_X[x], CurveData_Y[x]);
            }

            Color Clr = Color.FromArgb(ClrRnd.Next(255), ClrRnd.Next(255), ClrRnd.Next(255));
            
            // Generate a random-colored curve with circle symbols, and CurveName in the legend
            LineItem myCurve = myPane.AddCurve(CurveName, list, Clr,
                                    SymbolType.Circle);
            
            // Fill the axis background with a color gradient
            myPane.Chart.Fill = new Fill(Color.White, Color.LightGoldenrodYellow, 45F);

            // Fill the pane background with a color gradient
            myPane.Fill = new Fill(Color.White, Color.FromArgb(220, 220, 255), 45F);

            // Calculate the Axis Scale Ranges
            _zedObject.AxisChange();
        }
    }
}
