using System;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Represents a command that can be invoked and returns a result.
    /// </summary>
    /// 
    /// <inheritdoc cref="FuncCommandBase{TResult}" path="/typeparam"/>
    public sealed class FuncCommand<TResult> : FuncCommandBase<FuncCommand<TResult>, Func<TResult>, TResult>
    {
        public override TResult Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            return Callback == null ? default : Callback.Invoke();
        }
    }

}