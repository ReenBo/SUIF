using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.ViewSystems
{
    [RequireComponent(typeof(Collider))]
    public class UISurfaceMeshRaycastInput : MonoBehaviour
    {
        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private Camera _raycastCamera;
        [SerializeField] private Collider _targetCollider;
        [SerializeField] private float _maxRayDistance = 100f;

        private PanelSettings _boundPanelSettings;

        private void Awake()
        {
            if (_uiDocument == null)
            {
                _uiDocument = GetComponent<UIDocument>();
            }

            if (_targetCollider == null)
            {
                _targetCollider = GetComponent<Collider>();
            }
        }

        private void OnEnable()
        {
            BindPanel();
        }

        private void OnDisable()
        {
            UnbindPanel();
        }

        public void Configure(UIDocument uiDocument, Camera raycastCamera = null, Collider targetCollider = null)
        {
            UnbindPanel();
            _uiDocument = uiDocument;
            if (raycastCamera != null)
            {
                _raycastCamera = raycastCamera;
            }
            if (targetCollider != null)
            {
                _targetCollider = targetCollider;
            }
            if (isActiveAndEnabled)
            {
                BindPanel();
            }
        }

        private void BindPanel()
        {
            if (_uiDocument == null || _uiDocument.panelSettings == null)
            {
                return;
            }

            _boundPanelSettings = _uiDocument.panelSettings;
            _boundPanelSettings.SetScreenToPanelSpaceFunction(ConvertScreenToPanel);
        }

        private void UnbindPanel()
        {
            if (_boundPanelSettings != null)
            {
                _boundPanelSettings.SetScreenToPanelSpaceFunction(null);
                _boundPanelSettings = null;
            }
        }

        private Vector2 ConvertScreenToPanel(Vector2 screenPosition)
        {
            var invalid = new Vector2(float.NaN, float.NaN);
            var cam = _raycastCamera != null ? _raycastCamera : Camera.main;

            if (cam == null || _targetCollider == null || _boundPanelSettings == null)
            {
                return invalid;
            }

            var targetTexture = _boundPanelSettings.targetTexture;
            if (targetTexture == null)
            {
                return invalid;
            }

            var flippedY = Screen.height - screenPosition.y;
            var ray = cam.ScreenPointToRay(new Vector3(screenPosition.x, flippedY, 0f));

            if (!_targetCollider.Raycast(ray, out var hit, _maxRayDistance))
            {
                return invalid;
            }

            var uv = hit.textureCoord;
            return new Vector2(
                uv.x * targetTexture.width,
                (1f - uv.y) * targetTexture.height);
        }
    }
}
