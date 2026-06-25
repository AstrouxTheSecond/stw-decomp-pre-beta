using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Indicates whether a program element is compliant with the Common Language Specification (CLS). This class cannot be inherited.</summary>
	// Token: 0x020000BE RID: 190
	[Token(Token = "0x20000BE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x3E070", Offset = "0x3D470")]
	[AttributeUsage(AttributeTargets.All)]
	[Serializable]
	public sealed class CLSCompliantAttribute : Attribute
	{
		/// <summary>Initializes an instance of the <see cref="T:System.CLSCompliantAttribute" /> class with a Boolean value indicating whether the indicated program element is CLS-compliant.</summary>
		/// <param name="isCompliant">
		///   <see langword="true" /> if CLS-compliant; otherwise, <see langword="false" />.</param>
		// Token: 0x06000596 RID: 1430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000596")]
		[Address(RVA = "0x997C60", Offset = "0x997060", VA = "0x10997C60")]
		public CLSCompliantAttribute(bool isCompliant)
		{
		}

		// Token: 0x0400021F RID: 543
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400021F")]
		private bool m_compliant;
	}
}
