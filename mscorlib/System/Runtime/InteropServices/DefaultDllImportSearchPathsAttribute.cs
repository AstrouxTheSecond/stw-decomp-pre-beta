using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Specifies the paths that are used to search for DLLs that provide functions for platform invokes.</summary>
	// Token: 0x02000524 RID: 1316
	[Token(Token = "0x2000524")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x29500", Offset = "0x28900")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Method)]
	public sealed class DefaultDllImportSearchPathsAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.DefaultDllImportSearchPathsAttribute" /> class, specifying the paths to use when searching for the targets of platform invokes.</summary>
		/// <param name="paths">A bitwise combination of enumeration values that specify the paths that the LoadLibraryEx function searches during platform invokes.</param>
		// Token: 0x060026E9 RID: 9961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E9")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DefaultDllImportSearchPathsAttribute(DllImportSearchPath paths)
		{
		}

		// Token: 0x04001707 RID: 5895
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001707")]
		internal DllImportSearchPath _paths;
	}
}
