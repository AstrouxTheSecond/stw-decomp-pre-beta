using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Supports a value type that can be assigned <see langword="null" />. This class cannot be inherited.</summary>
	// Token: 0x0200017F RID: 383
	[Token(Token = "0x200017F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class Nullable
	{
		/// <summary>Returns the underlying type argument of the specified nullable type.</summary>
		/// <param name="nullableType">A <see cref="T:System.Type" /> object that describes a closed generic nullable type.</param>
		/// <returns>The type argument of the <paramref name="nullableType" /> parameter, if the <paramref name="nullableType" /> parameter is a closed generic nullable type; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="nullableType" /> is <see langword="null" />.</exception>
		// Token: 0x06000E8E RID: 3726 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E8E")]
		[Address(RVA = "0x8353E0", Offset = "0x8347E0", VA = "0x108353E0")]
		public static Type GetUnderlyingType(Type nullableType)
		{
			return null;
		}
	}
}
