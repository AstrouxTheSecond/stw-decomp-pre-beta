using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F3 RID: 1523
	[Token(Token = "0x20005F3")]
	internal sealed class BooleanArrayTypeInfo : TraceLoggingTypeInfo<bool[]>
	{
		// Token: 0x06002BD0 RID: 11216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD0")]
		[Address(RVA = "0x422110", Offset = "0x421510", VA = "0x10422110", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD1")]
		[Address(RVA = "0x4220E0", Offset = "0x4214E0", VA = "0x104220E0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref bool[] value)
		{
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD2")]
		[Address(RVA = "0x422180", Offset = "0x421580", VA = "0x10422180")]
		public BooleanArrayTypeInfo()
		{
		}
	}
}
