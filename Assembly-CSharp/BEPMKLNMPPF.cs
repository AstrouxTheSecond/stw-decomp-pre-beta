using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityEngine.Rendering;

// Token: 0x02000098 RID: 152
[Token(Token = "0x2000098")]
public sealed class BEPMKLNMPPF : BDEMFHAJHNH<AmbientOcclusionModel>
{
	// Token: 0x06001CE1 RID: 7393 RVA: 0x000AE108 File Offset: 0x000AC308
	[Token(Token = "0x6001CE1")]
	[Address(RVA = "0x9F0040", Offset = "0x9EF440", VA = "0x109F0040", Slot = "13")]
	public DepthTextureMode FHPBJMDMOFC()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.EAECCKFJKMH();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.FBBEFKJINEH();
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x000AE124 File Offset: 0x000AC324
	[Token(Token = "0x6001CE2")]
	[Address(RVA = "0x9F7E10", Offset = "0x9F7210", VA = "0x109F7E10", Slot = "14")]
	public string PHAJOCLDFPH()
	{
		return "0";
	}

	// Token: 0x06001CE3 RID: 7395 RVA: 0x000AE138 File Offset: 0x000AC338
	[Token(Token = "0x6001CE3")]
	[Address(RVA = "0x9F2E60", Offset = "0x9F2260", VA = "0x109F2E60", Slot = "15")]
	public string IOEBBHLHKJD()
	{
		return "Password";
	}

	// Token: 0x06001CE4 RID: 7396 RVA: 0x000AE14C File Offset: 0x000AC34C
	[Token(Token = "0x6001CE4")]
	[Address(RVA = "0x9F7C20", Offset = "0x9F7020", VA = "0x109F7C20")]
	private bool OJOLDJODKEB()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)6)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		return true;
	}

	// Token: 0x06001CE5 RID: 7397 RVA: 0x000AE194 File Offset: 0x000AC394
	[Token(Token = "0x6001CE5")]
	[Address(RVA = "0x9F1440", Offset = "0x9F0840", VA = "0x109F1440")]
	private bool HNDBBHOEOGN()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)8)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		return true;
	}

	// Token: 0x06001CE6 RID: 7398 RVA: 0x000AE1DC File Offset: 0x000AC3DC
	[Token(Token = "0x6001CE6")]
	[Address(RVA = "0x9F7A20", Offset = "0x9F6E20", VA = "0x109F7A20")]
	private BEPMKLNMPPF.KJAKNLILJFA OCLMNKOOEFB()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.VertexLit && actualRenderingPath == RenderingPath.VertexLit)
		{
			return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
		}
		while (actualRenderingPath == RenderingPath.VertexLit)
		{
		}
		RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath2 == RenderingPath.DeferredShading)
		{
			while (actualRenderingPath2 == RenderingPath.VertexLit)
			{
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001CE7 RID: 7399 RVA: 0x000AE228 File Offset: 0x000AC428
	[Token(Token = "0x6001CE7")]
	[Address(RVA = "0x9F2140", Offset = "0x9F1540", VA = "0x109F2140")]
	private BEPMKLNMPPF.KJAKNLILJFA IEFJHDCHCCD()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)6;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == RenderingPath.VertexLit)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001CE8 RID: 7400 RVA: 0x000AE270 File Offset: 0x000AC470
	[Token(Token = "0x6001CE8")]
	[Address(RVA = "0x9F78F0", Offset = "0x9F6CF0", VA = "0x109F78F0", Slot = "16")]
	public DepthTextureMode OAMCLKCDDNL()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if ((actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit) || actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == RenderingPath.Forward)
		{
		}
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.EAECCKFJKMH();
		return DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001CE9 RID: 7401 RVA: 0x000AE2C0 File Offset: 0x000AC4C0
	[Token(Token = "0x6001CE9")]
	[Address(RVA = "0x9F8A50", Offset = "0x9F7E50", VA = "0x109F8A50")]
	private BEPMKLNMPPF.KJAKNLILJFA POEBAJJFNJK()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)5 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return BEPMKLNMPPF.KJAKNLILJFA.GBuffer;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != (RenderingPath)7 || actualRenderingPath2 != RenderingPath.VertexLit)
			{
			}
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001CEA RID: 7402 RVA: 0x000AE310 File Offset: 0x000AC510
	[Token(Token = "0x6001CEA")]
	[Address(RVA = "0x9EE2E0", Offset = "0x9ED6E0", VA = "0x109EE2E0", Slot = "17")]
	public CameraEvent ECJLPKHMBDD()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath != RenderingPath.VertexLit)
			{
				return (CameraEvent)99;
			}
		}
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)0L)))
		{
			return (CameraEvent)(-48);
		}
		return (CameraEvent)99;
	}

	// Token: 0x06001CEB RID: 7403 RVA: 0x000AE378 File Offset: 0x000AC578
	[Token(Token = "0x6001CEB")]
	[Address(RVA = "0x9F2110", Offset = "0x9F1510", VA = "0x109F2110", Slot = "18")]
	public DepthTextureMode IDGMPNBIALL()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.APEIFPIFNIN();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.OCLMNKOOEFB();
		return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001CEC RID: 7404 RVA: 0x000AE394 File Offset: 0x000AC594
	[Token(Token = "0x6001CEC")]
	[Address(RVA = "0x9F5EF0", Offset = "0x9F52F0", VA = "0x109F5EF0", Slot = "19")]
	public void MJIKALECAAB(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Mechanics");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.MKIMOAOLDFJ("_AO_TmpMip_");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != (RenderingPath)4 && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("XFrameManager not initialized - add X-Frame to the main camera or remove XFrameCamera gameobject.");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.CDHOOKLDGBI();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.APEIFPIFNIN() == (BEPMKLNMPPF.KJAKNLILJFA)4)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
		{
			bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
			if (allowHDR && allowHDR)
			{
				RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
				if (actualRenderingPath == (RenderingPath)4 && actualRenderingPath == RenderingPath.Forward)
				{
					RenderTargetIdentifier[] mdokmjebmnl = this.MDOKMJEBMNL;
					RenderTargetIdentifier renderTargetIdentifier5;
					int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
					Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
					Matrix4x4 identity = Matrix4x4.identity;
				}
			}
			IntPtr ptr = IOJOAOAJMLA.m_Ptr;
			int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
			IntPtr ptr2 = IOJOAOAJMLA.m_Ptr;
			IntPtr ptr3 = IOJOAOAJMLA.m_Ptr;
			RenderTextureFormat renderTextureFormat;
			uint value__;
			renderTextureFormat.value__ = (int)value__;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice9 = renderTargetIdentifier7.m_DepthSlice;
			int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice11 = renderTargetIdentifier9.m_DepthSlice;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice12 = renderTargetIdentifier10.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier11;
		int depthSlice13 = renderTargetIdentifier11.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier12;
		int depthSlice14 = renderTargetIdentifier12.m_DepthSlice;
		IntPtr ptr4 = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001CED RID: 7405 RVA: 0x000AE630 File Offset: 0x000AC830
	[Token(Token = "0x6001CED")]
	[Address(RVA = "0x9F5E40", Offset = "0x9F5240", VA = "0x109F5E40")]
	private bool MJHKAOGKLIJ()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)6)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		return true;
	}

	// Token: 0x06001CEE RID: 7406 RVA: 0x000AE678 File Offset: 0x000AC878
	[Token(Token = "0x6001CEE")]
	[Address(RVA = "0x9EBF70", Offset = "0x9EB370", VA = "0x109EBF70", Slot = "20")]
	public void AOBMGDFFJJF(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("FurColorR");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.NLDMNBHPCBG("Mesh: ");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != (RenderingPath)4 && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("_USEINTERSECTIONFOAM_ON");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.EHCCNEHHNAP();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.ALGMBMCHJMO() == (BEPMKLNMPPF.KJAKNLILJFA)8)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)1L)))
		{
			int depthSlice10;
			if (!this.MJHKAOGKLIJ())
			{
				bool value__ = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
				int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
				int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
				int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
				RenderTextureFormat renderTextureFormat;
				renderTextureFormat.value__ = (value__ ? 1 : 0);
				RenderTargetIdentifier renderTargetIdentifier5;
				int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier6;
				int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
				int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
				RenderTargetIdentifier renderTargetIdentifier7;
				int depthSlice9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier8;
				depthSlice10 = renderTargetIdentifier8.m_DepthSlice;
			}
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice10;
			int depthSlice11 = builtinRenderTextureType.m_DepthSlice;
			Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
			Matrix4x4 identity = Matrix4x4.identity;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice12 = renderTargetIdentifier9.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice13 = renderTargetIdentifier10.m_DepthSlice;
		IntPtr ptr = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001CEF RID: 7407 RVA: 0x000AE90C File Offset: 0x000ACB0C
	[Token(Token = "0x6001CEF")]
	[Address(RVA = "0x9F2F90", Offset = "0x9F2390", VA = "0x109F2F90")]
	private bool JCCAJBAJHOJ()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.VertexLit)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		return true;
	}

	// Token: 0x06001CF0 RID: 7408 RVA: 0x000AE954 File Offset: 0x000ACB54
	[Token(Token = "0x6001CF0")]
	[Address(RVA = "0x9F5070", Offset = "0x9F4470", VA = "0x109F5070")]
	private bool MACNEGJHCCE()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)7)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001CF1 RID: 7409 RVA: 0x000AE99C File Offset: 0x000ACB9C
	[Token(Token = "0x6001CF1")]
	[Address(RVA = "0x9EBCD0", Offset = "0x9EB0D0", VA = "0x109EBCD0", Slot = "21")]
	public bool AGBECNLDMPG()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001CF2 RID: 7410 RVA: 0x000AE9C0 File Offset: 0x000ACBC0
	[Token(Token = "0x6001CF2")]
	[Address(RVA = "0x9EEA40", Offset = "0x9EDE40", VA = "0x109EEA40", Slot = "22")]
	public void FDMMKAFHLPF(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("s");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.CPBFJKFPDIB("VIGNETTE_CLASSIC");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != (RenderingPath)5 && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("System.Void Actor::RequestRandomTeleport(UnityEngine.Vector3)");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.AFCIHNKEEAK();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.EHCCNEHHNAP() == (BEPMKLNMPPF.KJAKNLILJFA)7)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)7L)))
		{
			int depthSlice10;
			if (!this.EEMICMAKMDM())
			{
				bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
				int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
				int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
				int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
				RenderTextureFormat renderTextureFormat;
				uint value__;
				renderTextureFormat.value__ = (int)value__;
				RenderTargetIdentifier renderTargetIdentifier5;
				int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier6;
				int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
				int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
				RenderTargetIdentifier renderTargetIdentifier7;
				int depthSlice9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier8;
				depthSlice10 = renderTargetIdentifier8.m_DepthSlice;
			}
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice10;
			int depthSlice11 = builtinRenderTextureType.m_DepthSlice;
			Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
			Matrix4x4 identity = Matrix4x4.identity;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice12 = renderTargetIdentifier9.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice13 = renderTargetIdentifier10.m_DepthSlice;
		IntPtr ptr = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001CF3 RID: 7411 RVA: 0x000AEC48 File Offset: 0x000ACE48
	[Token(Token = "0x6001CF3")]
	[Address(RVA = "0x9ECB50", Offset = "0x9EBF50", VA = "0x109ECB50", Slot = "23")]
	public bool APIEDBEGLGF()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001CF4 RID: 7412 RVA: 0x000AEC6C File Offset: 0x000ACE6C
	[Token(Token = "0x6001CF4")]
	[Address(RVA = "0x9F12B0", Offset = "0x9F06B0", VA = "0x109F12B0", Slot = "24")]
	public DepthTextureMode HHMGDPMMMML()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.IOKPIDHLEKO();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.IEFJHDCHCCD();
		return DepthTextureMode.DepthNormals;
	}

	// Token: 0x06001CF5 RID: 7413 RVA: 0x000AEC8C File Offset: 0x000ACE8C
	[Token(Token = "0x6001CF5")]
	[Address(RVA = "0x9F0120", Offset = "0x9EF520", VA = "0x109F0120", Slot = "25")]
	public bool FJOAOOGCPDD()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001CF6 RID: 7414 RVA: 0x000AECB0 File Offset: 0x000ACEB0
	[Token(Token = "0x6001CF6")]
	[Address(RVA = "0x9ECD60", Offset = "0x9EC160", VA = "0x109ECD60", Slot = "26")]
	public DepthTextureMode BDICDNBGFCC()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.AFCIHNKEEAK();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.JPPPGBLNFHH();
		return DepthTextureMode.Depth | DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001CF7 RID: 7415 RVA: 0x000AECD0 File Offset: 0x000ACED0
	[Token(Token = "0x6001CF7")]
	[Address(RVA = "0x9F7810", Offset = "0x9F6C10", VA = "0x109F7810")]
	private bool NOOEPPADBOF()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)4)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		return true;
	}

	// Token: 0x06001CF8 RID: 7416 RVA: 0x000AED18 File Offset: 0x000ACF18
	[Token(Token = "0x6001CF8")]
	[Address(RVA = "0x9F69D0", Offset = "0x9F5DD0", VA = "0x109F69D0", Slot = "27")]
	public DepthTextureMode MMHEAIMNAGD()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.FBBEFKJINEH();
		if (this.OIGILJHJHKO() != (BEPMKLNMPPF.KJAKNLILJFA)5)
		{
		}
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001CF9 RID: 7417 RVA: 0x000AED38 File Offset: 0x000ACF38
	[Token(Token = "0x6001CF9")]
	[Address(RVA = "0x9F4FB0", Offset = "0x9F43B0", VA = "0x109F4FB0", Slot = "28")]
	public CameraEvent LNLMHFFMMLK()
	{
		if (this.CLBAOBJODPI() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
		{
			return (CameraEvent)(-99);
		}
		return (CameraEvent)113;
	}

	// Token: 0x06001CFA RID: 7418 RVA: 0x000AED74 File Offset: 0x000ACF74
	[Token(Token = "0x6001CFA")]
	[Address(RVA = "0x9F05E0", Offset = "0x9EF9E0", VA = "0x109F05E0", Slot = "11")]
	public override string GKNNEAPDOGG()
	{
		return "Ambient Occlusion";
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x000AED88 File Offset: 0x000ACF88
	[Token(Token = "0x6001CFB")]
	[Address(RVA = "0x9EE000", Offset = "0x9ED400", VA = "0x109EE000", Slot = "29")]
	public CameraEvent DGACCGNGAJL()
	{
		if (this.CLBAOBJODPI() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)5L)))
		{
			return (CameraEvent)84;
		}
		return (CameraEvent)(-37);
	}

	// Token: 0x06001CFC RID: 7420 RVA: 0x000AEDC4 File Offset: 0x000ACFC4
	[Token(Token = "0x6001CFC")]
	[Address(RVA = "0x9EBD30", Offset = "0x9EB130", VA = "0x109EBD30", Slot = "30")]
	public bool AGOGKJBALDP()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001CFD RID: 7421 RVA: 0x000AEDE8 File Offset: 0x000ACFE8
	[Token(Token = "0x6001CFD")]
	[Address(RVA = "0x9F6CF0", Offset = "0x9F60F0", VA = "0x109F6CF0", Slot = "31")]
	public DepthTextureMode NJGNGCHCNPO()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.ALGMBMCHJMO();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.IOKPIDHLEKO();
		return DepthTextureMode.Depth | DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001CFE RID: 7422 RVA: 0x000AEE08 File Offset: 0x000AD008
	[Token(Token = "0x6001CFE")]
	[Address(RVA = "0x9F3100", Offset = "0x9F2500", VA = "0x109F3100")]
	private BEPMKLNMPPF.KJAKNLILJFA JILCJJPHBAM()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)4;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != (RenderingPath)4 || actualRenderingPath2 != RenderingPath.VertexLit)
			{
				return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001CFF RID: 7423 RVA: 0x000AEE58 File Offset: 0x000AD058
	[Token(Token = "0x6001CFF")]
	[Address(RVA = "0x9F7CD0", Offset = "0x9F70D0", VA = "0x109F7CD0", Slot = "32")]
	public bool OOADILCPGMO()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D00 RID: 7424 RVA: 0x000AEE7C File Offset: 0x000AD07C
	[Token(Token = "0x6001D00")]
	[Address(RVA = "0x9F3360", Offset = "0x9F2760", VA = "0x109F3360")]
	private BEPMKLNMPPF.KJAKNLILJFA JPPPGBLNFHH()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)4 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)8;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == RenderingPath.VertexLit)
		{
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D01 RID: 7425 RVA: 0x000AEEC4 File Offset: 0x000AD0C4
	[Token(Token = "0x6001D01")]
	[Address(RVA = "0x9F13E0", Offset = "0x9F07E0", VA = "0x109F13E0", Slot = "33")]
	public CameraEvent HKLNKFCCMEC()
	{
		if (this.EOJOCBIMFEB() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
		{
			return (CameraEvent)69;
		}
		return (CameraEvent)77;
	}

	// Token: 0x06001D02 RID: 7426 RVA: 0x000AEF00 File Offset: 0x000AD100
	[Token(Token = "0x6001D02")]
	[Address(RVA = "0x9EE420", Offset = "0x9ED820", VA = "0x109EE420")]
	private bool EDLGFPOFBEK()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)6)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D03 RID: 7427 RVA: 0x000AEF48 File Offset: 0x000AD148
	[Token(Token = "0x6001D03")]
	[Address(RVA = "0x9F4230", Offset = "0x9F3630", VA = "0x109F4230", Slot = "34")]
	public CameraEvent KMDCKBANHLJ()
	{
		if (this.FPJCGELAIIO() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
		{
			return (CameraEvent)(-14);
		}
		return (CameraEvent)75;
	}

	// Token: 0x06001D04 RID: 7428 RVA: 0x000AEF84 File Offset: 0x000AD184
	[Token(Token = "0x6001D04")]
	[Address(RVA = "0x9F2F60", Offset = "0x9F2360", VA = "0x109F2F60", Slot = "35")]
	public string JBNAAOOJPGK()
	{
		return "Box/Text";
	}

	// Token: 0x06001D05 RID: 7429 RVA: 0x000AEF98 File Offset: 0x000AD198
	[Token(Token = "0x6001D05")]
	[Address(RVA = "0x9F23A0", Offset = "0x9F17A0", VA = "0x109F23A0", Slot = "36")]
	public void ILAJMGBLDIO(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_TintColor");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.MKIMOAOLDFJ("_FXColor");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != (RenderingPath)5 && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("_Wavetint");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.AFCIHNKEEAK();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.AOEKPHAKHBD() == (BEPMKLNMPPF.KJAKNLILJFA)8)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
		{
			int depthSlice10;
			if (!this.EPLAIHIMDAI())
			{
				bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
				int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
				int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
				int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
				RenderTextureFormat renderTextureFormat;
				uint value__;
				renderTextureFormat.value__ = (int)value__;
				RenderTargetIdentifier renderTargetIdentifier5;
				int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier6;
				int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
				int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
				RenderTargetIdentifier renderTargetIdentifier7;
				int depthSlice9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier8;
				depthSlice10 = renderTargetIdentifier8.m_DepthSlice;
			}
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice10;
			int depthSlice11 = builtinRenderTextureType.m_DepthSlice;
			Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
			Matrix4x4 identity = Matrix4x4.identity;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice12 = renderTargetIdentifier9.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice13 = renderTargetIdentifier10.m_DepthSlice;
		IntPtr ptr = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x06001D06 RID: 7430 RVA: 0x000AF220 File Offset: 0x000AD420
	[Token(Token = "0x1700004A")]
	private bool BFHKIOLDMMB
	{
		[Token(Token = "0x6001D06")]
		[Address(RVA = "0x9F3FE0", Offset = "0x9F33E0", VA = "0x109F3FE0")]
		get
		{
			bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
			if (allowHDR && allowHDR)
			{
				RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
				if (actualRenderingPath == RenderingPath.DeferredShading)
				{
					return actualRenderingPath == RenderingPath.VertexLit;
				}
			}
			throw new NullReferenceException();
		}
	}

	// Token: 0x06001D07 RID: 7431 RVA: 0x000AF268 File Offset: 0x000AD468
	[Token(Token = "0x6001D07")]
	[Address(RVA = "0x9F7B50", Offset = "0x9F6F50", VA = "0x109F7B50")]
	private BEPMKLNMPPF.KJAKNLILJFA OIGILJHJHKO()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)4;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)7)
		{
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D08 RID: 7432 RVA: 0x000AF2B0 File Offset: 0x000AD4B0
	[Token(Token = "0x6001D08")]
	[Address(RVA = "0x9EE580", Offset = "0x9ED980", VA = "0x109EE580")]
	private BEPMKLNMPPF.KJAKNLILJFA EHCCNEHHNAP()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)4 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)8;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != RenderingPath.DeferredLighting || actualRenderingPath2 != RenderingPath.VertexLit)
			{
			}
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D09 RID: 7433 RVA: 0x000AF300 File Offset: 0x000AD500
	[Token(Token = "0x6001D09")]
	[Address(RVA = "0x9F78C0", Offset = "0x9F6CC0", VA = "0x109F78C0", Slot = "37")]
	public string OAFBKBKJEGB()
	{
		return "Box/Text";
	}

	// Token: 0x06001D0A RID: 7434 RVA: 0x000AF314 File Offset: 0x000AD514
	[Token(Token = "0x6001D0A")]
	[Address(RVA = "0x9F2E90", Offset = "0x9F2290", VA = "0x109F2E90")]
	private BEPMKLNMPPF.KJAKNLILJFA IOKPIDHLEKO()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.VertexLit && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)3;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)7)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x06001D0B RID: 7435 RVA: 0x000AF35C File Offset: 0x000AD55C
	[Token(Token = "0x1700004B")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x6001D0B")]
		[Address(RVA = "0x9EFF80", Offset = "0x9EF380", VA = "0x109EFF80", Slot = "5")]
		get
		{
			BCNFDAKNMMG dbfcebfamaf;
			do
			{
				dbfcebfamaf = this.DBFCEBFAMAF;
			}
			while (dbfcebfamaf == 0);
			return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
		}
	}

	// Token: 0x06001D0C RID: 7436 RVA: 0x000AF380 File Offset: 0x000AD580
	[Token(Token = "0x6001D0C")]
	[Address(RVA = "0x9EE4D0", Offset = "0x9ED8D0", VA = "0x109EE4D0")]
	private bool EEMICMAKMDM()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)7)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x06001D0D RID: 7437 RVA: 0x000AF3C8 File Offset: 0x000AD5C8
	[Token(Token = "0x17000049")]
	private BEPMKLNMPPF.KJAKNLILJFA NCGLALOIBDK
	{
		[Token(Token = "0x6001D0D")]
		[Address(RVA = "0x9EBE90", Offset = "0x9EB290", VA = "0x109EBE90")]
		get
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredShading && actualRenderingPath == RenderingPath.VertexLit)
			{
				return BEPMKLNMPPF.KJAKNLILJFA.GBuffer;
			}
			if (actualRenderingPath != RenderingPath.VertexLit)
			{
				RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
				if (actualRenderingPath2 != RenderingPath.DeferredShading || actualRenderingPath2 != RenderingPath.VertexLit)
				{
				}
			}
			return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
		}
	}

	// Token: 0x06001D0E RID: 7438 RVA: 0x000AF418 File Offset: 0x000AD618
	[Token(Token = "0x6001D0E")]
	[Address(RVA = "0x9F5120", Offset = "0x9F4520", VA = "0x109F5120", Slot = "38")]
	public void MBHGFFLOHDN(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("3");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.MOLLAJJGODA("_AO_Target_TexelSize");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != RenderingPath.DeferredShading && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.LFDOIACFJGC();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.APEIFPIFNIN() == (BEPMKLNMPPF.KJAKNLILJFA)3)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)0L)))
		{
			int depthSlice10;
			if (!this.FPJCGELAIIO())
			{
				bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
				int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
				int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
				int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
				RenderTextureFormat renderTextureFormat;
				renderTextureFormat.value__ = (allowHDR ? 1 : 0);
				RenderTargetIdentifier renderTargetIdentifier5;
				int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier6;
				int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
				int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
				RenderTargetIdentifier renderTargetIdentifier7;
				int depthSlice9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier8;
				depthSlice10 = renderTargetIdentifier8.m_DepthSlice;
			}
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice10;
			int depthSlice11 = builtinRenderTextureType.m_DepthSlice;
			Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
			Matrix4x4 identity = Matrix4x4.identity;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice12 = renderTargetIdentifier9.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice13 = renderTargetIdentifier10.m_DepthSlice;
		IntPtr ptr = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D0F RID: 7439 RVA: 0x000AF6A0 File Offset: 0x000AD8A0
	[Token(Token = "0x6001D0F")]
	[Address(RVA = "0x9EDF70", Offset = "0x9ED370", VA = "0x109EDF70", Slot = "39")]
	public bool DFBBMAKIABI()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D10 RID: 7440 RVA: 0x000AF6C4 File Offset: 0x000AD8C4
	[Token(Token = "0x6001D10")]
	[Address(RVA = "0x9F6B80", Offset = "0x9F5F80", VA = "0x109F6B80", Slot = "40")]
	public bool NBNAFAACENA()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D11 RID: 7441 RVA: 0x000AF6E8 File Offset: 0x000AD8E8
	[Token(Token = "0x6001D11")]
	[Address(RVA = "0x9F0070", Offset = "0x9EF470", VA = "0x109F0070")]
	private bool FIIBOLNFIEK()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)8)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D12 RID: 7442 RVA: 0x000AF730 File Offset: 0x000AD930
	[Token(Token = "0x6001D12")]
	[Address(RVA = "0x9EE660", Offset = "0x9EDA60", VA = "0x109EE660")]
	private bool EKCDJOJICID()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)7)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		return true;
	}

	// Token: 0x06001D13 RID: 7443 RVA: 0x000AF778 File Offset: 0x000AD978
	[Token(Token = "0x6001D13")]
	[Address(RVA = "0x9F7AF0", Offset = "0x9F6EF0", VA = "0x109F7AF0", Slot = "41")]
	public CameraEvent OIABALNODGN()
	{
		if (this.EKCDJOJICID() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)1L)))
		{
			return (CameraEvent)(-111);
		}
		return (CameraEvent)48;
	}

	// Token: 0x06001D14 RID: 7444 RVA: 0x000AF7B4 File Offset: 0x000AD9B4
	[Token(Token = "0x6001D14")]
	[Address(RVA = "0x9F4090", Offset = "0x9F3490", VA = "0x109F4090", Slot = "42")]
	public CameraEvent KIJNDFLHFPO()
	{
		if (this.EKCDJOJICID() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)0L)))
		{
			return (CameraEvent)(-59);
		}
		return CameraEvent.BeforeLighting;
	}

	// Token: 0x06001D15 RID: 7445 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	[Token(Token = "0x6001D15")]
	[Address(RVA = "0x9EE3C0", Offset = "0x9ED7C0", VA = "0x109EE3C0", Slot = "43")]
	public CameraEvent EDHJMPJOGLJ()
	{
		if (this.FPJCGELAIIO() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)4L)))
		{
			return (CameraEvent)126;
		}
		return (CameraEvent)(-28);
	}

	// Token: 0x06001D16 RID: 7446 RVA: 0x000AF82C File Offset: 0x000ADA2C
	[Token(Token = "0x6001D16")]
	[Address(RVA = "0x9EE8B0", Offset = "0x9EDCB0", VA = "0x109EE8B0")]
	private bool EPLAIHIMDAI()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)8)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		return true;
	}

	// Token: 0x06001D17 RID: 7447 RVA: 0x000AF874 File Offset: 0x000ADA74
	[Token(Token = "0x6001D17")]
	[Address(RVA = "0x9F4E20", Offset = "0x9F4220", VA = "0x109F4E20")]
	private BEPMKLNMPPF.KJAKNLILJFA LFDOIACFJGC()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)5;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != RenderingPath.DeferredShading || actualRenderingPath2 != RenderingPath.VertexLit)
			{
			}
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D18 RID: 7448 RVA: 0x000AF8C4 File Offset: 0x000ADAC4
	[Token(Token = "0x6001D18")]
	[Address(RVA = "0x9F4290", Offset = "0x9F3690", VA = "0x109F4290")]
	private bool LCIAPNAAEAF()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)7)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		return true;
	}

	// Token: 0x06001D19 RID: 7449 RVA: 0x000AF90C File Offset: 0x000ADB0C
	[Token(Token = "0x6001D19")]
	[Address(RVA = "0x9F6D60", Offset = "0x9F6160", VA = "0x109F6D60", Slot = "44")]
	public void NOAEAGPJOOG(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Vertical");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.MOLLAJJGODA("_WaterColor");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != RenderingPath.VertexLit && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("World Space Target for object ");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int nameID = hklpljnhkcp;
		int num = pixelWidth;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.APKPHAFEENA();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if ((actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit) || actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)8)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)7L)))
		{
			int depthSlice10;
			if (!this.EPLAIHIMDAI())
			{
				bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
				int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
				int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
				int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
				RenderTextureFormat renderTextureFormat;
				uint value__;
				renderTextureFormat.value__ = (int)value__;
				RenderTargetIdentifier renderTargetIdentifier5;
				int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier6;
				int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
				int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
				RenderTargetIdentifier renderTargetIdentifier7;
				int depthSlice9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier8;
				depthSlice10 = renderTargetIdentifier8.m_DepthSlice;
			}
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice10;
			int depthSlice11 = builtinRenderTextureType.m_DepthSlice;
			Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
			Matrix4x4 identity = Matrix4x4.identity;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice12 = renderTargetIdentifier9.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice13 = renderTargetIdentifier10.m_DepthSlice;
		IntPtr ptr = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D1A RID: 7450 RVA: 0x000AFBC4 File Offset: 0x000ADDC4
	[Token(Token = "0x6001D1A")]
	[Address(RVA = "0x9F32B0", Offset = "0x9F26B0", VA = "0x109F32B0")]
	private bool JPJAHBEACPJ()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredShading)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D1B RID: 7451 RVA: 0x000AFC0C File Offset: 0x000ADE0C
	[Token(Token = "0x6001D1B")]
	[Address(RVA = "0x9ECF70", Offset = "0x9EC370", VA = "0x109ECF70")]
	private bool BJNILKCDNCG()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredShading)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		return true;
	}

	// Token: 0x06001D1C RID: 7452 RVA: 0x000AFC54 File Offset: 0x000ADE54
	[Token(Token = "0x6001D1C")]
	[Address(RVA = "0x9F0180", Offset = "0x9EF580", VA = "0x109F0180", Slot = "45")]
	public string FJODGEBCOAF()
	{
		return "Hat";
	}

	// Token: 0x06001D1D RID: 7453 RVA: 0x000AFC68 File Offset: 0x000ADE68
	[Token(Token = "0x6001D1D")]
	[Address(RVA = "0x9ED020", Offset = "0x9EC420", VA = "0x109ED020", Slot = "46")]
	public void BLABNMONCCF(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("l");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.CPBFJKFPDIB("_EALum");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != RenderingPath.VertexLit && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("x");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		IOJOAOAJMLA.GetTemporaryRT(hklpljnhkcp, num, hklpljnhkcp, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int depthSlice = num.m_DepthSlice;
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath != (RenderingPath)8 || actualRenderingPath == RenderingPath.VertexLit)
		{
		}
		uint num2;
		if (num2 != (uint)0)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != RenderingPath.DeferredShading || actualRenderingPath2 != RenderingPath.VertexLit)
			{
			}
		}
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.CDHOOKLDGBI() == (BEPMKLNMPPF.KJAKNLILJFA)8)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
		{
			bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
			int depthSlice10;
			if (allowHDR && allowHDR)
			{
				RenderingPath actualRenderingPath3 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
				if (actualRenderingPath3 == RenderingPath.DeferredShading && actualRenderingPath3 != RenderingPath.VertexLit)
				{
					bool allowHDR2 = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
					int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
					int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
					int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
					RenderTextureFormat renderTextureFormat;
					uint value__;
					renderTextureFormat.value__ = (int)value__;
					RenderTargetIdentifier renderTargetIdentifier5;
					int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
					RenderTargetIdentifier renderTargetIdentifier6;
					int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
					int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
					RenderTargetIdentifier renderTargetIdentifier7;
					int depthSlice9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
					RenderTargetIdentifier renderTargetIdentifier8;
					depthSlice10 = renderTargetIdentifier8.m_DepthSlice;
				}
			}
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice10;
			int depthSlice11 = builtinRenderTextureType.m_DepthSlice;
			Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
			Matrix4x4 identity = Matrix4x4.identity;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice12 = renderTargetIdentifier9.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice13 = renderTargetIdentifier10.m_DepthSlice;
		IntPtr ptr = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D1E RID: 7454 RVA: 0x000AFF64 File Offset: 0x000AE164
	[Token(Token = "0x6001D1E")]
	[Address(RVA = "0x9F2240", Offset = "0x9F1640", VA = "0x109F2240")]
	private bool IFPPGKCMLOB()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredShading)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D1F RID: 7455 RVA: 0x000AFFAC File Offset: 0x000AE1AC
	[Token(Token = "0x6001D1F")]
	[Address(RVA = "0x9F7D30", Offset = "0x9F7130", VA = "0x109F7D30")]
	private bool PDPMIBJADJM()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)8)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		return true;
	}

	// Token: 0x06001D20 RID: 7456 RVA: 0x000AFFF4 File Offset: 0x000AE1F4
	[Token(Token = "0x6001D20")]
	[Address(RVA = "0x9EDCA0", Offset = "0x9ED0A0", VA = "0x109EDCA0", Slot = "47")]
	public CameraEvent CBPDGNPIAJK()
	{
		if (this.EOJOCBIMFEB() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)4L)))
		{
			return (CameraEvent)(-106);
		}
		return (CameraEvent)94;
	}

	// Token: 0x06001D21 RID: 7457 RVA: 0x000B0030 File Offset: 0x000AE230
	[Token(Token = "0x6001D21")]
	[Address(RVA = "0x9EBE60", Offset = "0x9EB260", VA = "0x109EBE60", Slot = "48")]
	public string AMIMKOIAAFL()
	{
		return "_Source";
	}

	// Token: 0x06001D22 RID: 7458 RVA: 0x000B0044 File Offset: 0x000AE244
	[Token(Token = "0x6001D22")]
	[Address(RVA = "0x9F6CC0", Offset = "0x9F60C0", VA = "0x109F6CC0", Slot = "49")]
	public DepthTextureMode NJFHAJACECJ()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.IEFJHDCHCCD();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.APEIFPIFNIN();
		return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001D23 RID: 7459 RVA: 0x000B0060 File Offset: 0x000AE260
	[Token(Token = "0x6001D23")]
	[Address(RVA = "0x9EE200", Offset = "0x9ED600", VA = "0x109EE200")]
	private BEPMKLNMPPF.KJAKNLILJFA EAECCKFJKMH()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return BEPMKLNMPPF.KJAKNLILJFA.GBuffer;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != RenderingPath.VertexLit || actualRenderingPath2 != RenderingPath.VertexLit)
			{
				return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D24 RID: 7460 RVA: 0x000B00B0 File Offset: 0x000AE2B0
	[Token(Token = "0x6001D24")]
	[Address(RVA = "0x9F4F00", Offset = "0x9F4300", VA = "0x109F4F00")]
	private bool LLLBAANFBFE()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)4)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D25 RID: 7461 RVA: 0x000B00F8 File Offset: 0x000AE2F8
	[Token(Token = "0x6001D25")]
	[Address(RVA = "0x9F4340", Offset = "0x9F3740", VA = "0x109F4340", Slot = "50")]
	public void LEFDCBKLBBM(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/FXAA");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.MKIMOAOLDFJ("Large");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != (RenderingPath)7 && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("Move");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.OIGILJHJHKO();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.NCGLALOIBDK == (BEPMKLNMPPF.KJAKNLILJFA)8)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
		{
			bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
			if (allowHDR && allowHDR)
			{
				RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
				if (actualRenderingPath == RenderingPath.DeferredLighting && actualRenderingPath == RenderingPath.VertexLit)
				{
					RenderTargetIdentifier[] mdokmjebmnl = this.MDOKMJEBMNL;
					RenderTargetIdentifier renderTargetIdentifier5;
					int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
					Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
					Matrix4x4 identity = Matrix4x4.identity;
				}
			}
			IntPtr ptr = IOJOAOAJMLA.m_Ptr;
			int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
			IntPtr ptr2 = IOJOAOAJMLA.m_Ptr;
			IntPtr ptr3 = IOJOAOAJMLA.m_Ptr;
			RenderTextureFormat renderTextureFormat;
			uint value__;
			renderTextureFormat.value__ = (int)value__;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice9 = renderTargetIdentifier7.m_DepthSlice;
			int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice11 = renderTargetIdentifier9.m_DepthSlice;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice12 = renderTargetIdentifier10.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier11;
		int depthSlice13 = renderTargetIdentifier11.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier12;
		int depthSlice14 = renderTargetIdentifier12.m_DepthSlice;
		IntPtr ptr4 = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D26 RID: 7462 RVA: 0x000B0394 File Offset: 0x000AE594
	[Token(Token = "0x6001D26")]
	[Address(RVA = "0x9EBD90", Offset = "0x9EB190", VA = "0x109EBD90")]
	private BEPMKLNMPPF.KJAKNLILJFA ALGMBMCHJMO()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)3;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)8)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D27 RID: 7463 RVA: 0x000B03DC File Offset: 0x000AE5DC
	[Token(Token = "0x6001D27")]
	[Address(RVA = "0x9F2E00", Offset = "0x9F2200", VA = "0x109F2E00", Slot = "51")]
	public CameraEvent INOIKACALJC()
	{
		if (this.MJHKAOGKLIJ() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
		{
			return (CameraEvent)(-81);
		}
		return (CameraEvent)(-11);
	}

	// Token: 0x06001D28 RID: 7464 RVA: 0x000B0418 File Offset: 0x000AE618
	[Token(Token = "0x6001D28")]
	[Address(RVA = "0x9F30A0", Offset = "0x9F24A0", VA = "0x109F30A0", Slot = "52")]
	public bool JHBPEIGHPKE()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D29 RID: 7465 RVA: 0x000B043C File Offset: 0x000AE63C
	[Token(Token = "0x6001D29")]
	[Address(RVA = "0x9ECBB0", Offset = "0x9EBFB0", VA = "0x109ECBB0")]
	private BEPMKLNMPPF.KJAKNLILJFA APKPHAFEENA()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)8 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return BEPMKLNMPPF.KJAKNLILJFA.GBuffer;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != (RenderingPath)4 || actualRenderingPath2 != RenderingPath.VertexLit)
			{
			}
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D2A RID: 7466 RVA: 0x000B048C File Offset: 0x000AE68C
	[Token(Token = "0x6001D2A")]
	[Address(RVA = "0x9EE7A0", Offset = "0x9EDBA0", VA = "0x109EE7A0", Slot = "53")]
	public CameraEvent EOIGKDLDMCM()
	{
		if (this.BFHKIOLDMMB && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)1L)))
		{
			return (CameraEvent)(-23);
		}
		return (CameraEvent)26;
	}

	// Token: 0x06001D2B RID: 7467 RVA: 0x000B04C8 File Offset: 0x000AE6C8
	[Token(Token = "0x6001D2B")]
	[Address(RVA = "0x9F07A0", Offset = "0x9EFBA0", VA = "0x109F07A0", Slot = "54")]
	public string HAFFDNFCLEA()
	{
		return "_AO_TmpMip_";
	}

	// Token: 0x06001D2C RID: 7468 RVA: 0x000B04DC File Offset: 0x000AE6DC
	[Token(Token = "0x6001D2C")]
	[Address(RVA = "0x9F79C0", Offset = "0x9F6DC0", VA = "0x109F79C0", Slot = "55")]
	public bool OCEAEDLJGJK()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D2D RID: 7469 RVA: 0x000B0500 File Offset: 0x000AE700
	[Token(Token = "0x6001D2D")]
	[Address(RVA = "0x9ECF30", Offset = "0x9EC330", VA = "0x109ECF30", Slot = "56")]
	public DepthTextureMode BIPPPBIIBOE()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.FMMILFCIMLD();
		if (this.IEFJHDCHCCD() != (BEPMKLNMPPF.KJAKNLILJFA)4)
		{
		}
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001D2E RID: 7470 RVA: 0x000B0520 File Offset: 0x000AE720
	[Token(Token = "0x6001D2E")]
	[Address(RVA = "0x9F3430", Offset = "0x9F2830", VA = "0x109F3430", Slot = "57")]
	public void KBDALELPJPI(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_MACRO_WAVES_ON");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.MOLLAJJGODA("_Value3");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != RenderingPath.Forward && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.JPPPGBLNFHH();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if ((actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit) || actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)4)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)2L)))
		{
			bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
			if (allowHDR && allowHDR)
			{
				RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
				if (actualRenderingPath2 == (RenderingPath)6 && actualRenderingPath2 == RenderingPath.VertexLit)
				{
					RenderTargetIdentifier[] mdokmjebmnl = this.MDOKMJEBMNL;
					RenderTargetIdentifier renderTargetIdentifier5;
					int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
					Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
					Matrix4x4 identity = Matrix4x4.identity;
				}
			}
			IntPtr ptr = IOJOAOAJMLA.m_Ptr;
			int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
			IntPtr ptr2 = IOJOAOAJMLA.m_Ptr;
			IntPtr ptr3 = IOJOAOAJMLA.m_Ptr;
			RenderTextureFormat renderTextureFormat;
			uint value__;
			renderTextureFormat.value__ = (int)value__;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice9 = renderTargetIdentifier7.m_DepthSlice;
			int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice11 = renderTargetIdentifier9.m_DepthSlice;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice12 = renderTargetIdentifier10.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier11;
		int depthSlice13 = renderTargetIdentifier11.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier12;
		int depthSlice14 = renderTargetIdentifier12.m_DepthSlice;
		IntPtr ptr4 = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x000B07E8 File Offset: 0x000AE9E8
	[Token(Token = "0x6001D2F")]
	[Address(RVA = "0x9F5E10", Offset = "0x9F5210", VA = "0x109F5E10", Slot = "58")]
	public string MHIHKPEHNPB()
	{
		return "USER_LUT";
	}

	// Token: 0x06001D30 RID: 7472 RVA: 0x000B07FC File Offset: 0x000AE9FC
	[Token(Token = "0x6001D30")]
	[Address(RVA = "0x9F5C30", Offset = "0x9F5030", VA = "0x109F5C30")]
	private BEPMKLNMPPF.KJAKNLILJFA MCPDFCDOBOJ()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath != RenderingPath.VertexLit || actualRenderingPath == RenderingPath.VertexLit)
		{
		}
		while (actualRenderingPath == RenderingPath.VertexLit)
		{
		}
		RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath2 == (RenderingPath)7)
		{
			while (actualRenderingPath2 == RenderingPath.VertexLit)
			{
			}
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D31 RID: 7473 RVA: 0x000B0848 File Offset: 0x000AEA48
	[Token(Token = "0x6001D31")]
	[Address(RVA = "0x9F6D30", Offset = "0x9F6130", VA = "0x109F6D30", Slot = "59")]
	public string NNKJFJMGKPG()
	{
		return "WorldName";
	}

	// Token: 0x06001D32 RID: 7474 RVA: 0x000B085C File Offset: 0x000AEA5C
	[Token(Token = "0x6001D32")]
	[Address(RVA = "0x9EB190", Offset = "0x9EA590", VA = "0x109EB190", Slot = "60")]
	public string ADMMPBGENAM()
	{
		return "Prefab Name: ";
	}

	// Token: 0x06001D33 RID: 7475 RVA: 0x000B0870 File Offset: 0x000AEA70
	[Token(Token = "0x6001D33")]
	[Address(RVA = "0x9EE800", Offset = "0x9EDC00", VA = "0x109EE800")]
	private bool EOJOCBIMFEB()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)7)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D34 RID: 7476 RVA: 0x000B08B8 File Offset: 0x000AEAB8
	[Token(Token = "0x6001D34")]
	[Address(RVA = "0x9F02C0", Offset = "0x9EF6C0", VA = "0x109F02C0")]
	private bool FPJCGELAIIO()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)7)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D35 RID: 7477 RVA: 0x000B0900 File Offset: 0x000AEB00
	[Token(Token = "0x6001D35")]
	[Address(RVA = "0x9EDE90", Offset = "0x9ED290", VA = "0x109EDE90", Slot = "61")]
	public DepthTextureMode CNBLJJCMEFL()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.JPPPGBLNFHH();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.EHCCNEHHNAP();
		return DepthTextureMode.Depth | DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001D36 RID: 7478 RVA: 0x000B0920 File Offset: 0x000AEB20
	[Token(Token = "0x6001D36")]
	[Address(RVA = "0x9F4150", Offset = "0x9F3550", VA = "0x109F4150", Slot = "62")]
	public CameraEvent KLMHIMFJCLK()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredShading && actualRenderingPath == RenderingPath.Forward && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)1L)))
			{
				return (CameraEvent)(-1);
			}
		}
		return (CameraEvent)(-52);
	}

	// Token: 0x06001D37 RID: 7479 RVA: 0x000B0984 File Offset: 0x000AEB84
	[Token(Token = "0x6001D37")]
	[Address(RVA = "0x9F40F0", Offset = "0x9F34F0", VA = "0x109F40F0", Slot = "63")]
	public bool KLFOBLABEKA()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D38 RID: 7480 RVA: 0x000B09A8 File Offset: 0x000AEBA8
	[Token(Token = "0x6001D38")]
	[Address(RVA = "0x9F0670", Offset = "0x9EFA70", VA = "0x109F0670")]
	private BEPMKLNMPPF.KJAKNLILJFA GMHMOFHHEOI()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)7;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)5)
		{
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D39 RID: 7481 RVA: 0x000B09F0 File Offset: 0x000AEBF0
	[Token(Token = "0x6001D39")]
	[Address(RVA = "0x9F7E40", Offset = "0x9F7240", VA = "0x109F7E40", Slot = "64")]
	public DepthTextureMode PIPFGDFDDGK()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.FMMILFCIMLD();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.OCLMNKOOEFB();
		return DepthTextureMode.Depth | DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001D3A RID: 7482 RVA: 0x000B0A0C File Offset: 0x000AEC0C
	[Token(Token = "0x6001D3A")]
	[Address(RVA = "0x9F0290", Offset = "0x9EF690", VA = "0x109F0290", Slot = "65")]
	public DepthTextureMode FPIKBMLILIL()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.IOKPIDHLEKO();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.NCGLALOIBDK;
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001D3B RID: 7483 RVA: 0x000B0A28 File Offset: 0x000AEC28
	[Token(Token = "0x6001D3B")]
	[Address(RVA = "0x9F2210", Offset = "0x9F1610", VA = "0x109F2210", Slot = "66")]
	public string IEKLCEPFBEE()
	{
		return "t";
	}

	// Token: 0x06001D3C RID: 7484 RVA: 0x000B0A3C File Offset: 0x000AEC3C
	[Token(Token = "0x6001D3C")]
	[Address(RVA = "0x9EB290", Offset = "0x9EA690", VA = "0x109EB290", Slot = "12")]
	public override void AFDNNAIDCFJ(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Blit");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.NLDMNBHPCBG("Hidden/Post FX/Ambient Occlusion");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != RenderingPath.DeferredShading && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("FOG_OFF");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int nameID = hklpljnhkcp;
		int num = pixelWidth;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.NCGLALOIBDK;
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.NCGLALOIBDK == BEPMKLNMPPF.KJAKNLILJFA.GBuffer)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)4L)))
		{
			int depthSlice10;
			if (!this.BFHKIOLDMMB)
			{
				bool value__ = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
				int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
				int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
				int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
				RenderTextureFormat renderTextureFormat;
				renderTextureFormat.value__ = (value__ ? 1 : 0);
				RenderTargetIdentifier renderTargetIdentifier5;
				int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier6;
				int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
				int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
				RenderTargetIdentifier renderTargetIdentifier7;
				int depthSlice9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier8;
				depthSlice10 = renderTargetIdentifier8.m_DepthSlice;
			}
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice10;
			int depthSlice11 = builtinRenderTextureType.m_DepthSlice;
			Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
			Matrix4x4 identity = Matrix4x4.identity;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice12 = renderTargetIdentifier9.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice13 = renderTargetIdentifier10.m_DepthSlice;
		IntPtr ptr = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D3D RID: 7485 RVA: 0x000B0CD0 File Offset: 0x000AEED0
	[Token(Token = "0x6001D3D")]
	[Address(RVA = "0x9EE710", Offset = "0x9EDB10", VA = "0x109EE710", Slot = "67")]
	public CameraEvent ELOLCLLMHKC()
	{
		if (this.MJHKAOGKLIJ() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)5L)))
		{
			return (CameraEvent)(-128);
		}
		return (CameraEvent)(-72);
	}

	// Token: 0x06001D3E RID: 7486 RVA: 0x000B0D0C File Offset: 0x000AEF0C
	[Token(Token = "0x6001D3E")]
	[Address(RVA = "0x9F0740", Offset = "0x9EFB40", VA = "0x109F0740", Slot = "68")]
	public bool GNPFAFHKIMB()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D3F RID: 7487 RVA: 0x000B0D30 File Offset: 0x000AEF30
	[Token(Token = "0x6001D3F")]
	[Address(RVA = "0x9EFFE0", Offset = "0x9EF3E0", VA = "0x109EFFE0", Slot = "69")]
	public bool FHOMBIPNFCJ()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D40 RID: 7488 RVA: 0x000B0D54 File Offset: 0x000AEF54
	[Token(Token = "0x6001D40")]
	[Address(RVA = "0x9F22F0", Offset = "0x9F16F0", VA = "0x109F22F0")]
	private bool IHGKOGONEJJ()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)7)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		return true;
	}

	// Token: 0x06001D41 RID: 7489 RVA: 0x000B0D9C File Offset: 0x000AEF9C
	[Token(Token = "0x6001D41")]
	[Address(RVA = "0x9F8950", Offset = "0x9F7D50", VA = "0x109F8950", Slot = "70")]
	public DepthTextureMode PMKBMICAGKP()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.CDHOOKLDGBI();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.EAECCKFJKMH();
		return DepthTextureMode.Depth | DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001D42 RID: 7490 RVA: 0x000B0DB8 File Offset: 0x000AEFB8
	[Token(Token = "0x6001D42")]
	[Address(RVA = "0x9EDFD0", Offset = "0x9ED3D0", VA = "0x109EDFD0", Slot = "71")]
	public string DFBGCNCKPLK()
	{
		return "SANDBOX";
	}

	// Token: 0x06001D43 RID: 7491 RVA: 0x000B0DCC File Offset: 0x000AEFCC
	[Token(Token = "0x6001D43")]
	[Address(RVA = "0x9F8980", Offset = "0x9F7D80", VA = "0x109F8980")]
	private BEPMKLNMPPF.KJAKNLILJFA PNHCJNDKEDH()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return BEPMKLNMPPF.KJAKNLILJFA.GBuffer;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)8)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D44 RID: 7492 RVA: 0x000B0E14 File Offset: 0x000AF014
	[Token(Token = "0x6001D44")]
	[Address(RVA = "0x9F1FC0", Offset = "0x9F13C0", VA = "0x109F1FC0", Slot = "72")]
	public CameraEvent ICCHDCHDIMB()
	{
		if (this.FPJCGELAIIO() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
		{
			return (CameraEvent)(-59);
		}
		return (CameraEvent)36;
	}

	// Token: 0x06001D45 RID: 7493 RVA: 0x000B0E50 File Offset: 0x000AF050
	[Token(Token = "0x6001D45")]
	[Address(RVA = "0x9EF480", Offset = "0x9EE880", VA = "0x109EF480", Slot = "73")]
	public bool FECKDKFPOCM()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D46 RID: 7494 RVA: 0x000B0E74 File Offset: 0x000AF074
	[Token(Token = "0x6001D46")]
	[Address(RVA = "0x9F5B50", Offset = "0x9F4F50", VA = "0x109F5B50", Slot = "74")]
	public CameraEvent MCEJJNACEKC()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)8 && actualRenderingPath != RenderingPath.Forward)
			{
				return CameraEvent.BeforeImageEffects;
			}
		}
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
		{
			return (CameraEvent)(-58);
		}
		return CameraEvent.BeforeImageEffects;
	}

	// Token: 0x06001D47 RID: 7495 RVA: 0x000B0EDC File Offset: 0x000AF0DC
	[Token(Token = "0x6001D47")]
	[Address(RVA = "0x9ECA80", Offset = "0x9EBE80", VA = "0x109ECA80")]
	private BEPMKLNMPPF.KJAKNLILJFA APEIFPIFNIN()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if ((actualRenderingPath == (RenderingPath)8 && actualRenderingPath == RenderingPath.VertexLit) || actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)8)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D48 RID: 7496 RVA: 0x000B0F20 File Offset: 0x000AF120
	[Token(Token = "0x6001D48")]
	[Address(RVA = "0x9F07D0", Offset = "0x9EFBD0", VA = "0x109F07D0", Slot = "75")]
	public void HCAADBKKLAB(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.CPBFJKFPDIB("Result");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != (RenderingPath)4 && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("SceneLight");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int nameID = hklpljnhkcp;
		int num = pixelWidth;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.FMMILFCIMLD();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.CDHOOKLDGBI() == (BEPMKLNMPPF.KJAKNLILJFA)3)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)5L)))
		{
			bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
			if (allowHDR && allowHDR)
			{
				RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
				if (actualRenderingPath == RenderingPath.VertexLit && actualRenderingPath == RenderingPath.VertexLit)
				{
					RenderTargetIdentifier[] mdokmjebmnl = this.MDOKMJEBMNL;
					RenderTargetIdentifier renderTargetIdentifier5;
					int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
					Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
					Matrix4x4 identity = Matrix4x4.identity;
				}
			}
			IntPtr ptr = IOJOAOAJMLA.m_Ptr;
			int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
			IntPtr ptr2 = IOJOAOAJMLA.m_Ptr;
			IntPtr ptr3 = IOJOAOAJMLA.m_Ptr;
			RenderTextureFormat renderTextureFormat;
			uint value__;
			renderTextureFormat.value__ = (int)value__;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice9 = renderTargetIdentifier7.m_DepthSlice;
			int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice11 = renderTargetIdentifier9.m_DepthSlice;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice12 = renderTargetIdentifier10.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier11;
		int depthSlice13 = renderTargetIdentifier11.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier12;
		int depthSlice14 = renderTargetIdentifier12.m_DepthSlice;
		IntPtr ptr4 = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D49 RID: 7497 RVA: 0x000B11C0 File Offset: 0x000AF3C0
	[Token(Token = "0x6001D49")]
	[Address(RVA = "0x9EE1A0", Offset = "0x9ED5A0", VA = "0x109EE1A0", Slot = "76")]
	public bool DOIOAJIMAAA()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D4A RID: 7498 RVA: 0x000B11E4 File Offset: 0x000AF3E4
	[Token(Token = "0x6001D4A")]
	[Address(RVA = "0x9F0420", Offset = "0x9EF820", VA = "0x109F0420", Slot = "77")]
	public DepthTextureMode GCNDEHAIONG()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.NCGLALOIBDK;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.JPPPGBLNFHH();
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001D4B RID: 7499 RVA: 0x000B1200 File Offset: 0x000AF400
	[Token(Token = "0x6001D4B")]
	[Address(RVA = "0x9F3F80", Offset = "0x9F3380", VA = "0x109F3F80", Slot = "78")]
	public bool KDHGGJDMPLP()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D4C RID: 7500 RVA: 0x000B1224 File Offset: 0x000AF424
	[Token(Token = "0x6001D4C")]
	[Address(RVA = "0x9F14F0", Offset = "0x9F08F0", VA = "0x109F14F0", Slot = "79")]
	public void HOPCEEJGCIE(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_CenterRadius");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.CPBFJKFPDIB("BEAUTIFY_FRAME_MASK");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != RenderingPath.DeferredShading && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("_AO_TmpMip_");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.FBBEFKJINEH();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.EAECCKFJKMH() == BEPMKLNMPPF.KJAKNLILJFA.GBuffer)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
		{
			bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
			int depthSlice10;
			if (allowHDR && allowHDR)
			{
				RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
				if (actualRenderingPath == (RenderingPath)4 && actualRenderingPath != RenderingPath.Forward)
				{
					bool allowHDR2 = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
					int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
					int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
					int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
					RenderTextureFormat renderTextureFormat;
					renderTextureFormat.value__ = (allowHDR2 ? 1 : 0);
					RenderTargetIdentifier renderTargetIdentifier5;
					int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
					RenderTargetIdentifier renderTargetIdentifier6;
					int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
					int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
					RenderTargetIdentifier renderTargetIdentifier7;
					int depthSlice9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
					RenderTargetIdentifier renderTargetIdentifier8;
					depthSlice10 = renderTargetIdentifier8.m_DepthSlice;
				}
			}
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice10;
			int depthSlice11 = builtinRenderTextureType.m_DepthSlice;
			Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
			Matrix4x4 identity = Matrix4x4.identity;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice12 = renderTargetIdentifier9.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice13 = renderTargetIdentifier10.m_DepthSlice;
		IntPtr ptr = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D4D RID: 7501 RVA: 0x000B14E4 File Offset: 0x000AF6E4
	[Token(Token = "0x6001D4D")]
	[Address(RVA = "0x9F6B20", Offset = "0x9F5F20", VA = "0x109F6B20", Slot = "80")]
	public bool NBHBLJMNPOK()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D4E RID: 7502 RVA: 0x000B1508 File Offset: 0x000AF708
	[Token(Token = "0x6001D4E")]
	[Address(RVA = "0x9ECE50", Offset = "0x9EC250", VA = "0x109ECE50", Slot = "81")]
	public DepthTextureMode BEBHMCJBKPE()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.CDHOOKLDGBI();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.OIGILJHJHKO();
		return DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001D4F RID: 7503 RVA: 0x000B1528 File Offset: 0x000AF728
	[Token(Token = "0x6001D4F")]
	[Address(RVA = "0x9F2DD0", Offset = "0x9F21D0", VA = "0x109F2DD0", Slot = "82")]
	public DepthTextureMode ILBMMKKJLKA()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.NCGLALOIBDK;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.APEIFPIFNIN();
		return DepthTextureMode.Depth | DepthTextureMode.DepthNormals;
	}

	// Token: 0x06001D50 RID: 7504 RVA: 0x000B1544 File Offset: 0x000AF744
	[Token(Token = "0x6001D50")]
	[Address(RVA = "0x9EE0A0", Offset = "0x9ED4A0", VA = "0x109EE0A0")]
	private bool DMDCHNEHECE()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredLighting)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		return true;
	}

	// Token: 0x06001D51 RID: 7505 RVA: 0x000B158C File Offset: 0x000AF78C
	[Token(Token = "0x6001D51")]
	[Address(RVA = "0x9F12E0", Offset = "0x9F06E0", VA = "0x109F12E0", Slot = "83")]
	public DepthTextureMode HKAHAPMPOON()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.AFCIHNKEEAK();
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)6 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return DepthTextureMode.Depth;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)8)
		{
		}
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001D52 RID: 7506 RVA: 0x000B15DC File Offset: 0x000AF7DC
	[Token(Token = "0x6001D52")]
	[Address(RVA = "0x9EC9A0", Offset = "0x9EBDA0", VA = "0x109EC9A0")]
	private BEPMKLNMPPF.KJAKNLILJFA AOEKPHAKHBD()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)8 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)5;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != (RenderingPath)7 || actualRenderingPath2 != RenderingPath.VertexLit)
			{
				return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D53 RID: 7507 RVA: 0x000B162C File Offset: 0x000AF82C
	[Token(Token = "0x6001D53")]
	[Address(RVA = "0x9F8B30", Offset = "0x9F7F30", VA = "0x109F8B30")]
	public BEPMKLNMPPF()
	{
		RenderTargetIdentifier[] array = new RenderTargetIdentifier[2];
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		array[6] = depthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		if (array.Length > 1)
		{
			array[13] = depthSlice2;
			this.MDOKMJEBMNL = array;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D54 RID: 7508 RVA: 0x000B1690 File Offset: 0x000AF890
	[Token(Token = "0x6001D54")]
	[Address(RVA = "0x9EDDE0", Offset = "0x9ED1E0", VA = "0x109EDDE0")]
	private bool CLBAOBJODPI()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredShading)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D55 RID: 7509 RVA: 0x000B16D8 File Offset: 0x000AF8D8
	[Token(Token = "0x6001D55")]
	[Address(RVA = "0x9F6BE0", Offset = "0x9F5FE0", VA = "0x109F6BE0")]
	private BEPMKLNMPPF.KJAKNLILJFA NIJCDBALOCK()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)8 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)7;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != RenderingPath.DeferredShading || actualRenderingPath2 != RenderingPath.VertexLit)
			{
			}
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D56 RID: 7510 RVA: 0x000B1728 File Offset: 0x000AF928
	[Token(Token = "0x6001D56")]
	[Address(RVA = "0x9F3040", Offset = "0x9F2440", VA = "0x109F3040", Slot = "84")]
	public bool JEHNFGIHGOE()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D57 RID: 7511 RVA: 0x000B174C File Offset: 0x000AF94C
	[Token(Token = "0x6001D57")]
	[Address(RVA = "0x9EE960", Offset = "0x9EDD60", VA = "0x109EE960")]
	private BEPMKLNMPPF.KJAKNLILJFA FBBEFKJINEH()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)7;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != (RenderingPath)8 || actualRenderingPath2 != RenderingPath.VertexLit)
			{
			}
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D58 RID: 7512 RVA: 0x000B179C File Offset: 0x000AF99C
	[Token(Token = "0x6001D58")]
	[Address(RVA = "0x9ECC90", Offset = "0x9EC090", VA = "0x109ECC90", Slot = "85")]
	public DepthTextureMode APNCDDEEPOI()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if ((actualRenderingPath == (RenderingPath)5 && actualRenderingPath == RenderingPath.VertexLit) || actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)7)
		{
		}
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.ALGMBMCHJMO();
		return DepthTextureMode.DepthNormals;
	}

	// Token: 0x06001D59 RID: 7513 RVA: 0x000B17EC File Offset: 0x000AF9EC
	[Token(Token = "0x6001D59")]
	[Address(RVA = "0x9EE770", Offset = "0x9EDB70", VA = "0x109EE770", Slot = "86")]
	public DepthTextureMode ENJMGIAALEN()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.EHCCNEHHNAP();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.AFCIHNKEEAK();
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001D5A RID: 7514 RVA: 0x000B180C File Offset: 0x000AFA0C
	[Token(Token = "0x6001D5A")]
	[Address(RVA = "0x9EDEC0", Offset = "0x9ED2C0", VA = "0x109EDEC0")]
	private bool CPHMHGDHNMA()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)8)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D5B RID: 7515 RVA: 0x000B1854 File Offset: 0x000AFA54
	[Token(Token = "0x6001D5B")]
	[Address(RVA = "0x9EB1C0", Offset = "0x9EA5C0", VA = "0x109EB1C0")]
	private BEPMKLNMPPF.KJAKNLILJFA AFCIHNKEEAK()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.DeferredShading && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)7;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)7)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D5C RID: 7516 RVA: 0x000B189C File Offset: 0x000AFA9C
	[Token(Token = "0x6001D5C")]
	[Address(RVA = "0x9ECE80", Offset = "0x9EC280", VA = "0x109ECE80")]
	private bool BHHJADDIKGH()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredLighting)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D5D RID: 7517 RVA: 0x000B18E4 File Offset: 0x000AFAE4
	[Token(Token = "0x6001D5D")]
	[Address(RVA = "0x9EDBD0", Offset = "0x9ECFD0", VA = "0x109EDBD0")]
	private BEPMKLNMPPF.KJAKNLILJFA BNEDEFANODH()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)6 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return BEPMKLNMPPF.KJAKNLILJFA.GBuffer;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)8)
		{
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D5E RID: 7518 RVA: 0x000B192C File Offset: 0x000AFB2C
	[Token(Token = "0x6001D5E")]
	[Address(RVA = "0x9F31E0", Offset = "0x9F25E0", VA = "0x109F31E0")]
	private BEPMKLNMPPF.KJAKNLILJFA JJAEEKFAIMH()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return BEPMKLNMPPF.KJAKNLILJFA.GBuffer;
		}
		if (actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == RenderingPath.Forward)
		{
		}
		return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
	}

	// Token: 0x06001D5F RID: 7519 RVA: 0x000B1974 File Offset: 0x000AFB74
	[Token(Token = "0x6001D5F")]
	[Address(RVA = "0x9F6A10", Offset = "0x9F5E10", VA = "0x109F6A10", Slot = "87")]
	public bool MMPFNPOFKOP()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D60 RID: 7520 RVA: 0x000B1998 File Offset: 0x000AFB98
	[Token(Token = "0x6001D60")]
	[Address(RVA = "0x9F2020", Offset = "0x9F1420", VA = "0x109F2020", Slot = "88")]
	public CameraEvent ICLPPPKJFAH()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)8 && actualRenderingPath == RenderingPath.VertexLit && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)2L)))
			{
				return (CameraEvent)32;
			}
		}
		return (CameraEvent)(-40);
	}

	// Token: 0x06001D61 RID: 7521 RVA: 0x000B1A00 File Offset: 0x000AFC00
	[Token(Token = "0x6001D61")]
	[Address(RVA = "0x9F01B0", Offset = "0x9EF5B0", VA = "0x109F01B0")]
	private BEPMKLNMPPF.KJAKNLILJFA FMMILFCIMLD()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)4 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)5;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != (RenderingPath)8 || actualRenderingPath2 != RenderingPath.VertexLit)
			{
				return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D62 RID: 7522 RVA: 0x000B1A50 File Offset: 0x000AFC50
	[Token(Token = "0x6001D62")]
	[Address(RVA = "0x9F0610", Offset = "0x9EFA10", VA = "0x109F0610", Slot = "89")]
	public CameraEvent GLHIJLBIOLH()
	{
		if (this.CLBAOBJODPI() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)7L)))
		{
			return (CameraEvent)46;
		}
		return (CameraEvent)30;
	}

	// Token: 0x06001D63 RID: 7523 RVA: 0x000B1A8C File Offset: 0x000AFC8C
	[Token(Token = "0x6001D63")]
	[Address(RVA = "0x9EDD00", Offset = "0x9ED100", VA = "0x109EDD00")]
	private BEPMKLNMPPF.KJAKNLILJFA CDHOOKLDGBI()
	{
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit)
		{
			return (BEPMKLNMPPF.KJAKNLILJFA)7;
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			RenderingPath actualRenderingPath2 = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath2 != (RenderingPath)4 || actualRenderingPath2 != RenderingPath.VertexLit)
			{
				return BEPMKLNMPPF.KJAKNLILJFA.DepthNormalsTexture;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D64 RID: 7524 RVA: 0x000B1ADC File Offset: 0x000AFCDC
	[Token(Token = "0x6001D64")]
	[Address(RVA = "0x9F5010", Offset = "0x9F4410", VA = "0x109F5010", Slot = "10")]
	public override CameraEvent LPEIJJPAAPP()
	{
		if (this.BFHKIOLDMMB && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)4L)))
		{
			return CameraEvent.BeforeReflections;
		}
		return CameraEvent.BeforeImageEffectsOpaque;
	}

	// Token: 0x06001D65 RID: 7525 RVA: 0x000B1B18 File Offset: 0x000AFD18
	[Token(Token = "0x6001D65")]
	[Address(RVA = "0x9F0450", Offset = "0x9EF850", VA = "0x109F0450")]
	private bool GHMJDGECOCF()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == (RenderingPath)7)
			{
				return actualRenderingPath == RenderingPath.Forward;
			}
		}
		return true;
	}

	// Token: 0x06001D66 RID: 7526 RVA: 0x000B1B60 File Offset: 0x000AFD60
	[Token(Token = "0x6001D66")]
	[Address(RVA = "0x9F7DE0", Offset = "0x9F71E0", VA = "0x109F7DE0", Slot = "90")]
	public DepthTextureMode PEEMLJPGNIO()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.APKPHAFEENA();
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa2 = this.EAECCKFJKMH();
		return DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06001D67 RID: 7527 RVA: 0x000B1B80 File Offset: 0x000AFD80
	[Token(Token = "0x6001D67")]
	[Address(RVA = "0x9F0370", Offset = "0x9EF770", VA = "0x109F0370")]
	private bool GBPLGAJPMOJ()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredLighting)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001D68 RID: 7528 RVA: 0x000B1BC8 File Offset: 0x000AFDC8
	[Token(Token = "0x6001D68")]
	[Address(RVA = "0x9EF4E0", Offset = "0x9EE8E0", VA = "0x109EF4E0", Slot = "91")]
	public void FEKOKEPMENL(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("DetectionEvent");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.CPBFJKFPDIB("_CenterY");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != RenderingPath.DeferredShading && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("_TimeX");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.AOEKPHAKHBD();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if ((actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.VertexLit) || actualRenderingPath == RenderingPath.VertexLit || this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath == (RenderingPath)5)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
		{
			int depthSlice10;
			if (!this.MJHKAOGKLIJ())
			{
				bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
				int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
				int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
				int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
				RenderTextureFormat renderTextureFormat;
				uint value__;
				renderTextureFormat.value__ = (int)value__;
				RenderTargetIdentifier renderTargetIdentifier5;
				int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier6;
				int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
				int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
				RenderTargetIdentifier renderTargetIdentifier7;
				int depthSlice9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
				RenderTargetIdentifier renderTargetIdentifier8;
				depthSlice10 = renderTargetIdentifier8.m_DepthSlice;
			}
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice10;
			int depthSlice11 = builtinRenderTextureType.m_DepthSlice;
			Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
			Matrix4x4 identity = Matrix4x4.identity;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier9;
		int depthSlice12 = renderTargetIdentifier9.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice13 = renderTargetIdentifier10.m_DepthSlice;
		IntPtr ptr = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D69 RID: 7529 RVA: 0x000B1E7C File Offset: 0x000B007C
	[Token(Token = "0x6001D69")]
	[Address(RVA = "0x9EE150", Offset = "0x9ED550", VA = "0x109EE150", Slot = "92")]
	public CameraEvent DMLJJAHHOAL()
	{
		if (this.BFHKIOLDMMB && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
		{
			return (CameraEvent)(-1);
		}
		return (CameraEvent)(-36);
	}

	// Token: 0x06001D6A RID: 7530 RVA: 0x000B1EB8 File Offset: 0x000B00B8
	[Token(Token = "0x6001D6A")]
	[Address(RVA = "0x9F7E70", Offset = "0x9F7270", VA = "0x109F7E70", Slot = "93")]
	public void PKNLDGGBIGF(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Terrain");
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Material material2 = kbiaimhkhoi.CPBFJKFPDIB("Maximum Players: ");
		if (this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath != (RenderingPath)5 && RenderSettings.fog)
		{
			int dpdkdhijgda = BEPMKLNMPPF.IGMLINNHAAB.DPDKDHIJGDA;
			float fogDensity = RenderSettings.fogDensity;
			float fogStartDistance = RenderSettings.fogStartDistance;
			float fogEndDistance = RenderSettings.fogEndDistance;
			kbiaimhkhoi.BDEALMIAFKD = typeof(Vector4).TypeHandle;
			FogMode fogMode = RenderSettings.fogMode;
		}
		material2.EnableKeyword("_GreenAmplifier");
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int hklpljnhkcp = BEPMKLNMPPF.IGMLINNHAAB.HKLPLJNHKCP;
		int num = pixelWidth;
		int nameID = hklpljnhkcp;
		IOJOAOAJMLA.GetTemporaryRT(nameID, num, hklpljnhkcp, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		int depthSlice = num.m_DepthSlice;
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.AFCIHNKEEAK();
		int bbilpbiaekd = BEPMKLNMPPF.IGMLINNHAAB.BBILPBIAEKD;
		IOJOAOAJMLA.GetTemporaryRT(bbilpbiaekd, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		int fglpoicblel = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
		int depthSlice3 = depthSlice2.m_DepthSlice;
		if (this.LFDOIACFJGC() == BEPMKLNMPPF.KJAKNLILJFA.DepthTexture)
		{
		}
		IOJOAOAJMLA.ReleaseTemporaryRT(hklpljnhkcp);
		int dpbbfkoaphe = BEPMKLNMPPF.IGMLINNHAAB.DPBBFKOAPHE;
		IOJOAOAJMLA.GetTemporaryRT(dpbbfkoaphe, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		int fglpoicblel2 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice4 = renderTargetIdentifier2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice5 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(bbilpbiaekd);
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)7L)))
		{
			bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
			if (allowHDR && allowHDR)
			{
				RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
				if (actualRenderingPath == (RenderingPath)7 && actualRenderingPath == RenderingPath.Forward)
				{
					RenderTargetIdentifier[] mdokmjebmnl = this.MDOKMJEBMNL;
					RenderTargetIdentifier renderTargetIdentifier5;
					int depthSlice7 = renderTargetIdentifier5.m_DepthSlice;
					Mesh mesh = CBOFNEINJDM.ELIDLLDHOFB;
					Matrix4x4 identity = Matrix4x4.identity;
				}
			}
			IntPtr ptr = IOJOAOAJMLA.m_Ptr;
			int aifgimghhji = BEPMKLNMPPF.IGMLINNHAAB.AIFGIMGHHJI;
			IntPtr ptr2 = IOJOAOAJMLA.m_Ptr;
			IntPtr ptr3 = IOJOAOAJMLA.m_Ptr;
			RenderTextureFormat renderTextureFormat;
			uint value__;
			renderTextureFormat.value__ = (int)value__;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice8 = renderTargetIdentifier6.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice9 = renderTargetIdentifier7.m_DepthSlice;
			int fglpoicblel3 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice11 = renderTargetIdentifier9.m_DepthSlice;
		}
		int fglpoicblel4 = BEPMKLNMPPF.IGMLINNHAAB.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier10;
		int depthSlice12 = renderTargetIdentifier10.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier11;
		int depthSlice13 = renderTargetIdentifier11.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier12;
		int depthSlice14 = renderTargetIdentifier12.m_DepthSlice;
		IntPtr ptr4 = IOJOAOAJMLA.m_Ptr;
		IOJOAOAJMLA.ReleaseTemporaryRT(dpbbfkoaphe);
	}

	// Token: 0x06001D6B RID: 7531 RVA: 0x000B2154 File Offset: 0x000B0354
	[Token(Token = "0x6001D6B")]
	[Address(RVA = "0x9F5D00", Offset = "0x9F5100", VA = "0x109F5D00", Slot = "94")]
	public CameraEvent MFLOHEPOOIA()
	{
		if (this.EEMICMAKMDM() && !this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)2L)))
		{
			return (CameraEvent)88;
		}
		return (CameraEvent)27;
	}

	// Token: 0x06001D6C RID: 7532 RVA: 0x000B2190 File Offset: 0x000B0390
	[Token(Token = "0x6001D6C")]
	[Address(RVA = "0x9ECDA0", Offset = "0x9EC1A0", VA = "0x109ECDA0")]
	private bool BDJKEGDBAKL()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.VertexLit)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		return true;
	}

	// Token: 0x06001D6D RID: 7533 RVA: 0x000B21D8 File Offset: 0x000B03D8
	[Token(Token = "0x6001D6D")]
	[Address(RVA = "0x9F5D60", Offset = "0x9F5160", VA = "0x109F5D60")]
	private bool MHEFCGKJNAF()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredShading)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		return true;
	}

	// Token: 0x06001D6E RID: 7534 RVA: 0x000B2220 File Offset: 0x000B0420
	[Token(Token = "0x6001D6E")]
	[Address(RVA = "0x9EE060", Offset = "0x9ED460", VA = "0x109EE060", Slot = "4")]
	public override DepthTextureMode DHIHAAGINEO()
	{
		BEPMKLNMPPF.KJAKNLILJFA kjaknliljfa = this.NCGLALOIBDK;
		if (this.NCGLALOIBDK != BEPMKLNMPPF.KJAKNLILJFA.GBuffer)
		{
		}
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001D6F RID: 7535 RVA: 0x000B2240 File Offset: 0x000B0440
	[Token(Token = "0x6001D6F")]
	[Address(RVA = "0x9F0500", Offset = "0x9EF900", VA = "0x109F0500", Slot = "95")]
	public CameraEvent GKBLOJDPLLN()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.DeferredShading && actualRenderingPath != RenderingPath.Forward)
			{
				return (CameraEvent)(-69);
			}
		}
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
		{
			return (CameraEvent)62;
		}
		return (CameraEvent)(-69);
	}

	// Token: 0x06001D70 RID: 7536 RVA: 0x000B22A8 File Offset: 0x000B04A8
	[Token(Token = "0x6001D70")]
	[Address(RVA = "0x9F6A70", Offset = "0x9F5E70", VA = "0x109F6A70")]
	private bool MNAPDACMIBH()
	{
		bool allowHDR = this.DBFCEBFAMAF.PENOLHJOHED.allowHDR;
		if (allowHDR && allowHDR)
		{
			RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
			if (actualRenderingPath == RenderingPath.VertexLit)
			{
				return actualRenderingPath == RenderingPath.VertexLit;
			}
		}
		throw new NullReferenceException();
	}

	// Token: 0x0400041A RID: 1050
	[Token(Token = "0x400041A")]
	private const string MOLMDFHGLHG = "Hidden/Post FX/Blit";

	// Token: 0x0400041B RID: 1051
	[Token(Token = "0x400041B")]
	private const string OILBLNILALA = "Hidden/Post FX/Ambient Occlusion";

	// Token: 0x0400041C RID: 1052
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400041C")]
	private readonly RenderTargetIdentifier[] MDOKMJEBMNL;

	// Token: 0x02000099 RID: 153
	[Token(Token = "0x2000099")]
	private static class IGMLINNHAAB
	{
		// Token: 0x06001D71 RID: 7537 RVA: 0x000B22F0 File Offset: 0x000B04F0
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001D71")]
		[Address(RVA = "0xA0BF20", Offset = "0xA0B320", VA = "0x10A0BF20")]
		static IGMLINNHAAB()
		{
		}

		// Token: 0x0400041D RID: 1053
		[Token(Token = "0x400041D")]
		internal static readonly int NHCCFAKKHPO = Shader.PropertyToID("_Intensity");

		// Token: 0x0400041E RID: 1054
		[Token(Token = "0x400041E")]
		internal static readonly int MGKOPNCKINI = Shader.PropertyToID("_Radius");

		// Token: 0x0400041F RID: 1055
		[Token(Token = "0x400041F")]
		internal static readonly int DPDKDHIJGDA = Shader.PropertyToID("_FogParams");

		// Token: 0x04000420 RID: 1056
		[Token(Token = "0x4000420")]
		internal static readonly int BPEHNNOFIDP = Shader.PropertyToID("_Downsample");

		// Token: 0x04000421 RID: 1057
		[Token(Token = "0x4000421")]
		internal static readonly int FBJFBLOGJPF = Shader.PropertyToID("_SampleCount");

		// Token: 0x04000422 RID: 1058
		[Token(Token = "0x4000422")]
		internal static readonly int HKLPLJNHKCP = Shader.PropertyToID("_OcclusionTexture1");

		// Token: 0x04000423 RID: 1059
		[Token(Token = "0x4000423")]
		internal static readonly int BBILPBIAEKD = Shader.PropertyToID("_OcclusionTexture2");

		// Token: 0x04000424 RID: 1060
		[Token(Token = "0x4000424")]
		internal static readonly int DPBBFKOAPHE = Shader.PropertyToID("_OcclusionTexture");

		// Token: 0x04000425 RID: 1061
		[Token(Token = "0x4000425")]
		internal static readonly int FGLPOICBLEL = Shader.PropertyToID("_MainTex");

		// Token: 0x04000426 RID: 1062
		[Token(Token = "0x4000426")]
		internal static readonly int AIFGIMGHHJI = Shader.PropertyToID("_TempRT");
	}

	// Token: 0x0200009A RID: 154
	[Token(Token = "0x200009A")]
	private enum KJAKNLILJFA
	{
		// Token: 0x04000428 RID: 1064
		[Token(Token = "0x4000428")]
		DepthTexture,
		// Token: 0x04000429 RID: 1065
		[Token(Token = "0x4000429")]
		DepthNormalsTexture,
		// Token: 0x0400042A RID: 1066
		[Token(Token = "0x400042A")]
		GBuffer
	}
}
