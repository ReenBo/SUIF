using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SUIF.API;
using SUIF.Attributes;
using UnityEngine.UIElements;

namespace SUIF.ViewSystems
{
    public class ViewFactory : IViewFactory
    {
        private readonly IUIDependencyResolver _resolver;
        private readonly IUISurfaceRegistry _surfaceRegistry;
        private readonly IUIAssetProvider _assetProvider;

        public ViewFactory(IUIDependencyResolver resolver, IUISurfaceRegistry surfaceRegistry, IUIAssetProvider assetProvider)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            _surfaceRegistry = surfaceRegistry ?? throw new ArgumentNullException(nameof(surfaceRegistry));
            _assetProvider = assetProvider ?? throw new ArgumentNullException(nameof(assetProvider));
        }

        public UniTask<TView> CreateAsync<TView>(CancellationToken ct = default) where TView : class, IView
        {
            var surface = _surfaceRegistry.GetRequiredSurface();
            return CreateAsync<TView>(surface, ct);
        }

        public async UniTask<TView> CreateAsync<TView>(IUISurface targetSurface, CancellationToken ct = default) where TView : class, IView
        {
            ct.ThrowIfCancellationRequested();
            var surface = targetSurface ?? _surfaceRegistry.GetRequiredSurface();
            var type = typeof(TView);
            var attr = UIViewAttributeCache<TView>.Attribute;

            if (attr is null)
            {
                throw new InvalidOperationException($"View {type.Name} must have UIView attribute.");
            }

            var visualTreeAsset = await _assetProvider.LoadAssetAsync<VisualTreeAsset>(attr.ViewKey, ct);
            ct.ThrowIfCancellationRequested();

            if (visualTreeAsset is null)
            {
                throw new InvalidOperationException($"Failed to load VisualTreeAsset for key '{attr.ViewKey}'.");
            }

            var template = visualTreeAsset.Instantiate();
            var viewElement = template.childCount > 0 ? template[0] : template;

            if (viewElement != template)
            {
                for (var i = 0; i < template.styleSheets.count; i++)
                {
                    viewElement.styleSheets.Add(template.styleSheets[i]);
                }
            }

            viewElement.name = type.Name;
            surface.MountView(viewElement, attr.Layer);

            var view = ViewTypeCache<TView>.CreateInstance(viewElement);
            var viewModelType = ViewTypeCache<TView>.ViewModelType;
            var viewModel = (IViewModel)_resolver.Resolve(viewModelType);

            view.Initialize(viewModel);
            return view;
        }

        public void ReleaseAsset(string key)
        {
            _assetProvider.ReleaseAsset(key);
        }
    }
}
