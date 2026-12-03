using SUIF.API;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.ViewSystems
{
    [RequireComponent(typeof(UIDocument))]
    public abstract class BaseUISurface : MonoBehaviour, IUISurface
    {
        [SerializeField] protected UIDocument _uiDocument;
        [SerializeField] private string _surfaceId;
        [SerializeField] private bool _inheritGlobalTheme = true;

        private IUISurfaceRegistry _registry;
        private bool _isRegistered;

        public string SurfaceId
        {
            get
            {
                if (!string.IsNullOrEmpty(_surfaceId))
                {
                    return _surfaceId;
                }

                return Kind == UISurfaceKind.Overlay2D
                    ? UISurfaceRegistry.DefaultOverlayId
                    : gameObject.name;
            }
        }

        public abstract UISurfaceKind Kind { get; }
        public virtual bool InheritGlobalTheme => _inheritGlobalTheme;
        public UIDocument Document => _uiDocument;
        public VisualElement RootContainer => _uiDocument != null ? _uiDocument.rootVisualElement : null;

        protected virtual bool IsDefaultSurface => Kind == UISurfaceKind.Overlay2D;

        public void BindRegistry(IUISurfaceRegistry registry)
        {
            if (ReferenceEquals(_registry, registry))
            {
                TryRegister();
                return;
            }

            TryUnregister();
            _registry = registry;
            TryRegister();
        }

        protected virtual void Awake()
        {
            if (_uiDocument == null)
            {
                _uiDocument = GetComponent<UIDocument>();
            }
        }

        protected virtual void OnEnable()
        {
            TryRegister();
        }

        protected virtual void OnDisable()
        {
            TryUnregister();
        }

        protected virtual void OnDestroy()
        {
            TryUnregister();
        }

        public virtual VisualElement ResolveMountContainer(UILayer layer)
        {
            var root = RootContainer;
            if (root == null)
            {
                return null;
            }

            var layerContainer = root.Q(layer.ToContainerName());
            return layerContainer ?? root;
        }

        public virtual void MountView(VisualElement viewElement, UILayer layer)
        {
            var mountContainer = ResolveMountContainer(layer);
            if (mountContainer == null)
            {
                throw new System.InvalidOperationException(
                    $"Failed to resolve container for layer '{layer}' on surface '{SurfaceId}'.");
            }

            if (Kind != UISurfaceKind.Overlay2D && viewElement != null)
            {
                viewElement.style.position = Position.Relative;
                viewElement.style.left = 0;
                viewElement.style.top = 0;
                viewElement.style.right = StyleKeyword.Null;
                viewElement.style.bottom = StyleKeyword.Null;
                viewElement.style.width = Length.Percent(100);
                viewElement.style.height = Length.Percent(100);
            }

            mountContainer.Add(viewElement);
        }

        public void SetSurfaceId(string surfaceId)
        {
            var wasRegistered = _isRegistered;
            if (wasRegistered)
            {
                TryUnregister();
            }

            _surfaceId = surfaceId;

            if (wasRegistered)
            {
                TryRegister();
            }
        }

        public void SetInheritGlobalTheme(bool inherit)
        {
            _inheritGlobalTheme = inherit;
        }

        private void TryRegister()
        {
            if (_registry == null || _isRegistered || !isActiveAndEnabled)
            {
                return;
            }

            _registry.RegisterSurface(this, IsDefaultSurface);
            _isRegistered = true;
        }

        private void TryUnregister()
        {
            if (_registry == null || !_isRegistered)
            {
                return;
            }

            _registry.UnregisterSurface(this);
            _isRegistered = false;
        }
    }
}
