using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Defines the attributes that can be associated with a property. These attribute values are defined in corhdr.h.</summary>
	// Token: 0x02000227 RID: 551
	[Token(Token = "0x2000227")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6A70", Offset = "0x5E70")]
	[Serializable]
	public enum PropertyAttributes
	{
		/// <summary>Specifies that no attributes are associated with a property.</summary>
		// Token: 0x04000AAF RID: 2735
		[Token(Token = "0x4000AAF")]
		None = 0,
		/// <summary>Specifies that the property is special, with the name describing how the property is special.</summary>
		// Token: 0x04000AB0 RID: 2736
		[Token(Token = "0x4000AB0")]
		SpecialName = 512,
		/// <summary>Specifies a flag reserved for runtime use only.</summary>
		// Token: 0x04000AB1 RID: 2737
		[Token(Token = "0x4000AB1")]
		ReservedMask = 62464,
		/// <summary>Specifies that the metadata internal APIs check the name encoding.</summary>
		// Token: 0x04000AB2 RID: 2738
		[Token(Token = "0x4000AB2")]
		RTSpecialName = 1024,
		/// <summary>Specifies that the property has a default value.</summary>
		// Token: 0x04000AB3 RID: 2739
		[Token(Token = "0x4000AB3")]
		HasDefault = 4096,
		/// <summary>Reserved.</summary>
		// Token: 0x04000AB4 RID: 2740
		[Token(Token = "0x4000AB4")]
		Reserved2 = 8192,
		/// <summary>Reserved.</summary>
		// Token: 0x04000AB5 RID: 2741
		[Token(Token = "0x4000AB5")]
		Reserved3 = 16384,
		/// <summary>Reserved.</summary>
		// Token: 0x04000AB6 RID: 2742
		[Token(Token = "0x4000AB6")]
		Reserved4 = 32768
	}
}
