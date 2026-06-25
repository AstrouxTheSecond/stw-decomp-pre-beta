using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents the method that will handle an event that has no event data.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">An object that contains no event data.</param>
	// Token: 0x020000DD RID: 221
	// (Invoke) Token: 0x06000801 RID: 2049
	[Token(Token = "0x20000DD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public delegate void EventHandler(object sender, EventArgs e);
}
