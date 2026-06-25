using System;
using System.IO;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000031 RID: 49
	[Token(Token = "0x2000025")]
	public class SHA1Wrapper
	{
		// Token: 0x0600036C RID: 876 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600034D")]
		[Address(RVA = "0x916FE0", Offset = "0x9163E0", VA = "0x10916FE0")]
		public SHA1Wrapper()
		{
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034E")]
		[Address(RVA = "0x916FB0", Offset = "0x9163B0", VA = "0x10916FB0")]
		public byte[] ComputeHash(Stream stream)
		{
			return null;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034F")]
		[Address(RVA = "0x916F80", Offset = "0x916380", VA = "0x10916F80")]
		public byte[] ComputeHash(byte[] bytes)
		{
			return null;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000350")]
		[Address(RVA = "0x916F50", Offset = "0x916350", VA = "0x10916F50")]
		public void Clear()
		{
		}

		// Token: 0x040000DE RID: 222
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000AC")]
		private SHA1Managed sha1;
	}
}
