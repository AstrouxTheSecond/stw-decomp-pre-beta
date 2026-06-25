using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000013")]
	public static class MessageProcessor
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x600005A")]
		[Address(RVA = "0xFEC0D0", Offset = "0xFEB4D0", VA = "0x10FEC0D0")]
		private static byte FirstLengthByte(byte[] buffer)
		{
			return 0;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x600005B")]
		[Address(RVA = "0xFEC420", Offset = "0xFEB820", VA = "0x10FEC420")]
		public static bool NeedToReadShortLength(byte[] buffer)
		{
			return default(bool);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x600005C")]
		[Address(RVA = "0xFEC3F0", Offset = "0xFEB7F0", VA = "0x10FEC3F0")]
		public static bool NeedToReadLongLength(byte[] buffer)
		{
			return default(bool);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x600005D")]
		[Address(RVA = "0xFEC380", Offset = "0xFEB780", VA = "0x10FEC380")]
		public static int GetOpcode(byte[] buffer)
		{
			return 0;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x600005E")]
		[Address(RVA = "0xFEC3B0", Offset = "0xFEB7B0", VA = "0x10FEC3B0")]
		public static int GetPayloadLength(byte[] buffer)
		{
			return 0;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x600005F")]
		[Address(RVA = "0xFEC0A0", Offset = "0xFEB4A0", VA = "0x10FEC0A0")]
		public static bool Finished(byte[] buffer)
		{
			return default(bool);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000060")]
		[Address(RVA = "0xFEC7B0", Offset = "0xFEBBB0", VA = "0x10FEC7B0")]
		public static void ValidateHeader(byte[] buffer, int maxLength, bool expectMask, bool opCodeContinuation = false)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000061")]
		[Address(RVA = "0xFEC780", Offset = "0xFEBB80", VA = "0x10FEC780")]
		public static void ToggleMask(byte[] src, int sourceOffset, int messageLength, byte[] maskBuffer, int maskOffset)
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000062")]
		[Address(RVA = "0xFEC650", Offset = "0xFEBA50", VA = "0x10FEC650")]
		public static void ToggleMask(byte[] src, int sourceOffset, ArrayBuffer dst, int messageLength, byte[] maskBuffer, int maskOffset)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000063")]
		[Address(RVA = "0xFEC6E0", Offset = "0xFEBAE0", VA = "0x10FEC6E0")]
		public static void ToggleMask(byte[] src, int srcOffset, byte[] dst, int dstOffset, int messageLength, byte[] maskBuffer, int maskOffset)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x6000064")]
		[Address(RVA = "0xFEC100", Offset = "0xFEB500", VA = "0x10FEC100")]
		private static int GetMessageLength(byte[] buffer, int offset, byte lenByte)
		{
			return 0;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000065")]
		[Address(RVA = "0xFEC560", Offset = "0xFEB960", VA = "0x10FEC560")]
		private static void ThrowIfMaskNotExpected(bool hasMask, bool expectMask)
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000066")]
		[Address(RVA = "0xFEC450", Offset = "0xFEB850", VA = "0x10FEC450")]
		private static void ThrowIfBadOpCode(int opcode, bool finished, bool opCodeContinuation)
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000067")]
		[Address(RVA = "0xFEC500", Offset = "0xFEB900", VA = "0x10FEC500")]
		private static void ThrowIfLengthZero(int msglen)
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000068")]
		[Address(RVA = "0xFEC5F0", Offset = "0xFEB9F0", VA = "0x10FEC5F0")]
		public static void ThrowIfMsgLengthTooLong(int msglen, int maxLength)
		{
		}
	}
}
