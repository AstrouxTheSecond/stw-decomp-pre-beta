using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001F2 RID: 498
	[Token(Token = "0x20001F2")]
	public abstract class RenderPipelineAsset : ScriptableObject
	{
		// Token: 0x0600089F RID: 2207 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600089F")]
		[Address(RVA = "0xA2DCD0", Offset = "0xA2D0D0", VA = "0x10A2DCD0")]
		internal RenderPipeline InternalCreatePipeline()
		{
			return null;
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A5")]
		public virtual string[] renderingLayerMaskNames
		{
			[Token(Token = "0x60008A0")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A6")]
		public virtual Material defaultMaterial
		{
			[Token(Token = "0x60008A1")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A7")]
		public virtual Shader autodeskInteractiveShader
		{
			[Token(Token = "0x60008A2")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A8")]
		public virtual Shader autodeskInteractiveTransparentShader
		{
			[Token(Token = "0x60008A3")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A9")]
		public virtual Shader autodeskInteractiveMaskedShader
		{
			[Token(Token = "0x60008A4")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001AA")]
		public virtual Shader terrainDetailLitShader
		{
			[Token(Token = "0x60008A5")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001AB")]
		public virtual Shader terrainDetailGrassShader
		{
			[Token(Token = "0x60008A6")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001AC")]
		public virtual Shader terrainDetailGrassBillboardShader
		{
			[Token(Token = "0x60008A7")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001AD")]
		public virtual Material defaultParticleMaterial
		{
			[Token(Token = "0x60008A8")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "12")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001AE")]
		public virtual Material defaultLineMaterial
		{
			[Token(Token = "0x60008A9")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001AF")]
		public virtual Material defaultTerrainMaterial
		{
			[Token(Token = "0x60008AA")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001B0")]
		public virtual Material defaultUIMaterial
		{
			[Token(Token = "0x60008AB")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001B1")]
		public virtual Material defaultUIOverdrawMaterial
		{
			[Token(Token = "0x60008AC")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001B2")]
		public virtual Material defaultUIETC1SupportedMaterial
		{
			[Token(Token = "0x60008AD")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001B3")]
		public virtual Material default2DMaterial
		{
			[Token(Token = "0x60008AE")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001B4")]
		public virtual Shader defaultShader
		{
			[Token(Token = "0x60008AF")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "19")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001B5")]
		public virtual Shader defaultSpeedTree7Shader
		{
			[Token(Token = "0x60008B0")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "20")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001B6")]
		public virtual Shader defaultSpeedTree8Shader
		{
			[Token(Token = "0x60008B1")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "21")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008B2 RID: 2226
		[Token(Token = "0x60008B2")]
		[Address(Slot = "22")]
		protected abstract RenderPipeline CreatePipeline();

		// Token: 0x060008B3 RID: 2227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B3")]
		[Address(RVA = "0xA2DF10", Offset = "0xA2D310", VA = "0x10A2DF10", Slot = "23")]
		protected virtual void OnValidate()
		{
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B4")]
		[Address(RVA = "0xA2DEC0", Offset = "0xA2D2C0", VA = "0x10A2DEC0", Slot = "24")]
		protected virtual void OnDisable()
		{
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B5")]
		[Address(RVA = "0x2B5460", Offset = "0x2B4860", VA = "0x102B5460")]
		protected RenderPipelineAsset()
		{
		}
	}
}
