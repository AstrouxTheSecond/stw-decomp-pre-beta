using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005D3 RID: 1491
	[Token(Token = "0x20005D3")]
	internal sealed class EnumerableTypeInfo<IterableType, ElementType> : TraceLoggingTypeInfo<IterableType> where IterableType : IEnumerable<ElementType>
	{
		// Token: 0x06002B5F RID: 11103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B5F")]
		[Address(RVA = "0xEE0FB0", Offset = "0xEE03B0", VA = "0x10EE0FB0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B60")]
		[Address(RVA = "0xEE0D20", Offset = "0xEE0120", VA = "0x10EE0D20", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref IterableType value)
		{
		}

		// Token: 0x04001864 RID: 6244
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001864")]
		private readonly TraceLoggingTypeInfo<ElementType> elementInfo;
	}
}
