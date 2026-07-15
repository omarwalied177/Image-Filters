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
            int Width  = original_bm.Width;

            byte[,] Buffer = new byte[Height, Width];

            unsafe
            {
                BitmapData bmd = original_bm.LockBits(
                    new Rectangle(0, 0, Width, Height),
                    ImageLockMode.ReadWrite,
                    original_bm.PixelFormat);

                int nWidth  = 0;
                bool Format32 = false, Format24 = false, Format8 = false;

                if (original_bm.PixelFormat == PixelFormat.Format24bppRgb)
                { Format24 = true; nWidth = Width * 3; }
                else if (original_bm.PixelFormat == PixelFormat.Format32bppArgb ||
                         original_bm.PixelFormat == PixelFormat.Format32bppRgb  ||
                         original_bm.PixelFormat == PixelFormat.Format32bppPArgb)
                { Format32 = true; nWidth = Width * 4; }
                else if (original_bm.PixelFormat == PixelFormat.Format8bppIndexed)
                { Format8  = true; nWidth = Width; }

                int nOffset = bmd.Stride - nWidth;
                byte* p = (byte*)bmd.Scan0;

                for (int y = 0; y < Height; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        if (Format8)       { Buffer[y, x] = p[0]; p++; }
                        else               { Buffer[y, x] = (byte)((p[0] + p[1] + p[2]) / 3);
                                             if (Format24) p += 3; else if (Format32) p += 4; }
                    }
                    p += nOffset;
                }
                original_bm.UnlockBits(bmd);
            }
            return Buffer;
        }

        public static int GetHeight(byte[,] ImageMatrix) => ImageMatrix.GetLength(0);
        public static int GetWidth (byte[,] ImageMatrix) => ImageMatrix.GetLength(1);

        public static void DisplayImage(byte[,] ImageMatrix, PictureBox PicBox)
        {
            int Height = ImageMatrix.GetLength(0);
            int Width  = ImageMatrix.GetLength(1);
            Bitmap ImageBMP = new Bitmap(Width, Height, PixelFormat.Format24bppRgb);

            unsafe
            {
                BitmapData bmd = ImageBMP.LockBits(
                    new Rectangle(0, 0, Width, Height),
                    ImageLockMode.ReadWrite,
                    ImageBMP.PixelFormat);

                int nOffset = bmd.Stride - Width * 3;
                byte* p = (byte*)bmd.Scan0;
                for (int i = 0; i < Height; i++)
                {
                    for (int j = 0; j < Width; j++)
                    { p[0] = p[1] = p[2] = ImageMatrix[i, j]; p += 3; }
                    p += nOffset;
                }
                ImageBMP.UnlockBits(bmd);
            }
            PicBox.Image = ImageBMP;
        }

        #endregion

        #region Helper: Extract Window

        /// <summary>
        /// Extracts the pixel values in a WS×WS window centred at (cy, cx).
        /// Pixels outside the image are clamped to the nearest border.
        /// </summary>
        private static byte[] GetWindow(byte[,] img, int cy, int cx, int WS)
        {
            int H    = GetHeight(img);
            int W    = GetWidth(img);
            int half = WS / 2;
            byte[] win = new byte[WS * WS];
            int k = 0;
            for (int dy = -half; dy <= half; dy++)
            {
                int ry = Math.Max(0, Math.Min(H - 1, cy + dy));
                for (int dx = -half; dx <= half; dx++)
                {
                    int rx = Math.Max(0, Math.Min(W - 1, cx + dx));
                    win[k++] = img[ry, rx];
                }
            }
            return win;
        }

        #endregion

        // ═══════════════════════════════════════════════════════
        //  MEDIAN FILTER
        // ═══════════════════════════════════════════════════════

        #region Median – Quick Sort

        public static byte[,] MedianFilter_QuickSort(byte[,] ImageMatrix, int WS)
        {
            int H = GetHeight(ImageMatrix), W = GetWidth(ImageMatrix);
            byte[,] result = new byte[H, W];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    byte[] win = GetWindow(ImageMatrix, y, x, WS);
                    QuickSort(win, 0, win.Length - 1);
                    result[y, x] = win[win.Length / 2];
                }
            return result;
        }

        private static void QuickSort(byte[] arr, int lo, int hi)
        {
            if (lo >= hi) return;
            int p = Partition(arr, lo, hi);
            QuickSort(arr, lo, p - 1);
            QuickSort(arr, p + 1, hi);
        }

        private static int Partition(byte[] arr, int lo, int hi)
        {
            byte pivot = arr[hi];
            int i = lo - 1;
            for (int j = lo; j < hi; j++)
                if (arr[j] <= pivot) { i++; Swap(ref arr[i], ref arr[j]); }
            Swap(ref arr[i + 1], ref arr[hi]);
            return i + 1;
        }

        private static void Swap(ref byte a, ref byte b) { byte t = a; a = b; b = t; }

        #endregion

        #region Median – Counting Sort

        public static byte[,] MedianFilter_CountingSort(byte[,] ImageMatrix, int WS)
        {
            int H = GetHeight(ImageMatrix), W = GetWidth(ImageMatrix);
            byte[,] result = new byte[H, W];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    byte[] win = GetWindow(ImageMatrix, y, x, WS);
                    result[y, x] = CountingSortMedian(win);
                }
            return result;
        }

        private static byte CountingSortMedian(byte[] arr)
        {
            int[] count = new int[256];
            foreach (byte b in arr) count[b]++;
            int median = arr.Length / 2 + 1;   // 1-based rank of median
            int cumul  = 0;
            for (int v = 0; v < 256; v++)
            {
                cumul += count[v];
                if (cumul >= median) return (byte)v;
            }
            return 0;
        }

        #endregion

        #region Median – Kth Smallest (CLRS 9.2 — randomised selection)

        public static byte[,] MedianFilter_KthSmallest(byte[,] ImageMatrix, int WS)
        {
            int H = GetHeight(ImageMatrix), W = GetWidth(ImageMatrix);
            byte[,] result = new byte[H, W];
            int k = (WS * WS) / 2;   // 0-based index of median
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    byte[] win = GetWindow(ImageMatrix, y, x, WS);
                    result[y, x] = KthSmallest(win, 0, win.Length - 1, k);
                }
            return result;
        }

        /// <summary>
        /// Randomised selection (CLRS 9.2). Finds the k-th smallest element
        /// (0-based) in arr[lo..hi] without fully sorting the array.
        /// </summary>
        private static readonly Random _rng = new Random(42);

        private static byte KthSmallest(byte[] arr, int lo, int hi, int k)
        {
            if (lo == hi) return arr[lo];

            // Randomise pivot to avoid worst-case O(n²) on sorted input
            int pivotIdx = lo + _rng.Next(hi - lo + 1);
            Swap(ref arr[pivotIdx], ref arr[hi]);

            int p = Partition(arr, lo, hi);
            int rank = p - lo;

            if (rank == k)    return arr[p];
            else if (k < rank) return KthSmallest(arr, lo, p - 1, k);
            else               return KthSmallest(arr, p + 1, hi, k - rank - 1);
        }

        #endregion

        // ═══════════════════════════════════════════════════════
        //  MIDPOINT FILTER
        // ═══════════════════════════════════════════════════════

        #region Midpoint – Separate min & max passes

        public static byte[,] MidpointFilter_SeparateMinMax(byte[,] ImageMatrix, int WS)
        {
            int H = GetHeight(ImageMatrix), W = GetWidth(ImageMatrix);
            byte[,] result = new byte[H, W];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    byte[] win = GetWindow(ImageMatrix, y, x, WS);
                    byte mn = win[0], mx = win[0];
                    for (int i = 1; i < win.Length; i++)    // two separate comparisons
                    {
                        if (win[i] < mn) mn = win[i];
                        if (win[i] > mx) mx = win[i];
                    }
                    result[y, x] = (byte)((mn + mx) / 2);
                }
            return result;
        }

        #endregion

        #region Midpoint – Efficient simultaneous min & max (CLRS 9.1)

        /// <summary>
        /// Finds both min and max using at most ⌊3n/2⌋ comparisons by
        /// processing elements in pairs, as described in CLRS Section 9.1.
        /// </summary>
        public static byte[,] MidpointFilter_EfficientMinMax(byte[,] ImageMatrix, int WS)
        {
            int H = GetHeight(ImageMatrix), W = GetWidth(ImageMatrix);
            byte[,] result = new byte[H, W];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    byte[] win = GetWindow(ImageMatrix, y, x, WS);
                    byte mn, mx;
                    EfficientMinMax(win, out mn, out mx);
                    result[y, x] = (byte)((mn + mx) / 2);
                }
            return result;
        }

        private static void EfficientMinMax(byte[] arr, out byte min, out byte max)
        {
            int i = 0;
            // Initialise from first pair (or single element)
            if (arr.Length % 2 == 1)
            { min = max = arr[0]; i = 1; }
            else
            {
                if (arr[0] < arr[1]) { min = arr[0]; max = arr[1]; }
                else                 { min = arr[1]; max = arr[0]; }
                i = 2;
            }

            // Process remaining elements in pairs — 3 comparisons per pair
            while (i + 1 < arr.Length)
            {
                byte lo, hi;
                if (arr[i] < arr[i + 1]) { lo = arr[i]; hi = arr[i + 1]; }
                else                     { lo = arr[i + 1]; hi = arr[i]; }
                if (lo < min) min = lo;
                if (hi > max) max = hi;
                i += 2;
            }
        }

        #endregion

        // ═══════════════════════════════════════════════════════
        //  BONUS: Histogram-based (Running-Histogram) Median
        // ═══════════════════════════════════════════════════════

        #region Bonus – Running Histogram Median (Huang et al.)

        /// <summary>
        /// Huang, Yang & Tang (1979) – O(r) per pixel instead of O(r² log r).
        /// For each pixel we slide the histogram window one column at a time,
        /// updating the count array incrementally rather than recomputing it.
        /// </summary>
        public static byte[,] MedianFilter_RunningHistogram(byte[,] ImageMatrix, int WS)
        {
            int H    = GetHeight(ImageMatrix), W = GetWidth(ImageMatrix);
            int half = WS / 2;
            byte[,] result = new byte[H, W];

            for (int y = 0; y < H; y++)
            {
                // Build the initial histogram for the first window column-strip
                int[] hist = new int[256];
                int   total = 0;

                // Fill histogram with the first WS columns × WS rows
                for (int fy = Math.Max(0, y - half); fy <= Math.Min(H - 1, y + half); fy++)
                    for (int fx = 0; fx < Math.Min(W, WS); fx++)
                    {
                        hist[ImageMatrix[fy, fx]]++;
                        total++;
                    }

                // Scan across columns
                for (int x = 0; x < W; x++)
                {
                    // Add new right column
                    if (x + half < W)
                    {
                        int rx = x + half;
                        for (int fy = Math.Max(0, y - half); fy <= Math.Min(H - 1, y + half); fy++)
                        { hist[ImageMatrix[fy, rx]]++; total++; }
                    }

                    // Find median in current histogram
                    int rank = total / 2 + 1;
                    int cum  = 0;
                    for (int v = 0; v < 256; v++)
                    {
                        cum += hist[v];
                        if (cum >= rank) { result[y, x] = (byte)v; break; }
                    }

                    // Remove left column (the one we're sliding away from)
                    int lx = x - half;
                    if (lx >= 0)
                    {
                        for (int fy = Math.Max(0, y - half); fy <= Math.Min(H - 1, y + half); fy++)
                        { hist[ImageMatrix[fy, lx]]--; total--; }
                    }
                }
            }
            return result;
        }

        #endregion
    }
}
