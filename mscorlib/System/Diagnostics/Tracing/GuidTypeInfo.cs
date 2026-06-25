using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200060A RID: 1546
	[Token(Token = "0x200060A")]
	internal sealed class GuidTypeInfo : TraceLoggingTypeInfo<Guid>
	{
		// Token: 0x06002C1E RID: 11294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C1E")]
		[Address(RVA = "0x3E0FA0", Offset = "0x3E03A0", VA = "0x103E0FA0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C1F")]
		[Address(RVA = "0x3E0F40", Offset = "0x3E0340", VA = "0x103E0F40", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref Guid value)
		{
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C20")]
		[Address(RVA = "0x3E1010", Offset = "0x3E0410", VA = "0x103E1010")]
		public GuidTypeInfo()
		{
		}
	}
}
