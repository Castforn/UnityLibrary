using System;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Interface that represents a read-only command that can be invoked without returning a result.
    /// </summary>
    public interface IReadOnlyActionCommand<T1> : IDisposableState
    {
        /// <summary>
        /// The callback associated with this command.
        /// </summary>
        Action<T1> Callback { get; }

        T1 Arg1 { get; }

        /// <inheritdoc cref="ActionCommandBase.Invoke"/>
        void Invoke();

        /// <summary>
        /// Invokes the command using the supplied arguments.
        /// </summary>
        void Invoke(T1 arg1);

        /// <inheritdoc cref="ActionCommandBase.Execute"/>
        void Execute();

        /// <summary>
        /// Invokes the command using the supplied arguments then disposes it after.
        /// </summary>
        void Execute(T1 arg1);
    }



    /// <inheritdoc cref="ActionCommand"/>
    public sealed class ActionCommand<T1> : ActionCommandBase<ActionCommand<T1>, Action<T1>>, IReadOnlyActionCommand<T1>
    {
        #region API
        public T1 Arg1 { get; set; }

        public override void Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            Callback?.Invoke(Arg1);
        }

        [HideInCallstack]
        public void Invoke(T1 arg1)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            Callback?.Invoke(arg1);
        }

        [HideInCallstack]
        public void Execute(T1 arg1)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            try
            {
                Invoke(arg1);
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
        }
        #endregion
    }

}