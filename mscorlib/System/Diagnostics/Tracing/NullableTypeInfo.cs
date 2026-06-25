using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000611 RID: 1553
	[Token(Token = "0x2000611")]
	internal sealed class NullableTypeInfo<T> : TraceLoggingTypeInfo<T?> where T : struct
	{
		// Token: 0x06002C32 RID: 11314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C32")]
		[Address(Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C33")]
		[Address(Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref T? value)
		{
		}

		// Token: 0x0400189B RID: 6299
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400189B")]
		private readonly TraceLoggingTypeInfo<T> valueInfo;
	}
}
