using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x200000F")]
	internal static class Constants
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000049")]
		[Address(RVA = "0xFEAE40", Offset = "0xFEA240", VA = "0x10FEAE40")]
		static Constants()
		{
		}

		// Token: 0x0400002E RID: 46
		[Token(Token = "0x400002C")]
		public const int HeaderSize = 4;

		// Token: 0x0400002F RID: 47
		[Token(Token = "0x400002D")]
		public const int HeaderMinSize = 2;

		// Token: 0x04000030 RID: 48
		[Token(Token = "0x400002E")]
		public const int ShortLength = 2;

		// Token: 0x04000031 RID: 49
		[Token(Token = "0x400002F")]
		public const int LongLength = 8;

		// Token: 0x04000032 RID: 50
		[Token(Token = "0x4000030")]
		public const int MaskSize = 4;

		// Token: 0x04000033 RID: 51
		[Token(Token = "0x4000031")]
		public const int BytePayloadLength = 125;

		// Token: 0x04000034 RID: 52
		[Token(Token = "0x4000032")]
		public const int UshortPayloadLength = 126;

		// Token: 0x04000035 RID: 53
		[Token(Token = "0x4000033")]
		public const int UlongPayloadLength = 127;

		// Token: 0x04000036 RID: 54
		[Token(Token = "0x4000034")]
		public const string HandshakeGUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";

		// Token: 0x04000037 RID: 55
		[Token(Token = "0x4000035")]
		public static readonly int HandshakeGUIDLength;

		// Token: 0x04000038 RID: 56
		[Token(Token = "0x4000036")]
		public static readonly byte[] HandshakeGUIDBytes;

		// Token: 0x04000039 RID: 57
		[Token(Token = "0x4000037")]
		public static readonly byte[] endOfHandshake;
	}
}
