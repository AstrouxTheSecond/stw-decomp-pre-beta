using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001A4 RID: 420
	[Token(Token = "0x20001A4")]
	internal class Datatype_yearMonth : Datatype_dateTimeBase
	{
		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x00007F98 File Offset: 0x00006198
		[Token(Token = "0x17000498")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010C3")]
			[Address(RVA = "0x825DE0", Offset = "0x8251E0", VA = "0x10825DE0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010C4")]
		[Address(RVA = "0x825D90", Offset = "0x825190", VA = "0x10825D90")]
		internal Datatype_yearMonth()
		{
		}
	}
}
