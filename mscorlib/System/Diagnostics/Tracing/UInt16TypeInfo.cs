using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005E9 RID: 1513
	[Token(Token = "0x20005E9")]
	internal sealed class UInt16TypeInfo : TraceLoggingTypeInfo<ushort>
	{
		// Token: 0x06002BB2 RID: 11186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB2")]
		[Address(RVA = "0x3EB020", Offset = "0x3EA420", VA = "0x103EB020", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB3")]
		[Address(RVA = "0x3EAFC0", Offset = "0x3EA3C0", VA = "0x103EAFC0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref ushort value)
		{
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB4")]
		[Address(RVA = "0x3EB090", Offset = "0x3EA490", VA = "0x103EB090")]
		public UInt16TypeInfo()
		{
		}
	}
}
