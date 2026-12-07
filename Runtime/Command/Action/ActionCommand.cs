using System;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Represents a command that can be invoked without returning a result.
    /// </summary>
    public sealed class ActionCommand : ActionCommandBase<ActionCommand, Action>
    {
        public override void Invoke()
        {
            LogUtility.ThrowExceptionIfDisposed(this);
            Callback?.Invoke();
        }
    }

}