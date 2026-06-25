using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents an ordered collection of nodes.</summary>
	// Token: 0x020000BF RID: 191
	[Token(Token = "0x20000BF")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x43FB0", Offset = "0x433B0")]
	public abstract class XmlNodeList : IEnumerable, IDisposable
	{
		/// <summary>Retrieves a node at the given index.</summary>
		/// <param name="index">The zero-based index into the list of nodes.</param>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> with the specified index in the collection. If <paramref name="index" /> is greater than or equal to the number of nodes in the list, this returns <see langword="null" />.</returns>
		// Token: 0x060009B6 RID: 2486
		[Token(Token = "0x60009B6")]
		[Address(Slot = "6")]
		public abstract XmlNode Item(int index);

		/// <summary>Gets the number of nodes in the <see langword="XmlNodeList" />.</summary>
		/// <returns>The number of nodes in the <see langword="XmlNodeList" />.</returns>
		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060009B7 RID: 2487
		[Token(Token = "0x170002B7")]
		public abstract int Count { [Token(Token = "0x60009B7")] [Address(Slot = "7")] get; }

		/// <summary>Gets an enumerator that iterates through the collection of nodes.</summary>
		/// <returns>An enumerator used to iterate through the collection of nodes.</returns>
		// Token: 0x060009B8 RID: 2488
		[Token(Token = "0x60009B8")]
		[Address(Slot = "8")]
		public abstract IEnumerator GetEnumerator();

		/// <summary>Gets a node at the given index.</summary>
		/// <param name="i">The zero-based index into the list of nodes.</param>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> with the specified index in the collection. If index is greater than or equal to the number of nodes in the list, this returns <see langword="null" />.</returns>
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002B8")]
		public virtual XmlNode ItemOf
		{
			[Token(Token = "0x60009B9")]
			[Address(RVA = "0x5BCB60", Offset = "0x5BBF60", VA = "0x105BCB60", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Xml.XmlNodeList" /> class.</summary>
		// Token: 0x060009BA RID: 2490 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009BA")]
		[Address(RVA = "0x4508D0", Offset = "0x44FCD0", VA = "0x104508D0", Slot = "5")]
		void IDisposable.Dispose()
		{
		}

		/// <summary>Disposes resources in the node list privately.</summary>
		// Token: 0x060009BB RID: 2491 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009BB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		protected virtual void PrivateDisposeNodeList()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlNodeList" /> class.</summary>
		// Token: 0x060009BC RID: 2492 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009BC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected XmlNodeList()
		{
		}
	}
}
