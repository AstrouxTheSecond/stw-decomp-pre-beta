using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies the visibility a property has to the design-time serializer.</summary>
	// Token: 0x020000D6 RID: 214
	[Token(Token = "0x20000D6")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public enum DesignerSerializationVisibility
	{
		/// <summary>The code generator does not produce code for the object.</summary>
		// Token: 0x0400035E RID: 862
		[Token(Token = "0x400035E")]
		Hidden,
		/// <summary>The code generator produces code for the object.</summary>
		// Token: 0x0400035F RID: 863
		[Token(Token = "0x400035F")]
		Visible,
		/// <summary>The code generator produces code for the contents of the object, rather than for the object itself.</summary>
		// Token: 0x04000360 RID: 864
		[Token(Token = "0x4000360")]
		Content
	}
}
