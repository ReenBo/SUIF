using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;
using UnityEngine.UIElements;

namespace SUIF.ViewSystems
{
    public class UIThemeService : IUIThemeService, IDisposable
    {
        private readonly IUISurfaceRegistry _surfaceRegistry;
        private readonly IUIAssetProvider _assetProvider;
        private StyleSheet _currentTypographyTheme;
        private string _currentThemeKey;

        public UIThemeService(IUISurfaceRegistry surfaceRegistry, IUIAssetProvider assetProvider)
        {
            _surfaceRegistry = surfaceRegistry ?? throw new ArgumentNullException(nameof(surfaceRegistry));
            _assetProvider = assetProvider ?? throw new ArgumentNullException(nameof(assetProvider));
            _surfaceRegistry.SurfaceRegistered += OnSurfaceRegistered;
        }

        public async UniTask SetTypographyThemeAsync(string addressableKey, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (_currentTypographyTheme != null)
            {
                foreach (var surface in _surfaceRegistry.Surfaces)
                {
                    if (surface.InheritGlobalTheme && surface.RootContainer != null)
                    {
                        surface.RootContainer.styleSheets.Remove(_currentTypographyTheme);
                    }
                }

                if (!string.IsNullOrEmpty(_currentThemeKey))
                {
                    _assetProvider.ReleaseAsset(_currentThemeKey);
                }
                _currentTypographyTheme = null;
                _currentThemeKey = null;
            }

            if (string.IsNullOrEmpty(addressableKey)) return;

            _currentThemeKey = addressableKey;
            var styleSheet = await _assetProvider.LoadAssetAsync<StyleSheet>(addressableKey, ct);
            ct.ThrowIfCancellationRequested();

            if (styleSheet != null)
            {
                _currentTypographyTheme = styleSheet;
                foreach (var surface in _surfaceRegistry.Surfaces)
                {
                    ApplyThemeToSurface(surface);
                }
            }
        }

        public void Dispose()
        {
            _surfaceRegistry.SurfaceRegistered -= OnSurfaceRegistered;

            if (!string.IsNullOrEmpty(_currentThemeKey))
            {
                _assetProvider.ReleaseAsset(_currentThemeKey);
                _currentThemeKey = null;
            }
        }

        private void OnSurfaceRegistered(IUISurface surface)
        {
            ApplyThemeToSurface(surface);
        }

        private void ApplyThemeToSurface(IUISurface surface)
        {
            if (_currentTypographyTheme == null || surface == null || !surface.InheritGlobalTheme)
            {
                return;
            }

            var container = surface.RootContainer;
            if (container != null && !container.styleSheets.Contains(_currentTypographyTheme))
            {
                container.styleSheets.Add(_currentTypographyTheme);
            }
        }
    }
}
