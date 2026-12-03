using SUIF.API;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.ViewSystems
{
    public class WorldSpaceUISurface : BaseUISurface
    {
        public override UISurfaceKind Kind => UISurfaceKind.WorldSpace3D;

        protected override void Awake()
        {
            base.Awake();

            if (_uiDocument != null && _uiDocument.panelSettings != null)
            {
                _uiDocument.panelSettings.renderMode = PanelRenderMode.WorldSpace;
            }
        }
    }
}
