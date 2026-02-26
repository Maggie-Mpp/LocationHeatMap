using Microsoft.Maui.Controls.Maps;      // Map, Circle (MapElement), etc.
using Microsoft.Maui.Devices.Sensors;    // Location
using Microsoft.Maui.Maps;               // Distance, MapSpan
using System;
using System.Collections.Generic;
using System.Linq;

namespace LocationHeatmap.Services;

/// <summary>
/// HeatmapRenderer extends MAUI Maps by clustering location points
/// and drawing density-based circles to simulate a heat map.
/// </summary>
public static class HeatmapRenderer
{
    /// <summary>
    /// Render a heatmap onto the given MAUI Map.
    /// </summary>
    public static void Render(Microsoft.Maui.Controls.Maps.Map map, IEnumerable<Location> points)
    {
        var list = points?.ToList() ?? new List<Location>();

        // clear everything unconditionally; we redraw from scratch
        if (list.Count == 0)
        {
            System.Diagnostics.Debug.WriteLine("[DEBUG] HeatmapRenderer: no points, clearing elements");
            map.MapElements.Clear();
            map.Pins.Clear();
            return;
        }

        map.MapElements.Clear();
        map.Pins.Clear();
        System.Diagnostics.Debug.WriteLine($"[DEBUG] Rendering {list.Count} points in assignment style");

        // draw raw points as solid blue dots with white outline
        int rawPointCount = 0;
        foreach (var p in list)
        {
            var dot = new Circle
            {
                Center = new Location(p.Latitude, p.Longitude),
                Radius = Distance.FromMeters(8),
                StrokeWidth = 2,
                StrokeColor = Colors.White.WithAlpha(0.9f),
                FillColor = Colors.Blue.WithAlpha(0.9f)
            };
            map.MapElements.Add(dot);
            rawPointCount++;
        }
        System.Diagnostics.Debug.WriteLine($"[DEBUG] Added {rawPointCount} blue point markers");


        // draw a highlight circle at the last (current) location
        try
        {
            var lastLoc = list.Last();
            var currentCircle = new Circle
            {
                Center = lastLoc,
                Radius = Distance.FromMeters(12),
                StrokeWidth = 3,
                StrokeColor = Colors.Blue.WithAlpha(0.8f),
                FillColor = Colors.Transparent
            };
            map.MapElements.Add(currentCircle);
            System.Diagnostics.Debug.WriteLine("[DEBUG] Added current location highlight");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[DEBUG] Failed to add current highlight: {ex.Message}");
        }

        // center map on last point
        var last = list.Last();
        map.MoveToRegion(MapSpan.FromCenterAndRadius(last, Distance.FromMeters(500)));
    }

    // no additional helpers needed for assignment style
}