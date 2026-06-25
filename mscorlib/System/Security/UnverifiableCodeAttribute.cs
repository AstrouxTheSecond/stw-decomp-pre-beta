using System;
using Cpp2IlInjected;

namespace System.Security
{
	/// <summary>Marks modules containing unverifiable code. This class cannot be inherited.</summary>
	// Token: 0x0200037B RID: 891
	[Token(Token = "0x200037B")]
	[AttributeUsage(AttributeTargets.Module)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x21670", Offset = "0x20A70")]
	public sealed class UnverifiableCodeAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.UnverifiableCodeAttribute" /> class.</summary>
		// Token: 0x06001E4C RID: 7756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E4C")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public UnverifiableCodeAttribute()
		{
		}
	}
}
