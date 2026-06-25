using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides data for the <see cref="E:System.AppDomain.AssemblyLoad" /> event.</summary>
	// Token: 0x02000160 RID: 352
	[Token(Token = "0x2000160")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class AssemblyLoadEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.AssemblyLoadEventArgs" /> class using the specified <see cref="T:System.Reflection.Assembly" />.</summary>
		/// <param name="loadedAssembly">An instance that represents the currently loaded assembly.</param>
		// Token: 0x06000DFC RID: 3580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DFC")]
		[Address(RVA = "0x9913B0", Offset = "0x9907B0", VA = "0x109913B0")]
		public AssemblyLoadEventArgs(Assembly loadedAssembly)
		{
		}

		// Token: 0x040005DF RID: 1503
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005DF")]
		private Assembly m_loadedAssembly;
	}
}
