using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200060F RID: 1551
	[Token(Token = "0x200060F")]
	internal sealed class DecimalTypeInfo : TraceLoggingTypeInfo<decimal>
	{
		// Token: 0x06002C2D RID: 11309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C2D")]
		[Address(RVA = "0x4234D0", Offset = "0x4228D0", VA = "0x104234D0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C2E")]
		[Address(RVA = "0x423440", Offset = "0x422840", VA = "0x10423440", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref decimal value)
		{
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C2F")]
		[Address(RVA = "0x423540", Offset = "0x422940", VA = "0x10423540")]
		public DecimalTypeInfo()
		{
		}
	}
}
