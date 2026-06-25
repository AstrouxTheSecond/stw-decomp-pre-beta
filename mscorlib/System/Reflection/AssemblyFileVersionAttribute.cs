using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Instructs a compiler to use a specific version number for the Win32 file version resource. The Win32 file version is not required to be the same as the assembly's version number.</summary>
	// Token: 0x02000205 RID: 517
	[Token(Token = "0x2000205")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x66C0", Offset = "0x5AC0")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class AssemblyFileVersionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyFileVersionAttribute" /> class, specifying the file version.</summary>
		/// <param name="version">The file version.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="version" /> is <see langword="null" />.</exception>
		// Token: 0x060012BD RID: 4797 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012BD")]
		[Address(RVA = "0xAFACA0", Offset = "0xAFA0A0", VA = "0x10AFACA0")]
		public AssemblyFileVersionAttribute(string version)
		{
		}

		// Token: 0x040009EE RID: 2542
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009EE")]
		private string _version;
	}
}
