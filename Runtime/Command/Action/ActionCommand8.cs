using System;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <inheritdoc cref="IReadOnlyActionCommand{T1}"/>
    public interface IReadOnlyActionCommand<T1, T2, T3, T4, T5, T6, T7, T8> : IDisposableState
    {
        /// <inheritdoc cref="IReadOnlyActionCommand{TCallback, T1}.Callback"/>
        Action<T1, T2, T3, T4, T5, T6, T7, T8> Callback { get; }

        T1 Arg1 { get; }
        T2 Arg2 { get; }
        T3 Arg3 { get; }
        T4 Arg4 { get; }
        T5 Arg5 { get; }
        T6 Arg6 { get; }
        T7 Arg7 { get; }
        T8 Arg8 { get; }

        /// <inheritdoc cref="ActionCommandBase.Invoke"/>
        void Invoke();

        /// <inheritdoc cref="IReadOnlyActionCommand{TCallback, T1}.Invoke(T1)"/>
        void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);

        /// <inheritdoc cref="ActionCommandBase.Execute"/>
        void Execute();

        /// <inheritdoc cref="IReadOnlyActionCommand{TCallback, T1}.Execute(T1)"/>
        void Execute(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    }



    /// <inheritdoc cref="ActionCommand"/>
    public sealed class ActionCommand<T1, T2, T3, T4, T5, T6, T7, T8> : ActionCommandBase<ActionCommand<T1, T2, T3, T4, T5, T6, T7, T8>, Action<T1, T2, T3, T4, T5, T6, T7, T8>>, IReadOnlyActionCommand<T1, T2, T3, T4, T5, T6, T7, T8>
    {
        #region API
        public T1 Arg1 { get; set; }
        public T2 Arg2 { get; set; }
        public T3 Arg3 { get; set; }
        public T4 Arg4 { get; set; }
        public T5 Arg5 { get; set; }
        public T6 Arg6 { get; set; }
        public T7 Arg7 { get; set; }
        public T8 Arg8 { get; set; }

        public override void Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            Callback?.Invoke(Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        }

        [HideInCallstack]
        public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            Callback?.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
        }

        [HideInCallstack]
        public void Execute(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            try
            {
                Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
            }
            finally
            {
                Dispose();
            }
        }
        #endregion

        #region Implementation
        protected sealed override void OnDispose()
        {
            Arg1 = default;
            Arg2 = default;
            Arg3 = default;
            Arg4 = default;
            Arg5 = default;
            Arg6 = default;
            Arg7 = default;
            Arg8 = default;
        }
        #endregion
    }

}