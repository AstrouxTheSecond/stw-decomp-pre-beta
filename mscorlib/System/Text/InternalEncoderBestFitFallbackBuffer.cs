using System;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001C2 RID: 450
	[Token(Token = "0x20001C2")]
	internal sealed class InternalEncoderBestFitFallbackBuffer : EncoderFallbackBuffer
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000192")]
		private static object InternalSyncObject
		{
			[Token(Token = "0x6001051")]
			[Address(RVA = "0xB8A520", Offset = "0xB89920", VA = "0x10B8A520")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001052")]
		[Address(RVA = "0xB8A3B0", Offset = "0xB897B0", VA = "0x10B8A3B0")]
		public InternalEncoderBestFitFallbackBuffer(InternalEncoderBestFitFallback fallback)
		{
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0000D080 File Offset: 0x0000B280
		[Token(Token = "0x6001053")]
		[Address(RVA = "0xB89F60", Offset = "0xB89360", VA = "0x10B89F60", Slot = "4")]
		public override bool Fallback(char charUnknown, int index)
		{
			return default(bool);
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0000D098 File Offset: 0x0000B298
		[Token(Token = "0x6001054")]
		[Address(RVA = "0xB8A060", Offset = "0xB89460", VA = "0x10B8A060", Slot = "5")]
		public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index)
		{
			return default(bool);
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x0000D0B0 File Offset: 0x0000B2B0
		[Token(Token = "0x6001055")]
		[Address(RVA = "0xB8A260", Offset = "0xB89660", VA = "0x10B8A260", Slot = "6")]
		public override char GetNextChar()
		{
			return '\0';
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x0000D0C8 File Offset: 0x0000B2C8
		[Token(Token = "0x6001056")]
		[Address(RVA = "0xB8A290", Offset = "0xB89690", VA = "0x10B8A290", Slot = "7")]
		public override bool MovePrevious()
		{
			return default(bool);
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
		[Token(Token = "0x17000193")]
		public override int Remaining
		{
			[Token(Token = "0x6001057")]
			[Address(RVA = "0xB8A590", Offset = "0xB89990", VA = "0x10B8A590", Slot = "8")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001058")]
		[Address(RVA = "0xB8A2C0", Offset = "0xB896C0", VA = "0x10B8A2C0", Slot = "9")]
		public override void Reset()
		{
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0000D0F8 File Offset: 0x0000B2F8
		[Token(Token = "0x6001059")]
		[Address(RVA = "0xB8A2E0", Offset = "0xB896E0", VA = "0x10B8A2E0")]
		private char TryBestFit(char cUnknown)
		{
			return '\0';
		}

		// Token: 0x040008CE RID: 2254
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008CE")]
		private char cBestFit;

		// Token: 0x040008CF RID: 2255
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008CF")]
		private InternalEncoderBestFitFallback oFallback;

		// Token: 0x040008D0 RID: 2256
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40008D0")]
		private int iCount;

		// Token: 0x040008D1 RID: 2257
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40008D1")]
		private int iSize;

		// Token: 0x040008D2 RID: 2258
		[Token(Token = "0x40008D2")]
		private static object s_InternalSyncObject;
	}
}
