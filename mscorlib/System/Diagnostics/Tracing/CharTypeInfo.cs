using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F2 RID: 1522
	[Token(Token = "0x20005F2")]
	internal sealed class CharTypeInfo : TraceLoggingTypeInfo<char>
	{
		// Token: 0x06002BCD RID: 11213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BCD")]
		[Address(RVA = "0x422630", Offset = "0x421A30", VA = "0x10422630", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BCE")]
		[Address(RVA = "0x422600", Offset = "0x421A00", VA = "0x10422600", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref char value)
		{
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BCF")]
		[Address(RVA = "0x4226A0", Offset = "0x421AA0", VA = "0x104226A0")]
		public CharTypeInfo()
		{
		}
	}
}
