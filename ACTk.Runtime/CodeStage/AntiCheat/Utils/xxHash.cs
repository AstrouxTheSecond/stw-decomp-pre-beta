using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	public class xxHash
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000021EC File Offset: 0x000003EC
		[Token(Token = "0x6000025")]
		[Address(RVA = "0xFD7D30", Offset = "0xFD7130", VA = "0x10FD7D30")]
		public static uint CalculateHash(byte[] buf, int len, uint seed)
		{
			return 0U;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public xxHash()
		{
		}

		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		private const uint PRIME32_1 = 2654435761U;

		// Token: 0x04000006 RID: 6
		[Token(Token = "0x4000006")]
		private const uint PRIME32_2 = 2246822519U;

		// Token: 0x04000007 RID: 7
		[Token(Token = "0x4000007")]
		private const uint PRIME32_3 = 3266489917U;

		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		private const uint PRIME32_4 = 668265263U;

		// Token: 0x04000009 RID: 9
		[Token(Token = "0x4000009")]
		private const uint PRIME32_5 = 374761393U;
	}
}
