using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005E6 RID: 1510
	[Token(Token = "0x20005E6")]
	internal sealed class ByteTypeInfo : TraceLoggingTypeInfo<byte>
	{
		// Token: 0x06002BA9 RID: 11177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BA9")]
		[Address(RVA = "0x422470", Offset = "0x421870", VA = "0x10422470", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BAA")]
		[Address(RVA = "0x422440", Offset = "0x421840", VA = "0x10422440", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref byte value)
		{
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BAB")]
		[Address(RVA = "0x4224E0", Offset = "0x4218E0", VA = "0x104224E0")]
		public ByteTypeInfo()
		{
		}
	}
}
