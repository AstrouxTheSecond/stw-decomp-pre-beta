using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Provides display instructions for the debugger.</summary>
	// Token: 0x020005C2 RID: 1474
	[Token(Token = "0x20005C2")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public enum DebuggerBrowsableState
	{
		/// <summary>Never show the element.</summary>
		// Token: 0x04001837 RID: 6199
		[Token(Token = "0x4001837")]
		Never,
		/// <summary>Show the element as collapsed.</summary>
		// Token: 0x04001838 RID: 6200
		[Token(Token = "0x4001838")]
		Collapsed = 2,
		/// <summary>Do not display the root element; display the child elements if the element is a collection or array of items.</summary>
		// Token: 0x04001839 RID: 6201
		[Token(Token = "0x4001839")]
		RootHidden
	}
}
