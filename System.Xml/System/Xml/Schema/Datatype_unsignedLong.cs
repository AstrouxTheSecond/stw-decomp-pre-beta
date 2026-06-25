using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001C1 RID: 449
	[Token(Token = "0x20001C1")]
	internal class Datatype_unsignedLong : Datatype_nonNegativeInteger
	{
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004EB")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001157")]
			[Address(RVA = "0x8251C0", Offset = "0x8245C0", VA = "0x108251C0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x00008538 File Offset: 0x00006738
		[Token(Token = "0x170004EC")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001158")]
			[Address(RVA = "0x825260", Offset = "0x824660", VA = "0x10825260", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00008550 File Offset: 0x00006750
		[Token(Token = "0x6001159")]
		[Address(RVA = "0x824E30", Offset = "0x824230", VA = "0x10824E30", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004ED")]
		public override Type ValueType
		{
			[Token(Token = "0x600115A")]
			[Address(RVA = "0x825270", Offset = "0x824670", VA = "0x10825270", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004EE")]
		internal override Type ListValueType
		{
			[Token(Token = "0x600115B")]
			[Address(RVA = "0x825210", Offset = "0x824610", VA = "0x10825210", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600115C")]
		[Address(RVA = "0x824EB0", Offset = "0x8242B0", VA = "0x10824EB0", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600115D")]
		[Address(RVA = "0x825130", Offset = "0x824530", VA = "0x10825130")]
		public Datatype_unsignedLong()
		{
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600115E")]
		[Address(RVA = "0x825030", Offset = "0x824430", VA = "0x10825030")]
		static Datatype_unsignedLong()
		{
		}

		// Token: 0x040008E6 RID: 2278
		[Token(Token = "0x40008E6")]
		private static readonly Type atomicValueType;

		// Token: 0x040008E7 RID: 2279
		[Token(Token = "0x40008E7")]
		private static readonly Type listValueType;

		// Token: 0x040008E8 RID: 2280
		[Token(Token = "0x40008E8")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
