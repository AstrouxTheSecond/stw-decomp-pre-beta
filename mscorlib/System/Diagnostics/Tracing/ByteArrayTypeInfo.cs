using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F4 RID: 1524
	[Token(Token = "0x20005F4")]
	internal sealed class ByteArrayTypeInfo : TraceLoggingTypeInfo<byte[]>
	{
		// Token: 0x06002BD3 RID: 11219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD3")]
		[Address(RVA = "0x4222D0", Offset = "0x4216D0", VA = "0x104222D0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD4")]
		[Address(RVA = "0x4222A0", Offset = "0x4216A0", VA = "0x104222A0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref byte[] value)
		{
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD5")]
		[Address(RVA = "0x422400", Offset = "0x421800", VA = "0x10422400")]
		public ByteArrayTypeInfo()
		{
		}
	}
}
