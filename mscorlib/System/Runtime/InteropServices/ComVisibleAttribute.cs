using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Controls accessibility of an individual managed type or member, or of all types within an assembly, to COM.</summary>
	// Token: 0x0200051A RID: 1306
	[Token(Token = "0x200051A")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Delegate)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x290C0", Offset = "0x284C0")]
	public sealed class ComVisibleAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see langword="ComVisibleAttribute" /> class.</summary>
		/// <param name="visibility">
		///   <see langword="true" /> to indicate that the type is visible to COM; otherwise, <see langword="false" />. The default is <see langword="true" />.</param>
		// Token: 0x060026E2 RID: 9954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E2")]
		[Address(RVA = "0x6902F0", Offset = "0x68F6F0", VA = "0x106902F0")]
		public ComVisibleAttribute(bool visibility)
		{
		}

		// Token: 0x040016A9 RID: 5801
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40016A9")]
		internal bool _val;
	}
}
