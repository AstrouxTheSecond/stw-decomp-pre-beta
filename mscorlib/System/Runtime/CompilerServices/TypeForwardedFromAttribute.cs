using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Specifies a source <see cref="T:System.Type" /> in another assembly.</summary>
	// Token: 0x020004FB RID: 1275
	[Token(Token = "0x20004FB")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate)]
	public sealed class TypeForwardedFromAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.TypeForwardedFromAttribute" /> class.</summary>
		/// <param name="assemblyFullName">The source <see cref="T:System.Type" /> in another assembly.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="assemblyFullName" /> is <see langword="null" /> or empty.</exception>
		// Token: 0x060026A6 RID: 9894 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026A6")]
		[Address(RVA = "0x6A0ED0", Offset = "0x6A02D0", VA = "0x106A0ED0")]
		public TypeForwardedFromAttribute(string assemblyFullName)
		{
		}

		/// <summary>Gets the assembly-qualified name of the source type.</summary>
		/// <returns>The assembly-qualified name of the source type.</returns>
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060026A7 RID: 9895 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005A9")]
		public string AssemblyFullName
		{
			[Token(Token = "0x60026A7")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400167E RID: 5758
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400167E")]
		private string assemblyFullName;
	}
}
