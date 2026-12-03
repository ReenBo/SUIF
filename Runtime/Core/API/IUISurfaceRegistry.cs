using System;
using System.Collections.Generic;

namespace SUIF.API
{
    public interface IUISurfaceRegistry
    {
        IUISurface DefaultSurface { get; }
        IReadOnlyCollection<IUISurface> Surfaces { get; }
        event Action<IUISurface> SurfaceRegistered;
        event Action<IUISurface> SurfaceUnregistered;
        void RegisterSurface(IUISurface surface, bool isDefault = false);
        void UnregisterSurface(IUISurface surface);
        bool TryGetSurface(string surfaceId, out IUISurface surface);
        IUISurface GetRequiredSurface(string surfaceId = null);
    }
}
