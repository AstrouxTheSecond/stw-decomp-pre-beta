using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000012")]
	public struct Message
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000054")]
		[Address(RVA = "0xFECAA0", Offset = "0xFEBEA0", VA = "0x10FECAA0")]
		public Message(EventType type)
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000055")]
		[Address(RVA = "0xFECAC0", Offset = "0xFEBEC0", VA = "0x10FECAC0")]
		public Message(ArrayBuffer data)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000056")]
		[Address(RVA = "0xFECA20", Offset = "0xFEBE20", VA = "0x10FECA20")]
		public Message(Exception exception)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000057")]
		[Address(RVA = "0xFECA40", Offset = "0xFEBE40", VA = "0x10FECA40")]
		public Message(int connId, EventType type)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000058")]
		[Address(RVA = "0xFECA70", Offset = "0xFEBE70", VA = "0x10FECA70")]
		public Message(int connId, ArrayBuffer data)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000059")]
		[Address(RVA = "0xFEC9F0", Offset = "0xFEBDF0", VA = "0x10FEC9F0")]
		public Message(int connId, Exception exception)
		{
		}

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000041")]
		public readonly int connId;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000042")]
		public readonly EventType type;

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000043")]
		public readonly ArrayBuffer data;

		// Token: 0x0400004C RID: 76
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000044")]
		public readonly Exception exception;
	}
}
