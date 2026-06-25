using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Deprecated. Freezes a string literal when creating native images using the Ngen.exe (Native Image Generator). This class cannot be inherited.</summary>
	// Token: 0x0200050C RID: 1292
	[Token(Token = "0x200050C")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public sealed class StringFreezingAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.StringFreezingAttribute" /> class.</summary>
		// Token: 0x060026BE RID: 9918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026BE")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public StringFreezingAttribute()
		{
		}
	}
}
