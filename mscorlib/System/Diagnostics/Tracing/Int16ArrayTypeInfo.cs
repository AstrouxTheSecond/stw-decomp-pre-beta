using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F6 RID: 1526
	[Token(Token = "0x20005F6")]
	internal sealed class Int16ArrayTypeInfo : TraceLoggingTypeInfo<short[]>
	{
		// Token: 0x06002BD9 RID: 11225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BD9")]
		[Address(RVA = "0x3E1410", Offset = "0x3E0810", VA = "0x103E1410", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BDA")]
		[Address(RVA = "0x3E1390", Offset = "0x3E0790", VA = "0x103E1390", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref short[] value)
		{
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BDB")]
		[Address(RVA = "0x3E1480", Offset = "0x3E0880", VA = "0x103E1480")]
		public Int16ArrayTypeInfo()
		{
		}
	}
}
