using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005FE RID: 1534
	[Token(Token = "0x20005FE")]
	internal sealed class CharArrayTypeInfo : TraceLoggingTypeInfo<char[]>
	{
		// Token: 0x06002BF1 RID: 11249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF1")]
		[Address(RVA = "0x422550", Offset = "0x421950", VA = "0x10422550", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF2")]
		[Address(RVA = "0x422520", Offset = "0x421920", VA = "0x10422520", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref char[] value)
		{
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF3")]
		[Address(RVA = "0x4225C0", Offset = "0x4219C0", VA = "0x104225C0")]
		public CharArrayTypeInfo()
		{
		}
	}
}
