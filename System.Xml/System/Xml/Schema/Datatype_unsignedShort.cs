using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001C3 RID: 451
	[Token(Token = "0x20001C3")]
	internal class Datatype_unsignedShort : Datatype_unsignedInt
	{
		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F3")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001167")]
			[Address(RVA = "0x8255F0", Offset = "0x8249F0", VA = "0x108255F0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x00008598 File Offset: 0x00006798
		[Token(Token = "0x170004F4")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001168")]
			[Address(RVA = "0x825690", Offset = "0x824A90", VA = "0x10825690", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x000085B0 File Offset: 0x000067B0
		[Token(Token = "0x6001169")]
		[Address(RVA = "0x8252C0", Offset = "0x8246C0", VA = "0x108252C0", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F5")]
		public override Type ValueType
		{
			[Token(Token = "0x600116A")]
			[Address(RVA = "0x8256A0", Offset = "0x824AA0", VA = "0x108256A0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F6")]
		internal override Type ListValueType
		{
			[Token(Token = "0x600116B")]
			[Address(RVA = "0x825640", Offset = "0x824A40", VA = "0x10825640", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600116C")]
		[Address(RVA = "0x825330", Offset = "0x824730", VA = "0x10825330", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600116D")]
		[Address(RVA = "0x825560", Offset = "0x824960", VA = "0x10825560")]
		public Datatype_unsignedShort()
		{
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600116E")]
		[Address(RVA = "0x825460", Offset = "0x824860", VA = "0x10825460")]
		static Datatype_unsignedShort()
		{
		}

		// Token: 0x040008EC RID: 2284
		[Token(Token = "0x40008EC")]
		private static readonly Type atomicValueType;

		// Token: 0x040008ED RID: 2285
		[Token(Token = "0x40008ED")]
		private static readonly Type listValueType;

		// Token: 0x040008EE RID: 2286
		[Token(Token = "0x40008EE")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
