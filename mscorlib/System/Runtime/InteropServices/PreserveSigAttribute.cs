using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates that the HRESULT or <see langword="retval" /> signature transformation that takes place during COM interop calls should be suppressed.</summary>
	// Token: 0x0200051F RID: 1311
	[Token(Token = "0x200051F")]
	[AttributeUsage(AttributeTargets.Method)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x24B60", Offset = "0x23F60")]
	public sealed class PreserveSigAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.PreserveSigAttribute" /> class.</summary>
		// Token: 0x060026E5 RID: 9957 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E5")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public PreserveSigAttribute()
		{
		}
	}
}
