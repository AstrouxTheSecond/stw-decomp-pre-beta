using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001A8 RID: 424
	[Token(Token = "0x20001A8")]
	internal class Datatype_month : Datatype_dateTimeBase
	{
		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x00007FF8 File Offset: 0x000061F8
		[Token(Token = "0x1700049C")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010CB")]
			[Address(RVA = "0x822FF0", Offset = "0x8223F0", VA = "0x10822FF0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010CC")]
		[Address(RVA = "0x822F90", Offset = "0x822390", VA = "0x10822F90")]
		internal Datatype_month()
		{
		}
	}
}
