using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000603 RID: 1539
	[Token(Token = "0x2000603")]
	internal sealed class EnumInt16TypeInfo<EnumType> : TraceLoggingTypeInfo<EnumType>
	{
		// Token: 0x06002C02 RID: 11266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C02")]
		[Address(RVA = "0xED8A00", Offset = "0xED7E00", VA = "0x10ED8A00", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C03")]
		[Address(RVA = "0xED7A60", Offset = "0xED6E60", VA = "0x10ED7A60", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C04")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C05")]
		[Address(RVA = "0x8715C0", Offset = "0x8709C0", VA = "0x108715C0")]
		public EnumInt16TypeInfo()
		{
		}
	}
}
