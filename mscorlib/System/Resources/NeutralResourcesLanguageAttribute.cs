using System;
using Cpp2IlInjected;

namespace System.Resources
{
	/// <summary>Informs the resource manager of an app's default culture. This class cannot be inherited.</summary>
	// Token: 0x020001EC RID: 492
	[Token(Token = "0x20001EC")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x4A50", Offset = "0x3E50")]
	public sealed class NeutralResourcesLanguageAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.NeutralResourcesLanguageAttribute" /> class.</summary>
		/// <param name="cultureName">The name of the culture that the current assembly's neutral resources were written in.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="cultureName" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001239 RID: 4665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001239")]
		[Address(RVA = "0x695C70", Offset = "0x695070", VA = "0x10695C70")]
		public NeutralResourcesLanguageAttribute(string cultureName)
		{
		}

		/// <summary>Gets the culture name.</summary>
		/// <returns>The name of the default culture for the main assembly.</returns>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600123A RID: 4666 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001C3")]
		public string CultureName
		{
			[Token(Token = "0x600123A")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the location for the <see cref="T:System.Resources.ResourceManager" /> class to use to retrieve neutral resources by using the resource fallback process.</summary>
		/// <returns>One of the enumeration values that indicates the location (main assembly or satellite) from which to retrieve neutral resources.</returns>
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x0000E400 File Offset: 0x0000C600
		[Token(Token = "0x170001C4")]
		public UltimateResourceFallbackLocation Location
		{
			[Token(Token = "0x600123B")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return UltimateResourceFallbackLocation.MainAssembly;
			}
		}

		// Token: 0x04000989 RID: 2441
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000989")]
		private string _culture;

		// Token: 0x0400098A RID: 2442
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400098A")]
		private UltimateResourceFallbackLocation _fallbackLoc;
	}
}
