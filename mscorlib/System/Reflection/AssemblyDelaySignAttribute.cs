using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies that the assembly is not fully signed when created.</summary>
	// Token: 0x02000207 RID: 519
	[Token(Token = "0x2000207")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x66C0", Offset = "0x5AC0")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class AssemblyDelaySignAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyDelaySignAttribute" /> class.</summary>
		/// <param name="delaySign">
		///   <see langword="true" /> if the feature this attribute represents is activated; otherwise, <see langword="false" />.</param>
		// Token: 0x060012BF RID: 4799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012BF")]
		[Address(RVA = "0x6902F0", Offset = "0x68F6F0", VA = "0x106902F0")]
		public AssemblyDelaySignAttribute(bool delaySign)
		{
		}

		// Token: 0x040009F0 RID: 2544
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009F0")]
		private bool m_delaySign;
	}
}
