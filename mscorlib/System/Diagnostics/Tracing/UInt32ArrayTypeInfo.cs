using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F9 RID: 1529
	[Token(Token = "0x20005F9")]
	internal sealed class UInt32ArrayTypeInfo : TraceLoggingTypeInfo<uint[]>
	{
		// Token: 0x06002BE2 RID: 11234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE2")]
		[Address(RVA = "0x3EB150", Offset = "0x3EA550", VA = "0x103EB150", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE3")]
		[Address(RVA = "0x3EB0D0", Offset = "0x3EA4D0", VA = "0x103EB0D0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref uint[] value)
		{
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE4")]
		[Address(RVA = "0x3EB1C0", Offset = "0x3EA5C0", VA = "0x103EB1C0")]
		public UInt32ArrayTypeInfo()
		{
		}
	}
}
