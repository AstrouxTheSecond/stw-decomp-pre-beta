using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Specifies the display proxy for a type.</summary>
	// Token: 0x020005C4 RID: 1476
	[Token(Token = "0x20005C4")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x36F00", Offset = "0x36300")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct)]
	public sealed class DebuggerTypeProxyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.DebuggerTypeProxyAttribute" /> class using the type of the proxy.</summary>
		/// <param name="type">The proxy type.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x06002B1D RID: 11037 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B1D")]
		[Address(RVA = "0x4232E0", Offset = "0x4226E0", VA = "0x104232E0")]
		public DebuggerTypeProxyAttribute(Type type)
		{
		}

		// Token: 0x0400183B RID: 6203
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400183B")]
		private string typeName;
	}
}
