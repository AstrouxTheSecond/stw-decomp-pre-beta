using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001B4 RID: 436
	[Token(Token = "0x20001B4")]
	internal class Datatype_NCName : Datatype_Name
	{
		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x000082C8 File Offset: 0x000064C8
		[Token(Token = "0x170004C3")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x600110D")]
			[Address(RVA = "0x81D950", Offset = "0x81CD50", VA = "0x1081D950", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600110E")]
		[Address(RVA = "0x81D850", Offset = "0x81CC50", VA = "0x1081D850", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600110F")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_NCName()
		{
		}
	}
}
