using System;
using global::R3;
using SUIF.Binding;
using UnityEngine.UIElements;

namespace SUIF.R3.Extensions
{
    public static class ButtonBindingExtensions
    {
        public static void ToClick(this ElementBunch<Button> bunch, Action action)
        {
            bunch.Element.clicked += action;
            bunch.Binder.AddDisposable(Disposable.Create((Element: bunch.Element, Action: action), state =>
            {
                state.Element.clicked -= state.Action;
            }));
        }

        public static void ToClick(this ElementBunch<Button> bunch, ReactiveCommand<Unit> command)
        {
            Action action = () => command.Execute(Unit.Default);
            bunch.Element.clicked += action;
            bunch.Binder.AddDisposable(Disposable.Create((Element: bunch.Element, Action: action), state =>
            {
                state.Element.clicked -= state.Action;
            }));
        }

        public static void ToHold(
            this ElementBunch<Button> bunch,
            Action<bool> onHoldChanged,
            string pressedClass = "is-pressed")
        {
            if (onHoldChanged == null)
            {
                throw new ArgumentNullException(nameof(onHoldChanged));
            }

            var element = bunch.Element;
            var isHeld = false;
            var activePointerId = -1;

            void SetHeld(bool held)
            {
                if (isHeld == held)
                {
                    return;
                }

                isHeld = held;
                if (!string.IsNullOrEmpty(pressedClass))
                {
                    if (held)
                    {
                        element.AddToClassList(pressedClass);
                    }
                    else
                    {
                        element.RemoveFromClassList(pressedClass);
                    }
                }

                onHoldChanged(held);
            }

            EventCallback<PointerDownEvent> onDown = evt =>
            {
                if (evt.button != 0)
                {
                    return;
                }

                activePointerId = evt.pointerId;
                element.CapturePointer(evt.pointerId);
                SetHeld(true);
            };

            EventCallback<PointerUpEvent> onUp = evt =>
            {
                if (activePointerId == evt.pointerId)
                {
                    if (element.HasPointerCapture(evt.pointerId))
                    {
                        element.ReleasePointer(evt.pointerId);
                    }
                    activePointerId = -1;
                    SetHeld(false);
                }
            };

            EventCallback<PointerCancelEvent> onCancel = evt =>
            {
                if (activePointerId == evt.pointerId)
                {
                    activePointerId = -1;
                    SetHeld(false);
                }
            };

            EventCallback<PointerCaptureOutEvent> onCaptureOut = evt =>
            {
                if (activePointerId == evt.pointerId)
                {
                    activePointerId = -1;
                    SetHeld(false);
                }
            };

            element.RegisterCallback(onDown, TrickleDown.TrickleDown);
            element.RegisterCallback(onUp, TrickleDown.TrickleDown);
            element.RegisterCallback(onCancel);
            element.RegisterCallback(onCaptureOut);

            bunch.Binder.AddDisposable(Disposable.Create(
                (Element: element, Down: onDown, Up: onUp, Cancel: onCancel, CaptureOut: onCaptureOut, SetHeld: (Action<bool>)SetHeld),
                static state =>
                {
                    state.SetHeld(false);
                    state.Element.UnregisterCallback(state.Down, TrickleDown.TrickleDown);
                    state.Element.UnregisterCallback(state.Up, TrickleDown.TrickleDown);
                    state.Element.UnregisterCallback(state.Cancel);
                    state.Element.UnregisterCallback(state.CaptureOut);
                }));
        }
    }
}
