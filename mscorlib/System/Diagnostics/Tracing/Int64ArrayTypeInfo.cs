using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005FA RID: 1530
	[Token(Token = "0x20005FA")]
	internal sealed class Int64ArrayTypeInfo : TraceLoggingTypeInfo<long[]>
	{
		// Token: 0x06002BE5 RID: 11237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE5")]
		[Address(RVA = "0x3E1890", Offset = "0x3E0C90", VA = "0x103E1890", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE6")]
		[Address(RVA = "0x3E1810", Offset = "0x3E0C10", VA = "0x103E1810", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref long[] value)
		{
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE7")]
		[Address(RVA = "0x3E1900", Offset = "0x3E0D00", VA = "0x103E1900")]
		public Int64ArrayTypeInfo()
		{
		}
	}
}
