using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x200001C")]
	internal struct Stats
	{
		// Token: 0x06000112 RID: 274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000112")]
		[Address(RVA = "0x1033040", Offset = "0x1032440", VA = "0x11033040")]
		public Stats(int connections, double uptime, int configuredTickRate, int actualTickRate, long sentBytesPerSecond, long receiveBytesPerSecond, float serverTickInterval, double fullUpdateAvg, double serverEarlyAvg, double serverLateAvg, double transportEarlyAvg, double transportLateAvg)
		{
		}

		// Token: 0x0400007D RID: 125
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007D")]
		public int connections;

		// Token: 0x0400007E RID: 126
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400007E")]
		public double uptime;

		// Token: 0x0400007F RID: 127
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007F")]
		public int configuredTickRate;

		// Token: 0x04000080 RID: 128
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000080")]
		public int actualTickRate;

		// Token: 0x04000081 RID: 129
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000081")]
		public long sentBytesPerSecond;

		// Token: 0x04000082 RID: 130
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000082")]
		public long receiveBytesPerSecond;

		// Token: 0x04000083 RID: 131
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000083")]
		public float serverTickInterval;

		// Token: 0x04000084 RID: 132
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000084")]
		public double fullUpdateAvg;

		// Token: 0x04000085 RID: 133
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000085")]
		public double serverEarlyAvg;

		// Token: 0x04000086 RID: 134
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000086")]
		public double serverLateAvg;

		// Token: 0x04000087 RID: 135
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000087")]
		public double transportEarlyAvg;

		// Token: 0x04000088 RID: 136
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000088")]
		public double transportLateAvg;
	}
}
