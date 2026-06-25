using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies the application elements on which it is valid to apply an attribute.</summary>
	// Token: 0x020000B4 RID: 180
	[Token(Token = "0x20000B4")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6A70", Offset = "0x5E70")]
	[Serializable]
	public enum AttributeTargets
	{
		/// <summary>Attribute can be applied to an assembly.</summary>
		// Token: 0x040001F2 RID: 498
		[Token(Token = "0x40001F2")]
		Assembly = 1,
		/// <summary>Attribute can be applied to a module.</summary>
		// Token: 0x040001F3 RID: 499
		[Token(Token = "0x40001F3")]
		Module = 2,
		/// <summary>Attribute can be applied to a class.</summary>
		// Token: 0x040001F4 RID: 500
		[Token(Token = "0x40001F4")]
		Class = 4,
		/// <summary>Attribute can be applied to a structure; that is, a value type.</summary>
		// Token: 0x040001F5 RID: 501
		[Token(Token = "0x40001F5")]
		Struct = 8,
		/// <summary>Attribute can be applied to an enumeration.</summary>
		// Token: 0x040001F6 RID: 502
		[Token(Token = "0x40001F6")]
		Enum = 16,
		/// <summary>Attribute can be applied to a constructor.</summary>
		// Token: 0x040001F7 RID: 503
		[Token(Token = "0x40001F7")]
		Constructor = 32,
		/// <summary>Attribute can be applied to a method.</summary>
		// Token: 0x040001F8 RID: 504
		[Token(Token = "0x40001F8")]
		Method = 64,
		/// <summary>Attribute can be applied to a property.</summary>
		// Token: 0x040001F9 RID: 505
		[Token(Token = "0x40001F9")]
		Property = 128,
		/// <summary>Attribute can be applied to a field.</summary>
		// Token: 0x040001FA RID: 506
		[Token(Token = "0x40001FA")]
		Field = 256,
		/// <summary>Attribute can be applied to an event.</summary>
		// Token: 0x040001FB RID: 507
		[Token(Token = "0x40001FB")]
		Event = 512,
		/// <summary>Attribute can be applied to an interface.</summary>
		// Token: 0x040001FC RID: 508
		[Token(Token = "0x40001FC")]
		Interface = 1024,
		/// <summary>Attribute can be applied to a parameter.</summary>
		// Token: 0x040001FD RID: 509
		[Token(Token = "0x40001FD")]
		Parameter = 2048,
		/// <summary>Attribute can be applied to a delegate.</summary>
		// Token: 0x040001FE RID: 510
		[Token(Token = "0x40001FE")]
		Delegate = 4096,
		/// <summary>Attribute can be applied to a return value.</summary>
		// Token: 0x040001FF RID: 511
		[Token(Token = "0x40001FF")]
		ReturnValue = 8192,
		/// <summary>Attribute can be applied to a generic parameter.</summary>
		// Token: 0x04000200 RID: 512
		[Token(Token = "0x4000200")]
		GenericParameter = 16384,
		/// <summary>Attribute can be applied to any application element.</summary>
		// Token: 0x04000201 RID: 513
		[Token(Token = "0x4000201")]
		All = 32767
	}
}
