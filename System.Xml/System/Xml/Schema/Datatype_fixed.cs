using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001CB RID: 459
	[Token(Token = "0x20001CB")]
	internal class Datatype_fixed : Datatype_decimal
	{
		// Token: 0x0600118F RID: 4495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600118F")]
		[Address(RVA = "0x8217F0", Offset = "0x820BF0", VA = "0x108217F0", Slot = "6")]
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			return null;
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001190")]
		[Address(RVA = "0x821A30", Offset = "0x820E30", VA = "0x10821A30", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001191")]
		[Address(RVA = "0x821B40", Offset = "0x820F40", VA = "0x10821B40")]
		public Datatype_fixed()
		{
		}
	}
}
