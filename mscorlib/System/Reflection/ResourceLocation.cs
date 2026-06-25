using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies the resource location.</summary>
	// Token: 0x02000218 RID: 536
	[Token(Token = "0x2000218")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6A70", Offset = "0x5E70")]
	[Serializable]
	public enum ResourceLocation
	{
		/// <summary>Specifies an embedded (that is, non-linked) resource.</summary>
		// Token: 0x04000A45 RID: 2629
		[Token(Token = "0x4000A45")]
		Embedded = 1,
		/// <summary>Specifies that the resource is contained in another assembly.</summary>
		// Token: 0x04000A46 RID: 2630
		[Token(Token = "0x4000A46")]
		ContainedInAnotherAssembly = 2,
		/// <summary>Specifies that the resource is contained in the manifest file.</summary>
		// Token: 0x04000A47 RID: 2631
		[Token(Token = "0x4000A47")]
		ContainedInManifestFile = 4
	}
}
