using System;
using Cpp2IlInjected;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	public class Type1Message : MessageBase
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0xC0A8D0", Offset = "0xC09CD0", VA = "0x10C0A8D0")]
		public Type1Message()
		{
		}

		// Token: 0x1700002E RID: 46
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700002E")]
		public string Domain
		{
			[Token(Token = "0x60000AE")]
			[Address(RVA = "0xC0A950", Offset = "0xC09D50", VA = "0x10C0A950")]
			set
			{
			}
		}

		// Token: 0x1700002F RID: 47
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700002F")]
		public string Host
		{
			[Token(Token = "0x60000AF")]
			[Address(RVA = "0xC0A9B0", Offset = "0xC09DB0", VA = "0x10C0A9B0")]
			set
			{
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0xC0A500", Offset = "0xC09900", VA = "0x10C0A500", Slot = "4")]
		protected override void Decode(byte[] message)
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0xC0A5D0", Offset = "0xC099D0", VA = "0x10C0A5D0", Slot = "5")]
		public override byte[] GetBytes()
		{
			return null;
		}

		// Token: 0x04000064 RID: 100
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000064")]
		private string _host;

		// Token: 0x04000065 RID: 101
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000065")]
		private string _domain;
	}
}
