using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F5 RID: 1525
	[Token(Token = "0x20005F5")]
	internal sealed class SByteArrayTypeInfo : TraceLoggingTypeInfo<sbyte[]>
	{
		// Token: 0x06002BD6 RID: 11222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD6")]
		[Address(RVA = "0x3E6540", Offset = "0x3E5940", VA = "0x103E6540", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD7")]
		[Address(RVA = "0x3E64C0", Offset = "0x3E58C0", VA = "0x103E64C0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref sbyte[] value)
		{
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD8")]
		[Address(RVA = "0x3E65B0", Offset = "0x3E59B0", VA = "0x103E65B0")]
		public SByteArrayTypeInfo()
		{
		}
	}
}
