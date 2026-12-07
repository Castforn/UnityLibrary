using System;
using UnityEngine;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Provides helpers for logging in the unity console.
    /// </summary>
    public static partial class LogUtility
    {
        /// <summary>
        /// Logs a message to the Unity console if <paramref name="obj"/> has been disposed.
        /// </summary>
        /// 
        /// <typeparam name="TObject">
        /// The type of the object to check. Must implement <see cref="IDisposableState"/>.
        /// </typeparam>
        /// 
        /// <param name="obj">
        /// The object whose <see cref="IDisposableState.IsDisposed"/> state is checked.
        /// </param>
        public static void LogIfDisposed<TObject>(TObject obj) where TObject : IDisposableState
        {
            if (!obj.IsDisposed) return;
            Debug.Log($"{obj.GetType().Name} has already been disposed.");
        }

        /// <summary>
        /// Logs a warning to the Unity console if <paramref name="obj"/> has been disposed.
        /// </summary>
        /// 
        /// <inheritdoc cref="LogIfDisposed{TObject}(TObject)" path="/typeparam"/>
        /// <inheritdoc cref="LogIfDisposed{TObject}(TObject)" path="/param"/>
        public static void LogWarningIfDisposed<TObject>(TObject obj) where TObject : IDisposableState
        {
            if (!obj.IsDisposed) return;
            Debug.LogWarning($"{obj.GetType().Name} has already been disposed.");
        }

        /// <summary>
        /// Logs an error to the Unity console if <paramref name="obj"/> has been disposed.
        /// </summary>
        /// 
        /// <inheritdoc cref="LogIfDisposed{TObject}(TObject)" path="/typeparam"/>
        /// <inheritdoc cref="LogIfDisposed{TObject}(TObject)" path="/param"/>
        public static void LogErrorIfDisposed<TObject>(TObject obj) where TObject : IDisposableState
        {
            if (!obj.IsDisposed) return;
            Debug.LogError($"{obj.GetType().Name} has already been disposed.");
        }

        /// <summary>
        /// Throws an <see cref="ObjectDisposedException"/> if <paramref name="obj"/> has been disposed.
        /// </summary>
        /// 
        /// <inheritdoc cref="LogIfDisposed{TObject}(TObject)" path="/typeparam"/>
        /// <inheritdoc cref="LogIfDisposed{TObject}(TObject)" path="/param"/>
        public static void ThrowExceptionIfDisposed<TObject>(TObject obj) where TObject : IDisposableState
        {
            if (!obj.IsDisposed) return;
            throw new ObjectDisposedException(obj.GetType().Name);
        }
    }

}