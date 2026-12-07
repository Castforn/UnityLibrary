using System;
using System.Collections.Generic;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Base class for a command that can be invoked and returns a result.
    /// </summary>
    /// 
    /// <typeparam name="TResult">
    /// The type of result outputed by the command.
    /// </typeparam>
    public abstract class FuncCommandBase<TResult> : IDisposableState
    {
        public bool IsDisposed { get; protected set; }

        /// <summary>
        /// Invokes the command and returns a result.
        /// </summary>
        [HideInCallstack]
        public abstract TResult Invoke();

        /// <summary>
        /// Invokes the command and returns a result then disposes it after.
        /// </summary>
        [HideInCallstack]
        public TResult Execute()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            TResult result;

            try
            {
                result = Invoke();
            }
            finally
            {
                Dispose();
            }

            return result;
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
    /// The type of delegate invoked by the func command.
    /// </typeparam>
    /// 
    /// <inheritdoc cref="FuncCommandBase{TResult}" path="/summary"/>
    /// <inheritdoc cref="FuncCommandBase{TResult}" path="/typeparam"/>
    public abstract class FuncCommandBase<TSelf, TCallback, TResult> : FuncCommandBase<TResult>
        where TSelf : FuncCommandBase<TSelf, TCallback, TResult>, new()
        where TCallback : Delegate
    {
        #region API
        /// <summary>
        /// Retrieves a pooled func command or creates a new instance.
        /// </summary>
        /// 
        /// <returns>
        /// A func command instance.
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

        /// <summary>
        /// The callback associated with this func command.
        /// </summary>
        public TCallback Callback { get; private set; }

        /// <summary>
        /// Is called when the func command is disposed.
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