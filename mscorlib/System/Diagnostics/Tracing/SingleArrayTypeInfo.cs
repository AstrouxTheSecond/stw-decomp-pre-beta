using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000600 RID: 1536
	[Token(Token = "0x2000600")]
	internal sealed class SingleArrayTypeInfo : TraceLoggingTypeInfo<float[]>
	{
		// Token: 0x06002BF7 RID: 11255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF7")]
		[Address(RVA = "0x3E7240", Offset = "0x3E6640", VA = "0x103E7240", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF8")]
		[Address(RVA = "0x3E71C0", Offset = "0x3E65C0", VA = "0x103E71C0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref float[] value)
		{
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF9")]
		[Address(RVA = "0x3E72B0", Offset = "0x3E66B0", VA = "0x103E72B0")]
		public SingleArrayTypeInfo()
		{
		}
	}
}
