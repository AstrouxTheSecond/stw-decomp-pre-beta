using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005F8 RID: 1528
	[Token(Token = "0x20005F8")]
	internal sealed class Int32ArrayTypeInfo : TraceLoggingTypeInfo<int[]>
	{
		// Token: 0x06002BDF RID: 11231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BDF")]
		[Address(RVA = "0x3E1650", Offset = "0x3E0A50", VA = "0x103E1650", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE0")]
		[Address(RVA = "0x3E15D0", Offset = "0x3E09D0", VA = "0x103E15D0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref int[] value)
		{
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BE1")]
		[Address(RVA = "0x3E16C0", Offset = "0x3E0AC0", VA = "0x103E16C0")]
		public Int32ArrayTypeInfo()
		{
		}
	}
}
