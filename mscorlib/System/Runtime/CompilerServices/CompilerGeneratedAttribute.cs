using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Distinguishes a compiler-generated element from a user-generated element. This class cannot be inherited.</summary>
	// Token: 0x02000500 RID: 1280
	[Token(Token = "0x2000500")]
	[AttributeUsage(AttributeTargets.All)]
	[Serializable]
	public sealed class CompilerGeneratedAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.CompilerGeneratedAttribute" /> class.</summary>
		// Token: 0x060026AC RID: 9900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026AC")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public CompilerGeneratedAttribute()
		{
		}
	}
}
