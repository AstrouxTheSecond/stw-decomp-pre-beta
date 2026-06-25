using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Provides information about an <see cref="T:System.Reflection.Assembly" /> reference.</summary>
	// Token: 0x02000209 RID: 521
	[Token(Token = "0x2000209")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6A70", Offset = "0x5E70")]
	[Serializable]
	public enum AssemblyNameFlags
	{
		/// <summary>Specifies that no flags are in effect.</summary>
		// Token: 0x040009F4 RID: 2548
		[Token(Token = "0x40009F4")]
		None = 0,
		/// <summary>Specifies that a public key is formed from the full public key rather than the public key token.</summary>
		// Token: 0x040009F5 RID: 2549
		[Token(Token = "0x40009F5")]
		PublicKey = 1,
		/// <summary>Specifies that just-in-time (JIT) compiler optimization is disabled for the assembly. This is the exact opposite of the meaning that is suggested by the member name.</summary>
		// Token: 0x040009F6 RID: 2550
		[Token(Token = "0x40009F6")]
		EnableJITcompileOptimizer = 16384,
		/// <summary>Specifies that just-in-time (JIT) compiler tracking is enabled for the assembly.</summary>
		// Token: 0x040009F7 RID: 2551
		[Token(Token = "0x40009F7")]
		EnableJITcompileTracking = 32768,
		/// <summary>Specifies that the assembly can be retargeted at runtime to an assembly from a different publisher. This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040009F8 RID: 2552
		[Token(Token = "0x40009F8")]
		Retargetable = 256
	}
}
