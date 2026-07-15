using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace ImageFilters
{
    public class ImageOperations
    {
        #region Open / Display
        public static byte[,] OpenImage(string ImagePath)
        {
            Bitmap original_bm = new Bitmap(ImagePath);
            int Height = original_bm.Height;
            int Width = original_bm.Width;

            byte[,] Buffer = new byte[Height, Width];

            unsafe
            {
                BitmapData bmd = original_bm.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.ReadWrite, original_bm.PixelFormat);
                int x, y;
                int nWidth = 0;
                bool Format32 = false;
                bool Format24 = false;
                bool Format8 = false;

                if (original_bm.PixelFormat == PixelFormat.Format24bppRgb)
                {
                    Format24 = true;
                    nWidth = Width * 3;
                }
                else if (original_bm.PixelFormat == PixelFormat.Format32bppArgb || original_bm.PixelFormat == PixelFormat.Format32bppRgb || original_bm.PixelFormat == PixelFormat.Format32bppPArgb)
                {
                    Format32 = true;
                    nWidth = Width * 4;
                }
                else if (original_bm.PixelFormat == PixelFormat.Format8bppIndexed)
                {
                    Format8 = true;
                    nWidth = Width;
                }
                int nOffset = bmd.Stride - nWidth;
                byte* p = (byte*)bmd.Scan0;
                for (y = 0; y < Height; y++)
                {
                    for (x = 0; x < Width; x++)
                    {
                        if (Format8)
                        {
                            Buffer[y, x] = p[0];
                            p++;
                        }
                        else
                        {
                            Buffer[y, x] = (byte)((int)(p[0] + p[1] + p[2]) / 3);
                            if (Format24) p += 3;
                            else if (Format32) p += 4;
                        }
                    }
                    p += nOffset;
                }
                original_bm.UnlockBits(bmd);
            }

            return Buffer;
        }
        public static int GetHeight(byte[,] ImageMatrix)
        {
            return ImageMatrix.GetLength(0);
        }
        public static int GetWidth(byte[,] ImageMatrix)
        {
            return ImageMatrix.GetLength(1);
        }
        public static void DisplayImage(byte[,] ImageMatrix, PictureBox PicBox)
        {
            // Create Image:
            //==============
            int Height = ImageMatrix.GetLength(0);
            int Width = ImageMatrix.GetLength(1);

            Bitmap ImageBMP = new Bitmap(Width, Height, PixelFormat.Format24bppRgb);

            unsafe
            {
                BitmapData bmd = ImageBMP.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.ReadWrite, ImageBMP.PixelFormat);
                int nWidth = 0;
                nWidth = Width * 3;
                int nOffset = bmd.Stride - nWidth;
                byte* p = (byte*)bmd.Scan0;
                for (int i = 0; i < Height; i++)
                {
                    for (int j = 0; j < Width; j++)
                    {
                        p[0] = p[1] = p[2] = ImageMatrix[i, j];
                        p += 3;
                    }

                    p += nOffset;
                }
                ImageBMP.UnlockBits(bmd);
            }
            PicBox.Image = ImageBMP;
        }
        #endregion
        #region Helper: Extract Window
        /// Extracts the pixel values in a WS×WS window centred at (cy, cx).
        /// Pixels outside the image are clamped to the nearest border.
        private static byte[] GetWindow(byte[,] Image, int CX,int CY,int WS)
        {
            int Height = GetHeight(Image);
            int Width = GetWidth(Image);
            byte[] window = new byte[WS * WS];
            int Offset = WS / 2;
            int k = 0;
            for(int DY = -Offset;DY<= Offset; DY++) {
                int RY = Math.Max(0, Math.Min(Height - 1, DY + CY));
                for (int DX = -Offset; DX <= Offset; DX++)
                {
                    int RX = Math.Max(0, Math.Min(Height - 1, DX + CX));
                    window[k++] = Image[RY, RX];
                }
            }
            return window;
        }
        #endregion

        // ═══════════════════════════════════════════════════════
        //  MEDIAN FILTER
        // ═══════════════════════════════════════════════════════

        #region Median – Quick Sort
        private static byte[,] MedianFilter_QuickSort(byte[,] img,int ws)
        {
            int H = GetHeight(img);
            int W = GetWidth(img);
            byte[,] result = new byte[H, W];
            for (int y = 0; y < H; y++)
            {
                for(int x = 0;x < W; x++) {
                    byte[] win = GetWindow(img, y, x, ws);
                    QuickSort(win, 0, win.Length - 1);
                    result[y,x] = win[win.Length / 2];
                }
            }
            return result;
        }
        private static void QuickSort(byte[] arr,int low,int high)
        {
            if (low < high) return;
            
            int sp = partition(arr, low, high);
            QuickSort(arr, low, sp - 1);
            QuickSort(arr, sp + 1, high);
            

        }
        private static int partition(byte[] arr,int low,int high)
        {
            int pivot = arr[low];
            int left = low + 1;
            int right = high - 1;
            bool done = false;
            while (!done)
            {
                while (left <= right && arr[left] <= pivot)
                    left++;
                while (right >= left && arr[right] >= pivot)
                    right++;
                if(right < left)
                    done = true;
                else
                    swap(ref arr[left], ref arr[right]);
            }
            swap(ref arr[right], ref arr[low]);
            return right;
        }
        private static void swap(ref byte a, ref byte b)
        {
            byte temp = a;
            a = b;
            b = temp;
        }
        #endregion

    }
}
