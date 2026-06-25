using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a node in a <see cref="T:System.Collections.Generic.LinkedList`1" />. This class cannot be inherited.</summary>
	/// <typeparam name="T">Specifies the element type of the linked list.</typeparam>
	// Token: 0x02000238 RID: 568
	[Token(Token = "0x2000238")]
	public sealed class LinkedListNode<T>
	{
		// Token: 0x06000DB6 RID: 3510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DB6")]
		[Address(RVA = "0xD2CDB0", Offset = "0xD2C1B0", VA = "0x10D2CDB0")]
		internal LinkedListNode(LinkedList<T> list, T value)
		{
		}

		/// <summary>Gets the next node in the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <returns>A reference to the next node in the <see cref="T:System.Collections.Generic.LinkedList`1" />, or <see langword="null" /> if the current node is the last element (<see cref="P:System.Collections.Generic.LinkedList`1.Last" />) of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</returns>
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002CA")]
		public LinkedListNode<T> Next
		{
			[Token(Token = "0x6000DB7")]
			[Address(RVA = "0xD2CDE0", Offset = "0xD2C1E0", VA = "0x10D2CDE0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value contained in the node.</summary>
		/// <returns>The value contained in the node.</returns>
		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002CB")]
		public T Value
		{
			[Token(Token = "0x6000DB8")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DB9")]
		[Address(RVA = "0xD2CD90", Offset = "0xD2C190", VA = "0x10D2CD90")]
		internal void Invalidate()
		{
		}

		// Token: 0x040009CD RID: 2509
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009CD")]
		internal LinkedList<T> list;

		// Token: 0x040009CE RID: 2510
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009CE")]
		internal LinkedListNode<T> next;

		// Token: 0x040009CF RID: 2511
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009CF")]
		internal LinkedListNode<T> prev;

		// Token: 0x040009D0 RID: 2512
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009D0")]
		internal T item;
	}
}
