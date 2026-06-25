using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000DB RID: 219
	[Token(Token = "0x20000DB")]
	internal sealed class UInt32Storage : DataStorage
	{
		// Token: 0x06000C7A RID: 3194 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C7A")]
		[Address(RVA = "0xB278F0", Offset = "0xB26CF0", VA = "0x10B278F0")]
		public UInt32Storage(DataColumn column)
		{
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C7B")]
		[Address(RVA = "0xB26A10", Offset = "0xB25E10", VA = "0x10B26A10", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0000737C File Offset: 0x0000557C
		[Token(Token = "0x6000C7C")]
		[Address(RVA = "0xB27280", Offset = "0xB26680", VA = "0x10B27280", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00007394 File Offset: 0x00005594
		[Token(Token = "0x6000C7D")]
		[Address(RVA = "0xB271A0", Offset = "0xB265A0", VA = "0x10B271A0", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C7E")]
		[Address(RVA = "0xB273A0", Offset = "0xB267A0", VA = "0x10B273A0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C7F")]
		[Address(RVA = "0xB27590", Offset = "0xB26990", VA = "0x10B27590", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C80")]
		[Address(RVA = "0xB27630", Offset = "0xB26A30", VA = "0x10B27630", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C81")]
		[Address(RVA = "0xB277E0", Offset = "0xB26BE0", VA = "0x10B277E0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C82")]
		[Address(RVA = "0xB276D0", Offset = "0xB26AD0", VA = "0x10B276D0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C83")]
		[Address(RVA = "0xB27450", Offset = "0xB26850", VA = "0x10B27450", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C84")]
		[Address(RVA = "0xB27320", Offset = "0xB26720", VA = "0x10B27320", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C85")]
		[Address(RVA = "0xB275F0", Offset = "0xB269F0", VA = "0x10B275F0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C86")]
		[Address(RVA = "0xB274C0", Offset = "0xB268C0", VA = "0x10B274C0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C87")]
		[Address(RVA = "0xB27770", Offset = "0xB26B70", VA = "0x10B27770", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000475 RID: 1141
		[Token(Token = "0x4000475")]
		private static readonly uint s_defaultValue;

		// Token: 0x04000476 RID: 1142
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000476")]
		private uint[] _values;
	}
}
