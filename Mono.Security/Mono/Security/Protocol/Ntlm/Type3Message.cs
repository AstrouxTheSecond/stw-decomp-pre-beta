using System;
using Cpp2IlInjected;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x0200001A RID: 26
	[Token(Token = "0x200001A")]
	public class Type3Message : MessageBase
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0xC0BBF0", Offset = "0xC0AFF0", VA = "0x10C0BBF0")]
		public Type3Message(Type2Message type2)
		{
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0xC0B120", Offset = "0xC0A520", VA = "0x10C0B120", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x17000033 RID: 51
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000033")]
		public string Domain
		{
			[Token(Token = "0x60000BB")]
			[Address(RVA = "0xC0BDE0", Offset = "0xC0B1E0", VA = "0x10C0BDE0")]
			set
			{
			}
		}

		// Token: 0x17000034 RID: 52
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000034")]
		public string Password
		{
			[Token(Token = "0x60000BC")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x17000035 RID: 53
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000035")]
		public string Username
		{
			[Token(Token = "0x60000BD")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0xC0AE90", Offset = "0xC0A290", VA = "0x10C0AE90", Slot = "4")]
		protected override void Decode(byte[] message)
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0xC0AE40", Offset = "0xC0A240", VA = "0x10C0AE40")]
		private string DecodeString(byte[] buffer, int offset, int len)
		{
			return null;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0xC0B0A0", Offset = "0xC0A4A0", VA = "0x10C0B0A0")]
		private byte[] EncodeString(string text)
		{
			return null;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0xC0B200", Offset = "0xC0A600", VA = "0x10C0B200", Slot = "5")]
		public override byte[] GetBytes()
		{
			return null;
		}

		// Token: 0x04000069 RID: 105
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000069")]
		private NtlmAuthLevel _level;

		// Token: 0x0400006A RID: 106
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400006A")]
		private byte[] _challenge;

		// Token: 0x0400006B RID: 107
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400006B")]
		private string _host;

		// Token: 0x0400006C RID: 108
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400006C")]
		private string _domain;

		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400006D")]
		private string _username;

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400006E")]
		private string _password;

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400006F")]
		private Type2Message _type2;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000070")]
		private byte[] _lm;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000071")]
		private byte[] _nt;
	}
}
