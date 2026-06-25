using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005E4 RID: 1508
	[Token(Token = "0x20005E4")]
	internal sealed class NullTypeInfo<DataType> : TraceLoggingTypeInfo<DataType>
	{
		// Token: 0x06002BA2 RID: 11170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BA2")]
		[Address(RVA = "0xC12EB0", Offset = "0xC122B0", VA = "0x10C12EB0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BA3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref DataType value)
		{
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002BA4")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BA5")]
		[Address(RVA = "0x3AE4B0", Offset = "0x3AD8B0", VA = "0x103AE4B0")]
		public NullTypeInfo()
		{
		}
	}
}
