using System;
using Cpp2IlInjected;

namespace System.Xml.XmlConfiguration
{
	/// <summary>Represents an XML reader section.</summary>
	// Token: 0x02000287 RID: 647
	[Token(Token = "0x2000287")]
	[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x4460", Offset = "0x3860")]
	public sealed class XmlReaderSection
	{
		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001A1A RID: 6682 RVA: 0x0000AE00 File Offset: 0x00009000
		[Token(Token = "0x170006D5")]
		internal static bool ProhibitDefaultUrlResolver
		{
			[Token(Token = "0x6001A1A")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A1B")]
		[Address(RVA = "0x390440", Offset = "0x38F840", VA = "0x10390440")]
		internal static XmlResolver CreateDefaultResolver()
		{
			return null;
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x0000AE18 File Offset: 0x00009018
		[Token(Token = "0x170006D6")]
		internal static bool CollapseWhiteSpaceIntoEmptyString
		{
			[Token(Token = "0x6001A1C")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
			get
			{
				return default(bool);
			}
		}
	}
}
