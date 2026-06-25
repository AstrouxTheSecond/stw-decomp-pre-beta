using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x200008A")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class ErrorEventArgs : EventArgs
	{
		// Token: 0x060002E4 RID: 740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E4")]
		[Address(RVA = "0x43C710", Offset = "0x43BB10", VA = "0x1043C710")]
		public ErrorEventArgs([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object currentObject, ErrorContext errorContext)
		{
		}

		// Token: 0x040001DD RID: 477
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001DD")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x14610", Offset = "0x13A10")]
		private readonly object <CurrentObject>k__BackingField;

		// Token: 0x040001DE RID: 478
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001DE")]
		[CompilerGenerated]
		private readonly ErrorContext <ErrorContext>k__BackingField;
	}
}
