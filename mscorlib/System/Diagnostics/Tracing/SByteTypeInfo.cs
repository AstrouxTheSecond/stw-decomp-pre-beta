using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005E7 RID: 1511
	[Token(Token = "0x20005E7")]
	internal sealed class SByteTypeInfo : TraceLoggingTypeInfo<sbyte>
	{
		// Token: 0x06002BAC RID: 11180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BAC")]
		[Address(RVA = "0x3E6650", Offset = "0x3E5A50", VA = "0x103E6650", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BAD")]
		[Address(RVA = "0x3E65F0", Offset = "0x3E59F0", VA = "0x103E65F0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref sbyte value)
		{
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BAE")]
		[Address(RVA = "0x3E66C0", Offset = "0x3E5AC0", VA = "0x103E66C0")]
		public SByteTypeInfo()
		{
		}
	}
}
