using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001A7 RID: 423
	[Token(Token = "0x20001A7")]
	internal class Datatype_day : Datatype_dateTimeBase
	{
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x00007FE0 File Offset: 0x000061E0
		[Token(Token = "0x1700049B")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010C9")]
			[Address(RVA = "0x820970", Offset = "0x81FD70", VA = "0x10820970", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010CA")]
		[Address(RVA = "0x820920", Offset = "0x81FD20", VA = "0x10820920")]
		internal Datatype_day()
		{
		}
	}
}
