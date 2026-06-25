using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200060C RID: 1548
	[Token(Token = "0x200060C")]
	internal sealed class DateTimeTypeInfo : TraceLoggingTypeInfo<DateTime>
	{
		// Token: 0x06002C24 RID: 11300 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C24")]
		[Address(RVA = "0x423160", Offset = "0x422560", VA = "0x10423160", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C25")]
		[Address(RVA = "0x423100", Offset = "0x422500", VA = "0x10423100", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref DateTime value)
		{
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C26")]
		[Address(RVA = "0x4231D0", Offset = "0x4225D0", VA = "0x104231D0")]
		public DateTimeTypeInfo()
		{
		}
	}
}
