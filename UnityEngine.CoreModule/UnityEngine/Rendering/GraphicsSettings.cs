using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001E8 RID: 488
	[Token(Token = "0x20001E8")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x2C6D0", Offset = "0x2BAD0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2C6D0", Offset = "0x2BAD0")]
	public sealed class GraphicsSettings : Object
	{
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00006498 File Offset: 0x00004698
		[Token(Token = "0x1700019F")]
		public static bool lightsUseLinearIntensity
		{
			[Token(Token = "0x6000844")]
			[Address(RVA = "0xA21800", Offset = "0xA20C00", VA = "0x10A21800")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x000064B0 File Offset: 0x000046B0
		[Token(Token = "0x6000845")]
		[Address(RVA = "0xA216E0", Offset = "0xA20AE0", VA = "0x10A216E0")]
		internal static bool AllowEnlightenSupportForUpgradedProject()
		{
			return default(bool);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x000064C8 File Offset: 0x000046C8
		[Token(Token = "0x6000846")]
		[Address(RVA = "0xA21730", Offset = "0xA20B30", VA = "0x10A21730")]
		public static bool HasShaderDefine(GraphicsTier tier, BuiltinShaderDefine defineHash)
		{
			return default(bool);
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2C910", Offset = "0x2BD10")]
		private static ScriptableObject INTERNAL_currentRenderPipeline
		{
			[Token(Token = "0x6000847")]
			[Address(RVA = "0xA21760", Offset = "0xA20B60", VA = "0x10A21760")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A1")]
		public static RenderPipelineAsset currentRenderPipeline
		{
			[Token(Token = "0x6000848")]
			[Address(RVA = "0xA21780", Offset = "0xA20B80", VA = "0x10A21780")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x000064E0 File Offset: 0x000046E0
		[Token(Token = "0x6000849")]
		[Address(RVA = "0xA21700", Offset = "0xA20B00", VA = "0x10A21700")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2C890", Offset = "0x2BC90")]
		public static BuiltinShaderMode GetShaderMode(BuiltinShaderType type)
		{
			return BuiltinShaderMode.Disabled;
		}
	}
}
