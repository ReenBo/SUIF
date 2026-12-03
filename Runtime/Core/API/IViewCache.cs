using System;
using System.Collections.Generic;
using SUIF.ViewSystems;

namespace SUIF.API
{
    public interface IViewCache
    {
        bool TryGetView(Type type, out ViewData viewData);
        bool TryGetView(Type type, string surfaceId, out ViewData viewData);
        void Register(Type type, ViewData viewData);
        void Register(ViewCacheKey key, ViewData viewData);
        void Unregister(Type type);
        void Unregister(ViewCacheKey key);
        IReadOnlyList<ViewData> GetAllViews();
        void GetViewsForSurface(string surfaceId, List<ViewData> results);
    }
}
