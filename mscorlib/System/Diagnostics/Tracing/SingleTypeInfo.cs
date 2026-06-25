using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F1 RID: 1521
	[Token(Token = "0x20005F1")]
	internal sealed class SingleTypeInfo : TraceLoggingTypeInfo<float>
	{
		// Token: 0x06002BCA RID: 11210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BCA")]
		[Address(RVA = "0x3E7350", Offset = "0x3E6750", VA = "0x103E7350", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BCB")]
		[Address(RVA = "0x3E72F0", Offset = "0x3E66F0", VA = "0x103E72F0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref float value)
		{
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BCC")]
		[Address(RVA = "0x3E73C0", Offset = "0x3E67C0", VA = "0x103E73C0")]
		public SingleTypeInfo()
		{
		}
	}
}
