using UnityEngine.UIElements;

namespace SUIF.API
{
    public enum UISurfaceKind
    {
        Overlay2D = 0,
        WorldSpace3D = 1,
        RenderTexture3D = 2
    }

    public interface IUISurface
    {
        string SurfaceId { get; }
        UISurfaceKind Kind { get; }
        bool InheritGlobalTheme { get; }
        VisualElement RootContainer { get; }
        VisualElement ResolveMountContainer(UILayer layer);
        void MountView(VisualElement viewElement, UILayer layer);
    }
}
