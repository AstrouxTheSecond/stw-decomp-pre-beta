using System;
using Cpp2IlInjected;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	public enum FontEngineError
	{
		// Token: 0x0400003D RID: 61
		[Token(Token = "0x400003D")]
		Success,
		// Token: 0x0400003E RID: 62
		[Token(Token = "0x400003E")]
		Invalid_File_Path,
		// Token: 0x0400003F RID: 63
		[Token(Token = "0x400003F")]
		Invalid_File_Format,
		// Token: 0x04000040 RID: 64
		[Token(Token = "0x4000040")]
		Invalid_File_Structure,
		// Token: 0x04000041 RID: 65
		[Token(Token = "0x4000041")]
		Invalid_File,
		// Token: 0x04000042 RID: 66
		[Token(Token = "0x4000042")]
		Invalid_Table = 8,
		// Token: 0x04000043 RID: 67
		[Token(Token = "0x4000043")]
		Invalid_Glyph_Index = 16,
		// Token: 0x04000044 RID: 68
		[Token(Token = "0x4000044")]
		Invalid_Character_Code,
		// Token: 0x04000045 RID: 69
		[Token(Token = "0x4000045")]
		Invalid_Pixel_Size = 23,
		// Token: 0x04000046 RID: 70
		[Token(Token = "0x4000046")]
		Invalid_Library = 33,
		// Token: 0x04000047 RID: 71
		[Token(Token = "0x4000047")]
		Invalid_Face = 35,
		// Token: 0x04000048 RID: 72
		[Token(Token = "0x4000048")]
		Invalid_Library_or_Face = 41,
		// Token: 0x04000049 RID: 73
		[Token(Token = "0x4000049")]
		Atlas_Generation_Cancelled = 100,
		// Token: 0x0400004A RID: 74
		[Token(Token = "0x400004A")]
		Invalid_SharedTextureData
	}
}
