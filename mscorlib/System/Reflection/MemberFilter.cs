using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Represents a delegate that is used to filter a list of members represented in an array of <see cref="T:System.Reflection.MemberInfo" /> objects.</summary>
	/// <param name="m">The <see cref="T:System.Reflection.MemberInfo" /> object to which the filter is applied.</param>
	/// <param name="filterCriteria">An arbitrary object used to filter the list.</param>
	/// <returns>
	///   <see langword="true" /> to include the member in the filtered list; otherwise <see langword="false" />.</returns>
	// Token: 0x0200021A RID: 538
	// (Invoke) Token: 0x060012D7 RID: 4823
	[Token(Token = "0x200021A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public delegate bool MemberFilter(MemberInfo m, object filterCriteria);
}
