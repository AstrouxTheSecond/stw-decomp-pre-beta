using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001B7 RID: 439
	[Token(Token = "0x20001B7")]
	internal class Datatype_ENTITY : Datatype_NCName
	{
		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x00008340 File Offset: 0x00006540
		[Token(Token = "0x170004C8")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001116")]
			[Address(RVA = "0x81C890", Offset = "0x81BC90", VA = "0x1081C890", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x00008358 File Offset: 0x00006558
		[Token(Token = "0x170004C9")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x6001117")]
			[Address(RVA = "0x384DC0", Offset = "0x3841C0", VA = "0x10384DC0", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001118")]
		[Address(RVA = "0x81C880", Offset = "0x81BC80", VA = "0x1081C880")]
		public Datatype_ENTITY()
		{
		}
	}
}
