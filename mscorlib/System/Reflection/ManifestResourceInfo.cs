using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Provides access to manifest resources, which are XML files that describe application dependencies.</summary>
	// Token: 0x02000217 RID: 535
	[Token(Token = "0x2000217")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class ManifestResourceInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.ManifestResourceInfo" /> class for a resource that is contained by the specified assembly and file, and that has the specified location.</summary>
		/// <param name="containingAssembly">The assembly that contains the manifest resource.</param>
		/// <param name="containingFileName">The name of the file that contains the manifest resource, if the file is not the same as the manifest file.</param>
		/// <param name="resourceLocation">A bitwise combination of enumeration values that provides information about the location of the manifest resource.</param>
		// Token: 0x060012D2 RID: 4818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012D2")]
		[Address(RVA = "0xB00B70", Offset = "0xAFFF70", VA = "0x10B00B70")]
		public ManifestResourceInfo(Assembly containingAssembly, string containingFileName, ResourceLocation resourceLocation)
		{
		}

		/// <summary>Gets the containing assembly for the manifest resource.</summary>
		/// <returns>The manifest resource's containing assembly.</returns>
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060012D3 RID: 4819 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001DD")]
		public virtual Assembly ReferencedAssembly
		{
			[Token(Token = "0x60012D3")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the file that contains the manifest resource, if it is not the same as the manifest file.</summary>
		/// <returns>The manifest resource's file name.</returns>
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001DE")]
		public virtual string FileName
		{
			[Token(Token = "0x60012D4")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the manifest resource's location.</summary>
		/// <returns>A bitwise combination of <see cref="T:System.Reflection.ResourceLocation" /> flags that indicates the location of the manifest resource.</returns>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060012D5 RID: 4821 RVA: 0x0000E580 File Offset: 0x0000C780
		[Token(Token = "0x170001DF")]
		public virtual ResourceLocation ResourceLocation
		{
			[Token(Token = "0x60012D5")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "6")]
			get
			{
				return (ResourceLocation)0;
			}
		}

		// Token: 0x04000A41 RID: 2625
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A41")]
		private Assembly _containingAssembly;

		// Token: 0x04000A42 RID: 2626
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000A42")]
		private string _containingFileName;

		// Token: 0x04000A43 RID: 2627
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A43")]
		private ResourceLocation _resourceLocation;
	}
}
