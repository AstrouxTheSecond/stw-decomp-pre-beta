using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005EE RID: 1518
	[Token(Token = "0x20005EE")]
	internal sealed class IntPtrTypeInfo : TraceLoggingTypeInfo<IntPtr>
	{
		// Token: 0x06002BC1 RID: 11201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC1")]
		[Address(RVA = "0x3E1C00", Offset = "0x3E1000", VA = "0x103E1C00", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC2")]
		[Address(RVA = "0x3E1BA0", Offset = "0x3E0FA0", VA = "0x103E1BA0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref IntPtr value)
		{
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC3")]
		[Address(RVA = "0x3E1C80", Offset = "0x3E1080", VA = "0x103E1C80")]
		public IntPtrTypeInfo()
		{
		}
	}
}
