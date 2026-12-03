using System;
using SUIF.API;
using SUIF.Common;
using SUIF.ViewSystems;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SUIF.VContainer
{
    public static class SUIFVContainerExtensions
    {
        public static void RegisterSUIF(this IContainerBuilder builder)
        {
            builder.Register<VContainerUIDependencyResolver>(Lifetime.Singleton).As<IUIDependencyResolver>();
            builder.Register<UISurfaceRegistry>(Lifetime.Singleton).As<IUISurfaceRegistry>();
            builder.Register<ViewCache>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<ViewFactory>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<UIWindowManager>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<UIThemeService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<UIFlow>(Lifetime.Singleton).AsImplementedInterfaces();
        }

        public static void RegisterDirectAssetProvider(this IContainerBuilder builder)
        {
            builder.Register<DirectAssetProvider>(Lifetime.Singleton).As<IUIAssetProvider>();
        }

        public static void RegisterUISurface<TSurface>(this IContainerBuilder builder, TSurface surface)
            where TSurface : BaseUISurface
        {
            if (surface == null)
            {
                return;
            }

            builder.RegisterComponent(surface).As<IUISurface>().AsSelf();
            var surfaces = new BaseUISurface[] { surface };
            builder.Register(
                    resolver => new ScopedUISurfaceBinder(resolver.Resolve<IUISurfaceRegistry>(), surfaces),
                    Lifetime.Singleton)
                .AsImplementedInterfaces();
        }

        public static void RegisterSceneUISurfaces(this IContainerBuilder builder, Transform root)
        {
            if (root == null)
            {
                return;
            }

            var surfaces = root.GetComponentsInChildren<BaseUISurface>(true);
            builder.Register(
                    resolver => new ScopedUISurfaceBinder(resolver.Resolve<IUISurfaceRegistry>(), surfaces),
                    Lifetime.Singleton)
                .AsImplementedInterfaces();
        }
    }

    internal sealed class ScopedUISurfaceBinder : IStartable, IDisposable
    {
        private readonly IUISurfaceRegistry _registry;
        private readonly BaseUISurface[] _surfaces;

        public ScopedUISurfaceBinder(IUISurfaceRegistry registry, BaseUISurface[] surfaces)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _surfaces = surfaces ?? Array.Empty<BaseUISurface>();
        }

        public void Start()
        {
            for (var i = 0; i < _surfaces.Length; i++)
            {
                if (_surfaces[i] != null)
                {
                    _surfaces[i].BindRegistry(_registry);
                }
            }
        }

        public void Dispose()
        {
            for (var i = 0; i < _surfaces.Length; i++)
            {
                if (_surfaces[i] != null)
                {
                    _surfaces[i].BindRegistry(null);
                }
            }
        }
    }
}
