using System;
using Cpp2IlInjected;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	public class Type2Message : MessageBase
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0xC0ACE0", Offset = "0xC0A0E0", VA = "0x10C0ACE0")]
		public Type2Message(byte[] message)
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0xC0AB40", Offset = "0xC09F40", VA = "0x10C0AB40", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000030")]
		public byte[] Nonce
		{
			[Token(Token = "0x60000B4")]
			[Address(RVA = "0xC0AD60", Offset = "0xC0A160", VA = "0x10C0AD60")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000031")]
		public string TargetName
		{
			[Token(Token = "0x60000B5")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000032")]
		public byte[] TargetInfo
		{
			[Token(Token = "0x60000B6")]
			[Address(RVA = "0xC0ADD0", Offset = "0xC0A1D0", VA = "0x10C0ADD0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0xC0AA10", Offset = "0xC09E10", VA = "0x10C0AA10", Slot = "4")]
		protected override void Decode(byte[] message)
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0xC0AC00", Offset = "0xC0A000", VA = "0x10C0AC00", Slot = "5")]
		public override byte[] GetBytes()
		{
			return null;
		}

		// Token: 0x04000066 RID: 102
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000066")]
		private byte[] _nonce;

		// Token: 0x04000067 RID: 103
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000067")]
		private string _targetName;

		// Token: 0x04000068 RID: 104
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000068")]
		private byte[] _targetInfo;
	}
}
