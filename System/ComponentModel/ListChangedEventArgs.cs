using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.IBindingList.ListChanged" /> event.</summary>
	// Token: 0x020000F3 RID: 243
	[Token(Token = "0x20000F3")]
	public class ListChangedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ListChangedEventArgs" /> class given the type of change and the index of the affected item.</summary>
		/// <param name="listChangedType">A <see cref="T:System.ComponentModel.ListChangedType" /> value indicating the type of change.</param>
		/// <param name="newIndex">The index of the item that was added, changed, or removed.</param>
		// Token: 0x06000523 RID: 1315 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000523")]
		[Address(RVA = "0x7A4000", Offset = "0x7A3400", VA = "0x107A4000")]
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ListChangedEventArgs" /> class given the type of change, the index of the affected item, and a <see cref="T:System.ComponentModel.PropertyDescriptor" /> describing the affected item.</summary>
		/// <param name="listChangedType">A <see cref="T:System.ComponentModel.ListChangedType" /> value indicating the type of change.</param>
		/// <param name="newIndex">The index of the item that was added or changed.</param>
		/// <param name="propDesc">The <see cref="T:System.ComponentModel.PropertyDescriptor" /> describing the item.</param>
		// Token: 0x06000524 RID: 1316 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000524")]
		[Address(RVA = "0x7A3F80", Offset = "0x7A3380", VA = "0x107A3F80")]
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, PropertyDescriptor propDesc)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ListChangedEventArgs" /> class given the type of change and the <see cref="T:System.ComponentModel.PropertyDescriptor" /> affected.</summary>
		/// <param name="listChangedType">A <see cref="T:System.ComponentModel.ListChangedType" /> value indicating the type of change.</param>
		/// <param name="propDesc">The <see cref="T:System.ComponentModel.PropertyDescriptor" /> that was added, removed, or changed.</param>
		// Token: 0x06000525 RID: 1317 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000525")]
		[Address(RVA = "0x7A3F20", Offset = "0x7A3320", VA = "0x107A3F20")]
		public ListChangedEventArgs(ListChangedType listChangedType, PropertyDescriptor propDesc)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ListChangedEventArgs" /> class given the type of change and the old and new index of the item that was moved.</summary>
		/// <param name="listChangedType">A <see cref="T:System.ComponentModel.ListChangedType" /> value indicating the type of change.</param>
		/// <param name="newIndex">The new index of the item that was moved.</param>
		/// <param name="oldIndex">The old index of the item that was moved.</param>
		// Token: 0x06000526 RID: 1318 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000526")]
		[Address(RVA = "0x7A3EB0", Offset = "0x7A32B0", VA = "0x107A3EB0")]
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, int oldIndex)
		{
		}

		/// <summary>Gets the type of change.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.ListChangedType" /> value indicating the type of change.</returns>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x000041B8 File Offset: 0x000023B8
		[Token(Token = "0x170000C3")]
		public ListChangedType ListChangedType
		{
			[Token(Token = "0x6000527")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return ListChangedType.Reset;
			}
		}

		/// <summary>Gets the index of the item affected by the change.</summary>
		/// <returns>The index of the affected by the change.</returns>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x000041D0 File Offset: 0x000023D0
		[Token(Token = "0x170000C4")]
		public int NewIndex
		{
			[Token(Token = "0x6000528")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the old index of an item that has been moved.</summary>
		/// <returns>The old index of the moved item.</returns>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x000041E8 File Offset: 0x000023E8
		[Token(Token = "0x170000C5")]
		public int OldIndex
		{
			[Token(Token = "0x6000529")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000386 RID: 902
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000386")]
		private ListChangedType listChangedType;

		// Token: 0x04000387 RID: 903
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000387")]
		private int newIndex;

		// Token: 0x04000388 RID: 904
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000388")]
		private int oldIndex;

		// Token: 0x04000389 RID: 905
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000389")]
		private PropertyDescriptor propDesc;
	}
}
