using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ZedGraph;

namespace ImageFilters
{
    public partial class Form2 : Form
    {
        byte[,] ImageMatrix; public Form2(byte[,] img)
        {
            InitializeComponent();

            ImageMatrix = img;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] windowSizes = { 3, 5, 7 };

            PointPairList quickSortList = new PointPairList();
            PointPairList countingSortList = new PointPairList();
            PointPairList kthSmallestList = new PointPairList();

            PointPairList separateMinMaxList = new PointPairList();
            PointPairList efficientMinMaxList = new PointPairList();

            foreach (int ws in windowSizes)
            {
                // ===============================
                // Median Filter - Quick Sort
                // ===============================
                int startTime = System.Environment.TickCount;

                byte[,] resultQuick = ImageOperations.MedianFilter_QuickSort(ImageMatrix, ws);

                int endTime = System.Environment.TickCount;

                int quickTime = endTime - startTime;


                // ===============================
                // Median Filter - Counting Sort
                // ===============================
                startTime = System.Environment.TickCount;

                byte[,] resultCounting = ImageOperations.MedianFilter_CountingSort(ImageMatrix, ws);

                endTime = System.Environment.TickCount;

                int countingTime = endTime - startTime;


                // ===============================
                // Median Filter - Kth Smallest
                // ===============================
                startTime = System.Environment.TickCount;

                byte[,] resultKth = ImageOperations.MedianFilter_KthElement(ImageMatrix, ws);

                endTime = System.Environment.TickCount;

                int kthTime = endTime - startTime;


                // ===============================
                // Midpoint Filter - Separate Min Max
                // ===============================
                startTime = System.Environment.TickCount;

                byte[,] resultSeparate = ImageOperations.MidpointFilter_SeparateMinMax(ImageMatrix, ws);

                endTime = System.Environment.TickCount;

                int separateTime = endTime - startTime;


                // ===============================
                // Midpoint Filter - Efficient Min Max
                // ===============================
                startTime = System.Environment.TickCount;

                byte[,] resultEfficient = ImageOperations.MidpointFilter_EfficientMinMax(ImageMatrix, ws);

                endTime = System.Environment.TickCount;

                int efficientTime = endTime - startTime;


                // Add values to graph lists
                quickSortList.Add(ws, quickTime);
                countingSortList.Add(ws, countingTime);
                kthSmallestList.Add(ws, kthTime);

                separateMinMaxList.Add(ws, separateTime);
                efficientMinMaxList.Add(ws, efficientTime);
            }

            DrawMedianGraph(quickSortList, countingSortList, kthSmallestList);
            DrawMidpointGraph(separateMinMaxList, efficientMinMaxList);
        }
        private void DrawMedianGraph(PointPairList quickSortList,
                             PointPairList countingSortList,
                             PointPairList kthSmallestList)
        {
            GraphPane pane = zedGraphControl1.GraphPane;

            pane.CurveList.Clear();

            pane.Title.Text = "Median Filter Execution Time";
            pane.XAxis.Title.Text = "Window Size";
            pane.YAxis.Title.Text = "Execution Time (ms)";

            pane.AddCurve("Quick Sort", quickSortList, Color.Red, SymbolType.Circle);
            pane.AddCurve("Counting Sort", countingSortList, Color.Blue, SymbolType.Diamond);
            pane.AddCurve("Kth Smallest", kthSmallestList, Color.Green, SymbolType.Square);

            zedGraphControl1.AxisChange();
            zedGraphControl1.Invalidate();
        }
        private void DrawMidpointGraph(PointPairList separateMinMaxList,
                               PointPairList efficientMinMaxList)
        {
            GraphPane pane = zedGraphControl2.GraphPane;

            pane.CurveList.Clear();

            pane.Title.Text = "Midpoint Filter Execution Time";
            pane.XAxis.Title.Text = "Window Size";
            pane.YAxis.Title.Text = "Execution Time (ms)";

            pane.AddCurve("Separate Min and Max", separateMinMaxList, Color.Purple, SymbolType.Circle);
            pane.AddCurve("Efficient Min and Max", efficientMinMaxList, Color.Orange, SymbolType.Diamond);

            zedGraphControl2.AxisChange();
            zedGraphControl2.Invalidate();
        }
    }
}