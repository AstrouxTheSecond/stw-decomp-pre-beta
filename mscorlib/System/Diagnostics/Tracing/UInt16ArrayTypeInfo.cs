using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F7 RID: 1527
	[Token(Token = "0x20005F7")]
	internal sealed class UInt16ArrayTypeInfo : TraceLoggingTypeInfo<ushort[]>
	{
		// Token: 0x06002BDC RID: 11228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BDC")]
		[Address(RVA = "0x3EAF10", Offset = "0x3EA310", VA = "0x103EAF10", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BDD")]
		[Address(RVA = "0x3EAE90", Offset = "0x3EA290", VA = "0x103EAE90", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref ushort[] value)
		{
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BDE")]
		[Address(RVA = "0x3EAF80", Offset = "0x3EA380", VA = "0x103EAF80")]
		public UInt16ArrayTypeInfo()
		{
		}
	}
}
