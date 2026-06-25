using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000607 RID: 1543
	[Token(Token = "0x2000607")]
	internal sealed class EnumInt64TypeInfo<EnumType> : TraceLoggingTypeInfo<EnumType>
	{
		// Token: 0x06002C12 RID: 11282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C12")]
		[Address(RVA = "0xEDB120", Offset = "0xEDA520", VA = "0x10EDB120", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C13")]
		[Address(RVA = "0xEDAD30", Offset = "0xEDA130", VA = "0x10EDAD30", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C14")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C15")]
		[Address(RVA = "0x8715C0", Offset = "0x8709C0", VA = "0x108715C0")]
		public EnumInt64TypeInfo()
		{
		}
	}
}
