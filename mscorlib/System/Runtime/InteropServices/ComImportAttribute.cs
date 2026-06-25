using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates that the attributed type was previously defined in COM.</summary>
	// Token: 0x0200051D RID: 1309
	[Token(Token = "0x200051D")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x292B0", Offset = "0x286B0")]
	public sealed class ComImportAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.ComImportAttribute" />.</summary>
		// Token: 0x060026E3 RID: 9955 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E3")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public ComImportAttribute()
		{
		}
	}
}
