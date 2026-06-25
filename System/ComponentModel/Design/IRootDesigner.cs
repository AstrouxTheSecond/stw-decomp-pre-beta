using System;
using Cpp2IlInjected;

namespace System.ComponentModel.Design
{
	/// <summary>Provides support for root-level designer view technologies.</summary>
	// Token: 0x0200012B RID: 299
	[Token(Token = "0x200012B")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IRootDesigner : IDesigner, IDisposable
	{
	}
}
