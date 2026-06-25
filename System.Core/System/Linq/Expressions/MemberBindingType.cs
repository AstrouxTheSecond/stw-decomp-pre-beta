using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Describes the binding types that are used in <see cref="T:System.Linq.Expressions.MemberInitExpression" /> objects.</summary>
	// Token: 0x02000096 RID: 150
	[Token(Token = "0x2000096")]
	public enum MemberBindingType
	{
		/// <summary>A binding that represents initializing a member with the value of an expression.</summary>
		// Token: 0x04000170 RID: 368
		[Token(Token = "0x4000170")]
		Assignment,
		/// <summary>A binding that represents recursively initializing members of a member.</summary>
		// Token: 0x04000171 RID: 369
		[Token(Token = "0x4000171")]
		MemberBinding,
		/// <summary>A binding that represents initializing a member of type <see cref="T:System.Collections.IList" /> or <see cref="T:System.Collections.Generic.ICollection`1" /> from a list of elements.</summary>
		// Token: 0x04000172 RID: 370
		[Token(Token = "0x4000172")]
		ListBinding
	}
}
