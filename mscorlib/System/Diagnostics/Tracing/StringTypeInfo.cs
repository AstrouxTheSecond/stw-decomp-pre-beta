using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000609 RID: 1545
	[Token(Token = "0x2000609")]
	internal sealed class StringTypeInfo : TraceLoggingTypeInfo<string>
	{
		// Token: 0x06002C1A RID: 11290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C1A")]
		[Address(RVA = "0x3E8300", Offset = "0x3E7700", VA = "0x103E8300", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C1B")]
		[Address(RVA = "0x3E8280", Offset = "0x3E7680", VA = "0x103E8280", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref string value)
		{
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C1C")]
		[Address(RVA = "0x3E8250", Offset = "0x3E7650", VA = "0x103E8250", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C1D")]
		[Address(RVA = "0x3E83F0", Offset = "0x3E77F0", VA = "0x103E83F0")]
		public StringTypeInfo()
		{
		}
	}
}
