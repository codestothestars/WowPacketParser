using System;
using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.SQL
{
    /// <summary>
    /// Table name in database
    /// Only usuable with structs or classes
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
    public sealed class DBTableNameAttribute : Attribute
    {
        /// <summary>
        /// Table name
        /// </summary>
        public readonly string Name;

        private readonly TargetedDbExpansion? _addedInVersion;

        private readonly TargetedDbExpansion? _removedInVersion;

        /// <summary>
        /// Database type
        /// </summary>
        public TargetedDbType DbType = TargetedDbType.WPP | TargetedDbType.TRINITY | TargetedDbType.VMANGOS | TargetedDbType.CMANGOS;

        /// <summary>
        /// </summary>
        /// <param name="name">table name</param>
        public DBTableNameAttribute(string name, TargetedDbExpansion addedInVersion = TargetedDbExpansion.Zero, TargetedDbExpansion removedInVersion = TargetedDbExpansion.Zero, TargetedDbType dbType = (TargetedDbType.WPP | TargetedDbType.TRINITY | TargetedDbType.VMANGOS | TargetedDbType.CMANGOS))
        {
            Name = name;
            DbType = dbType;
        }

        public bool IsNameAppropriateForDatabaseType()
        {
            return ((Settings.TargetedDbType & DbType) != 0);
        }

        public bool IsVisible()
        {
            TargetedDbExpansion target = Settings.TargetedDbExpansion;

            if (_addedInVersion.HasValue && !_removedInVersion.HasValue)
                return target >= _addedInVersion.Value;

            if (_addedInVersion.HasValue && _removedInVersion.HasValue)
                return target >= _addedInVersion.Value && target < _removedInVersion.Value;

            return true;
        }
    }
}
