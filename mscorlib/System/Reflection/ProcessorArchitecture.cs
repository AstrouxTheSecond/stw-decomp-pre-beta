using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Identifies the processor and bits-per-word of the platform targeted by an executable.</summary>
	// Token: 0x0200020B RID: 523
	[Token(Token = "0x200020B")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum ProcessorArchitecture
	{
		/// <summary>An unknown or unspecified combination of processor and bits-per-word.</summary>
		// Token: 0x040009FD RID: 2557
		[Token(Token = "0x40009FD")]
		None,
		/// <summary>Neutral with respect to processor and bits-per-word.</summary>
		// Token: 0x040009FE RID: 2558
		[Token(Token = "0x40009FE")]
		MSIL,
		/// <summary>A 32-bit Intel processor, either native or in the Windows on Windows environment on a 64-bit platform (WOW64).</summary>
		// Token: 0x040009FF RID: 2559
		[Token(Token = "0x40009FF")]
		X86,
		/// <summary>A 64-bit Intel Itanium processor only.</summary>
		// Token: 0x04000A00 RID: 2560
		[Token(Token = "0x4000A00")]
		IA64,
		/// <summary>A 64-bit processor based on the x64 architecture.</summary>
		// Token: 0x04000A01 RID: 2561
		[Token(Token = "0x4000A01")]
		Amd64,
		/// <summary>An ARM processor.</summary>
		// Token: 0x04000A02 RID: 2562
		[Token(Token = "0x4000A02")]
		Arm
	}
}
