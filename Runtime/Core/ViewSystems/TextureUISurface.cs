using SUIF.API;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.ViewSystems
{
    public class TextureUISurface : BaseUISurface
    {
        [SerializeField] private Renderer _targetRenderer;
        [SerializeField] private string _texturePropertyName = "_BaseMap";

        public override UISurfaceKind Kind => UISurfaceKind.RenderTexture3D;

        public RenderTexture TargetTexture =>
            _uiDocument != null && _uiDocument.panelSettings != null
                ? _uiDocument.panelSettings.targetTexture
                : null;

        protected override void Awake()
        {
            base.Awake();
            ApplyTargetTextureToRenderer();
        }

        public void ApplyTargetTextureToRenderer()
        {
            if (_targetRenderer == null)
            {
                _targetRenderer = GetComponent<Renderer>();
            }

            var rt = TargetTexture;
            if (_targetRenderer != null && rt != null && _targetRenderer.sharedMaterial != null)
            {
                var mat = _targetRenderer.sharedMaterial;
                if (!string.IsNullOrEmpty(_texturePropertyName) && mat.HasProperty(_texturePropertyName))
                {
                    mat.SetTexture(_texturePropertyName, rt);
                }
                else
                {
                    mat.mainTexture = rt;
                }
            }
        }
    }
}
