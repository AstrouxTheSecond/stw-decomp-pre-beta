using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using MS.Internal.Xml.Linq.ComponentModel;

namespace System.Xml.Linq
{
	/// <summary>Represents an XML element.  See XElement Class Overview and the Remarks section on this page for usage information and examples.</summary>
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000F")]
	[Attribute(Name = "XmlTypeConvertorAttribute", RVA = "0x45FD0", Offset = "0x453D0")]
	[TypeDescriptionProvider(typeof(XTypeDescriptionProvider<XElement>))]
	public class XElement : XContainer
	{
		/// <summary>Gets a value indicating whether this element has at least one attribute.</summary>
		/// <returns>
		///   <see langword="true" /> if this element has at least one attribute; otherwise <see langword="false" />.</returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x17000011")]
		public bool HasAttributes
		{
			[Token(Token = "0x600004F")]
			[Address(RVA = "0x7458E0", Offset = "0x744CE0", VA = "0x107458E0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether this element contains no content.</summary>
		/// <returns>
		///   <see langword="true" /> if this element contains no content; otherwise <see langword="false" />.</returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x17000012")]
		public bool IsEmpty
		{
			[Token(Token = "0x6000050")]
			[Address(RVA = "0x93F6C0", Offset = "0x93EAC0", VA = "0x1093F6C0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the name of this element.</summary>
		/// <returns>An <see cref="T:System.Xml.Linq.XName" /> that contains the name of this element.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000013")]
		public XName Name
		{
			[Token(Token = "0x6000051")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the node type for this node.</summary>
		/// <returns>The node type. For <see cref="T:System.Xml.Linq.XElement" /> objects, this value is <see cref="F:System.Xml.XmlNodeType.Element" />.</returns>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x17000014")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000052")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "6")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Gets or sets the concatenated text contents of this element.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains all of the text content of this element. If there are multiple text nodes, they will be concatenated.</returns>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000015")]
		public string Value
		{
			[Token(Token = "0x6000053")]
			[Address(RVA = "0x1049E70", Offset = "0x1049270", VA = "0x11049E70")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a collection of attributes of this element.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> of <see cref="T:System.Xml.Linq.XAttribute" /> of attributes of this element.</returns>
		// Token: 0x06000054 RID: 84 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x1049A80", Offset = "0x1048E80", VA = "0x11049A80")]
		public IEnumerable<XAttribute> Attributes()
		{
			return null;
		}

		/// <summary>Gets the prefix associated with a namespace for this <see cref="T:System.Xml.Linq.XElement" />.</summary>
		/// <param name="ns">An <see cref="T:System.Xml.Linq.XNamespace" /> to look up.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the namespace prefix.</returns>
		// Token: 0x06000055 RID: 85 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x1049BF0", Offset = "0x1048FF0", VA = "0x11049BF0")]
		public string GetPrefixOfNamespace(XNamespace ns)
		{
			return null;
		}

		/// <summary>Write this element to an <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="writer">An <see cref="T:System.Xml.XmlWriter" /> into which this method will write.</param>
		// Token: 0x06000056 RID: 86 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x1049DE0", Offset = "0x10491E0", VA = "0x11049DE0", Slot = "7")]
		public override void WriteTo(XmlWriter writer)
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x1049AE0", Offset = "0x1048EE0", VA = "0x11049AE0")]
		private IEnumerable<XAttribute> GetAttributes(XName name)
		{
			return null;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x1049B40", Offset = "0x1048F40", VA = "0x11049B40")]
		private string GetNamespaceOfPrefixInScope(string prefix, XElement outOfScope)
		{
			return null;
		}

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000020")]
		internal XName name;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000021")]
		internal XAttribute lastAttr;

		// Token: 0x02000010 RID: 16
		[Token(Token = "0x2000010")]
		[CompilerGenerated]
		private sealed class <GetAttributes>d__105 : IEnumerable<XAttribute>, IEnumerable, IEnumerator<XAttribute>, IDisposable, IEnumerator
		{
			// Token: 0x06000059 RID: 89 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000059")]
			[Address(RVA = "0x436EC0", Offset = "0x4362C0", VA = "0x10436EC0")]
			[DebuggerHidden]
			public <GetAttributes>d__105(int <>1__state)
			{
			}

			// Token: 0x0600005A RID: 90 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600005A")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600005B RID: 91 RVA: 0x00002250 File Offset: 0x00000450
			[Token(Token = "0x600005B")]
			[Address(RVA = "0x1048730", Offset = "0x1047B30", VA = "0x11048730", Slot = "8")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x0600005C RID: 92 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000016")]
			XAttribute IEnumerator<XAttribute>.Current
			{
				[Token(Token = "0x600005C")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "6")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600005D RID: 93 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600005D")]
			[Address(RVA = "0x1048840", Offset = "0x1047C40", VA = "0x11048840", Slot = "10")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x0600005E RID: 94 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000017")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600005E")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "9")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600005F RID: 95 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600005F")]
			[Address(RVA = "0x10487B0", Offset = "0x1047BB0", VA = "0x110487B0", Slot = "4")]
			[DebuggerHidden]
			IEnumerator<XAttribute> IEnumerable<XAttribute>.GetEnumerator()
			{
				return null;
			}

			// Token: 0x06000060 RID: 96 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000060")]
			[Address(RVA = "0x10487B0", Offset = "0x1047BB0", VA = "0x110487B0", Slot = "5")]
			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x04000022 RID: 34
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000022")]
			private int <>1__state;

			// Token: 0x04000023 RID: 35
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000023")]
			private XAttribute <>2__current;

			// Token: 0x04000024 RID: 36
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000024")]
			private int <>l__initialThreadId;

			// Token: 0x04000025 RID: 37
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000025")]
			public XElement <>4__this;

			// Token: 0x04000026 RID: 38
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000026")]
			private XAttribute <a>5__1;

			// Token: 0x04000027 RID: 39
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000027")]
			private XName name;

			// Token: 0x04000028 RID: 40
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000028")]
			public XName <>3__name;
		}
	}
}
