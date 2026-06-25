using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001B9 RID: 441
	[Token(Token = "0x20001B9")]
	internal class Datatype_integer : Datatype_decimal
	{
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001125 RID: 4389 RVA: 0x000083D0 File Offset: 0x000065D0
		[Token(Token = "0x170004D1")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001125")]
			[Address(RVA = "0x81F690", Offset = "0x81EA90", VA = "0x1081F690", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001126")]
		[Address(RVA = "0x822A10", Offset = "0x821E10", VA = "0x10822A10", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001127")]
		[Address(RVA = "0x822B30", Offset = "0x821F30", VA = "0x10822B30")]
		public Datatype_integer()
		{
		}
	}
}
