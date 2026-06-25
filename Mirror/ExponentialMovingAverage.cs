using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200007A RID: 122
	[Token(Token = "0x200005B")]
	public struct ExponentialMovingAverage
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00003630 File Offset: 0x00001830
		[Token(Token = "0x17000061")]
		[Obsolete]
		public double Var
		{
			[Token(Token = "0x6000368")]
			[Address(RVA = "0x62DBC0", Offset = "0x62CFC0", VA = "0x1062DBC0")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x62DB80", Offset = "0x62CF80", VA = "0x1062DB80")]
		public ExponentialMovingAverage(int n)
		{
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036A")]
		[Address(RVA = "0x62DAA0", Offset = "0x62CEA0", VA = "0x1062DAA0")]
		public void Add(double newValue)
		{
		}

		// Token: 0x0400014F RID: 335
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010B")]
		private readonly float alpha;

		// Token: 0x04000150 RID: 336
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400010C")]
		private bool initialized;

		// Token: 0x04000151 RID: 337
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400010D")]
		public double Value;

		// Token: 0x04000152 RID: 338
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400010E")]
		public double Variance;

		// Token: 0x04000153 RID: 339
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400010F")]
		public double StandardDeviation;
	}
}
