using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies how the ETW manifest for the event source is generated.</summary>
	// Token: 0x02000640 RID: 1600
	[Token(Token = "0x2000640")]
	[Flags]
	public enum EventManifestOptions
	{
		/// <summary>No options are specified.</summary>
		// Token: 0x040019A6 RID: 6566
		[Token(Token = "0x40019A6")]
		None = 0,
		/// <summary>Causes an exception to be raised if any inconsistencies occur when writing the manifest file.</summary>
		// Token: 0x040019A7 RID: 6567
		[Token(Token = "0x40019A7")]
		Strict = 1,
		/// <summary>Generates a resources node under the localization folder for every satellite assembly provided.</summary>
		// Token: 0x040019A8 RID: 6568
		[Token(Token = "0x40019A8")]
		AllCultures = 2,
		/// <summary>A manifest is generated only the event source must be registered on the host computer.</summary>
		// Token: 0x040019A9 RID: 6569
		[Token(Token = "0x40019A9")]
		OnlyIfNeededForRegistration = 4,
		/// <summary>Overrides the default behavior that the current <see cref="T:System.Diagnostics.Tracing.EventSource" /> must be the base class of the user-defined type passed to the write method. This enables the validation of .NET event sources.</summary>
		// Token: 0x040019AA RID: 6570
		[Token(Token = "0x40019AA")]
		AllowEventSourceOverride = 8
	}
}
