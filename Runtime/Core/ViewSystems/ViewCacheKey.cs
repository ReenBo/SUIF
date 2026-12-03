using System;

namespace SUIF.ViewSystems
{
    public readonly struct ViewCacheKey : IEquatable<ViewCacheKey>
    {
        public readonly Type ViewType;
        public readonly string SurfaceId;

        public ViewCacheKey(Type viewType, string surfaceId)
        {
            ViewType = viewType;
            SurfaceId = string.IsNullOrEmpty(surfaceId) ? UISurfaceRegistry.DefaultOverlayId : surfaceId;
        }

        public bool Equals(ViewCacheKey other)
        {
            return ViewType == other.ViewType && string.Equals(SurfaceId, other.SurfaceId, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is ViewCacheKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ViewType, SurfaceId);
        }

        public static bool operator ==(ViewCacheKey left, ViewCacheKey right) => left.Equals(right);
        public static bool operator !=(ViewCacheKey left, ViewCacheKey right) => !left.Equals(right);
    }
}
