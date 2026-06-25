using System;
using Cpp2IlInjected;

namespace System.Diagnostics.CodeAnalysis
{
	/// <summary>Specifies that the attributed code should be excluded from code coverage information.</summary>
	// Token: 0x020000B8 RID: 184
	[Token(Token = "0x20000B8")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event)]
	public sealed class ExcludeFromCodeCoverageAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverageAttribute" /> class.</summary>
		// Token: 0x06000441 RID: 1089 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000441")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public ExcludeFromCodeCoverageAttribute()
		{
		}
	}
}
