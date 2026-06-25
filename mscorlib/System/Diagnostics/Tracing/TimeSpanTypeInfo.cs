using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200060E RID: 1550
	[Token(Token = "0x200060E")]
	internal sealed class TimeSpanTypeInfo : TraceLoggingTypeInfo<TimeSpan>
	{
		// Token: 0x06002C2A RID: 11306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C2A")]
		[Address(RVA = "0x3E8430", Offset = "0x3E7830", VA = "0x103E8430", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C2B")]
		[Address(RVA = "0x3E1940", Offset = "0x3E0D40", VA = "0x103E1940", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref TimeSpan value)
		{
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C2C")]
		[Address(RVA = "0x3E84A0", Offset = "0x3E78A0", VA = "0x103E84A0")]
		public TimeSpanTypeInfo()
		{
		}
	}
}
