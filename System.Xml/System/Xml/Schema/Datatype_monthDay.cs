using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001A6 RID: 422
	[Token(Token = "0x20001A6")]
	internal class Datatype_monthDay : Datatype_dateTimeBase
	{
		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x00007FC8 File Offset: 0x000061C8
		[Token(Token = "0x1700049A")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010C7")]
			[Address(RVA = "0x822F80", Offset = "0x822380", VA = "0x10822F80", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010C8")]
		[Address(RVA = "0x822F30", Offset = "0x822330", VA = "0x10822F30")]
		internal Datatype_monthDay()
		{
		}
	}
}
