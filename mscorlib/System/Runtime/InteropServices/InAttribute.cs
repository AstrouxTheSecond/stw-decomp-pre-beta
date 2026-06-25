using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates that data should be marshaled from the caller to the callee, but not back to the caller.</summary>
	// Token: 0x02000520 RID: 1312
	[Token(Token = "0x2000520")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x29360", Offset = "0x28760")]
	[AttributeUsage(AttributeTargets.Parameter)]
	public sealed class InAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.InAttribute" /> class.</summary>
		// Token: 0x060026E6 RID: 9958 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E6")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public InAttribute()
		{
		}
	}
}
