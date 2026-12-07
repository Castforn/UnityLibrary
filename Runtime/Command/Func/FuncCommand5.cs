using System;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <inheritdoc cref="IReadOnlyFuncCommand{T1, TResult}"/>
    public interface IReadOnlyFuncCommand<T1, T2, T3, T4, T5, out TResult> : IDisposableState
    {
        /// <inheritdoc cref="IReadOnlyFuncCommand{TCallback, T1, TResult}.Callback"/>
        Func<T1, T2, T3, T4, T5, TResult> Callback { get; }

        T1 Arg1 { get; }
        T2 Arg2 { get; }
        T3 Arg3 { get; }
        T4 Arg4 { get; }
        T5 Arg5 { get; }

        /// <inheritdoc cref="FuncCommandBase{TResult}.Invoke"/>
        TResult Invoke();

        /// <inheritdoc cref="IReadOnlyFuncCommand{T1, TResult}.Invoke(T1)"/>
        TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);

        /// <inheritdoc cref="FuncCommandBase{TResult}.Execute"/>
        TResult Execute();

        /// <inheritdoc cref="IReadOnlyFuncCommand{T1, TResult}.Execute(T1)"/>
        TResult Execute(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    }



    /// <inheritdoc cref="FuncCommandBase{TResult}"/>
    public sealed class FuncCommand<T1, T2, T3, T4, T5, TResult> : FuncCommandBase<FuncCommand<T1, T2, T3, T4, T5, TResult>, Func<T1, T2, T3, T4, T5, TResult>, TResult>, IReadOnlyFuncCommand<T1, T2, T3, T4, T5, TResult>
    {
        #region API
        public T1 Arg1 { get; set; }
        public T2 Arg2 { get; set; }
        public T3 Arg3 { get; set; }
        public T4 Arg4 { get; set; }
        public T5 Arg5 { get; set; }

        public override TResult Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            return Callback == null ? default : Callback.Invoke(Arg1, Arg2, Arg3, Arg4, Arg5);
        }

        [HideInCallstack]
        public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            return Callback == null ? default : Callback.Invoke(arg1, arg2, arg3, arg4, arg5);
        }

        [HideInCallstack]
        public TResult Execute(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            TResult result;

            try
            {
                result = Invoke(arg1, arg2, arg3, arg4, arg5);
            }
            finally
            {
                Dispose();
            }

            return result;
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