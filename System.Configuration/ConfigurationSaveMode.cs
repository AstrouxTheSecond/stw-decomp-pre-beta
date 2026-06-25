using System;
using Cpp2IlInjected;

namespace System.Configuration
{
	/// <summary>Determines which properties are written out to a configuration file.</summary>
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	public enum ConfigurationSaveMode
	{
		/// <summary>Causes all properties to be written to the configuration file. This is useful mostly for creating information configuration files or moving configuration values from one machine to another.</summary>
		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		Full = 2,
		/// <summary>Causes only properties that differ from inherited values to be written to the configuration file.</summary>
		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		Minimal = 1,
		/// <summary>Causes only modified properties to be written to the configuration file, even when the value is the same as the inherited value.</summary>
		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		Modified = 0
	}
}
