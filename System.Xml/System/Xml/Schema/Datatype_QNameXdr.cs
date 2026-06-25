using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001C8 RID: 456
	[Token(Token = "0x20001C8")]
	internal class Datatype_QNameXdr : Datatype_anySimpleType
	{
		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x00008610 File Offset: 0x00006810
		[Token(Token = "0x170004FD")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x600117F")]
			[Address(RVA = "0x3FB360", Offset = "0x3FA760", VA = "0x103FB360", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001180")]
		[Address(RVA = "0x81DF40", Offset = "0x81D340", VA = "0x1081DF40", Slot = "6")]
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			return null;
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004FE")]
		public override Type ValueType
		{
			[Token(Token = "0x6001181")]
			[Address(RVA = "0x81E2C0", Offset = "0x81D6C0", VA = "0x1081E2C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004FF")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001182")]
			[Address(RVA = "0x81E270", Offset = "0x81D670", VA = "0x1081E270", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001183")]
		[Address(RVA = "0x81E1E0", Offset = "0x81D5E0", VA = "0x1081E1E0")]
		public Datatype_QNameXdr()
		{
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001184")]
		[Address(RVA = "0x81E160", Offset = "0x81D560", VA = "0x1081E160")]
		static Datatype_QNameXdr()
		{
		}

		// Token: 0x040008F3 RID: 2291
		[Token(Token = "0x40008F3")]
		private static readonly Type atomicValueType;

		// Token: 0x040008F4 RID: 2292
		[Token(Token = "0x40008F4")]
		private static readonly Type listValueType;
	}
}
