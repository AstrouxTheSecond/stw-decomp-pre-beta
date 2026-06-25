using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Defines the types of culture lists that can be retrieved using the <see cref="M:System.Globalization.CultureInfo.GetCultures(System.Globalization.CultureTypes)" /> method.</summary>
	// Token: 0x020002B9 RID: 697
	[Token(Token = "0x20002B9")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6A70", Offset = "0x5E70")]
	[Serializable]
	public enum CultureTypes
	{
		/// <summary>Cultures that are associated with a language but are not specific to a country/region.</summary>
		// Token: 0x04000D1A RID: 3354
		[Token(Token = "0x4000D1A")]
		NeutralCultures = 1,
		/// <summary>Cultures that are specific to a country/region.</summary>
		// Token: 0x04000D1B RID: 3355
		[Token(Token = "0x4000D1B")]
		SpecificCultures = 2,
		/// <summary>This member is deprecated. All cultures that are installed in the Windows operating system.</summary>
		// Token: 0x04000D1C RID: 3356
		[Token(Token = "0x4000D1C")]
		InstalledWin32Cultures = 4,
		/// <summary>All cultures that recognized by .NET, including neutral and specific cultures and custom cultures created by the user.
		/// On .NET Framework 4 and later versions and .NET Core running on Windows, it includes the culture data available from the Windows operating system. On .NET Core running on Linux and macOS, it includes culture data defined in the ICU libraries.
		///  <see cref="F:System.Globalization.CultureTypes.AllCultures" /> is a composite field that includes the <see cref="F:System.Globalization.CultureTypes.NeutralCultures" />, <see cref="F:System.Globalization.CultureTypes.SpecificCultures" />, and <see cref="F:System.Globalization.CultureTypes.InstalledWin32Cultures" /> values.</summary>
		// Token: 0x04000D1D RID: 3357
		[Token(Token = "0x4000D1D")]
		AllCultures = 7,
		/// <summary>This member is deprecated. Custom cultures created by the user.</summary>
		// Token: 0x04000D1E RID: 3358
		[Token(Token = "0x4000D1E")]
		UserCustomCulture = 8,
		/// <summary>This member is deprecated. Custom cultures created by the user that replace cultures shipped with the .NET Framework.</summary>
		// Token: 0x04000D1F RID: 3359
		[Token(Token = "0x4000D1F")]
		ReplacementCultures = 16,
		/// <summary>This member is deprecated and is ignored.</summary>
		// Token: 0x04000D20 RID: 3360
		[Token(Token = "0x4000D20")]
		[Obsolete]
		WindowsOnlyCultures = 32,
		/// <summary>This member is deprecated; using this value with <see cref="M:System.Globalization.CultureInfo.GetCultures(System.Globalization.CultureTypes)" /> returns neutral and specific cultures shipped with the .NET Framework 2.0.</summary>
		// Token: 0x04000D21 RID: 3361
		[Token(Token = "0x4000D21")]
		[Obsolete]
		FrameworkCultures = 64
	}
}
