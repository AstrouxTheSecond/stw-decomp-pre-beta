using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents the method that will handle the event raised by an exception that is not handled by the application domain.</summary>
	/// <param name="sender">The source of the unhandled exception event.</param>
	/// <param name="e">An UnhandledExceptionEventArgs that contains the event data.</param>
	// Token: 0x0200014F RID: 335
	// (Invoke) Token: 0x06000D73 RID: 3443
	[Token(Token = "0x200014F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public delegate void UnhandledExceptionEventHandler(object sender, UnhandledExceptionEventArgs e);
}
