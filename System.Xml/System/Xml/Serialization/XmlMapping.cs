using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Supports mappings between .NET Framework types and XML Schema data types. </summary>
	// Token: 0x0200012B RID: 299
	[Token(Token = "0x200012B")]
	public abstract class XmlMapping
	{
		// Token: 0x06000D1C RID: 3356 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D1C")]
		[Address(RVA = "0x973AC0", Offset = "0x972EC0", VA = "0x10973AC0")]
		internal XmlMapping(string elementName, string ns)
		{
		}

		/// <summary>Get the name of the mapped element.</summary>
		/// <returns>The name of the mapped element.</returns>
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700038B")]
		public string ElementName
		{
			[Token(Token = "0x6000D1D")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the namespace of the mapped element.</summary>
		/// <returns>The namespace of the mapped element.</returns>
		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700038C")]
		public string Namespace
		{
			[Token(Token = "0x6000D1E")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the key used to look up the mapping.</summary>
		/// <param name="key">A <see cref="T:System.String" /> that contains the lookup key.</param>
		// Token: 0x06000D1F RID: 3359 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D1F")]
		[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
		public void SetKey(string key)
		{
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700038D")]
		internal ObjectMap ObjectMap
		{
			[Token(Token = "0x6000D20")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D21")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700038E")]
		internal ArrayList RelatedMaps
		{
			[Token(Token = "0x6000D22")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D23")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x00006D38 File Offset: 0x00004F38
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700038F")]
		internal SerializationFormat Format
		{
			[Token(Token = "0x6000D24")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return SerializationFormat.Encoded;
			}
			[Token(Token = "0x6000D25")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000390")]
		internal SerializationSource Source
		{
			[Token(Token = "0x6000D26")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x040006E7 RID: 1767
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006E7")]
		private ObjectMap map;

		// Token: 0x040006E8 RID: 1768
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006E8")]
		private ArrayList relatedMaps;

		// Token: 0x040006E9 RID: 1769
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006E9")]
		private SerializationFormat format;

		// Token: 0x040006EA RID: 1770
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40006EA")]
		private SerializationSource source;

		// Token: 0x040006EB RID: 1771
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006EB")]
		internal string _elementName;

		// Token: 0x040006EC RID: 1772
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40006EC")]
		internal string _namespace;

		// Token: 0x040006ED RID: 1773
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006ED")]
		private string key;
	}
}
