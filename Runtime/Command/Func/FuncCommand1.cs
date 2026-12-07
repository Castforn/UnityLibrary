using System;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Interface that represents a read-only command that can be invoked and returns a result.
    /// </summary>
    public interface IReadOnlyFuncCommand<T1, out TResult> : IDisposableState
    {
        /// <summary>
        /// The callback associated with this command.
        /// </summary>
        Func<T1, TResult> Callback { get; }

        T1 Arg1 { get; }

        /// <inheritdoc cref="FuncCommandBase{TResult}.Invoke"/>
        TResult Invoke();

        /// <summary>
        /// Invokes the command using the supplied arguments and returns a result.
        /// </summary>
        TResult Invoke(T1 arg1);

        /// <inheritdoc cref="FuncCommandBase{TResult}.Execute"/>
        TResult Execute();

        /// <summary>
        /// Invokes the command using the supplied arguments and returns a result then disposes it after.
        /// </summary>
        TResult Execute(T1 arg1);
    }



    /// <inheritdoc cref="FuncCommandBase{TResult}"/>
    public sealed class FuncCommand<T1, TResult> : FuncCommandBase<FuncCommand<T1, TResult>, Func<T1, TResult>, TResult>, IReadOnlyFuncCommand<T1, TResult>
    {
        #region API
        public T1 Arg1 { get; set; }

        public override TResult Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            return Callback == null ? default : Callback.Invoke(Arg1);
        }

        [HideInCallstack]
        public TResult Invoke(T1 arg1)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            return Callback == null ? default : Callback.Invoke(arg1);
        }

        [HideInCallstack]
        public TResult Execute(T1 arg1)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            TResult result;

            try
            {
                result = Invoke(arg1);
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
        }
        #endregion
    }

}