using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a simple list of delegates. This class cannot be inherited.</summary>
	// Token: 0x020000DF RID: 223
	[Token(Token = "0x20000DF")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public sealed class EventHandlerList
	{
		/// <summary>Gets or sets the delegate for the specified object.</summary>
		/// <param name="key">An object to find in the list.</param>
		/// <returns>The delegate for the specified key, or <see langword="null" /> if a delegate does not exist.</returns>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B2")]
		public Delegate Item
		{
			[Token(Token = "0x60004EB")]
			[Address(RVA = "0x7A1B70", Offset = "0x7A0F70", VA = "0x107A1B70")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EC")]
		[Address(RVA = "0x7A1B50", Offset = "0x7A0F50", VA = "0x107A1B50")]
		private EventHandlerList.ListEntry Find(object key)
		{
			return null;
		}

		// Token: 0x04000377 RID: 887
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000377")]
		private EventHandlerList.ListEntry head;

		// Token: 0x04000378 RID: 888
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000378")]
		private Component parent;

		// Token: 0x020000E0 RID: 224
		[Token(Token = "0x20000E0")]
		private sealed class ListEntry
		{
			// Token: 0x04000379 RID: 889
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000379")]
			internal EventHandlerList.ListEntry next;

			// Token: 0x0400037A RID: 890
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400037A")]
			internal object key;

			// Token: 0x0400037B RID: 891
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400037B")]
			internal Delegate handler;
		}
	}
}
