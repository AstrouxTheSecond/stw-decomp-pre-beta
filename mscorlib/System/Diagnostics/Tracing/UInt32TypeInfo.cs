using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005EB RID: 1515
	[Token(Token = "0x20005EB")]
	internal sealed class UInt32TypeInfo : TraceLoggingTypeInfo<uint>
	{
		// Token: 0x06002BB8 RID: 11192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB8")]
		[Address(RVA = "0x3EB260", Offset = "0x3EA660", VA = "0x103EB260", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB9")]
		[Address(RVA = "0x3EB200", Offset = "0x3EA600", VA = "0x103EB200", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref uint value)
		{
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BBA")]
		[Address(RVA = "0x3EB2D0", Offset = "0x3EA6D0", VA = "0x103EB2D0")]
		public UInt32TypeInfo()
		{
		}
	}
}
