using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005CB RID: 1483
	[Token(Token = "0x20005CB")]
	internal sealed class ArrayTypeInfo<ElementType> : TraceLoggingTypeInfo<ElementType[]>
	{
		// Token: 0x06002B40 RID: 11072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B40")]
		[Address(RVA = "0xEE0FB0", Offset = "0xEE03B0", VA = "0x10EE0FB0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B41")]
		[Address(RVA = "0xF85ED0", Offset = "0xF852D0", VA = "0x10F85ED0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref ElementType[] value)
		{
		}

		// Token: 0x04001854 RID: 6228
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001854")]
		private readonly TraceLoggingTypeInfo<ElementType> elementInfo;
	}
}
