using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Abstract class for that is the base class for all particle types (e.g. <see cref="T:System.Xml.Schema.XmlSchemaAny" />).</summary>
	// Token: 0x0200024E RID: 590
	[Token(Token = "0x200024E")]
	public abstract class XmlSchemaParticle : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the number as a string value. The minimum number of times the particle can occur.</summary>
		/// <returns>The number as a string value. <see langword="String.Empty" /> indicates that <see langword="MinOccurs" /> is equal to the default value. The default is a null reference.</returns>
		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700066B")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x52E20", Offset = "0x52220")]
		public string MinOccursString
		{
			[Token(Token = "0x60016CB")]
			[Address(RVA = "0x4B25E0", Offset = "0x4B19E0", VA = "0x104B25E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60016CC")]
			[Address(RVA = "0x4B2A40", Offset = "0x4B1E40", VA = "0x104B2A40")]
			set
			{
			}
		}

		/// <summary>Gets or sets the number as a string value. Maximum number of times the particle can occur.</summary>
		/// <returns>The number as a string value. <see langword="String.Empty" /> indicates that <see langword="MaxOccurs" /> is equal to the default value. The default is a null reference.</returns>
		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060016CE RID: 5838 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700066C")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x54010", Offset = "0x53410")]
		public string MaxOccursString
		{
			[Token(Token = "0x60016CD")]
			[Address(RVA = "0x4B24F0", Offset = "0x4B18F0", VA = "0x104B24F0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60016CE")]
			[Address(RVA = "0x4B26B0", Offset = "0x4B1AB0", VA = "0x104B26B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the minimum number of times the particle can occur.</summary>
		/// <returns>The minimum number of times the particle can occur. The default is 1.</returns>
		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x00009BA0 File Offset: 0x00007DA0
		// (set) Token: 0x060016D0 RID: 5840 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700066D")]
		[XmlIgnore]
		public decimal MinOccurs
		{
			[Token(Token = "0x60016CF")]
			[Address(RVA = "0x4B2660", Offset = "0x4B1A60", VA = "0x104B2660")]
			get
			{
				return 0m;
			}
			[Token(Token = "0x60016D0")]
			[Address(RVA = "0x4B2B80", Offset = "0x4B1F80", VA = "0x104B2B80")]
			set
			{
			}
		}

		/// <summary>Gets or sets the maximum number of times the particle can occur.</summary>
		/// <returns>The maximum number of times the particle can occur. The default is 1.</returns>
		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x00009BB8 File Offset: 0x00007DB8
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700066E")]
		[XmlIgnore]
		public decimal MaxOccurs
		{
			[Token(Token = "0x60016D1")]
			[Address(RVA = "0x1A2880", Offset = "0x1A1C80", VA = "0x101A2880")]
			get
			{
				return 0m;
			}
			[Token(Token = "0x60016D2")]
			[Address(RVA = "0x4B28B0", Offset = "0x4B1CB0", VA = "0x104B28B0")]
			set
			{
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x00009BD0 File Offset: 0x00007DD0
		[Token(Token = "0x1700066F")]
		internal virtual bool IsEmpty
		{
			[Token(Token = "0x60016D3")]
			[Address(RVA = "0x4B2470", Offset = "0x4B1870", VA = "0x104B2470", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060016D4 RID: 5844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000670")]
		internal virtual string NameString
		{
			[Token(Token = "0x60016D4")]
			[Address(RVA = "0x4B2680", Offset = "0x4B1A80", VA = "0x104B2680", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016D5")]
		[Address(RVA = "0x4B2250", Offset = "0x4B1650", VA = "0x104B2250")]
		internal XmlQualifiedName GetQualifiedName()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaParticle" /> class.</summary>
		// Token: 0x060016D6 RID: 5846 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016D6")]
		[Address(RVA = "0x4B23F0", Offset = "0x4B17F0", VA = "0x104B23F0")]
		protected XmlSchemaParticle()
		{
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60016D7")]
		[Address(RVA = "0x4B2360", Offset = "0x4B1760", VA = "0x104B2360")]
		static XmlSchemaParticle()
		{
		}

		// Token: 0x04000C61 RID: 3169
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C61")]
		private decimal minOccurs;

		// Token: 0x04000C62 RID: 3170
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C62")]
		private decimal maxOccurs;

		// Token: 0x04000C63 RID: 3171
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000C63")]
		private XmlSchemaParticle.Occurs flags;

		// Token: 0x04000C64 RID: 3172
		[Token(Token = "0x4000C64")]
		internal static readonly XmlSchemaParticle Empty;

		// Token: 0x0200024F RID: 591
		[Token(Token = "0x200024F")]
		[Flags]
		private enum Occurs
		{
			// Token: 0x04000C66 RID: 3174
			[Token(Token = "0x4000C66")]
			None = 0,
			// Token: 0x04000C67 RID: 3175
			[Token(Token = "0x4000C67")]
			Min = 1,
			// Token: 0x04000C68 RID: 3176
			[Token(Token = "0x4000C68")]
			Max = 2
		}

		// Token: 0x02000250 RID: 592
		[Token(Token = "0x2000250")]
		private class EmptyParticle : XmlSchemaParticle
		{
			// Token: 0x17000671 RID: 1649
			// (get) Token: 0x060016D8 RID: 5848 RVA: 0x00009BE8 File Offset: 0x00007DE8
			[Token(Token = "0x17000671")]
			internal override bool IsEmpty
			{
				[Token(Token = "0x60016D8")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "14")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x060016D9 RID: 5849 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60016D9")]
			[Address(RVA = "0x4A2280", Offset = "0x4A1680", VA = "0x104A2280")]
			public EmptyParticle()
			{
			}
		}
	}
}
