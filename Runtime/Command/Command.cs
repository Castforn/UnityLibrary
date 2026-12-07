using System;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// Provides a unified access point for retrieving command instances.
    /// </summary>
    public static class Command
    {
        /// <inheritdoc cref="ActionCommandBase{TSelf, TCallback}.Get(TCallback)"/>
        public static ActionCommand GetAction(Action callback) => ActionCommand.Get(callback);

        /// <inheritdoc cref="ActionCommandBase{TSelf, TCallback}.Get(TCallback)"/>
        public static ActionCommand<T1> GetAction<T1>(Action<T1> callback) => ActionCommand<T1>.Get(callback);

        /// <inheritdoc cref="ActionCommandBase{TSelf, TCallback}.Get(TCallback)"/>
        public static ActionCommand<T1, T2> GetAction<T1, T2>(Action<T1, T2> callback) => ActionCommand<T1, T2>.Get(callback);

        /// <inheritdoc cref="ActionCommandBase{TSelf, TCallback}.Get(TCallback)"/>
        public static ActionCommand<T1, T2, T3> GetAction<T1, T2, T3>(Action<T1, T2, T3> callback) => ActionCommand<T1, T2, T3>.Get(callback);

        /// <inheritdoc cref="ActionCommandBase{TSelf, TCallback}.Get(TCallback)"/>
        public static ActionCommand<T1, T2, T3, T4> GetAction<T1, T2, T3, T4>(Action<T1, T2, T3, T4> callback) => ActionCommand<T1, T2, T3, T4>.Get(callback);

        /// <inheritdoc cref="ActionCommandBase{TSelf, TCallback}.Get(TCallback)"/>
        public static ActionCommand<T1, T2, T3, T4, T5> GetAction<T1, T2, T3, T4, T5>(Action<T1, T2, T3, T4, T5> callback) => ActionCommand<T1, T2, T3, T4, T5>.Get(callback);

        /// <inheritdoc cref="ActionCommandBase{TSelf, TCallback}.Get(TCallback)"/>
        public static ActionCommand<T1, T2, T3, T4, T5, T6> GetAction<T1, T2, T3, T4, T5, T6>(Action<T1, T2, T3, T4, T5, T6> callback) => ActionCommand<T1, T2, T3, T4, T5, T6>.Get(callback);

        /// <inheritdoc cref="ActionCommandBase{TSelf, TCallback}.Get(TCallback)"/>
        public static ActionCommand<T1, T2, T3, T4, T5, T6, T7> GetAction<T1, T2, T3, T4, T5, T6, T7>(Action<T1, T2, T3, T4, T5, T6, T7> callback) => ActionCommand<T1, T2, T3, T4, T5, T6, T7>.Get(callback);

        /// <inheritdoc cref="ActionCommandBase{TSelf, TCallback}.Get(TCallback)"/>
        public static ActionCommand<T1, T2, T3, T4, T5, T6, T7, T8> GetAction<T1, T2, T3, T4, T5, T6, T7, T8>(Action<T1, T2, T3, T4, T5, T6, T7, T8> callback) => ActionCommand<T1, T2, T3, T4, T5, T6, T7, T8>.Get(callback);



        /// <inheritdoc cref="FuncCommandBase{TSelf, TCallback, TResult}.Get(TCallback)"/>
        public static FuncCommand<TResult> GetFunc<TResult>(Func<TResult> callback) => FuncCommand<TResult>.Get(callback);

        /// <inheritdoc cref="FuncCommandBase{TSelf, TCallback, TResult}.Get(TCallback)"/>
        public static FuncCommand<T1, TResult> GetFunc<T1, TResult>(Func<T1, TResult> callback) => FuncCommand<T1, TResult>.Get(callback);

        /// <inheritdoc cref="FuncCommandBase{TSelf, TCallback, TResult}.Get(TCallback)"/>
        public static FuncCommand<T1, T2, TResult> GetFunc<T1, T2, TResult>(Func<T1, T2, TResult> callback) => FuncCommand<T1, T2, TResult>.Get(callback);

        /// <inheritdoc cref="FuncCommandBase{TSelf, TCallback, TResult}.Get(TCallback)"/>
        public static FuncCommand<T1, T2, T3, TResult> GetFunc<T1, T2, T3, TResult>(Func<T1, T2, T3, TResult> callback) => FuncCommand<T1, T2, T3, TResult>.Get(callback);

        /// <inheritdoc cref="FuncCommandBase{TSelf, TCallback, TResult}.Get(TCallback)"/>
        public static FuncCommand<T1, T2, T3, T4, TResult> GetFunc<T1, T2, T3, T4, TResult>(Func<T1, T2, T3, T4, TResult> callback) => FuncCommand<T1, T2, T3, T4, TResult>.Get(callback);

        /// <inheritdoc cref="FuncCommandBase{TSelf, TCallback, TResult}.Get(TCallback)"/>
        public static FuncCommand<T1, T2, T3, T4, T5, TResult> GetFunc<T1, T2, T3, T4, T5, TResult>(Func<T1, T2, T3, T4, T5, TResult> callback) => FuncCommand<T1, T2, T3, T4, T5, TResult>.Get(callback);

        /// <inheritdoc cref="FuncCommandBase{TSelf, TCallback, TResult}.Get(TCallback)"/>
        public static FuncCommand<T1, T2, T3, T4, T5, T6, TResult> GetFunc<T1, T2, T3, T4, T5, T6, TResult>(Func<T1, T2, T3, T4, T5, T6, TResult> callback) => FuncCommand<T1, T2, T3, T4, T5, T6, TResult>.Get(callback);

        /// <inheritdoc cref="FuncCommandBase{TSelf, TCallback, TResult}.Get(TCallback)"/>
        public static FuncCommand<T1, T2, T3, T4, T5, T6, T7, TResult> GetFunc<T1, T2, T3, T4, T5, T6, T7, TResult>(Func<T1, T2, T3, T4, T5, T6, T7, TResult> callback) => FuncCommand<T1, T2, T3, T4, T5, T6, T7, TResult>.Get(callback);

        /// <inheritdoc cref="FuncCommandBase{TSelf, TCallback, TResult}.Get(TCallback)"/>
        public static FuncCommand<T1, T2, T3, T4, T5, T6, T7, T8, TResult> GetFunc<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> callback) => FuncCommand<T1, T2, T3, T4, T5, T6, T7, T8, TResult>.Get(callback);



        /// <inheritdoc cref="PredicateCommand{T}.Get(Predicate{T})"/>
        public static PredicateCommand<T> GetPredicate<T>(Predicate<T> callback) => PredicateCommand<T>.Get(callback);
    }

}