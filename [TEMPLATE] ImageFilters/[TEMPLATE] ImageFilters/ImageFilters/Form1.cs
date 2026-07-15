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

            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;

            comboBox1.Items.Add("Midpoint Filter - Separate Min Max");
            comboBox1.Items.Add("Midpoint Filter - Efficient Min Max");
            comboBox1.Items.Add("Median Filter - Quick Sort");
            comboBox1.Items.Add("Median Filter - Kth Element");
            comboBox1.Items.Add("Median Filter - Counting Sort");

            comboBox2.Items.Add(3);
            comboBox2.Items.Add(5);
            comboBox2.Items.Add(7);

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }

        byte[,] ImageMatrix;
        byte[,] AfterImage;


        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string OpenedFilePath = openFileDialog1.FileName;

                // Original image
                ImageMatrix = ImageOperations.OpenImage(OpenedFilePath);

                // Display original
                DisplayImage(ImageMatrix, pictureBox1);
                int ws = int.Parse(comboBox2.SelectedItem.ToString());
                // Apply Median Filter
                if (comboBox1.SelectedItem.ToString() == "Midpoint Filter - Separate Min Max")
                    AfterImage = ImageOperations.MidpointFilter_SeparateMinMax(ImageMatrix, ws);
                else if (comboBox1.SelectedItem.ToString() == "Midpoint Filter - Efficient Min Max")
                    AfterImage = ImageOperations.MidpointFilter_EfficientMinMax(ImageMatrix,ws);
                else if (comboBox1.SelectedItem.ToString() == "Median Filter - Quick Sort")
                    AfterImage = ImageOperations.MedianFilter_QuickSort(ImageMatrix, ws);
                else if (comboBox1.SelectedItem.ToString() == "Median Filter - Kth Element")
                    AfterImage = ImageOperations.MedianFilter_KthElement(ImageMatrix, ws);
                else if (comboBox1.SelectedItem.ToString() == "Median Filter - Counting Sort")
                    AfterImage = ImageOperations.MedianFilter_CountingSort(ImageMatrix, ws);

                // Display filtered image
                ImageOperations.DisplayImage(AfterImage, pictureBox2);
            }
        }

        void DisplayImage(byte[,] ImageMatrix, PictureBox PicBox)
        {
            int width = ImageMatrix.GetLength(1);
            int height = ImageMatrix.GetLength(0);

            Bitmap bmp = new Bitmap(width, height);

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    byte pixel = ImageMatrix[i, j];
                    bmp.SetPixel(j, i, Color.FromArgb(pixel, pixel, pixel));
                }
            }

            PicBox.Image = bmp;
        }

private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2(ImageMatrix);
            frm.Show();
        }
    }
}