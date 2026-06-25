using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Rendering;

namespace StylizedWater
{
	// Token: 0x02000157 RID: 343
	[Token(Token = "0x2000157")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Light))]
	public class StylizedWaterShadowCaster : MonoBehaviour
	{
		// Token: 0x06003A38 RID: 14904 RVA: 0x0014800C File Offset: 0x0014620C
		[Token(Token = "0x6003A38")]
		[Address(RVA = "0xC74CC0", Offset = "0xC740C0", VA = "0x10C74CC0")]
		private void OnEnable()
		{
			if (!this.dirLight)
			{
				Light component = base.GetComponent<Light>();
				this.dirLight = component;
			}
			if (this.dirLight && this.dirLight.GetCommandBuffers((LightEvent)((ulong)3L)).Length < 1)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "Water Shadow Mask";
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				RenderTargetIdentifier value;
				dacbahbblap.SetGlobalTexture("_ShadowMask", value);
				Light light = this.dirLight;
			}
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x00148098 File Offset: 0x00146298
		[Token(Token = "0x6003A39")]
		[Address(RVA = "0xC74E40", Offset = "0xC74240", VA = "0x10C74E40")]
		private void PMIBCENEDON()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x001480C4 File Offset: 0x001462C4
		[Token(Token = "0x6003A3A")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public StylizedWaterShadowCaster()
		{
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x001480D4 File Offset: 0x001462D4
		[Token(Token = "0x6003A3B")]
		[Address(RVA = "0xC74740", Offset = "0xC73B40", VA = "0x10C74740")]
		private void LEENPAJEGPH()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x00148100 File Offset: 0x00146300
		[Token(Token = "0x6003A3C")]
		[Address(RVA = "0xC73EC0", Offset = "0xC732C0", VA = "0x10C73EC0")]
		private void HKDOOFNALNH()
		{
			if (!this.dirLight)
			{
				Light component = base.GetComponent<Light>();
				this.dirLight = component;
			}
			if (this.dirLight && this.dirLight.GetCommandBuffers((LightEvent)((ulong)2L)).Length < 1)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "_ColorR";
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				RenderTargetIdentifier value;
				dacbahbblap.SetGlobalTexture("4", value);
				Light light = this.dirLight;
			}
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x0014818C File Offset: 0x0014638C
		[Token(Token = "0x6003A3D")]
		[Address(RVA = "0xC73C40", Offset = "0xC73040", VA = "0x10C73C40")]
		private void DJACHDFJAHI()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x001481B8 File Offset: 0x001463B8
		[Token(Token = "0x6003A3E")]
		[Address(RVA = "0xC74BC0", Offset = "0xC73FC0", VA = "0x10C74BC0")]
		private void OLFCCCMHBGO()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x001481E4 File Offset: 0x001463E4
		[Token(Token = "0x6003A3F")]
		[Address(RVA = "0xC746C0", Offset = "0xC73AC0", VA = "0x10C746C0")]
		private void JPECGAFJAEI()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A40 RID: 14912 RVA: 0x00148210 File Offset: 0x00146410
		[Token(Token = "0x6003A40")]
		[Address(RVA = "0xC74C40", Offset = "0xC74040", VA = "0x10C74C40")]
		private void OnDisable()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x0014823C File Offset: 0x0014643C
		[Token(Token = "0x6003A41")]
		[Address(RVA = "0xC74B40", Offset = "0xC73F40", VA = "0x10C74B40")]
		private void NNLLFLNCCKE()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x00148268 File Offset: 0x00146468
		[Token(Token = "0x6003A42")]
		[Address(RVA = "0xC744C0", Offset = "0xC738C0", VA = "0x10C744C0")]
		private void JGAHKMOCLFO()
		{
			if (!this.dirLight)
			{
				Light component = base.GetComponent<Light>();
				this.dirLight = component;
			}
			if (this.dirLight && this.dirLight.GetCommandBuffers((LightEvent)((ulong)8L)).Length < 0)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "_SECONDARY_WAVES_ON";
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				RenderTargetIdentifier value;
				dacbahbblap.SetGlobalTexture("_Green_R", value);
				Light light = this.dirLight;
			}
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x001482F4 File Offset: 0x001464F4
		[Token(Token = "0x6003A43")]
		[Address(RVA = "0xC73D40", Offset = "0xC73140", VA = "0x10C73D40")]
		private void HGNBCGJGFIE()
		{
			if (!this.dirLight)
			{
				Light component = base.GetComponent<Light>();
				this.dirLight = component;
			}
			if (this.dirLight && this.dirLight.GetCommandBuffers((LightEvent)((ulong)7L)).Length < 0)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "Command ToggleSandboxAccessForOthers called on client.";
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				RenderTargetIdentifier value;
				dacbahbblap.SetGlobalTexture("_RotationMatrix", value);
				Light light = this.dirLight;
			}
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x00148380 File Offset: 0x00146580
		[Token(Token = "0x6003A44")]
		[Address(RVA = "0xC73AC0", Offset = "0xC72EC0", VA = "0x10C73AC0")]
		private void AJEDJMMHPBG()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x001483AC File Offset: 0x001465AC
		[Token(Token = "0x6003A45")]
		[Address(RVA = "0xC73CC0", Offset = "0xC730C0", VA = "0x10C73CC0")]
		private void GJCICEPDOMD()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x001483D8 File Offset: 0x001465D8
		[Token(Token = "0x6003A46")]
		[Address(RVA = "0xC74940", Offset = "0xC73D40", VA = "0x10C74940")]
		private void LOFBKHJHPNM()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x00148404 File Offset: 0x00146604
		[Token(Token = "0x6003A47")]
		[Address(RVA = "0xC73BC0", Offset = "0xC72FC0", VA = "0x10C73BC0")]
		private void BPENGEBLIKI()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x00148430 File Offset: 0x00146630
		[Token(Token = "0x6003A48")]
		[Address(RVA = "0xC73B40", Offset = "0xC72F40", VA = "0x10C73B40")]
		private void AJMECFAPEPP()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x0014845C File Offset: 0x0014665C
		[Token(Token = "0x6003A49")]
		[Address(RVA = "0xC741C0", Offset = "0xC735C0", VA = "0x10C741C0")]
		private void IEGIFENALGE()
		{
			if (!this.dirLight)
			{
				Light component = base.GetComponent<Light>();
				this.dirLight = component;
			}
			if (this.dirLight && this.dirLight.GetCommandBuffers((LightEvent)((ulong)4L)).Length < 1)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "_ScreenResolution";
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				RenderTargetIdentifier value;
				dacbahbblap.SetGlobalTexture("Disconnected from relay!", value);
				Light light = this.dirLight;
			}
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x001484E8 File Offset: 0x001466E8
		[Token(Token = "0x6003A4A")]
		[Address(RVA = "0xC749C0", Offset = "0xC73DC0", VA = "0x10C749C0")]
		private void NBKLBFEPOCK()
		{
			if (!this.dirLight)
			{
				Light component = base.GetComponent<Light>();
				this.dirLight = component;
			}
			if (this.dirLight && this.dirLight.GetCommandBuffers((LightEvent)((ulong)0L)).Length < 0)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "CameraFilterPack/Blur_Blurry";
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				RenderTargetIdentifier value;
				dacbahbblap.SetGlobalTexture("No controller script has been assigned to this 'TurnTowardControllerVelocity' component!", value);
				Light light = this.dirLight;
			}
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x00148574 File Offset: 0x00146774
		[Token(Token = "0x6003A4B")]
		[Address(RVA = "0xC74040", Offset = "0xC73440", VA = "0x10C74040")]
		private void IBNFMDMLJEH()
		{
			if (!this.dirLight)
			{
				Light component = base.GetComponent<Light>();
				this.dirLight = component;
			}
			if (this.dirLight && this.dirLight.GetCommandBuffers((LightEvent)((ulong)4L)).Length < 0)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "Connecting";
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				RenderTargetIdentifier value;
				dacbahbblap.SetGlobalTexture("Pause", value);
				Light light = this.dirLight;
			}
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x00148600 File Offset: 0x00146800
		[Token(Token = "0x6003A4C")]
		[Address(RVA = "0xC74340", Offset = "0xC73740", VA = "0x10C74340")]
		private void IOLABIGGOEA()
		{
			if (!this.dirLight)
			{
				Light component = base.GetComponent<Light>();
				this.dirLight = component;
			}
			if (this.dirLight && this.dirLight.GetCommandBuffers((LightEvent)((ulong)3L)).Length < 0)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "[PLAYER]";
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				RenderTargetIdentifier value;
				dacbahbblap.SetGlobalTexture("XFrameBillboard", value);
				Light light = this.dirLight;
			}
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x0014868C File Offset: 0x0014688C
		[Token(Token = "0x6003A4D")]
		[Address(RVA = "0xC74640", Offset = "0xC73A40", VA = "0x10C74640")]
		private void JLDBNICFKOL()
		{
			if (this.dirLight)
			{
				Light light = this.dirLight;
				return;
			}
		}

		// Token: 0x06003A4E RID: 14926 RVA: 0x001486B8 File Offset: 0x001468B8
		[Token(Token = "0x6003A4E")]
		[Address(RVA = "0xC747C0", Offset = "0xC73BC0", VA = "0x10C747C0")]
		private void LLOHCPNNBKB()
		{
			if (!this.dirLight)
			{
				Light component = base.GetComponent<Light>();
				this.dirLight = component;
			}
			if (this.dirLight && this.dirLight.GetCommandBuffers((LightEvent)((ulong)8L)).Length < 0)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "_NormalStrength";
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				RenderTargetIdentifier value;
				dacbahbblap.SetGlobalTexture("Location", value);
				Light light = this.dirLight;
			}
		}

		// Token: 0x04000A20 RID: 2592
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000A20")]
		private CommandBuffer DACBAHBBLAP;

		// Token: 0x04000A21 RID: 2593
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A21")]
		public Light dirLight;
	}
}
