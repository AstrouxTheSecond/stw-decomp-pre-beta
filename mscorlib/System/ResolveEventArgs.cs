using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides data for loader resolution events, such as the <see cref="E:System.AppDomain.TypeResolve" />, <see cref="E:System.AppDomain.ResourceResolve" />, <see cref="E:System.AppDomain.ReflectionOnlyAssemblyResolve" />, and <see cref="E:System.AppDomain.AssemblyResolve" /> events.</summary>
	// Token: 0x02000186 RID: 390
	[Token(Token = "0x2000186")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class ResolveEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ResolveEventArgs" /> class, specifying the name of the item to resolve.</summary>
		/// <param name="name">The name of an item to resolve.</param>
		// Token: 0x06000F02 RID: 3842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F02")]
		[Address(RVA = "0x696420", Offset = "0x695820", VA = "0x10696420")]
		public ResolveEventArgs(string name)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ResolveEventArgs" /> class, specifying the name of the item to resolve and the assembly whose dependency is being resolved.</summary>
		/// <param name="name">The name of an item to resolve.</param>
		/// <param name="requestingAssembly">The assembly whose dependency is being resolved.</param>
		// Token: 0x06000F03 RID: 3843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F03")]
		[Address(RVA = "0x6963C0", Offset = "0x6957C0", VA = "0x106963C0")]
		public ResolveEventArgs(string name, Assembly requestingAssembly)
		{
		}

		// Token: 0x04000652 RID: 1618
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000652")]
		private string m_Name;

		// Token: 0x04000653 RID: 1619
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000653")]
		private Assembly m_Requesting;
	}
}
