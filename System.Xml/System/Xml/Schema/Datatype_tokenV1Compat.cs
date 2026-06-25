using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001B0 RID: 432
	[Token(Token = "0x20001B0")]
	internal class Datatype_tokenV1Compat : Datatype_normalizedStringV1Compat
	{
		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x00008250 File Offset: 0x00006450
		[Token(Token = "0x170004BE")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001104")]
			[Address(RVA = "0x823C40", Offset = "0x823040", VA = "0x10823C40", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001105")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_tokenV1Compat()
		{
		}
	}
}
