using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Xml;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000BA RID: 186
	[Token(Token = "0x20000BA")]
	internal abstract class DataStorage
	{
		// Token: 0x06000A7A RID: 2682 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A7A")]
		[Address(RVA = "0x7C5580", Offset = "0x7C4980", VA = "0x107C5580")]
		protected DataStorage(DataColumn column, Type type, object defaultValue, StorageType storageType)
		{
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A7B")]
		[Address(RVA = "0x7C5550", Offset = "0x7C4950", VA = "0x107C5550")]
		protected DataStorage(DataColumn column, Type type, object defaultValue, object nullValue, StorageType storageType)
		{
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A7C")]
		[Address(RVA = "0x7C55F0", Offset = "0x7C49F0", VA = "0x107C55F0")]
		protected DataStorage(DataColumn column, Type type, object defaultValue, object nullValue, bool isICloneable, StorageType storageType)
		{
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000068E4 File Offset: 0x00004AE4
		[Token(Token = "0x1700016D")]
		internal DataSetDateTime DateTimeMode
		{
			[Token(Token = "0x6000A7D")]
			[Address(RVA = "0x7C5740", Offset = "0x7C4B40", VA = "0x107C5740")]
			get
			{
				return (DataSetDateTime)0;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016E")]
		internal IFormatProvider FormatProvider
		{
			[Token(Token = "0x6000A7E")]
			[Address(RVA = "0x7C5760", Offset = "0x7C4B60", VA = "0x107C5760")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A7F")]
		[Address(RVA = "0x7C2A40", Offset = "0x7C1E40", VA = "0x107C2A40", Slot = "4")]
		public virtual object Aggregate(int[] recordNos, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A80")]
		[Address(RVA = "0x7C29A0", Offset = "0x7C1DA0", VA = "0x107C29A0")]
		public object AggregateCount(int[] recordNos)
		{
			return null;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000068FC File Offset: 0x00004AFC
		[Token(Token = "0x6000A81")]
		[Address(RVA = "0x7C2AE0", Offset = "0x7C1EE0", VA = "0x107C2AE0")]
		protected int CompareBits(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000A82 RID: 2690
		[Token(Token = "0x6000A82")]
		[Address(Slot = "5")]
		public abstract int Compare(int recordNo1, int recordNo2);

		// Token: 0x06000A83 RID: 2691
		[Token(Token = "0x6000A83")]
		[Address(Slot = "6")]
		public abstract int CompareValueTo(int recordNo1, object value);

		// Token: 0x06000A84 RID: 2692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A84")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "7")]
		public virtual object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A85")]
		[Address(RVA = "0x7C2BD0", Offset = "0x7C1FD0", VA = "0x107C2BD0")]
		protected void CopyBits(int srcRecordNo, int dstRecordNo)
		{
		}

		// Token: 0x06000A86 RID: 2694
		[Token(Token = "0x6000A86")]
		[Address(Slot = "8")]
		public abstract void Copy(int recordNo1, int recordNo2);

		// Token: 0x06000A87 RID: 2695
		[Token(Token = "0x6000A87")]
		[Address(Slot = "9")]
		public abstract object Get(int recordNo);

		// Token: 0x06000A88 RID: 2696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A88")]
		[Address(RVA = "0x7C3DA0", Offset = "0x7C31A0", VA = "0x107C3DA0")]
		protected object GetBits(int recordNo)
		{
			return null;
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00006914 File Offset: 0x00004B14
		[Token(Token = "0x6000A89")]
		[Address(RVA = "0x7C3F80", Offset = "0x7C3380", VA = "0x107C3F80", Slot = "10")]
		public virtual int GetStringLength(int record)
		{
			return 0;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0000692C File Offset: 0x00004B2C
		[Token(Token = "0x6000A8A")]
		[Address(RVA = "0x7C40F0", Offset = "0x7C34F0", VA = "0x107C40F0")]
		protected bool HasValue(int recordNo)
		{
			return default(bool);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00006944 File Offset: 0x00004B44
		[Token(Token = "0x6000A8B")]
		[Address(RVA = "0x7C4410", Offset = "0x7C3810", VA = "0x107C4410", Slot = "11")]
		public virtual bool IsNull(int recordNo)
		{
			return default(bool);
		}

		// Token: 0x06000A8C RID: 2700
		[Token(Token = "0x6000A8C")]
		[Address(Slot = "12")]
		public abstract void Set(int recordNo, object value);

		// Token: 0x06000A8D RID: 2701 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A8D")]
		[Address(RVA = "0x7C4750", Offset = "0x7C3B50", VA = "0x107C4750")]
		protected void SetNullBit(int recordNo, bool flag)
		{
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A8E")]
		[Address(RVA = "0x7C46F0", Offset = "0x7C3AF0", VA = "0x107C46F0", Slot = "13")]
		public virtual void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000A8F RID: 2703
		[Token(Token = "0x6000A8F")]
		[Address(Slot = "14")]
		public abstract object ConvertXmlToObject(string s);

		// Token: 0x06000A90 RID: 2704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A90")]
		[Address(RVA = "0x7C2B90", Offset = "0x7C1F90", VA = "0x107C2B90", Slot = "15")]
		public virtual object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib)
		{
			return null;
		}

		// Token: 0x06000A91 RID: 2705
		[Token(Token = "0x6000A91")]
		[Address(Slot = "16")]
		public abstract string ConvertObjectToXml(object value);

		// Token: 0x06000A92 RID: 2706 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A92")]
		[Address(RVA = "0x7C2B40", Offset = "0x7C1F40", VA = "0x107C2B40", Slot = "17")]
		public virtual void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib)
		{
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A93")]
		[Address(RVA = "0x7C2C40", Offset = "0x7C2040", VA = "0x107C2C40")]
		public static DataStorage CreateStorage(DataColumn column, Type dataType, StorageType typeCode)
		{
			return null;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0000695C File Offset: 0x00004B5C
		[Token(Token = "0x6000A94")]
		[Address(RVA = "0x7C3E70", Offset = "0x7C3270", VA = "0x107C3E70")]
		internal static StorageType GetStorageType(Type dataType)
		{
			return StorageType.Empty;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A95")]
		[Address(RVA = "0x7C3F90", Offset = "0x7C3390", VA = "0x107C3F90")]
		internal static Type GetTypeStorage(StorageType storageType)
		{
			return null;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00006974 File Offset: 0x00004B74
		[Token(Token = "0x6000A96")]
		[Address(RVA = "0x7C4670", Offset = "0x7C3A70", VA = "0x107C4670")]
		internal static bool IsTypeCustomType(Type type)
		{
			return default(bool);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0000698C File Offset: 0x00004B8C
		[Token(Token = "0x6000A97")]
		[Address(RVA = "0x7C46D0", Offset = "0x7C3AD0", VA = "0x107C46D0")]
		internal static bool IsTypeCustomType(StorageType typeCode)
		{
			return default(bool);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x000069A4 File Offset: 0x00004BA4
		[Token(Token = "0x6000A98")]
		[Address(RVA = "0x7C4660", Offset = "0x7C3A60", VA = "0x107C4660")]
		internal static bool IsSqlType(StorageType storageType)
		{
			return default(bool);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000069BC File Offset: 0x00004BBC
		[Token(Token = "0x6000A99")]
		[Address(RVA = "0x7C4580", Offset = "0x7C3980", VA = "0x107C4580")]
		public static bool IsSqlType(Type dataType)
		{
			return default(bool);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x000069D4 File Offset: 0x00004BD4
		[Token(Token = "0x6000A9A")]
		[Address(RVA = "0x7C3D30", Offset = "0x7C3130", VA = "0x107C3D30")]
		private static bool DetermineIfValueType(StorageType typeCode, Type dataType)
		{
			return default(bool);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A9B")]
		[Address(RVA = "0x7C41D0", Offset = "0x7C35D0", VA = "0x107C41D0")]
		internal static void ImplementsInterfaces(StorageType typeCode, Type dataType, out bool sqlType, out bool nullable, out bool xmlSerializable, out bool changeTracking, out bool revertibleChangeTracking)
		{
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A9C")]
		[Address(RVA = "0x7C42E0", Offset = "0x7C36E0", VA = "0x107C42E0")]
		private static Tuple<bool, bool, bool, bool> InspectTypeForInterfaces(Type dataType)
		{
			return null;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x000069EC File Offset: 0x00004BEC
		[Token(Token = "0x6000A9D")]
		[Address(RVA = "0x7C4120", Offset = "0x7C3520", VA = "0x107C4120")]
		internal static bool ImplementsINullableValue(StorageType typeCode, Type dataType)
		{
			return default(bool);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00006A04 File Offset: 0x00004C04
		[Token(Token = "0x6000A9E")]
		[Address(RVA = "0x7C4440", Offset = "0x7C3840", VA = "0x107C4440")]
		public static bool IsObjectNull(object value)
		{
			return default(bool);
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00006A1C File Offset: 0x00004C1C
		[Token(Token = "0x6000A9F")]
		[Address(RVA = "0x7C44D0", Offset = "0x7C38D0", VA = "0x107C44D0")]
		public static bool IsObjectSqlNull(object value)
		{
			return default(bool);
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AA0")]
		[Address(RVA = "0x7C3DE0", Offset = "0x7C31E0", VA = "0x107C3DE0")]
		internal object GetEmptyStorageInternal(int recordCount)
		{
			return null;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AA1")]
		[Address(RVA = "0x7C2C10", Offset = "0x7C2010", VA = "0x107C2C10")]
		internal void CopyValueInternal(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AA2")]
		[Address(RVA = "0x7C4780", Offset = "0x7C3B80", VA = "0x107C4780")]
		internal void SetStorageInternal(object store, BitArray nullbits)
		{
		}

		// Token: 0x06000AA3 RID: 2723
		[Token(Token = "0x6000AA3")]
		[Address(Slot = "18")]
		protected abstract object GetEmptyStorage(int recordCount);

		// Token: 0x06000AA4 RID: 2724
		[Token(Token = "0x6000AA4")]
		[Address(Slot = "19")]
		protected abstract void CopyValue(int record, object store, BitArray nullbits, int storeIndex);

		// Token: 0x06000AA5 RID: 2725
		[Token(Token = "0x6000AA5")]
		[Address(Slot = "20")]
		protected abstract void SetStorage(object store, BitArray nullbits);

		// Token: 0x06000AA6 RID: 2726 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AA6")]
		[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
		protected void SetNullStorage(BitArray nullbits)
		{
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AA7")]
		[Address(RVA = "0x7C4000", Offset = "0x7C3400", VA = "0x107C4000")]
		internal static Type GetType(string value)
		{
			return null;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AA8")]
		[Address(RVA = "0x7C3E00", Offset = "0x7C3200", VA = "0x107C3E00")]
		internal static string GetQualifiedName(Type type)
		{
			return null;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000AA9")]
		[Address(RVA = "0x7C47B0", Offset = "0x7C3BB0", VA = "0x107C47B0")]
		static DataStorage()
		{
		}

		// Token: 0x04000436 RID: 1078
		[Token(Token = "0x4000436")]
		private static readonly Type[] s_storageClassType;

		// Token: 0x04000437 RID: 1079
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000437")]
		internal readonly DataColumn _column;

		// Token: 0x04000438 RID: 1080
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000438")]
		internal readonly DataTable _table;

		// Token: 0x04000439 RID: 1081
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000439")]
		internal readonly Type _dataType;

		// Token: 0x0400043A RID: 1082
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400043A")]
		internal readonly StorageType _storageTypeCode;

		// Token: 0x0400043B RID: 1083
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400043B")]
		private BitArray _dbNullBits;

		// Token: 0x0400043C RID: 1084
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400043C")]
		private readonly object _defaultValue;

		// Token: 0x0400043D RID: 1085
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400043D")]
		internal readonly object _nullValue;

		// Token: 0x0400043E RID: 1086
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400043E")]
		internal readonly bool _isCloneable;

		// Token: 0x0400043F RID: 1087
		[FieldOffset(Offset = "0x25")]
		[Token(Token = "0x400043F")]
		internal readonly bool _isCustomDefinedType;

		// Token: 0x04000440 RID: 1088
		[FieldOffset(Offset = "0x26")]
		[Token(Token = "0x4000440")]
		internal readonly bool _isStringType;

		// Token: 0x04000441 RID: 1089
		[FieldOffset(Offset = "0x27")]
		[Token(Token = "0x4000441")]
		internal readonly bool _isValueType;

		// Token: 0x04000442 RID: 1090
		[Token(Token = "0x4000442")]
		private static readonly Func<Type, Tuple<bool, bool, bool, bool>> s_inspectTypeForInterfaces;

		// Token: 0x04000443 RID: 1091
		[Token(Token = "0x4000443")]
		private static readonly ConcurrentDictionary<Type, Tuple<bool, bool, bool, bool>> s_typeImplementsInterface;
	}
}
