using System;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <inheritdoc cref="IReadOnlyActionCommand{T1}"/>
    public interface IReadOnlyActionCommand<T1, T2, T3, T4, T5> : IDisposableState
    {
        /// <inheritdoc cref="IReadOnlyActionCommand{TCallback, T1}.Callback"/>
        Action<T1, T2, T3, T4, T5> Callback { get; }

        T1 Arg1 { get; }
        T2 Arg2 { get; }
        T3 Arg3 { get; }
        T4 Arg4 { get; }
        T5 Arg5 { get; }

        /// <inheritdoc cref="ActionCommandBase.Invoke"/>
        void Invoke();

        /// <inheritdoc cref="IReadOnlyActionCommand{TCallback, T1}.Invoke(T1)"/>
        void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);

        /// <inheritdoc cref="ActionCommandBase.Execute"/>
        void Execute();

        /// <inheritdoc cref="IReadOnlyActionCommand{TCallback, T1}.Execute(T1)"/>
        void Execute(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    }



    /// <inheritdoc cref="ActionCommand"/>
    public sealed class ActionCommand<T1, T2, T3, T4, T5> : ActionCommandBase<ActionCommand<T1, T2, T3, T4, T5>, Action<T1, T2, T3, T4, T5>>, IReadOnlyActionCommand<T1, T2, T3, T4, T5>
    {
        #region API
        public T1 Arg1 { get; set; }
        public T2 Arg2 { get; set; }
        public T3 Arg3 { get; set; }
        public T4 Arg4 { get; set; }
        public T5 Arg5 { get; set; }

        public override void Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            Callback?.Invoke(Arg1, Arg2, Arg3, Arg4, Arg5);
        }

        [HideInCallstack]
        public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            Callback?.Invoke(arg1, arg2, arg3, arg4, arg5);
        }

        [HideInCallstack]
        public void Execute(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            try
            {
                Invoke(arg1, arg2, arg3, arg4, arg5);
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
        }
        #endregion
    }

}