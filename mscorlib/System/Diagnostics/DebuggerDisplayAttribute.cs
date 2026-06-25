using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Determines how a class or field is displayed in the debugger variable windows.</summary>
	// Token: 0x020005C5 RID: 1477
	[Token(Token = "0x20005C5")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Delegate)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x36FC0", Offset = "0x363C0")]
	public sealed class DebuggerDisplayAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.DebuggerDisplayAttribute" /> class.</summary>
		/// <param name="value">The string to be displayed in the value column for instances of the type; an empty string ("") causes the value column to be hidden.</param>
		// Token: 0x06002B1E RID: 11038 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B1E")]
		[Address(RVA = "0x423280", Offset = "0x422680", VA = "0x10423280")]
		public DebuggerDisplayAttribute(string value)
		{
		}

		// Token: 0x0400183C RID: 6204
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400183C")]
		private string name;

		// Token: 0x0400183D RID: 6205
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400183D")]
		private string value;

		// Token: 0x0400183E RID: 6206
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400183E")]
		private string type;
	}
}
