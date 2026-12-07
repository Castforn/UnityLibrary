using System;
using System.Collections.Generic;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Interface that represents a read-only command that can be invoked and returns a <see langword="bool"/>.
    /// </summary>
    public interface IReadOnlyPredicateCommand<T> : IDisposableState
    {
        /// <summary>
        /// The callback associated with this command.
        /// </summary>
        public Predicate<T> Callback { get; }

        T Arg { get; }

        /// <summary>
        /// Invokes the command and returns a <see langword="bool"/>.
        /// </summary>
        bool Invoke();

        /// <summary>
        /// Invokes the command using the supplied arguments and returns a <see langword="bool"/>.
        /// </summary>
        bool Invoke(T arg);

        /// <summary>
        /// Invokes the command and returns a <see langword="bool"/> then disposes it after.
        /// </summary>
        bool Execute();

        /// <summary>
        /// Invokes the command using the supplied arguments and returns a <see langword="bool"/> then disposes it after.
        /// </summary>
        bool Execute(T arg);
    }



    /// <summary>
    /// Represents a command that can be invoked and returns a <see langword="bool"/>.
    /// </summary>
    public sealed class PredicateCommand<T> : IReadOnlyPredicateCommand<T>
    {
        #region API
        /// <summary>
        /// Retrieves a pooled command or creates a new instance.
        /// </summary>
        /// 
        /// <returns>
        /// A command instance.
        /// </returns>
        public static PredicateCommand<T> Get(Predicate<T> callback)
        {
            PredicateCommand<T> command;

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



        public Predicate<T> Callback { get; private set; }
        public T Arg { get; set; }
        public bool IsDisposed { get; private set; }



        [HideInCallstack]
        public bool Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            return Callback != null && Callback.Invoke(Arg);
        }

        [HideInCallstack]
        public bool Invoke(T arg)
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            return Callback != null && Callback.Invoke(arg);
        }

        [HideInCallstack]
        public bool Execute()
        {
            bool result;
            LogUtility.ThrowExceptionIfDisposed(this);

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

        [HideInCallstack]
        public bool Execute(T arg)
        {
            bool result;
            LogUtility.ThrowExceptionIfDisposed(this);

            try
            {
                result = Invoke(arg);
            }
            finally
            {
                Dispose();
            }

            return result;
        }



        public void Dispose()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            IsDisposed = true;

            Callback = null;
            Arg = default;

            _pool.Push(this);
        }
        #endregion

        #region Implementation
        static readonly Stack<PredicateCommand<T>> _pool = new();
        #endregion
    }

}