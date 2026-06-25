using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F0 RID: 1520
	[Token(Token = "0x20005F0")]
	internal sealed class DoubleTypeInfo : TraceLoggingTypeInfo<double>
	{
		// Token: 0x06002BC7 RID: 11207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC7")]
		[Address(RVA = "0x425C70", Offset = "0x425070", VA = "0x10425C70", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC8")]
		[Address(RVA = "0x425C40", Offset = "0x425040", VA = "0x10425C40", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref double value)
		{
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC9")]
		[Address(RVA = "0x425CE0", Offset = "0x4250E0", VA = "0x10425CE0")]
		public DoubleTypeInfo()
		{
		}
	}
}
