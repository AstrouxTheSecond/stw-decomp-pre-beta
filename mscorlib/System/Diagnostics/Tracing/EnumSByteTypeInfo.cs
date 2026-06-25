using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000602 RID: 1538
	[Token(Token = "0x2000602")]
	internal sealed class EnumSByteTypeInfo<EnumType> : TraceLoggingTypeInfo<EnumType>
	{
		// Token: 0x06002BFE RID: 11262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BFE")]
		[Address(RVA = "0xEDC5A0", Offset = "0xEDB9A0", VA = "0x10EDC5A0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BFF")]
		[Address(RVA = "0xEDC1B0", Offset = "0xEDB5B0", VA = "0x10EDC1B0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C00")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C01")]
		[Address(RVA = "0x8715C0", Offset = "0x8709C0", VA = "0x108715C0")]
		public EnumSByteTypeInfo()
		{
		}
	}
}
