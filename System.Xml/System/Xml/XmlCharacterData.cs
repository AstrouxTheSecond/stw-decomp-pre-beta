using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Provides text manipulation methods that are used by several classes.</summary>
	// Token: 0x020000A8 RID: 168
	[Token(Token = "0x20000A8")]
	public abstract class XmlCharacterData : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlCharacterData" /> class.</summary>
		/// <param name="data">String that contains character data to be added to document.</param>
		/// <param name="doc">
		///       <see cref="T:System.Xml.XmlDocument" /> to contain character data.</param>
		// Token: 0x0600082A RID: 2090 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600082A")]
		[Address(RVA = "0x384D70", Offset = "0x384170", VA = "0x10384D70")]
		protected internal XmlCharacterData(string data, XmlDocument doc)
		{
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The value of the node.</returns>
		/// <exception cref="T:System.ArgumentException">Node is read-only. </exception>
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700021F")]
		public override string Value
		{
			[Token(Token = "0x600082B")]
			[Address(RVA = "0x1F4D90", Offset = "0x1F4190", VA = "0x101F4D90", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x600082C")]
			[Address(RVA = "0x3859B0", Offset = "0x384DB0", VA = "0x103859B0", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Gets or sets the concatenated values of the node and all the children of the node.</summary>
		/// <returns>The concatenated values of the node and all the children of the node.</returns>
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600082E RID: 2094 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000220")]
		public override string InnerText
		{
			[Token(Token = "0x600082D")]
			[Address(RVA = "0x37D6F0", Offset = "0x37CAF0", VA = "0x1037D6F0", Slot = "38")]
			get
			{
				return null;
			}
			[Token(Token = "0x600082E")]
			[Address(RVA = "0x385990", Offset = "0x384D90", VA = "0x10385990", Slot = "39")]
			set
			{
			}
		}

		/// <summary>Contains the data of the node.</summary>
		/// <returns>The data of the node.</returns>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000221")]
		public virtual string Data
		{
			[Token(Token = "0x600082F")]
			[Address(RVA = "0x3858D0", Offset = "0x384CD0", VA = "0x103858D0", Slot = "55")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000830")]
			[Address(RVA = "0x385910", Offset = "0x384D10", VA = "0x10385910", Slot = "56")]
			set
			{
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00004F38 File Offset: 0x00003138
		[Token(Token = "0x6000831")]
		[Address(RVA = "0x385860", Offset = "0x384C60", VA = "0x10385860")]
		internal bool CheckOnData(string data)
		{
			return default(bool);
		}

		// Token: 0x040004D6 RID: 1238
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004D6")]
		private string data;
	}
}
