using System;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <inheritdoc cref="IReadOnlyFuncCommand{T1, TResult}"/>
    public interface IReadOnlyFuncCommand<T1, T2, T3, T4, T5, T6, T7, T8, out TResult> : IDisposableState
    {
        /// <inheritdoc cref="IReadOnlyFuncCommand{TCallback, T1, TResult}.Callback"/>
        Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> Callback { get; }

        T1 Arg1 { get; }
        T2 Arg2 { get; }
        T3 Arg3 { get; }
        T4 Arg4 { get; }
        T5 Arg5 { get; }
        T6 Arg6 { get; }
        T7 Arg7 { get; }
        T8 Arg8 { get; }

        /// <inheritdoc cref="FuncCommandBase{TResult}.Invoke"/>
        TResult Invoke();

        /// <inheritdoc cref="IReadOnlyFuncCommand{T1, TResult}.Invoke(T1)"/>
        TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);

        /// <inheritdoc cref="FuncCommandBase{TResult}.Execute"/>
        TResult Execute();

        /// <inheritdoc cref="IReadOnlyFuncCommand{T1, TResult}.Execute(T1)"/>
        TResult Execute(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    }



    /// <inheritdoc cref="FuncCommandBase{TResult}"/>
    public sealed class FuncCommand<T1, T2, T3, T4, T5, T6, T7, T8, TResult> : FuncCommandBase<FuncCommand<T1, T2, T3, T4, T5, T6, T7, T8, TResult>, Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult>, TResult>, IReadOnlyFuncCommand<T1, T2, T3, T4, T5, T6, T7, T8, TResult>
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

        public override TResult Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            return Callback == null ? default : Callback.Invoke(Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        }

        [HideInCallstack]
        public TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            return Callback == null ? default : Callback.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
        }

        [HideInCallstack]
        public TResult Execute(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            TResult result;

            try
            {
                result = Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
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
            Arg6 = default;
            Arg7 = default;
            Arg8 = default;
        }
        #endregion
    }

}