using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Provides information about the type of code contained in an assembly.</summary>
	// Token: 0x0200020A RID: 522
	[Token(Token = "0x200020A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
	[Serializable]
	public enum AssemblyContentType
	{
		/// <summary>The assembly contains .NET Framework code.</summary>
		// Token: 0x040009FA RID: 2554
		[Token(Token = "0x40009FA")]
		Default,
		/// <summary>The assembly contains Windows Runtime code.</summary>
		// Token: 0x040009FB RID: 2555
		[Token(Token = "0x40009FB")]
		WindowsRuntime
	}
}
