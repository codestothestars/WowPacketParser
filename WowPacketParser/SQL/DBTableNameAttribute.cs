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
        public DBTableNameAttribute(string name, TargetedDbType dbType = (TargetedDbType.WPP | TargetedDbType.TRINITY | TargetedDbType.VMANGOS | TargetedDbType.CMANGOS))
        {
            Name = name;
            DbType = dbType;
        }

        public bool IsNameAppropriateForDatabaseType()
        {
            return ((Settings.TargetedDbType & DbType) != 0);
        }

        /// <summary>
        /// </summary>
        /// <param name="name">table name</param>
        /// <param name="addedInVersion">initial version</param>
        public DBTableNameAttribute(string name, TargetedDbExpansion addedInVersion, TargetedDbType dbType = (TargetedDbType.WPP | TargetedDbType.TRINITY | TargetedDbType.VMANGOS | TargetedDbType.CMANGOS))
            : this(name)
        {
            _addedInVersion = addedInVersion;
            DbType = dbType;
        }

        /// <summary>
        /// </summary>
        /// <param name="name">table name</param>
        /// <param name="addedInVersion">initial version</param>
        /// <param name="removedInVersion">final version</param>
        public DBTableNameAttribute(string name, TargetedDbExpansion addedInVersion, TargetedDbExpansion removedInVersion, TargetedDbType dbType = (TargetedDbType.WPP | TargetedDbType.TRINITY | TargetedDbType.VMANGOS | TargetedDbType.CMANGOS))
            : this(name, addedInVersion)
        {
            _removedInVersion = removedInVersion;
            DbType = dbType;
        }

        public bool IsVisible()
        {
            TargetedDbExpansion target = Settings.TargetedDbExpansion;

            if (_addedInVersion.HasValue)
                if (_addedInVersion.Value < target)
                    return false;

            if (_removedInVersion.HasValue)
                if (target >= _removedInVersion.Value)
                    return false;

            return true;
        }
    }
}
