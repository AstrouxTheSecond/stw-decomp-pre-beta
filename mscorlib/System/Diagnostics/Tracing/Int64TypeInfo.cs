using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005EC RID: 1516
	[Token(Token = "0x20005EC")]
	internal sealed class Int64TypeInfo : TraceLoggingTypeInfo<long>
	{
		// Token: 0x06002BBB RID: 11195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BBB")]
		[Address(RVA = "0x3E19B0", Offset = "0x3E0DB0", VA = "0x103E19B0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BBC")]
		[Address(RVA = "0x3E1940", Offset = "0x3E0D40", VA = "0x103E1940", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref long value)
		{
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BBD")]
		[Address(RVA = "0x3E1A20", Offset = "0x3E0E20", VA = "0x103E1A20")]
		public Int64TypeInfo()
		{
		}
	}
}
