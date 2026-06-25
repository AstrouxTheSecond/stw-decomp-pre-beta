using System;
using Cpp2IlInjected;

namespace Mono.Net.Security
{
	// Token: 0x02000050 RID: 80
	[Token(Token = "0x2000050")]
	internal class BufferOffsetSize2 : BufferOffsetSize
	{
		// Token: 0x06000129 RID: 297 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x5D2220", Offset = "0x5D1620", VA = "0x105D2220")]
		public BufferOffsetSize2(int size)
		{
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x5D21A0", Offset = "0x5D15A0", VA = "0x105D21A0")]
		public void Reset()
		{
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x5D2100", Offset = "0x5D1500", VA = "0x105D2100")]
		public void MakeRoom(int size)
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x5D2040", Offset = "0x5D1440", VA = "0x105D2040")]
		public void AppendData(byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x040000A3 RID: 163
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000A3")]
		public readonly int InitialSize;
	}
}
