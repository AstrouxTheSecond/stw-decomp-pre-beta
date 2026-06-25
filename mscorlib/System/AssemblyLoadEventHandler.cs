using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents the method that handles the <see cref="E:System.AppDomain.AssemblyLoad" /> event of an <see cref="T:System.AppDomain" />.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="args">An <see cref="T:System.AssemblyLoadEventArgs" /> that contains the event data.</param>
	// Token: 0x02000161 RID: 353
	// (Invoke) Token: 0x06000DFE RID: 3582
	[Token(Token = "0x2000161")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public delegate void AssemblyLoadEventHandler(object sender, AssemblyLoadEventArgs args);
}
