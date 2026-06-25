using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200019A RID: 410
	[Token(Token = "0x200019A")]
	internal class Datatype_yearMonthDuration : Datatype_duration
	{
		// Token: 0x060010A9 RID: 4265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A9")]
		[Address(RVA = "0x825BA0", Offset = "0x824FA0", VA = "0x10825BA0", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x00007ED8 File Offset: 0x000060D8
		[Token(Token = "0x1700048E")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010AA")]
			[Address(RVA = "0x825D80", Offset = "0x825180", VA = "0x10825D80", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010AB")]
		[Address(RVA = "0x825D30", Offset = "0x825130", VA = "0x10825D30")]
		public Datatype_yearMonthDuration()
		{
		}
	}
}
