using SkiaSharp;
using SkiaSharp.Views.Maui;
using WorldCup.Models;

using WorldCup.ViewModels;

namespace WorldCup;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        BindingContext = _viewModel;
    }

    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.Countries))
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                CanvasView.InvalidateSurface();
            });
        }
    }

    private float _scale = 1f;
    private float _xOffset = 0f;
    private float _yOffset = 0f;
    
    private float _startScale = 1f;
    private float _startXOffset = 0f;
    private float _startYOffset = 0f;

    private void OnPaintSurface(
        object? sender,
        SKPaintSurfaceEventArgs e)
    {
        var canvas = e.Surface.Canvas;

        canvas.Clear(SKColors.White);

        if (_viewModel.Countries.Any() is false)
        {
            return;
        }

        canvas.Save();
        canvas.Translate(_xOffset, _yOffset);
        canvas.Scale(_scale);

        foreach (var country in _viewModel.Countries)
        {
            float opacity = 1.0f;
            if (_viewModel.SelectedCountry != null && _viewModel.SelectedCountry != country)
            {
                opacity = 0.2f;
            }

            using var combinedPath = GetCountryPath(country);

            if (country.Flag is not null)
            {
                DrawFlagInCountry(
                    canvas,
                    combinedPath,
                    country.Flag,
                    opacity);
            }
            else
            {
                using var paint = new SKPaint
                {
                    Color = SKColors.LightGray.WithAlpha((byte)(255 * opacity)),
                    Style = SKPaintStyle.Fill,
                    IsAntialias = true
                };
                canvas.DrawPath(combinedPath, paint);
            }
        }
        
        canvas.Restore();
    }

    private SKPath GetCountryPath(Country country)
    {
        var combinedPath = new SKPath();
        foreach (var pathData in country.Paths)
        {
            using var path = SKPath.ParseSvgPathData(pathData);
            combinedPath.AddPath(path);
        }
        return combinedPath;
    }

    private void OnPanUpdated(object? sender, PanUpdatedEventArgs e)
    {
        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _startXOffset = _xOffset;
                _startYOffset = _yOffset;
                break;
            case GestureStatus.Running:
                // MAUI Pan coordinates are relative to the start of the gesture
                // We must scale them by the device density because the SkiaSharp canvas 
                // operates in physical pixels.
                float density = (float)DeviceDisplay.MainDisplayInfo.Density;
                _xOffset = (float)(_startXOffset + e.TotalX * density);
                _yOffset = (float)(_startYOffset + e.TotalY * density);
                CanvasView.InvalidateSurface();
                break;
        }
    }

    private void OnZoomSliderValueChanged(object? sender, ValueChangedEventArgs e)
    {
        float oldScale = _scale;
        float newScale = (float)e.NewValue;

        if (Math.Abs(oldScale - newScale) < 0.0001f)
            return;

        // Calculate the screen center in physical pixels
        float density = (float)DeviceDisplay.MainDisplayInfo.Density;
        float centerX = (float)(CanvasView.Width / 2) * density;
        float centerY = (float)(CanvasView.Height / 2) * density;

        // To zoom into the center of the screen, we want the point that is currently 
        // at the center of the screen to remain at the center after scaling.
        // P_screen = P_canvas * scale + offset
        // P_canvas = (P_screen - offset) / scale
        
        // Find the canvas point currently at the screen center
        float canvasCenterX = (centerX - _xOffset) / oldScale;
        float canvasCenterY = (centerY - _yOffset) / oldScale;

        // Apply new scale
        _scale = newScale;

        // Adjust offsets so the same canvas point stays at screen center
        // offset' = P_screen - P_canvas * scale'
        _xOffset = centerX - canvasCenterX * _scale;
        _yOffset = centerY - canvasCenterY * _scale;

        CanvasView.InvalidateSurface();
    }

    private void OnTapped(object? sender, TappedEventArgs e)
    {
        var hitCountry = GetHitCountry(e);

        _viewModel.SelectedCountry = _viewModel.SelectedCountry == hitCountry ? null : // Toggle off if same country tapped
            hitCountry;

        System.Diagnostics.Debug.WriteLine(_viewModel.SelectedCountry != null
            ? $"[DEBUG_LOG] Selected country: {_viewModel.SelectedCountry.Name}"
            : $"[DEBUG_LOG] Selection cleared");

        CanvasView.InvalidateSurface();
    }

    private Country? GetHitCountry(TappedEventArgs e)
    {
        if (_viewModel.Countries.Any() is false) return null;

        // Get tap position relative to the CanvasView
        var point = e.GetPosition(CanvasView);
        if (point == null) return null;

        // SkiaSharp's canvas coordinates are in physical pixels, while MAUI uses logical pixels.
        // We need to account for the display density.
        float density = (float)DeviceDisplay.MainDisplayInfo.Density;
        var physicalPoint = new SKPoint((float)point.Value.X * density, (float)point.Value.Y * density);

        // Convert screen coordinates to canvas coordinates
        // Canvas is translated then scaled: P_canvas = (P_screen * Density - Offset) / Scale
        float canvasX = (physicalPoint.X - _xOffset) / _scale;
        float canvasY = (physicalPoint.Y - _yOffset) / _scale;
        var skPoint = new SKPoint(canvasX, canvasY);

        foreach (var country in _viewModel.Countries)
        {
            foreach (var pathData in country.Paths)
            {
                using var path = SKPath.ParseSvgPathData(pathData);
                if (path.Contains(skPoint.X, skPoint.Y))
                {
                    return country;
                }
            }
        }

        return null;
    }

    private void DrawFlagInCountry(
        SKCanvas canvas,
        SKPath countryPath,
        SKBitmap flagBitmap,
        float opacity = 1.0f)
    {
        canvas.Save();

        canvas.ClipPath(countryPath);

        var bounds = countryPath.Bounds;

        float scaleX = bounds.Width / flagBitmap.Width;
        float scaleY = bounds.Height / flagBitmap.Height;

        float scale = Math.Max(scaleX, scaleY);

        float width = flagBitmap.Width * scale;
        float height = flagBitmap.Height * scale;

        float x = bounds.MidX - (width / 2);
        float y = bounds.MidY - (height / 2);

        using var paint = new SKPaint
        {
            Color = SKColors.White.WithAlpha((byte)(255 * opacity))
        };

        using var image = SKImage.FromBitmap(flagBitmap);
        canvas.DrawImage(
            image,
            new SKRect(
                x,
                y,
                x + width,
                y + height),
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear),
            paint);

        canvas.Restore();
    }
}