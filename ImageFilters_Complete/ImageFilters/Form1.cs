using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ImageFilters
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ── State ────────────────────────────────────────────────
        byte[,] ImageMatrix;   // loaded noisy image

        // ── Open Image ───────────────────────────────────────────
        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Bitmap Images|*.bmp|All Files|*.*";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ImageMatrix = ImageOperations.OpenImage(dlg.FileName);
                ImageOperations.DisplayImage(ImageMatrix, pictureBox1);
                pictureBox2.Image = null;
                lblStatus.Text = string.Format(
                    "Loaded: {0} × {1} pixels",
                    ImageOperations.GetWidth(ImageMatrix),
                    ImageOperations.GetHeight(ImageMatrix));
            }
        }

        // ── Apply Filter ─────────────────────────────────────────
        private void btnApply_Click(object sender, EventArgs e)
        {
            if (ImageMatrix == null)
            { MessageBox.Show("Please open an image first."); return; }

            int WS = (int)numWindowSize.Value;
            if (WS % 2 == 0) { MessageBox.Show("Window size must be odd."); return; }

            byte[,] result = null;
            long start = System.Environment.TickCount;

            string filter = cboFilter.SelectedItem.ToString();
            string method = cboMethod.SelectedItem.ToString();

            if (filter == "Median Filter")
            {
                switch (method)
                {
                    case "Quick Sort":      result = ImageOperations.MedianFilter_QuickSort   (ImageMatrix, WS); break;
                    case "Counting Sort":   result = ImageOperations.MedianFilter_CountingSort(ImageMatrix, WS); break;
                    case "Kth Smallest":    result = ImageOperations.MedianFilter_KthSmallest (ImageMatrix, WS); break;
                    case "Running Histogram (Bonus)":
                                            result = ImageOperations.MedianFilter_RunningHistogram(ImageMatrix, WS); break;
                }
            }
            else // Midpoint Filter
            {
                switch (method)
                {
                    case "Separate Min & Max": result = ImageOperations.MidpointFilter_SeparateMinMax  (ImageMatrix, WS); break;
                    case "Efficient Min & Max": result = ImageOperations.MidpointFilter_EfficientMinMax(ImageMatrix, WS); break;
                }
            }

            long elapsed = System.Environment.TickCount - start;

            if (result != null)
            {
                ImageOperations.DisplayImage(result, pictureBox2);
                lblStatus.Text = string.Format(
                    "{0} | {1} | WS={2} | Time={3} ms",
                    filter, method, WS, elapsed);
            }
        }

        // ── Show Graph ───────────────────────────────────────────
        private void btnGraph_Click(object sender, EventArgs e)
        {
            if (ImageMatrix == null)
            { MessageBox.Show("Please open an image first."); return; }

            // Window sizes to test: 3, 5, 7, 9, 11
            int[] sizes  = { 3, 5, 7, 9, 11 };
            double[] xs  = Array.ConvertAll(sizes, s => (double)s);

            string filter = cboFilter.SelectedItem.ToString();
            Form graphForm = new Form();
            graphForm.Text   = "Execution Time – " + filter;
            graphForm.Width  = 800;
            graphForm.Height = 550;

            ZedGraph.ZedGraphControl zg = new ZedGraph.ZedGraphControl();
            graphForm.Controls.Add(zg);

            ZedGraph zed = new ZedGraph(zg, filter + " – Execution Time",
                                        "Window Size", "Time (ms)");

            if (filter == "Median Filter")
            {
                string[] methods = { "Quick Sort", "Counting Sort", "Kth Smallest", "Running Histogram (Bonus)" };
                foreach (string m in methods)
                {
                    double[] ys = new double[sizes.Length];
                    for (int i = 0; i < sizes.Length; i++)
                    {
                        long t0 = System.Environment.TickCount;
                        switch (m)
                        {
                            case "Quick Sort":   ImageOperations.MedianFilter_QuickSort   (ImageMatrix, sizes[i]); break;
                            case "Counting Sort":ImageOperations.MedianFilter_CountingSort(ImageMatrix, sizes[i]); break;
                            case "Kth Smallest": ImageOperations.MedianFilter_KthSmallest (ImageMatrix, sizes[i]); break;
                            default:             ImageOperations.MedianFilter_RunningHistogram(ImageMatrix, sizes[i]); break;
                        }
                        ys[i] = System.Environment.TickCount - t0;
                    }
                    zed.AddNewCurve(m, xs, ys);
                }
            }
            else  // Midpoint
            {
                string[] methods = { "Separate Min & Max", "Efficient Min & Max" };
                foreach (string m in methods)
                {
                    double[] ys = new double[sizes.Length];
                    for (int i = 0; i < sizes.Length; i++)
                    {
                        long t0 = System.Environment.TickCount;
                        if (m == "Separate Min & Max")
                            ImageOperations.MidpointFilter_SeparateMinMax  (ImageMatrix, sizes[i]);
                        else
                            ImageOperations.MidpointFilter_EfficientMinMax(ImageMatrix, sizes[i]);
                        ys[i] = System.Environment.TickCount - t0;
                    }
                    zed.AddNewCurve(m, xs, ys);
                }
            }

            zed.DrawGraph(graphForm);
            graphForm.ShowDialog();
        }

        // ── Filter combo changed: update Method combo ─────────────
        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboMethod.Items.Clear();
            if (cboFilter.SelectedItem.ToString() == "Median Filter")
            {
                cboMethod.Items.AddRange(new string[] {
                    "Quick Sort", "Counting Sort", "Kth Smallest", "Running Histogram (Bonus)" });
            }
            else
            {
                cboMethod.Items.AddRange(new string[] {
                    "Separate Min & Max", "Efficient Min & Max" });
            }
            cboMethod.SelectedIndex = 0;
        }
    }
}
