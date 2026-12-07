using System;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <inheritdoc cref="IReadOnlyActionCommand{T1}"/>
    public interface IReadOnlyActionCommand<T1, T2> : IDisposableState
    {
        /// <inheritdoc cref="IReadOnlyActionCommand{TCallback, T1}.Callback"/>
        Action<T1, T2> Callback { get; }

        T1 Arg1 { get; }
        T2 Arg2 { get; }

        /// <inheritdoc cref="ActionCommandBase.Invoke"/>
        void Invoke();

        /// <inheritdoc cref="IReadOnlyActionCommand{TCallback, T1}.Invoke(T1)"/>
        void Invoke(T1 arg1, T2 arg2);

        /// <inheritdoc cref="ActionCommandBase.Execute"/>
        void Execute();

        /// <inheritdoc cref="IReadOnlyActionCommand{TCallback, T1}.Execute(T1)"/>
        void Execute(T1 arg1, T2 arg2);
    }



    /// <inheritdoc cref="ActionCommand"/>
    public sealed class ActionCommand<T1, T2> : ActionCommandBase<ActionCommand<T1, T2>, Action<T1, T2>>, IReadOnlyActionCommand<T1, T2>
    {
        #region API
        public T1 Arg1 { get; set; }
        public T2 Arg2 { get; set; }

        public override void Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            Callback?.Invoke(Arg1, Arg2);
        }

        [HideInCallstack]
        public void Invoke(T1 arg1, T2 arg2)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            Callback?.Invoke(arg1, arg2);
        }

        [HideInCallstack]
        public void Execute(T1 arg1, T2 arg2)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            try
            {
                Invoke(arg1, arg2);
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
        }
        #endregion
    }

}