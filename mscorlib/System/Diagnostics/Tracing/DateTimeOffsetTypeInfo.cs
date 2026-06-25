using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200060D RID: 1549
	[Token(Token = "0x200060D")]
	internal sealed class DateTimeOffsetTypeInfo : TraceLoggingTypeInfo<DateTimeOffset>
	{
		// Token: 0x06002C27 RID: 11303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C27")]
		[Address(RVA = "0x423020", Offset = "0x422420", VA = "0x10423020", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C28")]
		[Address(RVA = "0x422FA0", Offset = "0x4223A0", VA = "0x10422FA0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref DateTimeOffset value)
		{
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C29")]
		[Address(RVA = "0x4230C0", Offset = "0x4224C0", VA = "0x104230C0")]
		public DateTimeOffsetTypeInfo()
		{
		}
	}
}
