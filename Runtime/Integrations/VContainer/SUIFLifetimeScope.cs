using SUIF.API;
using SUIF.ViewSystems;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SUIF.VContainer
{
    public abstract class SUIFLifetimeScope : LifetimeScope
    {
        [SerializeField] private OverlayUISurface _overlaySurfacePrefab;

        protected override void Configure(IContainerBuilder builder)
        {
            if (_overlaySurfacePrefab != null)
            {
                builder.RegisterComponentInNewPrefab(_overlaySurfacePrefab, Lifetime.Singleton)
                    .As<OverlayUISurface>()
                    .As<IUISurface>();
            }

            builder.RegisterSUIF();
            ConfigureWindows(builder);
        }

        protected virtual void ConfigureWindows(IContainerBuilder builder)
        {
        }
    }
}
