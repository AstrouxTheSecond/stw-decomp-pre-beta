using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005E5 RID: 1509
	[Token(Token = "0x20005E5")]
	internal sealed class BooleanTypeInfo : TraceLoggingTypeInfo<bool>
	{
		// Token: 0x06002BA6 RID: 11174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BA6")]
		[Address(RVA = "0x4221F0", Offset = "0x4215F0", VA = "0x104221F0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BA7")]
		[Address(RVA = "0x4221C0", Offset = "0x4215C0", VA = "0x104221C0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref bool value)
		{
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BA8")]
		[Address(RVA = "0x422260", Offset = "0x421660", VA = "0x10422260")]
		public BooleanTypeInfo()
		{
		}
	}
}
