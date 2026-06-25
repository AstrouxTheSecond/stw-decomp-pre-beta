using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Common
{
	// Token: 0x0200004B RID: 75
	[Token(Token = "0x200002F")]
	[Serializable]
	internal struct ACTkByte4
	{
		// Token: 0x0600044D RID: 1101 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x90E960", Offset = "0x90DD60", VA = "0x1090E960")]
		public void Shuffle()
		{
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x90E980", Offset = "0x90DD80", VA = "0x1090E980")]
		public void UnShuffle()
		{
		}

		// Token: 0x04000190 RID: 400
		[FieldOffset(Offset = "0x352C3516")]
		[Token(Token = "0x400011F")]
		public byte b1;

		// Token: 0x04000191 RID: 401
		[FieldOffset(Offset = "0x356A3531")]
		[Token(Token = "0x4000120")]
		public byte b2;

		// Token: 0x04000192 RID: 402
		[FieldOffset(Offset = "0x359E358D")]
		[Token(Token = "0x4000121")]
		public byte b3;

		// Token: 0x04000193 RID: 403
		[FieldOffset(Offset = "0x35B935A4")]
		[Token(Token = "0x4000122")]
		public byte b4;
	}
}
