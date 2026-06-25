using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Supports a simple iteration over a collection. This class cannot be inherited. </summary>
	// Token: 0x02000219 RID: 537
	[Token(Token = "0x2000219")]
	public sealed class XmlSchemaCollectionEnumerator : IEnumerator
	{
		// Token: 0x06001558 RID: 5464 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001558")]
		[Address(RVA = "0x4A3A50", Offset = "0x4A2E50", VA = "0x104A3A50")]
		internal XmlSchemaCollectionEnumerator(Hashtable collection)
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaCollectionEnumerator.System#Collections#IEnumerator#Reset" />.</summary>
		// Token: 0x06001559 RID: 5465 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001559")]
		[Address(RVA = "0x4A39F0", Offset = "0x4A2DF0", VA = "0x104A39F0", Slot = "6")]
		void IEnumerator.Reset()
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaCollectionEnumerator.MoveNext" />.</summary>
		/// <returns>Returns the next node.</returns>
		// Token: 0x0600155A RID: 5466 RVA: 0x000096C0 File Offset: 0x000078C0
		[Token(Token = "0x600155A")]
		[Address(RVA = "0x4A39A0", Offset = "0x4A2DA0", VA = "0x104A39A0", Slot = "4")]
		bool IEnumerator.MoveNext()
		{
			return default(bool);
		}

		/// <summary>Advances the enumerator to the next schema in the collection.</summary>
		/// <returns>
		///     <see langword="true" /> if the move was successful; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
		// Token: 0x0600155B RID: 5467 RVA: 0x000096D8 File Offset: 0x000078D8
		[Token(Token = "0x600155B")]
		[Address(RVA = "0x4A3950", Offset = "0x4A2D50", VA = "0x104A3950")]
		public bool MoveNext()
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.Schema.XmlSchemaCollectionEnumerator.Current" />.</summary>
		/// <returns>Returns the current node.</returns>
		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005DC")]
		object IEnumerator.Current
		{
			[Token(Token = "0x600155C")]
			[Address(RVA = "0x4A3A40", Offset = "0x4A2E40", VA = "0x104A3A40", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the current <see cref="T:System.Xml.Schema.XmlSchema" /> in the collection.</summary>
		/// <returns>The current <see langword="XmlSchema" /> in the collection.</returns>
		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005DD")]
		public XmlSchema Current
		{
			[Token(Token = "0x600155D")]
			[Address(RVA = "0x4A3B00", Offset = "0x4A2F00", VA = "0x104A3B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x0600155E RID: 5470 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005DE")]
		internal XmlSchemaCollectionNode CurrentNode
		{
			[Token(Token = "0x600155E")]
			[Address(RVA = "0x4A3A90", Offset = "0x4A2E90", VA = "0x104A3A90")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000BC1 RID: 3009
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BC1")]
		private IDictionaryEnumerator enumerator;
	}
}
