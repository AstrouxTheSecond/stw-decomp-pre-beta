using System;
using Cpp2IlInjected;

namespace Microsoft.Win32
{
	/// <summary>Specifies optional behavior when retrieving name/value pairs from a registry key.</summary>
	// Token: 0x02000067 RID: 103
	[Token(Token = "0x2000067")]
	[Flags]
	public enum RegistryValueOptions
	{
		/// <summary>No optional behavior is specified.</summary>
		// Token: 0x040001A1 RID: 417
		[Token(Token = "0x40001A1")]
		None = 0,
		/// <summary>A value of type <see cref="F:Microsoft.Win32.RegistryValueKind.ExpandString" /> is retrieved without expanding its embedded environment variables.</summary>
		// Token: 0x040001A2 RID: 418
		[Token(Token = "0x40001A2")]
		DoNotExpandEnvironmentNames = 1
	}
}
