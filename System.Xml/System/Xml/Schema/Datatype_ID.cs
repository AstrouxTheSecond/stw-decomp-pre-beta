using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001B5 RID: 437
	[Token(Token = "0x20001B5")]
	internal class Datatype_ID : Datatype_NCName
	{
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x000082E0 File Offset: 0x000064E0
		[Token(Token = "0x170004C4")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001110")]
			[Address(RVA = "0x81C8B0", Offset = "0x81BCB0", VA = "0x1081C8B0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x000082F8 File Offset: 0x000064F8
		[Token(Token = "0x170004C5")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x6001111")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001112")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_ID()
		{
		}
	}
}
