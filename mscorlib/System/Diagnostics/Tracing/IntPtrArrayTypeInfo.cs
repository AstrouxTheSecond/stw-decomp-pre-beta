using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005FC RID: 1532
	[Token(Token = "0x20005FC")]
	internal sealed class IntPtrArrayTypeInfo : TraceLoggingTypeInfo<IntPtr[]>
	{
		// Token: 0x06002BEB RID: 11243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BEB")]
		[Address(RVA = "0x3E1AE0", Offset = "0x3E0EE0", VA = "0x103E1AE0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BEC")]
		[Address(RVA = "0x3E1A60", Offset = "0x3E0E60", VA = "0x103E1A60", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref IntPtr[] value)
		{
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BED")]
		[Address(RVA = "0x3E1B60", Offset = "0x3E0F60", VA = "0x103E1B60")]
		public IntPtrArrayTypeInfo()
		{
		}
	}
}
