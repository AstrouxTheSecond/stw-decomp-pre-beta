using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001A3 RID: 419
	[Token(Token = "0x20001A3")]
	internal class Datatype_date : Datatype_dateTimeBase
	{
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x00007F80 File Offset: 0x00006180
		[Token(Token = "0x17000497")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010C1")]
			[Address(RVA = "0x820720", Offset = "0x81FB20", VA = "0x10820720", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010C2")]
		[Address(RVA = "0x8206D0", Offset = "0x81FAD0", VA = "0x108206D0")]
		internal Datatype_date()
		{
		}
	}
}
