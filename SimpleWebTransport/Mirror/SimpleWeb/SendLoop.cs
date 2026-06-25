using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x2000018")]
	internal static class SendLoop
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000077")]
		[Address(RVA = "0xFEDE50", Offset = "0xFED250", VA = "0x10FEDE50")]
		public static void Loop(SendLoop.Config config)
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x6000078")]
		[Address(RVA = "0xFEE500", Offset = "0xFED900", VA = "0x10FEE500")]
		private static int SendMessage(byte[] buffer, int startOffset, ArrayBuffer msg, bool setMask, MaskHelper maskHelper)
		{
			return 0;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000079")]
		[Address(RVA = "0xFEE620", Offset = "0xFEDA20", VA = "0x10FEE620")]
		public static int WriteHeader(byte[] buffer, int startOffset, int msgLength, bool setMask)
		{
			return 0;
		}

		// Token: 0x0200001E RID: 30
		[Token(Token = "0x2000029")]
		public struct Config
		{
			// Token: 0x06000081 RID: 129 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D2")]
			[Address(RVA = "0xFEA950", Offset = "0xFE9D50", VA = "0x10FEA950")]
			public Config(Connection conn, int bufferSize, bool setMask)
			{
			}

			// Token: 0x06000082 RID: 130 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D3")]
			[Address(RVA = "0xFEA900", Offset = "0xFE9D00", VA = "0x10FEA900")]
			public void Deconstruct(out Connection conn, out int bufferSize, out bool setMask)
			{
			}

			// Token: 0x0400005A RID: 90
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000094")]
			public readonly Connection conn;

			// Token: 0x0400005B RID: 91
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000095")]
			public readonly int bufferSize;

			// Token: 0x0400005C RID: 92
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000096")]
			public readonly bool setMask;
		}
	}
}
