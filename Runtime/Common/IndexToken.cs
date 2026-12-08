using System;

namespace Castforn.UnityLibrary
{

    /// <summary>
    /// A token used to identify an index.
    /// </summary>
    public readonly struct IndexToken : IEquatable<IndexToken>, IFormattable
    {
        #region Lifecycle
        public IndexToken(int index)
        {
            Version = ++increment == 0 ? 1 : increment;
            Index = index;
        }
        #endregion

        #region API
        /// <summary>
        /// The version of this token.
        /// </summary>
        public readonly int Version;

        /// <summary>
        /// The index of this token.
        /// </summary>
        public readonly int Index;

        public bool Equals(IndexToken other) =>
            Version == other.Version &&
            Index == other.Index;

        public string ToString(string format, IFormatProvider formatProvider) =>
            format switch
            {
                nameof(Version) => Version.ToString(),
                nameof(Index) => Index.ToString(),
                _ => ToString(),
            };

        public override readonly bool Equals(object obj) => obj is IndexToken other && Equals(other);
        public override readonly int GetHashCode() => HashCode.Combine(Version, Index);
        public override readonly string ToString() => $"({Version}, {Index})";

        public static bool operator ==(IndexToken left, IndexToken right) => left.Equals(right);
        public static bool operator !=(IndexToken left, IndexToken right) => !left.Equals(right);
        public static implicit operator bool(IndexToken value) => value.Version != 0;
        #endregion

        #region Implementation
        static int increment;
        #endregion
    }

}