using System;
using Cpp2IlInjected;

namespace System.Resources
{
	/// <summary>Specifies whether a <see cref="T:System.Resources.ResourceManager" /> object looks for the resources of the app's default culture in the main assembly or in a satellite assembly.</summary>
	// Token: 0x020001F9 RID: 505
	[Token(Token = "0x20001F9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum UltimateResourceFallbackLocation
	{
		/// <summary>Fallback resources are located in the main assembly.</summary>
		// Token: 0x040009E3 RID: 2531
		[Token(Token = "0x40009E3")]
		MainAssembly,
		/// <summary>Fallback resources are located in a satellite assembly.</summary>
		// Token: 0x040009E4 RID: 2532
		[Token(Token = "0x40009E4")]
		Satellite
	}
}
