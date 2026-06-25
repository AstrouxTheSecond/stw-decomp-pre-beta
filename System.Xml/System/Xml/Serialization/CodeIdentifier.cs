using System;
using Cpp2IlInjected;
using Microsoft.CSharp;

namespace System.Xml.Serialization
{
	/// <summary>Provides static methods to convert input text into names for code entities.</summary>
	// Token: 0x02000106 RID: 262
	[Token(Token = "0x2000106")]
	public class CodeIdentifier
	{
		/// <summary>Produces a Pascal-case string from an input string. </summary>
		/// <param name="identifier">The name of a code entity, such as a method parameter, typically taken from an XML element or attribute name.</param>
		/// <returns>A Pascal-case version of the parameter string.</returns>
		// Token: 0x06000C66 RID: 3174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C66")]
		[Address(RVA = "0x5080F0", Offset = "0x5074F0", VA = "0x105080F0")]
		public static string MakePascal(string identifier)
		{
			return null;
		}

		/// <summary>Produces a valid code entity name from an input string. </summary>
		/// <param name="identifier">The name of a code entity, such as a method parameter, typically taken from an XML element or attribute name.</param>
		/// <returns>A string that can be used as a code identifier, such as the name of a method parameter.</returns>
		// Token: 0x06000C67 RID: 3175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C67")]
		[Address(RVA = "0x5083B0", Offset = "0x5077B0", VA = "0x105083B0")]
		public static string MakeValid(string identifier)
		{
			return null;
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x000069C0 File Offset: 0x00004BC0
		[Token(Token = "0x6000C68")]
		[Address(RVA = "0x508000", Offset = "0x507400", VA = "0x10508000")]
		private static bool IsValidStart(char c)
		{
			return default(bool);
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x000069D8 File Offset: 0x00004BD8
		[Token(Token = "0x6000C69")]
		[Address(RVA = "0x508060", Offset = "0x507460", VA = "0x10508060")]
		private static bool IsValid(char c)
		{
			return default(bool);
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000C6A")]
		[Address(RVA = "0x508510", Offset = "0x507910", VA = "0x10508510")]
		static CodeIdentifier()
		{
		}

		// Token: 0x04000680 RID: 1664
		[Token(Token = "0x4000680")]
		internal static CodeDomProvider csharp;
	}
}
