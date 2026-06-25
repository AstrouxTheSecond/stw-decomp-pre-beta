using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000608 RID: 1544
	[Token(Token = "0x2000608")]
	internal sealed class EnumUInt64TypeInfo<EnumType> : TraceLoggingTypeInfo<EnumType>
	{
		// Token: 0x06002C16 RID: 11286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C16")]
		[Address(RVA = "0xEE0C40", Offset = "0xEE0040", VA = "0x10EE0C40", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C17")]
		[Address(RVA = "0xEDFA00", Offset = "0xEDEE00", VA = "0x10EDFA00", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C18")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C19")]
		[Address(RVA = "0x8715C0", Offset = "0x8709C0", VA = "0x108715C0")]
		public EnumUInt64TypeInfo()
		{
		}
	}
}
