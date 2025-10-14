/* ==== Stubs so MissionPlanner builds without GDAL.NET (C#7.3-safe) ==== */

using System;
using System.Collections.Generic;
using GMap.NET;               // для PointLatLng
using GMap.NET.MapProviders;

namespace GDAL
{
    public class GDAL : MissionPlanner.Utilities.IGDAL
    {
        public GDAL() { }
        public static void AllRegister() { }
        public static void GDALDestroyDriverManager() { }
        public void ScanDirectory(string s) { /* no-op */ }
        public GMapProvider GetProvider() { return null; }
    }

    namespace GDALProvider
    {
        public static class Instance
        {
            public static bool IsInstalled { get; set; } = false;
            public static double opacity { get; set; } = 1.0;
            public static void Init() { }
            public static void Shutdown() { }
        }
    }
}

namespace OGR
{
    // Элемент с полями, которые дергает код (a.y / a.x / a.z)
    public class Coord
    {
        public double x;
        public double y;
        public double z;
        public Coord() { }
        public Coord(double y, double x, double z) { this.y = y; this.x = x; this.z = z; }
    }

    // Делегаты под лямбды в FlightPlanner.cs
    public delegate void NewPointHandler(PointLatLng pnt);
    public delegate void NewLineStringHandler(IEnumerable<Coord> line);
    public delegate void NewPolygonHandler(IEnumerable<IEnumerable<Coord>> polygons);

    public class DataSource : IDisposable
    {
        public string Path { get; set; }
        public bool IsOpen { get; set; }

        public event NewPointHandler NewPoint;
        public event NewLineStringHandler NewLineString;
        public event NewPolygonHandler NewPolygon;

        public DataSource() { Path = string.Empty; IsOpen = true; }

        // Используется в коде: ogr.Process();
        public void Process() { /* no-op */ }

        public void Dispose() { /* no-op */ }

        // вспомогательные вызовы (не используются)
        public void RaiseNewPoint(PointLatLng p) { var h = NewPoint; if (h != null) h(p); }
        public void RaiseNewLineString(IEnumerable<Coord> ls) { var h = NewLineString; if (h != null) h(ls); }
        public void RaiseNewPolygon(IEnumerable<IEnumerable<Coord>> polys) { var h = NewPolygon; if (h != null) h(polys); }
    }

    public static class OGR
    {
        public static void RegisterAll() { }
        public static DataSource Open(string path) { return new DataSource { Path = path, IsOpen = true }; }
        public static DataSource Open(string path, int update) { return new DataSource { Path = path, IsOpen = true }; }
        public static DataSource Open(string path, int update, ref float progress) { progress = 0f; return new DataSource { Path = path, IsOpen = true }; }
        public static DataSource Open(string path, int update, ref int progress) { progress = 0; return new DataSource { Path = path, IsOpen = true }; }
    }
}

/* Расширения, чтобы компилятор ПРЯМО видeл `a` как OGR.Coord.
   Не ломают стандартный System.Linq — просто добавляют нужные перегрузки. */
namespace System.Linq
{
    public static class EnumerableFix
    {
        // 1) Обычный случай: последовательность Coord
        public static IEnumerable<TResult> Select<TResult>(
            this IEnumerable<OGR.Coord> source,
            System.Func<OGR.Coord, TResult> selector)
        {
            foreach (var item in source)
                yield return selector(item);
        }

        // 2) На всякий: последовательность последовательностей Coord
        public static IEnumerable<TResult> Select<TResult>(
            this IEnumerable<IEnumerable<OGR.Coord>> source,
            System.Func<OGR.Coord, TResult> selector)
        {
            foreach (var seq in source)
                if (seq != null)
                    foreach (var item in seq)
                        yield return selector(item);
        }
    }
}
