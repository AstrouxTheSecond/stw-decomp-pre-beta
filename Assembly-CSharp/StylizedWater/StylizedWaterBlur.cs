using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Rendering;

namespace StylizedWater
{
	// Token: 0x02000154 RID: 340
	[Token(Token = "0x2000154")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	public class StylizedWaterBlur : MonoBehaviour
	{
		// Token: 0x060039DF RID: 14815 RVA: 0x00145474 File Offset: 0x00143674
		[Token(Token = "0x60039DF")]
		[Address(RVA = "0xC72CF0", Offset = "0xC720F0", VA = "0x10C72CF0")]
		private static Material CCJIAMPDAIO()
		{
			Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.LILLNECAOID());
				StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)-40L);
			}
			return StylizedWaterBlur.BMNGILEALOE;
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x001454B4 File Offset: 0x001436B4
		[Token(Token = "0x60039E0")]
		[Address(RVA = "0xC736B0", Offset = "0xC72AB0", VA = "0x10C736B0")]
		public void Render()
		{
			if (this.cam)
			{
				CommandBuffer dacbahbblap = this.DACBAHBBLAP;
				if (dacbahbblap != 0)
				{
					this.cam.RemoveCommandBuffer((CameraEvent)((ulong)15L), dacbahbblap);
				}
				CommandBuffer commandBuffer = new CommandBuffer();
				this.DACBAHBBLAP = commandBuffer;
				commandBuffer.name = "Grab screen and blur";
				int num = Shader.PropertyToID("_BlurBuffer1");
				int nameID = Shader.PropertyToID("_BlurBuffer2");
				this.DACBAHBBLAP.GetTemporaryRT(num, 0, 0, 0, (FilterMode)((ulong)1L));
				this.DACBAHBBLAP.GetTemporaryRT(nameID, 0, 0, 0, (FilterMode)((ulong)1L));
				CommandBuffer dacbahbblap2 = this.DACBAHBBLAP;
				RenderTargetIdentifier renderTargetIdentifier;
				int depthSlice = renderTargetIdentifier.m_DepthSlice;
				int depthSlice2 = depthSlice.m_DepthSlice;
				int value = depthSlice;
				int num2 = 0;
				int nameID2;
				if (this.passes > num2)
				{
					float num3 = this.length;
					CommandBuffer dacbahbblap3 = this.DACBAHBBLAP;
					int height = Screen.height;
					dacbahbblap3.SetGlobalFloat("BlurLength", (float)value);
					CommandBuffer dacbahbblap4 = this.DACBAHBBLAP;
					nameID2 = num;
					RenderTargetIdentifier renderTargetIdentifier2;
					int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
					int depthSlice4 = depthSlice3.m_DepthSlice;
					Material material = StylizedWaterBlur.OCLPILFIAFL;
					CommandBuffer dacbahbblap5 = this.DACBAHBBLAP;
					RenderTargetIdentifier renderTargetIdentifier3;
					int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
					int depthSlice6 = depthSlice5.m_DepthSlice;
					Material material2 = StylizedWaterBlur.OCLPILFIAFL;
					num2++;
				}
				CommandBuffer dacbahbblap6 = this.DACBAHBBLAP;
				RenderTargetIdentifier renderTargetIdentifier4;
				int depthSlice7 = renderTargetIdentifier4.m_DepthSlice;
				Camera camera = this.cam;
				this.DACBAHBBLAP.ReleaseTemporaryRT(nameID2);
				this.DACBAHBBLAP.ReleaseTemporaryRT(nameID);
			}
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x00145640 File Offset: 0x00143840
		[Token(Token = "0x60039E1")]
		[Address(RVA = "0xC73A90", Offset = "0xC72E90", VA = "0x10C73A90")]
		public StylizedWaterBlur()
		{
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x00145664 File Offset: 0x00143864
		[Token(Token = "0x60039E2")]
		[Address(RVA = "0xC73060", Offset = "0xC72460", VA = "0x10C73060")]
		private static Material EGDPPAODDMB()
		{
			Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.MCONKMJMAJM);
				StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)126L);
			}
			return StylizedWaterBlur.BMNGILEALOE;
		}

		// Token: 0x060039E3 RID: 14819 RVA: 0x001456A4 File Offset: 0x001438A4
		[Token(Token = "0x60039E3")]
		[Address(RVA = "0xC73420", Offset = "0xC72820", VA = "0x10C73420")]
		private static Material OJNJOBFBJDE()
		{
			Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.MCONKMJMAJM);
				StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)-95L);
			}
			return StylizedWaterBlur.BMNGILEALOE;
		}

		// Token: 0x060039E4 RID: 14820 RVA: 0x001456E4 File Offset: 0x001438E4
		[Token(Token = "0x60039E4")]
		[Address(RVA = "0xC73220", Offset = "0xC72620", VA = "0x10C73220")]
		private static Shader MIFIADGHNAG()
		{
			Shader haclhdkjmhp = StylizedWaterBlur.HACLHDKJMHP;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.HACLHDKJMHP = Shader.Find("_GlobalStrength");
			}
			return StylizedWaterBlur.HACLHDKJMHP;
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x00145710 File Offset: 0x00143910
		[Token(Token = "0x60039E5")]
		[Address(RVA = "0xC734E0", Offset = "0xC728E0", VA = "0x10C734E0")]
		private void OnDisable()
		{
			UnityEngine.Object.DestroyImmediate(StylizedWaterBlur.OCLPILFIAFL);
			CommandBuffer dacbahbblap = this.DACBAHBBLAP;
			if (dacbahbblap != 0)
			{
				dacbahbblap.Clear();
				Camera camera = this.cam;
			}
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x00145748 File Offset: 0x00143948
		[Token(Token = "0x60039E6")]
		[Address(RVA = "0xC72BC0", Offset = "0xC71FC0", VA = "0x10C72BC0")]
		private void AJEDJMMHPBG()
		{
			Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.MCONKMJMAJM);
				StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)-78L);
			}
			UnityEngine.Object.DestroyImmediate(StylizedWaterBlur.BMNGILEALOE);
			if (typeof(UnityEngine.Object).TypeHandle != 0)
			{
			}
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x00145794 File Offset: 0x00143994
		[Token(Token = "0x60039E7")]
		[Address(RVA = "0xC732A0", Offset = "0xC726A0", VA = "0x10C732A0")]
		private static Material MPOKOEOLABJ()
		{
			Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.LILLNECAOID());
				StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)-65L);
			}
			return StylizedWaterBlur.BMNGILEALOE;
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x001457D4 File Offset: 0x001439D4
		[Token(Token = "0x60039E8")]
		[Address(RVA = "0xC73360", Offset = "0xC72760", VA = "0x10C73360")]
		private static Material NECGDOPBCEP()
		{
			Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.MIFIADGHNAG());
				StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)-27L);
			}
			return StylizedWaterBlur.BMNGILEALOE;
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x00145814 File Offset: 0x00143A14
		[Token(Token = "0x60039E9")]
		[Address(RVA = "0xC735F0", Offset = "0xC729F0", VA = "0x10C735F0")]
		private static Material PHEDKNOAEGB()
		{
			Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.MCONKMJMAJM);
				StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)-78L);
			}
			return StylizedWaterBlur.BMNGILEALOE;
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x00145854 File Offset: 0x00143A54
		[Token(Token = "0x60039EA")]
		[Address(RVA = "0xC73570", Offset = "0xC72970", VA = "0x10C73570")]
		private void OnEnable()
		{
			if (!this.cam)
			{
				Camera component = base.GetComponent<Camera>();
				this.cam = component;
			}
			this.Render();
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060039EB RID: 14827 RVA: 0x00145884 File Offset: 0x00143A84
		[Token(Token = "0x17000169")]
		private static Shader MCONKMJMAJM
		{
			[Token(Token = "0x60039EB")]
			[Address(RVA = "0xC73120", Offset = "0xC72520", VA = "0x10C73120")]
			get
			{
				Shader haclhdkjmhp = StylizedWaterBlur.HACLHDKJMHP;
				bool flag;
				if (flag)
				{
					StylizedWaterBlur.HACLHDKJMHP = Shader.Find("Hidden/SWS/Blur");
				}
				return StylizedWaterBlur.HACLHDKJMHP;
			}
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x001458B0 File Offset: 0x00143AB0
		[Token(Token = "0x60039EC")]
		[Address(RVA = "0xC72FA0", Offset = "0xC723A0", VA = "0x10C72FA0")]
		private static Material DKBPFPMBJKF()
		{
			Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.MIFIADGHNAG());
				StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)116L);
			}
			return StylizedWaterBlur.BMNGILEALOE;
		}

		// Token: 0x060039ED RID: 14829 RVA: 0x001458F0 File Offset: 0x00143AF0
		[Token(Token = "0x60039ED")]
		[Address(RVA = "0xC72E70", Offset = "0xC72270", VA = "0x10C72E70")]
		private void DJACHDFJAHI()
		{
			Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.MIFIADGHNAG());
				StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)-27L);
			}
			UnityEngine.Object.DestroyImmediate(StylizedWaterBlur.BMNGILEALOE);
			if (typeof(UnityEngine.Object).TypeHandle != 0)
			{
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060039EE RID: 14830 RVA: 0x0014593C File Offset: 0x00143B3C
		[Token(Token = "0x1700016A")]
		private static Material OCLPILFIAFL
		{
			[Token(Token = "0x60039EE")]
			[Address(RVA = "0xC72DB0", Offset = "0xC721B0", VA = "0x10C72DB0")]
			get
			{
				Material bmngilealoe = StylizedWaterBlur.BMNGILEALOE;
				bool flag;
				if (flag)
				{
					StylizedWaterBlur.BMNGILEALOE = new Material(StylizedWaterBlur.MCONKMJMAJM);
					StylizedWaterBlur.BMNGILEALOE.hideFlags = (HideFlags)((ulong)61L);
				}
				return StylizedWaterBlur.BMNGILEALOE;
			}
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x0014597C File Offset: 0x00143B7C
		[Token(Token = "0x60039EF")]
		[Address(RVA = "0xC731A0", Offset = "0xC725A0", VA = "0x10C731A0")]
		private static Shader LILLNECAOID()
		{
			Shader haclhdkjmhp = StylizedWaterBlur.HACLHDKJMHP;
			bool flag;
			if (flag)
			{
				StylizedWaterBlur.HACLHDKJMHP = Shader.Find("_GreenAmplifier");
			}
			return StylizedWaterBlur.HACLHDKJMHP;
		}

		// Token: 0x04000A0F RID: 2575
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000A0F")]
		public Camera cam;

		// Token: 0x04000A10 RID: 2576
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A10")]
		public float length = 6f;

		// Token: 0x04000A11 RID: 2577
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000A11")]
		public int passes = (int)((ulong)4L);

		// Token: 0x04000A12 RID: 2578
		[Token(Token = "0x4000A12")]
		private static Shader HACLHDKJMHP;

		// Token: 0x04000A13 RID: 2579
		[Token(Token = "0x4000A13")]
		private static Material BMNGILEALOE;

		// Token: 0x04000A14 RID: 2580
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000A14")]
		private CommandBuffer DACBAHBBLAP;
	}
}
