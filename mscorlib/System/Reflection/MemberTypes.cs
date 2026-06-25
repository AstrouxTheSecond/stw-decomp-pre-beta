using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Marks each type of member that is defined as a derived class of <see cref="T:System.Reflection.MemberInfo" />.</summary>
	// Token: 0x0200021D RID: 541
	[Token(Token = "0x200021D")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	[Serializable]
	public enum MemberTypes
	{
		/// <summary>Specifies that the member is a constructor</summary>
		// Token: 0x04000A66 RID: 2662
		[Token(Token = "0x4000A66")]
		Constructor = 1,
		/// <summary>Specifies that the member is an event.</summary>
		// Token: 0x04000A67 RID: 2663
		[Token(Token = "0x4000A67")]
		Event = 2,
		/// <summary>Specifies that the member is a field.</summary>
		// Token: 0x04000A68 RID: 2664
		[Token(Token = "0x4000A68")]
		Field = 4,
		/// <summary>Specifies that the member is a method.</summary>
		// Token: 0x04000A69 RID: 2665
		[Token(Token = "0x4000A69")]
		Method = 8,
		/// <summary>Specifies that the member is a property.</summary>
		// Token: 0x04000A6A RID: 2666
		[Token(Token = "0x4000A6A")]
		Property = 16,
		/// <summary>Specifies that the member is a type.</summary>
		// Token: 0x04000A6B RID: 2667
		[Token(Token = "0x4000A6B")]
		TypeInfo = 32,
		/// <summary>Specifies that the member is a custom member type.</summary>
		// Token: 0x04000A6C RID: 2668
		[Token(Token = "0x4000A6C")]
		Custom = 64,
		/// <summary>Specifies that the member is a nested type.</summary>
		// Token: 0x04000A6D RID: 2669
		[Token(Token = "0x4000A6D")]
		NestedType = 128,
		/// <summary>Specifies all member types.</summary>
		// Token: 0x04000A6E RID: 2670
		[Token(Token = "0x4000A6E")]
		All = 191
	}
}
