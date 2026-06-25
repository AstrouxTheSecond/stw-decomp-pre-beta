using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200019B RID: 411
	[Token(Token = "0x200019B")]
	internal class Datatype_dayTimeDuration : Datatype_duration
	{
		// Token: 0x060010AC RID: 4268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010AC")]
		[Address(RVA = "0x820730", Offset = "0x81FB30", VA = "0x10820730", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x00007EF0 File Offset: 0x000060F0
		[Token(Token = "0x1700048F")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010AD")]
			[Address(RVA = "0x820910", Offset = "0x81FD10", VA = "0x10820910", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010AE")]
		[Address(RVA = "0x8208C0", Offset = "0x81FCC0", VA = "0x108208C0")]
		public Datatype_dayTimeDuration()
		{
		}
	}
}
