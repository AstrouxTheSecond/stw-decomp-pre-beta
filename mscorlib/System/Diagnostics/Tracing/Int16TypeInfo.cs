using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005E8 RID: 1512
	[Token(Token = "0x20005E8")]
	internal sealed class Int16TypeInfo : TraceLoggingTypeInfo<short>
	{
		// Token: 0x06002BAF RID: 11183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BAF")]
		[Address(RVA = "0x3E1520", Offset = "0x3E0920", VA = "0x103E1520", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB0")]
		[Address(RVA = "0x3E14C0", Offset = "0x3E08C0", VA = "0x103E14C0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref short value)
		{
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB1")]
		[Address(RVA = "0x3E1590", Offset = "0x3E0990", VA = "0x103E1590")]
		public Int16TypeInfo()
		{
		}
	}
}
