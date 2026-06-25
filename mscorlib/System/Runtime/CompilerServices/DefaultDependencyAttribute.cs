using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Provides a hint to the common language runtime (CLR) indicating how likely a dependency is to be loaded. This class is used in a dependent assembly to indicate what hint should be used when the parent does not specify the <see cref="T:System.Runtime.CompilerServices.DependencyAttribute" /> attribute.  This class cannot be inherited.</summary>
	// Token: 0x020004FD RID: 1277
	[Token(Token = "0x20004FD")]
	[Serializable]
	public sealed class DefaultDependencyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.DefaultDependencyAttribute" /> class with the specified <see cref="T:System.Runtime.CompilerServices.LoadHint" /> binding.</summary>
		/// <param name="loadHintArgument">One of the <see cref="T:System.Runtime.CompilerServices.LoadHint" /> values that indicates the default binding preference.</param>
		// Token: 0x060026A8 RID: 9896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026A8")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DefaultDependencyAttribute(LoadHint loadHintArgument)
		{
		}

		// Token: 0x04001683 RID: 5763
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001683")]
		private LoadHint loadHint;
	}
}
