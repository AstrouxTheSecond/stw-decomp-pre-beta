using System;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001B7 RID: 439
	[Token(Token = "0x20001B7")]
	internal sealed class InternalDecoderBestFitFallbackBuffer : DecoderFallbackBuffer
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000180")]
		private static object InternalSyncObject
		{
			[Token(Token = "0x6000FFE")]
			[Address(RVA = "0xB89DE0", Offset = "0xB891E0", VA = "0x10B89DE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FFF")]
		[Address(RVA = "0xB89C70", Offset = "0xB89070", VA = "0x10B89C70")]
		public InternalDecoderBestFitFallbackBuffer(InternalDecoderBestFitFallback fallback)
		{
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0000CD50 File Offset: 0x0000AF50
		[Token(Token = "0x6001000")]
		[Address(RVA = "0xB89A60", Offset = "0xB88E60", VA = "0x10B89A60", Slot = "4")]
		public override bool Fallback(byte[] bytesUnknown, int index)
		{
			return default(bool);
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0000CD68 File Offset: 0x0000AF68
		[Token(Token = "0x6001001")]
		[Address(RVA = "0xB89AB0", Offset = "0xB88EB0", VA = "0x10B89AB0", Slot = "5")]
		public override char GetNextChar()
		{
			return '\0';
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x0000CD80 File Offset: 0x0000AF80
		[Token(Token = "0x17000181")]
		public override int Remaining
		{
			[Token(Token = "0x6001002")]
			[Address(RVA = "0xB86C20", Offset = "0xB86020", VA = "0x10B86C20", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001003")]
		[Address(RVA = "0xB86BE0", Offset = "0xB85FE0", VA = "0x10B86BE0", Slot = "7")]
		public override void Reset()
		{
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0000CD98 File Offset: 0x0000AF98
		[Token(Token = "0x6001004")]
		[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "9")]
		internal unsafe override int InternalFallback(byte[] bytes, byte* pBytes)
		{
			return 0;
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0000CDB0 File Offset: 0x0000AFB0
		[Token(Token = "0x6001005")]
		[Address(RVA = "0xB89AE0", Offset = "0xB88EE0", VA = "0x10B89AE0")]
		private char TryBestFit(byte[] bytesCheck)
		{
			return '\0';
		}

		// Token: 0x040008B5 RID: 2229
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008B5")]
		internal char cBestFit;

		// Token: 0x040008B6 RID: 2230
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008B6")]
		internal int iCount;

		// Token: 0x040008B7 RID: 2231
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008B7")]
		internal int iSize;

		// Token: 0x040008B8 RID: 2232
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008B8")]
		private InternalDecoderBestFitFallback oFallback;

		// Token: 0x040008B9 RID: 2233
		[Token(Token = "0x40008B9")]
		private static object s_InternalSyncObject;
	}
}
