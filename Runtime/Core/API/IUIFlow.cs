using System.Threading;
using Cysharp.Threading.Tasks;

namespace SUIF.API
{
    public interface IUIFlow
    {
        UniTask<TView> OpenAsync<TView>(CancellationToken ct = default) where TView : class, IView;
        UniTask<TView> OpenAsync<TView>(IUISurface surface, CancellationToken ct = default) where TView : class, IView;
        UniTask<TView> OpenAsync<TView>(string surfaceId, CancellationToken ct = default) where TView : class, IView;
        UniTask<TView> OpenViewAsync<TView>(CancellationToken ct = default) where TView : class, IView;
        void Close<TView>() where TView : class, IView;
        void Close<TView>(IUISurface surface) where TView : class, IView;
        void Close<TView>(string surfaceId) where TView : class, IView;
        UniTask CloseViewAsync<TView>(CancellationToken ct = default) where TView : class, IView;
        void CloseSurface(IUISurface surface, bool destroy = false);
        void CloseSurface(string surfaceId, bool destroy = false);
        void CloseAll();
    }
}
