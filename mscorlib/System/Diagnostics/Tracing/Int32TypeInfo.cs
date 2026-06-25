using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005EA RID: 1514
	[Token(Token = "0x20005EA")]
	internal sealed class Int32TypeInfo : TraceLoggingTypeInfo<int>
	{
		// Token: 0x06002BB5 RID: 11189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB5")]
		[Address(RVA = "0x3E1760", Offset = "0x3E0B60", VA = "0x103E1760", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB6")]
		[Address(RVA = "0x3E1700", Offset = "0x3E0B00", VA = "0x103E1700", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref int value)
		{
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB7")]
		[Address(RVA = "0x3E17D0", Offset = "0x3E0BD0", VA = "0x103E17D0")]
		public Int32TypeInfo()
		{
		}
	}
}
