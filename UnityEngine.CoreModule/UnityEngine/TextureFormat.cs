using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200006C RID: 108
	[Token(Token = "0x200006C")]
	public enum TextureFormat
	{
		// Token: 0x04000113 RID: 275
		[Token(Token = "0x4000113")]
		Alpha8 = 1,
		// Token: 0x04000114 RID: 276
		[Token(Token = "0x4000114")]
		ARGB4444,
		// Token: 0x04000115 RID: 277
		[Token(Token = "0x4000115")]
		RGB24,
		// Token: 0x04000116 RID: 278
		[Token(Token = "0x4000116")]
		RGBA32,
		// Token: 0x04000117 RID: 279
		[Token(Token = "0x4000117")]
		ARGB32,
		// Token: 0x04000118 RID: 280
		[Token(Token = "0x4000118")]
		RGB565 = 7,
		// Token: 0x04000119 RID: 281
		[Token(Token = "0x4000119")]
		R16 = 9,
		// Token: 0x0400011A RID: 282
		[Token(Token = "0x400011A")]
		DXT1,
		// Token: 0x0400011B RID: 283
		[Token(Token = "0x400011B")]
		DXT5 = 12,
		// Token: 0x0400011C RID: 284
		[Token(Token = "0x400011C")]
		RGBA4444,
		// Token: 0x0400011D RID: 285
		[Token(Token = "0x400011D")]
		BGRA32,
		// Token: 0x0400011E RID: 286
		[Token(Token = "0x400011E")]
		RHalf,
		// Token: 0x0400011F RID: 287
		[Token(Token = "0x400011F")]
		RGHalf,
		// Token: 0x04000120 RID: 288
		[Token(Token = "0x4000120")]
		RGBAHalf,
		// Token: 0x04000121 RID: 289
		[Token(Token = "0x4000121")]
		RFloat,
		// Token: 0x04000122 RID: 290
		[Token(Token = "0x4000122")]
		RGFloat,
		// Token: 0x04000123 RID: 291
		[Token(Token = "0x4000123")]
		RGBAFloat,
		// Token: 0x04000124 RID: 292
		[Token(Token = "0x4000124")]
		YUY2,
		// Token: 0x04000125 RID: 293
		[Token(Token = "0x4000125")]
		RGB9e5Float,
		// Token: 0x04000126 RID: 294
		[Token(Token = "0x4000126")]
		BC4 = 26,
		// Token: 0x04000127 RID: 295
		[Token(Token = "0x4000127")]
		BC5,
		// Token: 0x04000128 RID: 296
		[Token(Token = "0x4000128")]
		BC6H = 24,
		// Token: 0x04000129 RID: 297
		[Token(Token = "0x4000129")]
		BC7,
		// Token: 0x0400012A RID: 298
		[Token(Token = "0x400012A")]
		DXT1Crunched = 28,
		// Token: 0x0400012B RID: 299
		[Token(Token = "0x400012B")]
		DXT5Crunched,
		// Token: 0x0400012C RID: 300
		[Token(Token = "0x400012C")]
		PVRTC_RGB2,
		// Token: 0x0400012D RID: 301
		[Token(Token = "0x400012D")]
		PVRTC_RGBA2,
		// Token: 0x0400012E RID: 302
		[Token(Token = "0x400012E")]
		PVRTC_RGB4,
		// Token: 0x0400012F RID: 303
		[Token(Token = "0x400012F")]
		PVRTC_RGBA4,
		// Token: 0x04000130 RID: 304
		[Token(Token = "0x4000130")]
		ETC_RGB4,
		// Token: 0x04000131 RID: 305
		[Token(Token = "0x4000131")]
		EAC_R = 41,
		// Token: 0x04000132 RID: 306
		[Token(Token = "0x4000132")]
		EAC_R_SIGNED,
		// Token: 0x04000133 RID: 307
		[Token(Token = "0x4000133")]
		EAC_RG,
		// Token: 0x04000134 RID: 308
		[Token(Token = "0x4000134")]
		EAC_RG_SIGNED,
		// Token: 0x04000135 RID: 309
		[Token(Token = "0x4000135")]
		ETC2_RGB,
		// Token: 0x04000136 RID: 310
		[Token(Token = "0x4000136")]
		ETC2_RGBA1,
		// Token: 0x04000137 RID: 311
		[Token(Token = "0x4000137")]
		ETC2_RGBA8,
		// Token: 0x04000138 RID: 312
		[Token(Token = "0x4000138")]
		ASTC_4x4,
		// Token: 0x04000139 RID: 313
		[Token(Token = "0x4000139")]
		ASTC_5x5,
		// Token: 0x0400013A RID: 314
		[Token(Token = "0x400013A")]
		ASTC_6x6,
		// Token: 0x0400013B RID: 315
		[Token(Token = "0x400013B")]
		ASTC_8x8,
		// Token: 0x0400013C RID: 316
		[Token(Token = "0x400013C")]
		ASTC_10x10,
		// Token: 0x0400013D RID: 317
		[Token(Token = "0x400013D")]
		ASTC_12x12,
		// Token: 0x0400013E RID: 318
		[Token(Token = "0x400013E")]
		[Obsolete]
		ETC_RGB4_3DS = 60,
		// Token: 0x0400013F RID: 319
		[Token(Token = "0x400013F")]
		[Obsolete]
		ETC_RGBA8_3DS,
		// Token: 0x04000140 RID: 320
		[Token(Token = "0x4000140")]
		RG16,
		// Token: 0x04000141 RID: 321
		[Token(Token = "0x4000141")]
		R8,
		// Token: 0x04000142 RID: 322
		[Token(Token = "0x4000142")]
		ETC_RGB4Crunched,
		// Token: 0x04000143 RID: 323
		[Token(Token = "0x4000143")]
		ETC2_RGBA8Crunched,
		// Token: 0x04000144 RID: 324
		[Token(Token = "0x4000144")]
		ASTC_HDR_4x4,
		// Token: 0x04000145 RID: 325
		[Token(Token = "0x4000145")]
		ASTC_HDR_5x5,
		// Token: 0x04000146 RID: 326
		[Token(Token = "0x4000146")]
		ASTC_HDR_6x6,
		// Token: 0x04000147 RID: 327
		[Token(Token = "0x4000147")]
		ASTC_HDR_8x8,
		// Token: 0x04000148 RID: 328
		[Token(Token = "0x4000148")]
		ASTC_HDR_10x10,
		// Token: 0x04000149 RID: 329
		[Token(Token = "0x4000149")]
		ASTC_HDR_12x12,
		// Token: 0x0400014A RID: 330
		[Token(Token = "0x400014A")]
		RG32,
		// Token: 0x0400014B RID: 331
		[Token(Token = "0x400014B")]
		RGB48,
		// Token: 0x0400014C RID: 332
		[Token(Token = "0x400014C")]
		RGBA64,
		// Token: 0x0400014D RID: 333
		[Token(Token = "0x400014D")]
		ASTC_RGB_4x4 = 48,
		// Token: 0x0400014E RID: 334
		[Token(Token = "0x400014E")]
		ASTC_RGB_5x5,
		// Token: 0x0400014F RID: 335
		[Token(Token = "0x400014F")]
		ASTC_RGB_6x6,
		// Token: 0x04000150 RID: 336
		[Token(Token = "0x4000150")]
		ASTC_RGB_8x8,
		// Token: 0x04000151 RID: 337
		[Token(Token = "0x4000151")]
		ASTC_RGB_10x10,
		// Token: 0x04000152 RID: 338
		[Token(Token = "0x4000152")]
		ASTC_RGB_12x12,
		// Token: 0x04000153 RID: 339
		[Token(Token = "0x4000153")]
		ASTC_RGBA_4x4,
		// Token: 0x04000154 RID: 340
		[Token(Token = "0x4000154")]
		ASTC_RGBA_5x5,
		// Token: 0x04000155 RID: 341
		[Token(Token = "0x4000155")]
		ASTC_RGBA_6x6,
		// Token: 0x04000156 RID: 342
		[Token(Token = "0x4000156")]
		ASTC_RGBA_8x8,
		// Token: 0x04000157 RID: 343
		[Token(Token = "0x4000157")]
		ASTC_RGBA_10x10,
		// Token: 0x04000158 RID: 344
		[Token(Token = "0x4000158")]
		ASTC_RGBA_12x12
	}
}
