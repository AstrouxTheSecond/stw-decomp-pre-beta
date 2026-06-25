using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005FF RID: 1535
	[Token(Token = "0x20005FF")]
	internal sealed class DoubleArrayTypeInfo : TraceLoggingTypeInfo<double[]>
	{
		// Token: 0x06002BF4 RID: 11252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF4")]
		[Address(RVA = "0x425B90", Offset = "0x424F90", VA = "0x10425B90", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF5")]
		[Address(RVA = "0x425B60", Offset = "0x424F60", VA = "0x10425B60", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref double[] value)
		{
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF6")]
		[Address(RVA = "0x425C00", Offset = "0x425000", VA = "0x10425C00")]
		public DoubleArrayTypeInfo()
		{
		}
	}
}
