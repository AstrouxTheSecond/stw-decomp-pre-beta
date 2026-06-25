using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001A2 RID: 418
	[Token(Token = "0x20001A2")]
	internal class Datatype_time : Datatype_dateTimeBase
	{
		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x00007F68 File Offset: 0x00006168
		[Token(Token = "0x17000496")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010BF")]
			[Address(RVA = "0x823C30", Offset = "0x823030", VA = "0x10823C30", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010C0")]
		[Address(RVA = "0x823BE0", Offset = "0x822FE0", VA = "0x10823BE0")]
		internal Datatype_time()
		{
		}
	}
}
