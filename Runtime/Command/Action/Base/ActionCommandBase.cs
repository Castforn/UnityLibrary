using System;
using System.Collections.Generic;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Base class for a command that can be invoked without returning a result.
    /// </summary>
    public abstract class ActionCommandBase : IDisposableState
    {
        public bool IsDisposed { get; protected set; }

        /// <summary>
        /// Invokes the command.
        /// </summary>
        [HideInCallstack]
        public abstract void Invoke();

        /// <summary>
        /// Invokes the command then disposes it after.
        /// </summary>
        [HideInCallstack]
        public void Execute()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            try
            {
                Invoke();
            }
            finally
            {
                Dispose();
            }
        }

        /// <summary>
        /// Disposes the command.
        /// </summary>
        public abstract void Dispose();
    }



    /// <typeparam name="TSelf">
    /// The concrete type of itself.
    /// </typeparam>
    /// 
    /// <typeparam name="TCallback">
    /// The type of delegate invoked by the command.
    /// </typeparam>
    /// 
    /// <inheritdoc cref="ActionCommandBase" path="/summary"/>
    public abstract class ActionCommandBase<TSelf, TCallback> : ActionCommandBase
        where TSelf : ActionCommandBase<TSelf, TCallback>, new()
        where TCallback : Delegate
    {
        #region API
        /// <summary>
        /// Retrieves a pooled command or creates a new instance.
        /// </summary>
        /// 
        /// <returns>
        /// A command instance.
        /// </returns>
        public static TSelf Get(TCallback callback)
        {
            TSelf command;

            while (_pool.TryPop(out command))
            {
                if (command == null) continue;
                command.Callback = callback;

                command.IsDisposed = false;
                return command;
            }

            command = new()
            {
                Callback = callback,
            };
            return command;
        }



        public TCallback Callback { get; private set; }

        /// <summary>
        /// Is called when the command is disposed.
        /// </summary>
        protected virtual void OnDispose() { }
        #endregion

        #region Implementation
        static readonly Stack<TSelf> _pool = new();

        public sealed override void Dispose()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            IsDisposed = true;

            Callback = null;
            OnDispose();

            _pool.Push((TSelf)this);
        }
        #endregion
    }

}