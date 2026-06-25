using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Provides a simple on/off switch that controls debugging and tracing output.</summary>
	// Token: 0x020000B2 RID: 178
	[Token(Token = "0x20000B2")]
	[SwitchLevel(typeof(bool))]
	public class BooleanSwitch : Switch
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.BooleanSwitch" /> class with the specified display name and description.</summary>
		/// <param name="displayName">The name to display on a user interface.</param>
		/// <param name="description">The description of the switch.</param>
		// Token: 0x06000431 RID: 1073 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x842F70", Offset = "0x842370", VA = "0x10842F70")]
		public BooleanSwitch(string displayName, string description)
		{
		}
	}
}
