using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004D RID: 77
	[Token(Token = "0x200004D")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class EnumInfo
	{
		// Token: 0x0600018A RID: 394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018A")]
		[Address(RVA = "0x43BCA0", Offset = "0x43B0A0", VA = "0x1043BCA0")]
		public EnumInfo(bool isFlags, ulong[] values, string[] names, string[] resolvedNames)
		{
		}

		// Token: 0x04000163 RID: 355
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000163")]
		public readonly bool IsFlags;

		// Token: 0x04000164 RID: 356
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000164")]
		public readonly ulong[] Values;

		// Token: 0x04000165 RID: 357
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000165")]
		public readonly string[] Names;

		// Token: 0x04000166 RID: 358
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000166")]
		public readonly string[] ResolvedNames;
	}
}
