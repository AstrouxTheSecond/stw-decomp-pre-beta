using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200060B RID: 1547
	[Token(Token = "0x200060B")]
	internal sealed class GuidArrayTypeInfo : TraceLoggingTypeInfo<Guid[]>
	{
		// Token: 0x06002C21 RID: 11297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C21")]
		[Address(RVA = "0x3E0E90", Offset = "0x3E0290", VA = "0x103E0E90", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C22")]
		[Address(RVA = "0x3E0E10", Offset = "0x3E0210", VA = "0x103E0E10", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref Guid[] value)
		{
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C23")]
		[Address(RVA = "0x3E0F00", Offset = "0x3E0300", VA = "0x103E0F00")]
		public GuidArrayTypeInfo()
		{
		}
	}
}
