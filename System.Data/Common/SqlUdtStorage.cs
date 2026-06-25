using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D7 RID: 215
	[Token(Token = "0x20000D7")]
	internal sealed class SqlUdtStorage : DataStorage
	{
		// Token: 0x06000C39 RID: 3129 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C39")]
		[Address(RVA = "0xB23950", Offset = "0xB22D50", VA = "0x10B23950")]
		public SqlUdtStorage(DataColumn column, Type type)
		{
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C3A")]
		[Address(RVA = "0xB23830", Offset = "0xB22C30", VA = "0x10B23830")]
		private SqlUdtStorage(DataColumn column, Type type, object nullValue)
		{
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C3B")]
		[Address(RVA = "0xB23230", Offset = "0xB22630", VA = "0x10B23230")]
		internal static object GetStaticNullForUdtType(Type type)
		{
			return null;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0000725C File Offset: 0x0000545C
		[Token(Token = "0x6000C3C")]
		[Address(RVA = "0xB23480", Offset = "0xB22880", VA = "0x10B23480", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C3D")]
		[Address(RVA = "0xB22770", Offset = "0xB21B70", VA = "0x10B22770", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00007274 File Offset: 0x00005474
		[Token(Token = "0x6000C3E")]
		[Address(RVA = "0xB22950", Offset = "0xB21D50", VA = "0x10B22950", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0000728C File Offset: 0x0000548C
		[Token(Token = "0x6000C3F")]
		[Address(RVA = "0xB227C0", Offset = "0xB21BC0", VA = "0x10B227C0", Slot = "6")]
		public override int CompareValueTo(int recordNo1, object value)
		{
			return 0;
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C40")]
		[Address(RVA = "0xB23170", Offset = "0xB22570", VA = "0x10B23170", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C41")]
		[Address(RVA = "0xB0FA80", Offset = "0xB0EE80", VA = "0x10B0FA80", Slot = "9")]
		public override object Get(int recordNo)
		{
			return null;
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C42")]
		[Address(RVA = "0xB23620", Offset = "0xB22A20", VA = "0x10B23620", Slot = "12")]
		public override void Set(int recordNo, object value)
		{
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C43")]
		[Address(RVA = "0xB23520", Offset = "0xB22920", VA = "0x10B23520", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C44")]
		[Address(RVA = "0xB22C80", Offset = "0xB22080", VA = "0x10B22C80", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C45")]
		[Address(RVA = "0xB22E70", Offset = "0xB22270", VA = "0x10B22E70", Slot = "15")]
		public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib)
		{
			return null;
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C46")]
		[Address(RVA = "0xB22A70", Offset = "0xB21E70", VA = "0x10B22A70", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C47")]
		[Address(RVA = "0xB229A0", Offset = "0xB21DA0", VA = "0x10B229A0", Slot = "17")]
		public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib)
		{
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C48")]
		[Address(RVA = "0xB231F0", Offset = "0xB225F0", VA = "0x10B231F0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C49")]
		[Address(RVA = "0xB23040", Offset = "0xB22440", VA = "0x10B23040", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C4A")]
		[Address(RVA = "0xB235C0", Offset = "0xB229C0", VA = "0x10B235C0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000C4B")]
		[Address(RVA = "0xB237E0", Offset = "0xB22BE0", VA = "0x10B237E0")]
		static SqlUdtStorage()
		{
		}

		// Token: 0x0400046C RID: 1132
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400046C")]
		private object[] _values;

		// Token: 0x0400046D RID: 1133
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400046D")]
		private readonly bool _implementsIXmlSerializable;

		// Token: 0x0400046E RID: 1134
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x400046E")]
		private readonly bool _implementsIComparable;

		// Token: 0x0400046F RID: 1135
		[Token(Token = "0x400046F")]
		private static readonly Dictionary<Type, object> s_typeToNull;
	}
}
