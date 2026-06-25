using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000089 RID: 137
	[Token(Token = "0x2000089")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public class ErrorContext
	{
		// Token: 0x060002DF RID: 735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DF")]
		[Address(RVA = "0x43C6E0", Offset = "0x43BAE0", VA = "0x1043C6E0")]
		internal ErrorContext([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object originalObject, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object member, string path, Exception error)
		{
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00002EC8 File Offset: 0x000010C8
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000076")]
		internal bool Traced
		{
			[Token(Token = "0x60002E0")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60002E1")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000077")]
		public Exception Error
		{
			[Token(Token = "0x60002E2")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00002EE0 File Offset: 0x000010E0
		[Token(Token = "0x17000078")]
		public bool Handled
		{
			[Token(Token = "0x60002E3")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x040001D7 RID: 471
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001D7")]
		[CompilerGenerated]
		private bool <Traced>k__BackingField;

		// Token: 0x040001D8 RID: 472
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001D8")]
		[CompilerGenerated]
		private readonly Exception <Error>k__BackingField;

		// Token: 0x040001D9 RID: 473
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001D9")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x14610", Offset = "0x13A10")]
		private readonly object <OriginalObject>k__BackingField;

		// Token: 0x040001DA RID: 474
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001DA")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x14610", Offset = "0x13A10")]
		private readonly object <Member>k__BackingField;

		// Token: 0x040001DB RID: 475
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001DB")]
		[CompilerGenerated]
		private readonly string <Path>k__BackingField;

		// Token: 0x040001DC RID: 476
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001DC")]
		[CompilerGenerated]
		private bool <Handled>k__BackingField;
	}
}
