# Image Filters

A Windows Forms tool for removing noise from grayscale images with two non-linear
filters, each implemented several ways so the implementations can be compared.
Load a bitmap, pick a filter, a method and an odd window size, and the filtered
image appears next to the original. A second screen plots execution time against
window size for the method you pick.

Data Structures and Algorithms course project, Ain Shams University, Faculty of
Computer and Information Sciences.

## Filters and methods

| Filter | Method | How it works |
| --- | --- | --- |
| Median | Quick Sort | Sorts each window with a hand-written quicksort and takes the middle value |
| Median | Counting Sort | Counting sort over the 256 possible byte values, O(window) instead of O(window log window) |
| Median | Kth Smallest | Quickselect: partitions the window until the median position is in place, no full sort |
| Median | Running Histogram (bonus) | Keeps a 256-bin histogram of the window and slides it across the row, so only the leaving and entering pixels change the counts |
| Midpoint | Separate Min & Max | Finds the minimum and maximum of the window in two passes and takes their average |
| Midpoint | Efficient Min & Max | Finds both in a single pass |

The window size is a control from 3 to 21 in steps of 2, so it is always odd and
the window has a true centre.

## Structure

```
ImageFilters_Complete/ImageFilters/
  Form1.cs            UI: open image, apply filter, time it, open the graph
  ImageOperations.cs  image loading, display, window extraction and the six filters
  ZedGraph.cs         thin wrapper that draws the timing chart
  lib/ZedGraph.dll    chart library the project references
ZedGraphSampleCS_v5.0.9/  the ZedGraph vendor sample that shipped with the library
Documentation.docx        the written report for the course
```

## Running it

Windows with Visual Studio 2022, .NET Framework 4.8. Open
`ImageFilters_Complete/ImageFilters/ImageFilters.csproj` and run. The ZedGraph
reference resolves to `lib/ZedGraph.dll` (the 5.0.9 build that ships with the
library), so the project builds without installing anything else.

Input is `.bmp` grayscale; the status line shows the loaded image size.

## Known limitations

- Only bitmap files are accepted by the open dialog.
- The filters run on the UI thread, so a large window on a large image freezes
  the form while it works.
- `ZedGraphSampleCS_v5.0.9/` is the vendor's sample project, kept because the
  report refers to it; it is not part of the app.
- Build output is not in the repository; `.gitignore` keeps `bin/`, `obj/` and
  `.vs/` out. `[TEMPLATE] ImageFilters/` is an untouched copy of the project as
  it was handed out, kept for reference.
- No automated tests; results are checked by eye and by the timing chart.
