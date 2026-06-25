using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents a collection of nodes that can be accessed by name or index.</summary>
	// Token: 0x020000B9 RID: 185
	[Token(Token = "0x20000B9")]
	public class XmlNamedNodeMap : IEnumerable
	{
		// Token: 0x0600095E RID: 2398 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600095E")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal XmlNamedNodeMap(XmlNode parent)
		{
		}

		/// <summary>Retrieves an <see cref="T:System.Xml.XmlNode" /> specified by name.</summary>
		/// <param name="name">The qualified name of the node to retrieve. It is matched against the <see cref="P:System.Xml.XmlNode.Name" /> property of the matching node.</param>
		/// <returns>An <see langword="XmlNode" /> with the specified name or <see langword="null" /> if a matching node is not found.</returns>
		// Token: 0x0600095F RID: 2399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600095F")]
		[Address(RVA = "0x5BBAA0", Offset = "0x5BAEA0", VA = "0x105BBAA0", Slot = "5")]
		public virtual XmlNode GetNamedItem(string name)
		{
			return null;
		}

		/// <summary>Adds an <see cref="T:System.Xml.XmlNode" /> using its <see cref="P:System.Xml.XmlNode.Name" /> property.</summary>
		/// <param name="node">An <see langword="XmlNode" /> to store in the <see langword="XmlNamedNodeMap" />. If a node with that name is already present in the map, it is replaced by the new one.</param>
		/// <returns>If the <paramref name="node" /> replaces an existing node with the same name, the old node is returned; otherwise, <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="node" /> was created from a different <see cref="T:System.Xml.XmlDocument" /> than the one that created the <see langword="XmlNamedNodeMap" />; or the <see langword="XmlNamedNodeMap" /> is read-only.</exception>
		// Token: 0x06000960 RID: 2400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000960")]
		[Address(RVA = "0x5BBEB0", Offset = "0x5BB2B0", VA = "0x105BBEB0", Slot = "6")]
		public virtual XmlNode SetNamedItem(XmlNode node)
		{
			return null;
		}

		/// <summary>Gets the number of nodes in the <see langword="XmlNamedNodeMap" />.</summary>
		/// <returns>The number of nodes.</returns>
		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x00005418 File Offset: 0x00003618
		[Token(Token = "0x17000299")]
		public virtual int Count
		{
			[Token(Token = "0x6000961")]
			[Address(RVA = "0x5BC030", Offset = "0x5BB430", VA = "0x105BC030", Slot = "7")]
			get
			{
				return 0;
			}
		}

		/// <summary>Provides support for the "foreach" style iteration over the collection of nodes in the <see langword="XmlNamedNodeMap" />.</summary>
		/// <returns>An enumerator object.</returns>
		// Token: 0x06000962 RID: 2402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000962")]
		[Address(RVA = "0x5BBA80", Offset = "0x5BAE80", VA = "0x105BBA80", Slot = "8")]
		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00005430 File Offset: 0x00003630
		[Token(Token = "0x6000963")]
		[Address(RVA = "0x5BB8A0", Offset = "0x5BACA0", VA = "0x105BB8A0")]
		internal int FindNodeOffset(string name)
		{
			return 0;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00005448 File Offset: 0x00003648
		[Token(Token = "0x6000964")]
		[Address(RVA = "0x5BB980", Offset = "0x5BAD80", VA = "0x105BB980")]
		internal int FindNodeOffset(string localName, string namespaceURI)
		{
			return 0;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000965")]
		[Address(RVA = "0x5BB750", Offset = "0x5BAB50", VA = "0x105BB750", Slot = "9")]
		internal virtual XmlNode AddNode(XmlNode node)
		{
			return null;
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000966")]
		[Address(RVA = "0x5BB6B0", Offset = "0x5BAAB0", VA = "0x105BB6B0", Slot = "10")]
		internal virtual XmlNode AddNodeForLoad(XmlNode node, XmlDocument doc)
		{
			return null;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000967")]
		[Address(RVA = "0x5BBD40", Offset = "0x5BB140", VA = "0x105BBD40", Slot = "11")]
		internal virtual XmlNode RemoveNodeAt(int i)
		{
			return null;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000968")]
		[Address(RVA = "0x5BBE70", Offset = "0x5BB270", VA = "0x105BBE70")]
		internal XmlNode ReplaceNodeAt(int i, XmlNode node)
		{
			return null;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000969")]
		[Address(RVA = "0x5BBBE0", Offset = "0x5BAFE0", VA = "0x105BBBE0", Slot = "12")]
		internal virtual XmlNode InsertNodeAt(int i, XmlNode node)
		{
			return null;
		}

		// Token: 0x04000534 RID: 1332
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000534")]
		internal XmlNode parent;

		// Token: 0x04000535 RID: 1333
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000535")]
		internal XmlNamedNodeMap.SmallXmlNodeList nodes;

		// Token: 0x020000BA RID: 186
		[Token(Token = "0x20000BA")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		internal struct SmallXmlNodeList
		{
			// Token: 0x1700029A RID: 666
			// (get) Token: 0x0600096A RID: 2410 RVA: 0x00005460 File Offset: 0x00003660
			[Token(Token = "0x1700029A")]
			public int Count
			{
				[Token(Token = "0x600096A")]
				[Address(RVA = "0x5AC780", Offset = "0x5ABB80", VA = "0x105AC780")]
				get
				{
					return 0;
				}
			}

			// Token: 0x1700029B RID: 667
			// (get) Token: 0x0600096B RID: 2411 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700029B")]
			public object Item
			{
				[Token(Token = "0x600096B")]
				[Address(RVA = "0x5AC7F0", Offset = "0x5ABBF0", VA = "0x105AC7F0")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600096C RID: 2412 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600096C")]
			[Address(RVA = "0x5AC3B0", Offset = "0x5AB7B0", VA = "0x105AC3B0")]
			public void Add(object value)
			{
			}

			// Token: 0x0600096D RID: 2413 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600096D")]
			[Address(RVA = "0x5AC6D0", Offset = "0x5ABAD0", VA = "0x105AC6D0")]
			public void RemoveAt(int index)
			{
			}

			// Token: 0x0600096E RID: 2414 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600096E")]
			[Address(RVA = "0x5AC570", Offset = "0x5AB970", VA = "0x105AC570")]
			public void Insert(int index, object value)
			{
			}

			// Token: 0x0600096F RID: 2415 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600096F")]
			[Address(RVA = "0x5AC4B0", Offset = "0x5AB8B0", VA = "0x105AC4B0")]
			public IEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x04000536 RID: 1334
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000536")]
			private object field;

			// Token: 0x020000BB RID: 187
			[Token(Token = "0x20000BB")]
			private class SingleObjectEnumerator : IEnumerator
			{
				// Token: 0x06000970 RID: 2416 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000970")]
				[Address(RVA = "0x5AC320", Offset = "0x5AB720", VA = "0x105AC320")]
				public SingleObjectEnumerator(object value)
				{
				}

				// Token: 0x1700029C RID: 668
				// (get) Token: 0x06000971 RID: 2417 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x1700029C")]
				public object Current
				{
					[Token(Token = "0x6000971")]
					[Address(RVA = "0x5AC350", Offset = "0x5AB750", VA = "0x105AC350", Slot = "5")]
					get
					{
						return null;
					}
				}

				// Token: 0x06000972 RID: 2418 RVA: 0x00005478 File Offset: 0x00003678
				[Token(Token = "0x6000972")]
				[Address(RVA = "0x5AC2F0", Offset = "0x5AB6F0", VA = "0x105AC2F0", Slot = "4")]
				public bool MoveNext()
				{
					return default(bool);
				}

				// Token: 0x06000973 RID: 2419 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000973")]
				[Address(RVA = "0x548150", Offset = "0x547550", VA = "0x10548150", Slot = "6")]
				public void Reset()
				{
				}

				// Token: 0x04000537 RID: 1335
				[FieldOffset(Offset = "0x8")]
				[Token(Token = "0x4000537")]
				private object loneValue;

				// Token: 0x04000538 RID: 1336
				[FieldOffset(Offset = "0xC")]
				[Token(Token = "0x4000538")]
				private int position;
			}
		}
	}
}
