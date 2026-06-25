using System;
using System.Xml;
using Cpp2IlInjected;

namespace System.Configuration
{
	/// <summary>Provides a wrapper type definition for configuration sections that are not handled by the <see cref="N:System.Configuration" /> types.</summary>
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	public sealed class IgnoreSection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IgnoreSection" /> class.</summary>
		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1072300", Offset = "0x1071700", VA = "0x11072300")]
		public IgnoreSection()
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000002")]
		protected internal override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x600000B")]
			[Address(RVA = "0x1072330", Offset = "0x1071730", VA = "0x11072330", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1072210", Offset = "0x1071610", VA = "0x11072210", Slot = "8")]
		protected internal override void DeserializeSection(XmlReader xmlReader)
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1072240", Offset = "0x1071640", VA = "0x11072240", Slot = "5")]
		protected internal override bool IsModified()
		{
			return default(bool);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x10722A0", Offset = "0x10716A0", VA = "0x110722A0", Slot = "6")]
		protected internal override void Reset(ConfigurationElement parentSection)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1072270", Offset = "0x1071670", VA = "0x11072270", Slot = "7")]
		protected internal override void ResetModified()
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x10722D0", Offset = "0x10716D0", VA = "0x110722D0", Slot = "9")]
		protected internal override string SerializeSection(ConfigurationElement parentSection, string name, ConfigurationSaveMode saveMode)
		{
			return null;
		}
	}
}
