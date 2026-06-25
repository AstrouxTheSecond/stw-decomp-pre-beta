using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001A5 RID: 421
	[Token(Token = "0x20001A5")]
	internal class Datatype_year : Datatype_dateTimeBase
	{
		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x00007FB0 File Offset: 0x000061B0
		[Token(Token = "0x17000499")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010C5")]
			[Address(RVA = "0x825E40", Offset = "0x825240", VA = "0x10825E40", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010C6")]
		[Address(RVA = "0x825DF0", Offset = "0x8251F0", VA = "0x10825DF0")]
		internal Datatype_year()
		{
		}
	}
}
