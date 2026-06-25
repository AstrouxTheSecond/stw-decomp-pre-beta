using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005FB RID: 1531
	[Token(Token = "0x20005FB")]
	internal sealed class UInt64ArrayTypeInfo : TraceLoggingTypeInfo<ulong[]>
	{
		// Token: 0x06002BE8 RID: 11240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE8")]
		[Address(RVA = "0x3EB390", Offset = "0x3EA790", VA = "0x103EB390", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE9")]
		[Address(RVA = "0x3EB310", Offset = "0x3EA710", VA = "0x103EB310", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref ulong[] value)
		{
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BEA")]
		[Address(RVA = "0x3EB400", Offset = "0x3EA800", VA = "0x103EB400")]
		public UInt64ArrayTypeInfo()
		{
		}
	}
}
