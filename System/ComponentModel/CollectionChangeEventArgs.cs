using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.Data.DataColumnCollection.CollectionChanged" /> event.</summary>
	// Token: 0x020000C3 RID: 195
	[Token(Token = "0x20000C3")]
	public class CollectionChangeEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.CollectionChangeEventArgs" /> class.</summary>
		/// <param name="action">One of the <see cref="T:System.ComponentModel.CollectionChangeAction" /> values that specifies how the collection changed.</param>
		/// <param name="element">An <see cref="T:System.Object" /> that specifies the instance of the collection where the change occurred.</param>
		// Token: 0x06000463 RID: 1123 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000463")]
		[Address(RVA = "0x79D680", Offset = "0x79CA80", VA = "0x1079D680")]
		public CollectionChangeEventArgs(CollectionChangeAction action, object element)
		{
		}

		/// <summary>Gets an action that specifies how the collection changed.</summary>
		/// <returns>One of the <see cref="T:System.ComponentModel.CollectionChangeAction" /> values.</returns>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00003C90 File Offset: 0x00001E90
		[Token(Token = "0x17000097")]
		public virtual CollectionChangeAction Action
		{
			[Token(Token = "0x6000464")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return (CollectionChangeAction)0;
			}
		}

		/// <summary>Gets the instance of the collection with the change.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the instance of the collection with the change, or <see langword="null" /> if you refresh the collection.</returns>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000098")]
		public virtual object Element
		{
			[Token(Token = "0x6000465")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000342 RID: 834
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000342")]
		private CollectionChangeAction action;

		// Token: 0x04000343 RID: 835
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000343")]
		private object element;
	}
}
