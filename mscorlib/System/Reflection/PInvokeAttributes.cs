using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000219 RID: 537
	[Token(Token = "0x2000219")]
	[Flags]
	[Serializable]
	internal enum PInvokeAttributes
	{
		// Token: 0x04000A49 RID: 2633
		[Token(Token = "0x4000A49")]
		NoMangle = 1,
		// Token: 0x04000A4A RID: 2634
		[Token(Token = "0x4000A4A")]
		CharSetMask = 6,
		// Token: 0x04000A4B RID: 2635
		[Token(Token = "0x4000A4B")]
		CharSetNotSpec = 0,
		// Token: 0x04000A4C RID: 2636
		[Token(Token = "0x4000A4C")]
		CharSetAnsi = 2,
		// Token: 0x04000A4D RID: 2637
		[Token(Token = "0x4000A4D")]
		CharSetUnicode = 4,
		// Token: 0x04000A4E RID: 2638
		[Token(Token = "0x4000A4E")]
		CharSetAuto = 6,
		// Token: 0x04000A4F RID: 2639
		[Token(Token = "0x4000A4F")]
		BestFitUseAssem = 0,
		// Token: 0x04000A50 RID: 2640
		[Token(Token = "0x4000A50")]
		BestFitEnabled = 16,
		// Token: 0x04000A51 RID: 2641
		[Token(Token = "0x4000A51")]
		BestFitDisabled = 32,
		// Token: 0x04000A52 RID: 2642
		[Token(Token = "0x4000A52")]
		BestFitMask = 48,
		// Token: 0x04000A53 RID: 2643
		[Token(Token = "0x4000A53")]
		ThrowOnUnmappableCharUseAssem = 0,
		// Token: 0x04000A54 RID: 2644
		[Token(Token = "0x4000A54")]
		ThrowOnUnmappableCharEnabled = 4096,
		// Token: 0x04000A55 RID: 2645
		[Token(Token = "0x4000A55")]
		ThrowOnUnmappableCharDisabled = 8192,
		// Token: 0x04000A56 RID: 2646
		[Token(Token = "0x4000A56")]
		ThrowOnUnmappableCharMask = 12288,
		// Token: 0x04000A57 RID: 2647
		[Token(Token = "0x4000A57")]
		SupportsLastError = 64,
		// Token: 0x04000A58 RID: 2648
		[Token(Token = "0x4000A58")]
		CallConvMask = 1792,
		// Token: 0x04000A59 RID: 2649
		[Token(Token = "0x4000A59")]
		CallConvWinapi = 256,
		// Token: 0x04000A5A RID: 2650
		[Token(Token = "0x4000A5A")]
		CallConvCdecl = 512,
		// Token: 0x04000A5B RID: 2651
		[Token(Token = "0x4000A5B")]
		CallConvStdcall = 768,
		// Token: 0x04000A5C RID: 2652
		[Token(Token = "0x4000A5C")]
		CallConvThiscall = 1024,
		// Token: 0x04000A5D RID: 2653
		[Token(Token = "0x4000A5D")]
		CallConvFastcall = 1280,
		// Token: 0x04000A5E RID: 2654
		[Token(Token = "0x4000A5E")]
		MaxValue = 65535
	}
}
