using System;
using Cpp2IlInjected;

namespace System.Configuration.Assemblies
{
	/// <summary>Defines the different types of assembly version compatibility. This feature is not available in version 1.0 of the .NET Framework.</summary>
	// Token: 0x020001B3 RID: 435
	[Token(Token = "0x20001B3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum AssemblyVersionCompatibility
	{
		/// <summary>The assembly cannot execute with other versions if they are executing on the same machine.</summary>
		// Token: 0x040008AD RID: 2221
		[Token(Token = "0x40008AD")]
		SameMachine = 1,
		/// <summary>The assembly cannot execute with other versions if they are executing in the same process.</summary>
		// Token: 0x040008AE RID: 2222
		[Token(Token = "0x40008AE")]
		SameProcess,
		/// <summary>The assembly cannot execute with other versions if they are executing in the same application domain.</summary>
		// Token: 0x040008AF RID: 2223
		[Token(Token = "0x40008AF")]
		SameDomain
	}
}
