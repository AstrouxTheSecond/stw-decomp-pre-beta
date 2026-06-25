using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000610 RID: 1552
	[Token(Token = "0x2000610")]
	internal sealed class KeyValuePairTypeInfo<K, V> : TraceLoggingTypeInfo<KeyValuePair<K, V>>
	{
		// Token: 0x06002C30 RID: 11312 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C30")]
		[Address(RVA = "0xC126F0", Offset = "0xC11AF0", VA = "0x10C126F0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C31")]
		[Address(RVA = "0xC12680", Offset = "0xC11A80", VA = "0x10C12680", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref KeyValuePair<K, V> value)
		{
		}

		// Token: 0x04001899 RID: 6297
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001899")]
		private readonly TraceLoggingTypeInfo<K> keyInfo;

		// Token: 0x0400189A RID: 6298
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400189A")]
		private readonly TraceLoggingTypeInfo<V> valueInfo;
	}
}
