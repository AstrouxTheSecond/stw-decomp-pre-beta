using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200007E RID: 126
	[Token(Token = "0x200005F")]
	public struct TimeSample
	{
		// Token: 0x060003BF RID: 959 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x62A5C0", Offset = "0x6299C0", VA = "0x1062A5C0")]
		public TimeSample(int n)
		{
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x62A500", Offset = "0x629900", VA = "0x1062A500")]
		public void Begin()
		{
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600037A")]
		[Address(RVA = "0x62A540", Offset = "0x629940", VA = "0x1062A540")]
		public void End()
		{
		}

		// Token: 0x04000156 RID: 342
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000112")]
		private readonly Stopwatch watch;

		// Token: 0x04000157 RID: 343
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000113")]
		private double beginTime;

		// Token: 0x04000158 RID: 344
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000114")]
		private ExponentialMovingAverage ema;

		// Token: 0x04000159 RID: 345
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000115")]
		public double average;
	}
}
