using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents an entity declaration, such as &lt;!ENTITY... &gt;.</summary>
	// Token: 0x020000B1 RID: 177
	[Token(Token = "0x20000B1")]
	public class XmlEntity : XmlNode
	{
		// Token: 0x060008FA RID: 2298 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008FA")]
		[Address(RVA = "0x5B4410", Offset = "0x5B3810", VA = "0x105B4410")]
		internal XmlEntity(string name, string strdata, string publicId, string systemId, string notationName, XmlDocument doc)
		{
		}

		/// <summary>Creates a duplicate of this node. Entity nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlEntity" /> object throws an exception.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself.</param>
		/// <returns>Returns a copy of the <see cref="T:System.Xml.XmlNode" /> from which the method is called.</returns>
		/// <exception cref="T:System.InvalidOperationException">Entity nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlEntity" /> object throws an exception.</exception>
		// Token: 0x060008FB RID: 2299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008FB")]
		[Address(RVA = "0x5B4370", Offset = "0x5B3770", VA = "0x105B4370", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is read-only; otherwise <see langword="false" />.Because <see langword="XmlEntity" /> nodes are read-only, this property always returns <see langword="true" />.</returns>
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x00005268 File Offset: 0x00003468
		[Token(Token = "0x1700026F")]
		public override bool IsReadOnly
		{
			[Token(Token = "0x60008FC")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "37")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the name of the node.</summary>
		/// <returns>The name of the entity.</returns>
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000270")]
		public override string Name
		{
			[Token(Token = "0x60008FD")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the node without the namespace prefix.</summary>
		/// <returns>For <see langword="XmlEntity" /> nodes, this property returns the name of the entity.</returns>
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000271")]
		public override string LocalName
		{
			[Token(Token = "0x60008FE")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the concatenated values of the entity node and all its children.</summary>
		/// <returns>The concatenated values of the node and all its children.</returns>
		/// <exception cref="T:System.InvalidOperationException">Attempting to set the property. </exception>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000272")]
		public override string InnerText
		{
			[Token(Token = "0x60008FF")]
			[Address(RVA = "0x5AF270", Offset = "0x5AE670", VA = "0x105AF270", Slot = "38")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000900")]
			[Address(RVA = "0x5B45A0", Offset = "0x5B39A0", VA = "0x105B45A0", Slot = "39")]
			set
			{
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00005280 File Offset: 0x00003480
		[Token(Token = "0x17000273")]
		internal override bool IsContainer
		{
			[Token(Token = "0x6000901")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "18")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000274")]
		internal override XmlLinkedNode LastNode
		{
			[Token(Token = "0x6000902")]
			[Address(RVA = "0x5B44D0", Offset = "0x5B38D0", VA = "0x105B44D0", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000903")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160", Slot = "20")]
			set
			{
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00005298 File Offset: 0x00003498
		[Token(Token = "0x6000904")]
		[Address(RVA = "0x5B43D0", Offset = "0x5B37D0", VA = "0x105B43D0", Slot = "27")]
		internal override bool IsValidChildType(XmlNodeType type)
		{
			return default(bool);
		}

		/// <summary>Gets the type of the node.</summary>
		/// <returns>The node type. For <see langword="XmlEntity" /> nodes, the value is XmlNodeType.Entity.</returns>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x000052B0 File Offset: 0x000034B0
		[Token(Token = "0x17000275")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000905")]
			[Address(RVA = "0x5B4590", Offset = "0x5B3990", VA = "0x105B4590", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Gets the value of the system identifier on the entity declaration.</summary>
		/// <returns>The system identifier on the entity. If there is no system identifier, <see langword="null" /> is returned.</returns>
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000276")]
		public string SystemId
		{
			[Token(Token = "0x6000906")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the markup representing the children of this node.</summary>
		/// <returns>For <see langword="XmlEntity" /> nodes, String.Empty is returned.</returns>
		/// <exception cref="T:System.InvalidOperationException">Attempting to set the property. </exception>
		// Token: 0x17000277 RID: 631
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000277")]
		public override string InnerXml
		{
			[Token(Token = "0x6000907")]
			[Address(RVA = "0x5B4600", Offset = "0x5B3A00", VA = "0x105B4600", Slot = "40")]
			set
			{
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />. For <see langword="XmlEntity" /> nodes, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000908 RID: 2312 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000908")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. For <see langword="XmlEntity" /> nodes, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000909 RID: 2313 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000909")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		/// <summary>Gets the base Uniform Resource Identifier (URI) of the current node.</summary>
		/// <returns>The location from which the node was loaded.</returns>
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000278")]
		public override string BaseURI
		{
			[Token(Token = "0x600090A")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "42")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600090B")]
		[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
		internal void SetBaseURI(string inBaseURI)
		{
		}

		// Token: 0x04000516 RID: 1302
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000516")]
		private string publicId;

		// Token: 0x04000517 RID: 1303
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000517")]
		private string systemId;

		// Token: 0x04000518 RID: 1304
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000518")]
		private string notationName;

		// Token: 0x04000519 RID: 1305
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000519")]
		private string name;

		// Token: 0x0400051A RID: 1306
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400051A")]
		private string unparsedReplacementStr;

		// Token: 0x0400051B RID: 1307
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400051B")]
		private string baseURI;

		// Token: 0x0400051C RID: 1308
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400051C")]
		private XmlLinkedNode lastChild;

		// Token: 0x0400051D RID: 1309
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400051D")]
		private bool childrenFoliating;
	}
}
