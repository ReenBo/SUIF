using SUIF.API;
using UnityEngine.UIElements;

namespace SUIF.ViewSystems
{
    public class OverlayUISurface : BaseUISurface
    {
        public override UISurfaceKind Kind => UISurfaceKind.Overlay2D;

        protected override void Awake()
        {
            base.Awake();
            ConfigureOverlayLayers();
        }

        public void ConfigureOverlayLayers()
        {
            var root = RootContainer;
            if (root == null)
            {
                return;
            }

            var viewBox = root.Q("ViewBox");
            if (viewBox == null)
            {
                return;
            }

            viewBox.style.flexGrow = 1;
            viewBox.style.width = Length.Percent(100);
            viewBox.style.height = Length.Percent(100);

            foreach (var child in viewBox.Children())
            {
                child.style.position = Position.Absolute;
                child.style.left = 0;
                child.style.top = 0;
                child.style.right = 0;
                child.style.bottom = 0;
                child.style.flexGrow = 1;
            }
        }
    }
}
