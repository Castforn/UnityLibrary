using System;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Extends <see cref="IDisposable"/> with a <see langword="bool"/> to check whether the object has already been disposed,
    /// </summary>
    public interface IDisposableState : IDisposable
    {
        /// <summary>
        /// Whether the object has been disposed.
        /// </summary>
        bool IsDisposed { get; }
    }

}