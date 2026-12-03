using System;
using System.Collections.Generic;
using SUIF.API;

namespace SUIF.ViewSystems
{
    public sealed class UISurfaceRegistry : IUISurfaceRegistry
    {
        public const string DefaultOverlayId = "overlay";

        private readonly Dictionary<string, IUISurface> _surfacesById = new(StringComparer.Ordinal);
        private readonly List<IUISurface> _surfaces = new();
        private IUISurface _defaultSurface;

        public IUISurface DefaultSurface => _defaultSurface;
        public IReadOnlyCollection<IUISurface> Surfaces => _surfaces;

        public event Action<IUISurface> SurfaceRegistered;
        public event Action<IUISurface> SurfaceUnregistered;

        public void RegisterSurface(IUISurface surface, bool isDefault = false)
        {
            if (surface == null)
            {
                throw new ArgumentNullException(nameof(surface));
            }

            if (string.IsNullOrEmpty(surface.SurfaceId))
            {
                throw new ArgumentException("SurfaceId cannot be null or empty.", nameof(surface));
            }

            if (_surfacesById.TryGetValue(surface.SurfaceId, out var existing))
            {
                if (ReferenceEquals(existing, surface))
                {
                    if (isDefault)
                    {
                        _defaultSurface = surface;
                    }
                    return;
                }

                _surfaces.Remove(existing);
                _surfacesById[surface.SurfaceId] = surface;
                _surfaces.Add(surface);
                SurfaceUnregistered?.Invoke(existing);
            }
            else
            {
                _surfacesById.Add(surface.SurfaceId, surface);
                _surfaces.Add(surface);
            }

            if (isDefault || _defaultSurface == null || string.Equals(surface.SurfaceId, DefaultOverlayId, StringComparison.Ordinal))
            {
                _defaultSurface = surface;
            }

            SurfaceRegistered?.Invoke(surface);
        }

        public void UnregisterSurface(IUISurface surface)
        {
            if (surface == null || string.IsNullOrEmpty(surface.SurfaceId))
            {
                return;
            }

            if (!_surfacesById.TryGetValue(surface.SurfaceId, out var existing) || !ReferenceEquals(existing, surface))
            {
                return;
            }

            _surfacesById.Remove(surface.SurfaceId);
            _surfaces.Remove(surface);

            if (ReferenceEquals(_defaultSurface, surface))
            {
                _defaultSurface = _surfacesById.TryGetValue(DefaultOverlayId, out var overlay)
                    ? overlay
                    : (_surfaces.Count > 0 ? _surfaces[0] : null);
            }

            SurfaceUnregistered?.Invoke(surface);
        }

        public bool TryGetSurface(string surfaceId, out IUISurface surface)
        {
            if (string.IsNullOrEmpty(surfaceId))
            {
                surface = _defaultSurface;
                return surface != null;
            }

            return _surfacesById.TryGetValue(surfaceId, out surface);
        }

        public IUISurface GetRequiredSurface(string surfaceId = null)
        {
            if (TryGetSurface(surfaceId, out var surface))
            {
                return surface;
            }

            var requested = string.IsNullOrEmpty(surfaceId) ? "<default>" : surfaceId;
            throw new InvalidOperationException($"UI surface '{requested}' is not registered in IUISurfaceRegistry.");
        }
    }
}
