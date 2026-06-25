using System;
using Cpp2IlInjected;

namespace Mono.Net.Security
{
	// Token: 0x0200004F RID: 79
	[Token(Token = "0x200004F")]
	internal class BufferOffsetSize
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x1700001A")]
		public int EndOffset
		{
			[Token(Token = "0x6000125")]
			[Address(RVA = "0x5D2430", Offset = "0x5D1830", VA = "0x105D2430")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x1700001B")]
		public int Remaining
		{
			[Token(Token = "0x6000126")]
			[Address(RVA = "0x5D2440", Offset = "0x5D1840", VA = "0x105D2440")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x5D2370", Offset = "0x5D1770", VA = "0x105D2370")]
		public BufferOffsetSize(byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x5D2300", Offset = "0x5D1700", VA = "0x105D2300", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400009E")]
		public byte[] Buffer;

		// Token: 0x0400009F RID: 159
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400009F")]
		public int Offset;

		// Token: 0x040000A0 RID: 160
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A0")]
		public int Size;

		// Token: 0x040000A1 RID: 161
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000A1")]
		public int TotalBytes;

		// Token: 0x040000A2 RID: 162
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000A2")]
		public bool Complete;
	}
}
