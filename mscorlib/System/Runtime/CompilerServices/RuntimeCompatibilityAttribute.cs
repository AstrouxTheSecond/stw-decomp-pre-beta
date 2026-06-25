using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Specifies whether to wrap exceptions that do not derive from the <see cref="T:System.Exception" /> class with a <see cref="T:System.Runtime.CompilerServices.RuntimeWrappedException" /> object. This class cannot be inherited.</summary>
	// Token: 0x020004F2 RID: 1266
	[Token(Token = "0x20004F2")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public sealed class RuntimeCompatibilityAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.RuntimeCompatibilityAttribute" /> class.</summary>
		// Token: 0x06002681 RID: 9857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002681")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public RuntimeCompatibilityAttribute()
		{
		}

		/// <summary>Gets or sets a value that indicates whether to wrap exceptions that do not derive from the <see cref="T:System.Exception" /> class with a <see cref="T:System.Runtime.CompilerServices.RuntimeWrappedException" /> object.</summary>
		/// <returns>
		///   <see langword="true" /> if exceptions that do not derive from the <see cref="T:System.Exception" /> class should appear wrapped with a <see cref="T:System.Runtime.CompilerServices.RuntimeWrappedException" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005A2 RID: 1442
		// (set) Token: 0x06002682 RID: 9858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005A2")]
		public bool WrapNonExceptionThrows
		{
			[Token(Token = "0x6002682")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
			set
			{
			}
		}

		// Token: 0x04001673 RID: 5747
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001673")]
		private bool m_wrapNonExceptionThrows;
	}
}
