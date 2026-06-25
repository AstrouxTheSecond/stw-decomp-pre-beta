using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005ED RID: 1517
	[Token(Token = "0x20005ED")]
	internal sealed class UInt64TypeInfo : TraceLoggingTypeInfo<ulong>
	{
		// Token: 0x06002BBE RID: 11198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BBE")]
		[Address(RVA = "0x3EB4B0", Offset = "0x3EA8B0", VA = "0x103EB4B0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BBF")]
		[Address(RVA = "0x3EB440", Offset = "0x3EA840", VA = "0x103EB440", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref ulong value)
		{
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC0")]
		[Address(RVA = "0x3EB520", Offset = "0x3EA920", VA = "0x103EB520")]
		public UInt64TypeInfo()
		{
		}
	}
}
