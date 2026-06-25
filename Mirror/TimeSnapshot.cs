using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000064 RID: 100
	[Token(Token = "0x2000050")]
	public struct TimeSnapshot : Snapshot
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00003150 File Offset: 0x00001350
		// (set) Token: 0x0600030D RID: 781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000051")]
		public double remoteTime
		{
			[Token(Token = "0x60002DC")]
			[Address(RVA = "0x3D8D00", Offset = "0x3D8100", VA = "0x103D8D00", Slot = "4")]
			[CompilerGenerated]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x60002DD")]
			[Address(RVA = "0x619B50", Offset = "0x618F50", VA = "0x10619B50", Slot = "5")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00003168 File Offset: 0x00001368
		// (set) Token: 0x0600030F RID: 783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000052")]
		public double localTime
		{
			[Token(Token = "0x60002DE")]
			[Address(RVA = "0x62A680", Offset = "0x629A80", VA = "0x1062A680", Slot = "6")]
			[CompilerGenerated]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x60002DF")]
			[Address(RVA = "0x62A690", Offset = "0x629A90", VA = "0x1062A690", Slot = "7")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E0")]
		[Address(RVA = "0x62A660", Offset = "0x629A60", VA = "0x1062A660")]
		public TimeSnapshot(double remoteTime, double localTime)
		{
		}

		// Token: 0x0400011D RID: 285
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F6")]
		[CompilerGenerated]
		private double <remoteTime>k__BackingField;

		// Token: 0x0400011E RID: 286
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000F7")]
		[CompilerGenerated]
		private double <localTime>k__BackingField;
	}
}
