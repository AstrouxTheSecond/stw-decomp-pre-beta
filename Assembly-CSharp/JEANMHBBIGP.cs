using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityEngine.Rendering;

// Token: 0x020000B1 RID: 177
[Token(Token = "0x20000B1")]
public sealed class JEANMHBBIGP : BDEMFHAJHNH<MotionBlurModel>
{
	// Token: 0x060020B6 RID: 8374 RVA: 0x000C62C4 File Offset: 0x000C44C4
	[Token(Token = "0x60020B6")]
	[Address(RVA = "0xBCA1A0", Offset = "0xBC95A0", VA = "0x10BCA1A0")]
	public void NNAHEAOEOCK()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.JKGOLACPAAB();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x060020B7 RID: 8375 RVA: 0x000C62EC File Offset: 0x000C44EC
	[Token(Token = "0x60020B7")]
	[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70", Slot = "13")]
	public void MNHEHMNHBJE()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x060020B8 RID: 8376 RVA: 0x000C6300 File Offset: 0x000C4500
	[Token(Token = "0x60020B8")]
	[Address(RVA = "0xBCAD60", Offset = "0xBCA160", VA = "0x10BCAD60", Slot = "14")]
	public void DCGALEPIPLC()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x060020B9 RID: 8377 RVA: 0x000C6318 File Offset: 0x000C4518
	[Token(Token = "0x60020B9")]
	[Address(RVA = "0xBD24F0", Offset = "0xBD18F0", VA = "0x10BD24F0", Slot = "15")]
	public void NOINMLHHDHN(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("CameraFilterPack/Drawing_Comics");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_ReflectionFresnel");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.EPNJCPHBBBN();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.DKPDEHAPPPI();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.HHJIIDDAGAO();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x060020BA RID: 8378 RVA: 0x000C6574 File Offset: 0x000C4774
	[Token(Token = "0x60020BA")]
	[Address(RVA = "0xBC8360", Offset = "0xBC7760", VA = "0x10BC8360", Slot = "16")]
	public void ADBMJGLPINC(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Hidden/Post FX/Ambient Occlusion");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Command RequestActorID called on client.");
			bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			int nameID = aifgimghhji;
			RenderTextureFormat renderTextureFormat;
			renderTextureFormat.value__ = (value__ ? 1 : 0);
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, height, 0, (FilterMode)((ulong)0L), renderTextureFormat);
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.KHEHMAKDMEM();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.AEJMNDEBMJJ();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.AEJMNDEBMJJ();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(nameID);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x060020BB RID: 8379 RVA: 0x000C67F0 File Offset: 0x000C49F0
	[Token(Token = "0x60020BB")]
	[Address(RVA = "0xBD15C0", Offset = "0xBD09C0", VA = "0x10BD15C0")]
	public JEANMHBBIGP.AEKJPMEPMLB MBMNJHFDCHC()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x060020BC RID: 8380 RVA: 0x000C6818 File Offset: 0x000C4A18
	[Token(Token = "0x60020BC")]
	[Address(RVA = "0x1F03C0", Offset = "0x1EF7C0", VA = "0x101F03C0", Slot = "17")]
	public DepthTextureMode ICGEPDGGAON()
	{
		return DepthTextureMode.Depth | DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors;
	}

	// Token: 0x060020BD RID: 8381 RVA: 0x000C6828 File Offset: 0x000C4A28
	[Token(Token = "0x60020BD")]
	[Address(RVA = "0xBCA140", Offset = "0xBC9540", VA = "0x10BCA140")]
	public void FJGKFPMBJCA()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NNMHAFMIECG();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x060020BE RID: 8382 RVA: 0x000C6850 File Offset: 0x000C4A50
	[Token(Token = "0x60020BE")]
	[Address(RVA = "0x3FB510", Offset = "0x3FA910", VA = "0x103FB510", Slot = "18")]
	public CameraEvent MFLOHEPOOIA()
	{
		return (CameraEvent)(-101);
	}

	// Token: 0x060020BF RID: 8383 RVA: 0x000C6860 File Offset: 0x000C4A60
	[Token(Token = "0x60020BF")]
	[Address(RVA = "0xBCDB50", Offset = "0xBCCF50", VA = "0x10BCDB50", Slot = "19")]
	public void FDMMKAFHLPF(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Attempt change to ");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("4-6");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.FEBEJGGFNGH();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.KHJAHDHHLJF;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.BINHIFLMGAJ();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x060020C0 RID: 8384 RVA: 0x000C6ABC File Offset: 0x000C4CBC
	[Token(Token = "0x1700005A")]
	public JEANMHBBIGP.AEKJPMEPMLB KHJAHDHHLJF
	{
		[Token(Token = "0x60020C0")]
		[Address(RVA = "0xBCB560", Offset = "0xBCA960", VA = "0x10BCB560")]
		get
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
			if (jjgbiheaiec == 0)
			{
				JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
				this.JJGBIHEAIEC = jjgbiheaiec2;
			}
			return jjgbiheaiec;
		}
	}

	// Token: 0x060020C1 RID: 8385 RVA: 0x000C6AE4 File Offset: 0x000C4CE4
	[Token(Token = "0x60020C1")]
	[Address(RVA = "0xBCE2D0", Offset = "0xBCD6D0", VA = "0x10BCE2D0", Slot = "20")]
	public void HKHIBHNDGCF()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x060020C2 RID: 8386 RVA: 0x000C6AFC File Offset: 0x000C4CFC
	[Token(Token = "0x60020C2")]
	[Address(RVA = "0xBCB5B0", Offset = "0xBCA9B0", VA = "0x10BCB5B0", Slot = "21")]
	public void EAJOHONJANG(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Menu");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Press 'E' to fast travel");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.FEBEJGGFNGH();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.HHJIIDDAGAO();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.DFICNAJJDPN();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x060020C3 RID: 8387 RVA: 0x000C6D58 File Offset: 0x000C4F58
	[Token(Token = "0x60020C3")]
	[Address(RVA = "0xBCAA60", Offset = "0xBC9E60", VA = "0x10BCAA60", Slot = "7")]
	public override void BIOPDIPANOP()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x060020C4 RID: 8388 RVA: 0x000C6D70 File Offset: 0x000C4F70
	[Token(Token = "0x60020C4")]
	[Address(RVA = "0xBC8AC0", Offset = "0xBC7EC0", VA = "0x10BC8AC0", Slot = "22")]
	public bool AEHAPOFPILL()
	{
		if (!this.KALNMCLMCAL().FLGBDCDFAEO())
		{
		}
		return SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES2 || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x060020C5 RID: 8389 RVA: 0x000C6DAC File Offset: 0x000C4FAC
	[Token(Token = "0x60020C5")]
	[Address(RVA = "0xBD34C0", Offset = "0xBD28C0", VA = "0x10BD34C0", Slot = "23")]
	public string OLOHIEEJMHK()
	{
		return "PlayerData";
	}

	// Token: 0x060020C6 RID: 8390 RVA: 0x000C6DC0 File Offset: 0x000C4FC0
	[Token(Token = "0x60020C6")]
	[Address(RVA = "0xBD14E0", Offset = "0xBD08E0", VA = "0x10BD14E0", Slot = "24")]
	public string MALLMGIHALC()
	{
		return "PlayerName";
	}

	// Token: 0x060020C7 RID: 8391 RVA: 0x000C6DD4 File Offset: 0x000C4FD4
	[Token(Token = "0x60020C7")]
	[Address(RVA = "0xBD3550", Offset = "0xBD2950", VA = "0x10BD3550")]
	public JEANMHBBIGP.AEKJPMEPMLB PEAHDOKNKKE()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x060020C8 RID: 8392 RVA: 0x000C6DFC File Offset: 0x000C4FFC
	[Token(Token = "0x60020C8")]
	[Address(RVA = "0xBCABD0", Offset = "0xBC9FD0", VA = "0x10BCABD0", Slot = "25")]
	public CameraEvent CBFPHAHJOPH()
	{
		return (CameraEvent)(-17);
	}

	// Token: 0x060020C9 RID: 8393 RVA: 0x000C6E0C File Offset: 0x000C500C
	[Token(Token = "0x60020C9")]
	[Address(RVA = "0xBCEB50", Offset = "0xBCDF50", VA = "0x10BCEB50", Slot = "26")]
	public string GMNMMAIFEFG()
	{
		return "Map";
	}

	// Token: 0x060020CA RID: 8394 RVA: 0x000C6E20 File Offset: 0x000C5020
	[Token(Token = "0x60020CA")]
	[Address(RVA = "0xBCA200", Offset = "0xBC9600", VA = "0x10BCA200")]
	public void ANLAPPEKCPN()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NGJJAHBJBEO();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x060020CB RID: 8395 RVA: 0x000C6E48 File Offset: 0x000C5048
	[Token(Token = "0x60020CB")]
	[Address(RVA = "0x9EAF70", Offset = "0x9EA370", VA = "0x109EAF70", Slot = "27")]
	public void GBGIPGIDFCJ()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x060020CC RID: 8396 RVA: 0x000C6E5C File Offset: 0x000C505C
	[Token(Token = "0x60020CC")]
	[Address(RVA = "0xBD1510", Offset = "0xBD0910", VA = "0x10BD1510", Slot = "28")]
	public bool MBBPDNHGNNG()
	{
		if (!this.HDEDDKCKGNE().FLGBDCDFAEO())
		{
		}
		return SystemInfo.graphicsDeviceType == GraphicsDeviceType.Xbox360 || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x060020CD RID: 8397 RVA: 0x000C6E98 File Offset: 0x000C5098
	[Token(Token = "0x60020CD")]
	[Address(RVA = "0xBCECB0", Offset = "0xBCE0B0", VA = "0x10BCECB0", Slot = "29")]
	public void HEDMPJGLPIO(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_AO_tmpAlbedo");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("RPC SendMessage called on server.");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.GEHFKOCFGGE;
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.DKPDEHAPPPI();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.OADKLPNFDHI();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x060020CE RID: 8398 RVA: 0x000C70F4 File Offset: 0x000C52F4
	[Token(Token = "0x60020CE")]
	[Address(RVA = "0xBCEC60", Offset = "0xBCE060", VA = "0x10BCEC60")]
	public JEANMHBBIGP.EGOGMIHFJPJ HDEDDKCKGNE()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x060020CF RID: 8399 RVA: 0x000C711C File Offset: 0x000C531C
	[Token(Token = "0x60020CF")]
	[Address(RVA = "0x385D80", Offset = "0x385180", VA = "0x10385D80", Slot = "30")]
	public DepthTextureMode NJCHMEHAHBI()
	{
		return (DepthTextureMode)8;
	}

	// Token: 0x060020D0 RID: 8400 RVA: 0x000C712C File Offset: 0x000C532C
	[Token(Token = "0x60020D0")]
	[Address(RVA = "0x820550", Offset = "0x81F950", VA = "0x10820550", Slot = "10")]
	public override CameraEvent LPEIJJPAAPP()
	{
		return CameraEvent.BeforeImageEffects;
	}

	// Token: 0x060020D1 RID: 8401 RVA: 0x000C713C File Offset: 0x000C533C
	[Token(Token = "0x60020D1")]
	[Address(RVA = "0xBCA1A0", Offset = "0xBC95A0", VA = "0x10BCA1A0")]
	public void POAPGKIAEFF()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.JKGOLACPAAB();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x060020D2 RID: 8402 RVA: 0x000C7164 File Offset: 0x000C5364
	[Token(Token = "0x60020D2")]
	[Address(RVA = "0xBD2D20", Offset = "0xBD2120", VA = "0x10BD2D20")]
	public JEANMHBBIGP.EGOGMIHFJPJ OGMKJJDDEPH()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x060020D3 RID: 8403 RVA: 0x000C718C File Offset: 0x000C538C
	[Token(Token = "0x60020D3")]
	[Address(RVA = "0xBCAA60", Offset = "0xBC9E60", VA = "0x10BCAA60", Slot = "31")]
	public void CJPBECFLKOC()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x060020D4 RID: 8404 RVA: 0x000C71A4 File Offset: 0x000C53A4
	[Token(Token = "0x60020D4")]
	[Address(RVA = "0xBCE2D0", Offset = "0xBCD6D0", VA = "0x10BCE2D0", Slot = "32")]
	public void FGCCHKBEKEH()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x060020D5 RID: 8405 RVA: 0x000C71BC File Offset: 0x000C53BC
	[Token(Token = "0x60020D5")]
	[Address(RVA = "0xBCA140", Offset = "0xBC9540", VA = "0x10BCA140")]
	public void AKNIIMOFBGI()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NNMHAFMIECG();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x060020D6 RID: 8406 RVA: 0x000C71E4 File Offset: 0x000C53E4
	[Token(Token = "0x60020D6")]
	[Address(RVA = "0xBCA140", Offset = "0xBC9540", VA = "0x10BCA140")]
	public void HKKHEDCEOKP()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NNMHAFMIECG();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x060020D7 RID: 8407 RVA: 0x000C720C File Offset: 0x000C540C
	[Token(Token = "0x60020D7")]
	[Address(RVA = "0xBCA230", Offset = "0xBC9630", VA = "0x10BCA230", Slot = "33")]
	public void APILBIGMBDL(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("SWS_IntersectionMask");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.OGMKJJDDEPH();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.MBMNJHFDCHC();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.BINHIFLMGAJ();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x060020D8 RID: 8408 RVA: 0x000C7468 File Offset: 0x000C5668
	[Token(Token = "0x60020D8")]
	[Address(RVA = "0xBCA200", Offset = "0xBC9600", VA = "0x10BCA200")]
	public void PIAEOCCFLKO()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NGJJAHBJBEO();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x060020D9 RID: 8409 RVA: 0x000C7490 File Offset: 0x000C5690
	[Token(Token = "0x60020D9")]
	[Address(RVA = "0xBCEB80", Offset = "0xBCDF80", VA = "0x10BCEB80", Slot = "34")]
	public bool GNPFAFHKIMB()
	{
		if (!this.HDEDDKCKGNE().FLGBDCDFAEO())
		{
		}
		if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGL2)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x060020DA RID: 8410 RVA: 0x000C74CC File Offset: 0x000C56CC
	[Token(Token = "0x60020DA")]
	[Address(RVA = "0x243E80", Offset = "0x243280", VA = "0x10243E80", Slot = "35")]
	public CameraEvent FCHCNCHOEKA()
	{
		return (CameraEvent)(-112);
	}

	// Token: 0x060020DB RID: 8411 RVA: 0x000C74DC File Offset: 0x000C56DC
	[Token(Token = "0x60020DB")]
	[Address(RVA = "0xBCE2D0", Offset = "0xBCD6D0", VA = "0x10BCE2D0", Slot = "36")]
	public void NBPGMLIDHEE()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x060020DC RID: 8412 RVA: 0x000C74F4 File Offset: 0x000C56F4
	[Token(Token = "0x60020DC")]
	[Address(RVA = "0x9EAF70", Offset = "0x9EA370", VA = "0x109EAF70", Slot = "37")]
	public void BBNKOHJLNKN()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x060020DD RID: 8413 RVA: 0x000C7508 File Offset: 0x000C5708
	[Token(Token = "0x60020DD")]
	[Address(RVA = "0x3FB510", Offset = "0x3FA910", VA = "0x103FB510", Slot = "38")]
	public CameraEvent DPKBNOPDNJH()
	{
		return (CameraEvent)(-101);
	}

	// Token: 0x060020DE RID: 8414 RVA: 0x000C7518 File Offset: 0x000C5718
	[Token(Token = "0x60020DE")]
	[Address(RVA = "0xBD2CA0", Offset = "0xBD20A0", VA = "0x10BD2CA0")]
	public JEANMHBBIGP.AEKJPMEPMLB OADKLPNFDHI()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x060020DF RID: 8415 RVA: 0x000C7540 File Offset: 0x000C5740
	[Token(Token = "0x60020DF")]
	[Address(RVA = "0xBD2C20", Offset = "0xBD2020", VA = "0x10BD2C20", Slot = "39")]
	public string NOOCKEBMKGB()
	{
		return "PlayerName";
	}

	// Token: 0x060020E0 RID: 8416 RVA: 0x000C7554 File Offset: 0x000C5754
	[Token(Token = "0x60020E0")]
	[Address(RVA = "0xBCAA60", Offset = "0xBC9E60", VA = "0x10BCAA60", Slot = "40")]
	public void JKPGHJNBPGC()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x060020E1 RID: 8417 RVA: 0x000C756C File Offset: 0x000C576C
	[Token(Token = "0x60020E1")]
	[Address(RVA = "0xBCAA10", Offset = "0xBC9E10", VA = "0x10BCAA10")]
	public JEANMHBBIGP.AEKJPMEPMLB BINHIFLMGAJ()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x060020E2 RID: 8418 RVA: 0x000C7594 File Offset: 0x000C5794
	[Token(Token = "0x60020E2")]
	[Address(RVA = "0xBCE2D0", Offset = "0xBCD6D0", VA = "0x10BCE2D0", Slot = "41")]
	public void IMHDFDKFIAH()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x060020E3 RID: 8419 RVA: 0x000C75AC File Offset: 0x000C57AC
	[Token(Token = "0x60020E3")]
	[Address(RVA = "0xBCD360", Offset = "0xBCC760", VA = "0x10BCD360", Slot = "42")]
	public CameraEvent FAEBBALCDAD()
	{
		return (CameraEvent)122;
	}

	// Token: 0x060020E4 RID: 8420 RVA: 0x000C75BC File Offset: 0x000C57BC
	[Token(Token = "0x60020E4")]
	[Address(RVA = "0x9EAF70", Offset = "0x9EA370", VA = "0x109EAF70", Slot = "43")]
	public void LEAIOGAMLFE()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x060020E5 RID: 8421 RVA: 0x000C75D0 File Offset: 0x000C57D0
	[Token(Token = "0x60020E5")]
	[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70", Slot = "44")]
	public void FCFOPBMOEFG()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x060020E6 RID: 8422 RVA: 0x000C75E4 File Offset: 0x000C57E4
	[Token(Token = "0x60020E6")]
	[Address(RVA = "0xBD0300", Offset = "0xBCF700", VA = "0x10BD0300")]
	public JEANMHBBIGP.AEKJPMEPMLB JOKOKCEEFFB()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x060020E7 RID: 8423 RVA: 0x000C760C File Offset: 0x000C580C
	[Token(Token = "0x60020E7")]
	[Address(RVA = "0xBCEAF0", Offset = "0xBCDEF0", VA = "0x10BCEAF0", Slot = "45")]
	public string GHDGBFBCPJO()
	{
		return "CHROMATIC_ABERRATION";
	}

	// Token: 0x060020E8 RID: 8424 RVA: 0x000C7620 File Offset: 0x000C5820
	[Token(Token = "0x60020E8")]
	[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "46")]
	public DepthTextureMode MMBDIBGIHOM()
	{
		return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
	}

	// Token: 0x060020E9 RID: 8425 RVA: 0x000C7630 File Offset: 0x000C5830
	[Token(Token = "0x60020E9")]
	[Address(RVA = "0xBD2D70", Offset = "0xBD2170", VA = "0x10BD2D70", Slot = "47")]
	public void OKLKFECCKBO(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_BloomTex3");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Fog");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.EOILMONGGLK();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.DKPDEHAPPPI();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.KHJAHDHHLJF;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x060020EA RID: 8426 RVA: 0x000C788C File Offset: 0x000C5A8C
	[Token(Token = "0x60020EA")]
	[Address(RVA = "0xBCE280", Offset = "0xBCD680", VA = "0x10BCE280")]
	public JEANMHBBIGP.EGOGMIHFJPJ FEBEJGGFNGH()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x060020EB RID: 8427 RVA: 0x000C78B4 File Offset: 0x000C5AB4
	[Token(Token = "0x60020EB")]
	[Address(RVA = "0xBD0350", Offset = "0xBCF750", VA = "0x10BD0350")]
	public JEANMHBBIGP.EGOGMIHFJPJ KALNMCLMCAL()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x060020EC RID: 8428 RVA: 0x000C78DC File Offset: 0x000C5ADC
	[Token(Token = "0x60020EC")]
	[Address(RVA = "0xBCA200", Offset = "0xBC9600", VA = "0x10BCA200")]
	public void FDBCMJKECFC()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NGJJAHBJBEO();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x060020ED RID: 8429 RVA: 0x000C7904 File Offset: 0x000C5B04
	[Token(Token = "0x60020ED")]
	[Address(RVA = "0xBCEB20", Offset = "0xBCDF20", VA = "0x10BCEB20", Slot = "11")]
	public override string GKNNEAPDOGG()
	{
		return "Motion Blur";
	}

	// Token: 0x060020EE RID: 8430 RVA: 0x000C7918 File Offset: 0x000C5B18
	[Token(Token = "0x60020EE")]
	[Address(RVA = "0xBD3DB0", Offset = "0xBD31B0", VA = "0x10BD3DB0")]
	public JEANMHBBIGP()
	{
	}

	// Token: 0x060020EF RID: 8431 RVA: 0x000C792C File Offset: 0x000C5B2C
	[Token(Token = "0x60020EF")]
	[Address(RVA = "0x81D840", Offset = "0x81CC40", VA = "0x1081D840", Slot = "48")]
	public CameraEvent ELAGCOFELCJ()
	{
		return (CameraEvent)63;
	}

	// Token: 0x060020F0 RID: 8432 RVA: 0x000C793C File Offset: 0x000C5B3C
	[Token(Token = "0x60020F0")]
	[Address(RVA = "0xBD3680", Offset = "0xBD2A80", VA = "0x10BD3680", Slot = "49")]
	public void PMOGAJKOGHM(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("XFrameCamera");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_FadeFX");
			bool value__ = !this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			RenderTextureFormat renderTextureFormat;
			renderTextureFormat.value__ = (value__ ? 1 : 0);
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 0, (FilterMode)((ulong)0L), renderTextureFormat);
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.KHEHMAKDMEM();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.PEAHDOKNKKE();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.PEAHDOKNKKE();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x060020F1 RID: 8433 RVA: 0x000C7BA4 File Offset: 0x000C5DA4
	[Token(Token = "0x60020F1")]
	[Address(RVA = "0xBCAB80", Offset = "0xBC9F80", VA = "0x10BCAB80")]
	public JEANMHBBIGP.AEKJPMEPMLB CAAHJCNBHCK()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x060020F2 RID: 8434 RVA: 0x000C7BCC File Offset: 0x000C5DCC
	[Token(Token = "0x60020F2")]
	[Address(RVA = "0x401F90", Offset = "0x401390", VA = "0x10401F90", Slot = "50")]
	public CameraEvent KEKDBJIGNFB()
	{
		return (CameraEvent)68;
	}

	// Token: 0x060020F3 RID: 8435 RVA: 0x000C7BDC File Offset: 0x000C5DDC
	[Token(Token = "0x60020F3")]
	[Address(RVA = "0xBCFB90", Offset = "0xBCEF90", VA = "0x10BCFB90", Slot = "51")]
	public string JBNAAOOJPGK()
	{
		return "_Value";
	}

	// Token: 0x060020F4 RID: 8436 RVA: 0x000C7BF0 File Offset: 0x000C5DF0
	[Token(Token = "0x60020F4")]
	[Address(RVA = "0xBCD310", Offset = "0xBCC710", VA = "0x10BCD310")]
	public JEANMHBBIGP.EGOGMIHFJPJ EPNJCPHBBBN()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x060020F5 RID: 8437 RVA: 0x000C7C18 File Offset: 0x000C5E18
	[Token(Token = "0x60020F5")]
	[Address(RVA = "0x385D80", Offset = "0x385180", VA = "0x10385D80", Slot = "52")]
	public DepthTextureMode BFKODLNEJKM()
	{
		return (DepthTextureMode)8;
	}

	// Token: 0x060020F6 RID: 8438 RVA: 0x000C7C28 File Offset: 0x000C5E28
	[Token(Token = "0x60020F6")]
	[Address(RVA = "0x9EAF70", Offset = "0x9EA370", VA = "0x109EAF70", Slot = "6")]
	public override void BJFHOCNDOIO()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x060020F7 RID: 8439 RVA: 0x000C7C3C File Offset: 0x000C5E3C
	[Token(Token = "0x60020F7")]
	[Address(RVA = "0xBD35A0", Offset = "0xBD29A0", VA = "0x10BD35A0", Slot = "53")]
	public bool PJDBOLMGHDD()
	{
		if (!this.GEHFKOCFGGE.FLGBDCDFAEO())
		{
		}
		if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x060020F8 RID: 8440 RVA: 0x000C7C78 File Offset: 0x000C5E78
	[Token(Token = "0x60020F8")]
	[Address(RVA = "0x5B4590", Offset = "0x5B3990", VA = "0x105B4590", Slot = "54")]
	public DepthTextureMode NJHMIAJJFAP()
	{
		return DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors;
	}

	// Token: 0x060020F9 RID: 8441 RVA: 0x000C7C88 File Offset: 0x000C5E88
	[Token(Token = "0x60020F9")]
	[Address(RVA = "0xBCAA60", Offset = "0xBC9E60", VA = "0x10BCAA60", Slot = "55")]
	public void KLNGOJBOJNF()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x060020FA RID: 8442 RVA: 0x000C7CA0 File Offset: 0x000C5EA0
	[Token(Token = "0x60020FA")]
	[Address(RVA = "0xBD2CF0", Offset = "0xBD20F0", VA = "0x10BD2CF0", Slot = "56")]
	public string OGJINJPIGCG()
	{
		return "";
	}

	// Token: 0x060020FB RID: 8443 RVA: 0x000C7CB4 File Offset: 0x000C5EB4
	[Token(Token = "0x60020FB")]
	[Address(RVA = "0xBCA200", Offset = "0xBC9600", VA = "0x10BCA200")]
	public void LBJHPHMDJJF()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NGJJAHBJBEO();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x060020FC RID: 8444 RVA: 0x000C7CDC File Offset: 0x000C5EDC
	[Token(Token = "0x60020FC")]
	[Address(RVA = "0x9EAF70", Offset = "0x9EA370", VA = "0x109EAF70", Slot = "57")]
	public void BHIGEDFEIKG()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x060020FD RID: 8445 RVA: 0x000C7CF0 File Offset: 0x000C5EF0
	[Token(Token = "0x60020FD")]
	[Address(RVA = "0xBD3650", Offset = "0xBD2A50", VA = "0x10BD3650", Slot = "58")]
	public string PJPKLBLNCMG()
	{
		return "CameraFilterPack/Color_Contrast";
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x060020FE RID: 8446 RVA: 0x000C7D04 File Offset: 0x000C5F04
	[Token(Token = "0x1700005B")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x60020FE")]
		[Address(RVA = "0xBCE2F0", Offset = "0xBCD6F0", VA = "0x10BCE2F0", Slot = "5")]
		get
		{
			if (!this.GEHFKOCFGGE.FLGBDCDFAEO())
			{
			}
			if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2)
			{
				return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
			}
			throw new NullReferenceException();
		}
	}

	// Token: 0x060020FF RID: 8447 RVA: 0x000C7D40 File Offset: 0x000C5F40
	[Token(Token = "0x60020FF")]
	[Address(RVA = "0xBD34F0", Offset = "0xBD28F0", VA = "0x10BD34F0", Slot = "59")]
	public string OOPBEGKOGLM()
	{
		return "_Normals";
	}

	// Token: 0x06002100 RID: 8448 RVA: 0x000C7D54 File Offset: 0x000C5F54
	[Token(Token = "0x6002100")]
	[Address(RVA = "0xBCE2D0", Offset = "0xBCD6D0", VA = "0x10BCE2D0", Slot = "60")]
	public void PPPLNJCEDBM()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x06002101 RID: 8449 RVA: 0x000C7D6C File Offset: 0x000C5F6C
	[Token(Token = "0x6002101")]
	[Address(RVA = "0xBD02F0", Offset = "0xBCF6F0", VA = "0x10BD02F0", Slot = "61")]
	public CameraEvent JMOAMJHJIIP()
	{
		return (CameraEvent)(-5);
	}

	// Token: 0x06002102 RID: 8450 RVA: 0x000C7D7C File Offset: 0x000C5F7C
	[Token(Token = "0x6002102")]
	[Address(RVA = "0xBCA140", Offset = "0xBC9540", VA = "0x10BCA140")]
	public void HIMNCGPDHAN()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NNMHAFMIECG();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x06002103 RID: 8451 RVA: 0x000C7DA4 File Offset: 0x000C5FA4
	[Token(Token = "0x6002103")]
	[Address(RVA = "0xBCABE0", Offset = "0xBC9FE0", VA = "0x10BCABE0", Slot = "62")]
	public CameraEvent CCGBEJEMCNP()
	{
		return (CameraEvent)62;
	}

	// Token: 0x06002104 RID: 8452 RVA: 0x000C7DB4 File Offset: 0x000C5FB4
	[Token(Token = "0x6002104")]
	[Address(RVA = "0xBD34A0", Offset = "0xBD28A0", VA = "0x10BD34A0", Slot = "63")]
	public void OLFCCCMHBGO()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x06002105 RID: 8453 RVA: 0x000C7DCC File Offset: 0x000C5FCC
	[Token(Token = "0x6002105")]
	[Address(RVA = "0xBCF3E0", Offset = "0xBCE7E0", VA = "0x10BCF3E0")]
	public JEANMHBBIGP.AEKJPMEPMLB HHJIIDDAGAO()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x06002106 RID: 8454 RVA: 0x000C7DF4 File Offset: 0x000C5FF4
	[Token(Token = "0x6002106")]
	[Address(RVA = "0xBD0B80", Offset = "0xBCFF80", VA = "0x10BD0B80", Slot = "64")]
	public bool KDHGGJDMPLP()
	{
		if (!this.GEHFKOCFGGE.FLGBDCDFAEO())
		{
		}
		if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.PlayStation3)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002107 RID: 8455 RVA: 0x000C7E30 File Offset: 0x000C6030
	[Token(Token = "0x6002107")]
	[Address(RVA = "0xBD0C30", Offset = "0xBD0030", VA = "0x10BD0C30")]
	public JEANMHBBIGP.EGOGMIHFJPJ KHEHMAKDMEM()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x06002108 RID: 8456 RVA: 0x000C7E58 File Offset: 0x000C6058
	[Token(Token = "0x6002108")]
	[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70", Slot = "65")]
	public void FCMNGMOMLND()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002109 RID: 8457 RVA: 0x000C7E6C File Offset: 0x000C606C
	[Token(Token = "0x6002109")]
	[Address(RVA = "0xBD0C80", Offset = "0xBD0080", VA = "0x10BD0C80")]
	public JEANMHBBIGP.EGOGMIHFJPJ LBFELLLGKAN()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x0600210A RID: 8458 RVA: 0x000C7E94 File Offset: 0x000C6094
	[Token(Token = "0x600210A")]
	[Address(RVA = "0xBD03A0", Offset = "0xBCF7A0", VA = "0x10BD03A0", Slot = "66")]
	public void KBIFKNLKILP(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("XFrameCamera");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_BloomSourceTex");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.BPKJLEOJEHA();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.JOKOKCEEFFB();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.MBMNJHFDCHC();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x0600210B RID: 8459 RVA: 0x000C80F0 File Offset: 0x000C62F0
	[Token(Token = "0x600210B")]
	[Address(RVA = "0xBCEAE0", Offset = "0xBCDEE0", VA = "0x10BCEAE0", Slot = "67")]
	public CameraEvent GGMDDMHLAGP()
	{
		return (CameraEvent)(-36);
	}

	// Token: 0x0600210C RID: 8460 RVA: 0x000C8100 File Offset: 0x000C6300
	[Token(Token = "0x600210C")]
	[Address(RVA = "0xBCAD30", Offset = "0xBCA130", VA = "0x10BCAD30")]
	public void CNDMCKHDOPB()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.CLKCFPGPFLJ();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x0600210D RID: 8461 RVA: 0x000C8128 File Offset: 0x000C6328
	[Token(Token = "0x600210D")]
	[Address(RVA = "0xBCADD0", Offset = "0xBCA1D0", VA = "0x10BCADD0", Slot = "68")]
	public CameraEvent DGACCGNGAJL()
	{
		return (CameraEvent)(-89);
	}

	// Token: 0x0600210E RID: 8462 RVA: 0x000C8138 File Offset: 0x000C6338
	[Token(Token = "0x600210E")]
	[Address(RVA = "0xBCF430", Offset = "0xBCE830", VA = "0x10BCF430", Slot = "69")]
	public string HOJGJDKCDAB()
	{
		return "mm':'ss";
	}

	// Token: 0x0600210F RID: 8463 RVA: 0x000C814C File Offset: 0x000C634C
	[Token(Token = "0x600210F")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "70")]
	public DepthTextureMode BGNFFGPHLEF()
	{
	}

	// Token: 0x06002110 RID: 8464 RVA: 0x000C815C File Offset: 0x000C635C
	[Token(Token = "0x6002110")]
	[Address(RVA = "0xBD0D80", Offset = "0xBD0180", VA = "0x10BD0D80", Slot = "71")]
	public string LGGOGAHGMMH()
	{
		return "_SECONDARY_WAVES_ON";
	}

	// Token: 0x06002111 RID: 8465 RVA: 0x000C8170 File Offset: 0x000C6370
	[Token(Token = "0x6002111")]
	[Address(RVA = "0xBCA1D0", Offset = "0xBC95D0", VA = "0x10BCA1D0", Slot = "72")]
	public string ANJMMOCFPFL()
	{
		return "_BloomTex4";
	}

	// Token: 0x06002112 RID: 8466 RVA: 0x000C8184 File Offset: 0x000C6384
	[Token(Token = "0x6002112")]
	[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70", Slot = "73")]
	public void GDBDAAACCIH()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002113 RID: 8467 RVA: 0x000C8198 File Offset: 0x000C6398
	[Token(Token = "0x6002113")]
	[Address(RVA = "0xBCA140", Offset = "0xBC9540", VA = "0x10BCA140")]
	public void ENJHEDLCNHJ()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NNMHAFMIECG();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x06002114 RID: 8468 RVA: 0x000C81C0 File Offset: 0x000C63C0
	[Token(Token = "0x6002114")]
	[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "74")]
	public DepthTextureMode MKNAOCLCBHG()
	{
		return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06002115 RID: 8469 RVA: 0x000C81D0 File Offset: 0x000C63D0
	[Token(Token = "0x6002115")]
	[Address(RVA = "0xBCA1A0", Offset = "0xBC95A0", VA = "0x10BCA1A0")]
	public void PGKICNDGMKN()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.JKGOLACPAAB();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x06002116 RID: 8470 RVA: 0x000C81F8 File Offset: 0x000C63F8
	[Token(Token = "0x6002116")]
	[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70", Slot = "75")]
	public void CLCCEMILBGN()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002117 RID: 8471 RVA: 0x000C820C File Offset: 0x000C640C
	[Token(Token = "0x6002117")]
	[Address(RVA = "0xBC9A10", Offset = "0xBC8E10", VA = "0x10BC9A10", Slot = "76")]
	public void AKAABLEEJNF(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_Circle");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("_DotSize");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.FEBEJGGFNGH();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.PEAHDOKNKKE();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.JOKOKCEEFFB();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002118 RID: 8472 RVA: 0x000C8468 File Offset: 0x000C6668
	[Token(Token = "0x6002118")]
	[Address(RVA = "0x9EAF70", Offset = "0x9EA370", VA = "0x109EAF70", Slot = "77")]
	public void LOEJPEFAFMH()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06002119 RID: 8473 RVA: 0x000C847C File Offset: 0x000C667C
	[Token(Token = "0x6002119")]
	[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70", Slot = "78")]
	public void EGCOLDEMOLN()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x0600211A RID: 8474 RVA: 0x000C8490 File Offset: 0x000C6690
	[Token(Token = "0x600211A")]
	[Address(RVA = "0xBCB510", Offset = "0xBCA910", VA = "0x10BCB510")]
	public JEANMHBBIGP.AEKJPMEPMLB DKPDEHAPPPI()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x0600211B RID: 8475 RVA: 0x000C84B8 File Offset: 0x000C66B8
	[Token(Token = "0x600211B")]
	[Address(RVA = "0x9EAF70", Offset = "0x9EA370", VA = "0x109EAF70", Slot = "79")]
	public void EPMDJIGEFBC()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x0600211C RID: 8476 RVA: 0x000C84CC File Offset: 0x000C66CC
	[Token(Token = "0x600211C")]
	[Address(RVA = "0x9EAF70", Offset = "0x9EA370", VA = "0x109EAF70", Slot = "80")]
	public void FMCFKNPHFFM()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x0600211D RID: 8477 RVA: 0x000C84E0 File Offset: 0x000C66E0
	[Token(Token = "0x600211D")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "81")]
	public DepthTextureMode LEFIDINHHMM()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x0600211E RID: 8478 RVA: 0x000C84F0 File Offset: 0x000C66F0
	[Token(Token = "0x600211E")]
	[Address(RVA = "0xBCBCE0", Offset = "0xBCB0E0", VA = "0x10BCBCE0", Slot = "82")]
	public void EHFFGMDHEOJ(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("FurColorR");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("NetworkManager");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.MPOLMHECJBK();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.KHJAHDHHLJF;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.OADKLPNFDHI();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x0600211F RID: 8479 RVA: 0x000C874C File Offset: 0x000C694C
	[Token(Token = "0x600211F")]
	[Address(RVA = "0xBD02F0", Offset = "0xBCF6F0", VA = "0x10BD02F0", Slot = "83")]
	public CameraEvent LECIKCENBGG()
	{
		return (CameraEvent)(-5);
	}

	// Token: 0x06002120 RID: 8480 RVA: 0x000C875C File Offset: 0x000C695C
	[Token(Token = "0x6002120")]
	[Address(RVA = "0xBC8B70", Offset = "0xBC7F70", VA = "0x10BC8B70")]
	public JEANMHBBIGP.AEKJPMEPMLB AEJMNDEBMJJ()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x06002121 RID: 8481 RVA: 0x000C8784 File Offset: 0x000C6984
	[Token(Token = "0x6002121")]
	[Address(RVA = "0xBCD270", Offset = "0xBCC670", VA = "0x10BCD270")]
	public JEANMHBBIGP.AEKJPMEPMLB EMLPAOGGCID()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x06002122 RID: 8482 RVA: 0x000C87AC File Offset: 0x000C69AC
	[Token(Token = "0x6002122")]
	[Address(RVA = "0xBCD370", Offset = "0xBCC770", VA = "0x10BCD370", Slot = "84")]
	public void FCCGOACHPPG(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("\n\nRecommended Players: ");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("|");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.GEHFKOCFGGE;
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.CAAHJCNBHCK();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.CAAHJCNBHCK();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002123 RID: 8483 RVA: 0x000C8A08 File Offset: 0x000C6C08
	[Token(Token = "0x6002123")]
	[Address(RVA = "0xBCA170", Offset = "0xBC9570", VA = "0x10BCA170", Slot = "85")]
	public string AMIMKOIAAFL()
	{
		return " Players in area";
	}

	// Token: 0x06002124 RID: 8484 RVA: 0x000C8A1C File Offset: 0x000C6C1C
	[Token(Token = "0x6002124")]
	[Address(RVA = "0xBD0DB0", Offset = "0xBD01B0", VA = "0x10BD0DB0", Slot = "86")]
	public void LOMKLDKCBNB(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("https://zeoworks.com/games/SlendytubbiesWorlds.html");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_Contrast");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.LBFELLLGKAN();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.DKPDEHAPPPI();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.DFICNAJJDPN();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002125 RID: 8485 RVA: 0x000C8C78 File Offset: 0x000C6E78
	[Token(Token = "0x6002125")]
	[Address(RVA = "0xBCE3A0", Offset = "0xBCD7A0", VA = "0x10BCE3A0", Slot = "87")]
	public void FOFEBNAOLEP(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Textures/dirt2");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_MacroBlendDistance");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.OGMKJJDDEPH();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.DFICNAJJDPN();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.KHJAHDHHLJF;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06002126 RID: 8486 RVA: 0x000C8ED4 File Offset: 0x000C70D4
	[Token(Token = "0x6002126")]
	[Address(RVA = "0x81DF30", Offset = "0x81D330", VA = "0x1081DF30", Slot = "88")]
	public CameraEvent OJHDFEAOANE()
	{
		return (CameraEvent)35;
	}

	// Token: 0x06002127 RID: 8487 RVA: 0x000C8EE4 File Offset: 0x000C70E4
	[Token(Token = "0x6002127")]
	[Address(RVA = "0xBD1D70", Offset = "0xBD1170", VA = "0x10BD1D70")]
	public JEANMHBBIGP.EGOGMIHFJPJ MPOLMHECJBK()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x06002128 RID: 8488 RVA: 0x000C8F0C File Offset: 0x000C710C
	[Token(Token = "0x6002128")]
	[Address(RVA = "0xBCC410", Offset = "0xBCB810", VA = "0x10BCC410", Slot = "89")]
	public void EHGCOJGNGKO(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("_Value4");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("NetworkManager");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.OGMKJJDDEPH();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.OADKLPNFDHI();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.BINHIFLMGAJ();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06002129 RID: 8489 RVA: 0x000C9168 File Offset: 0x000C7368
	[Token(Token = "0x6002129")]
	[Address(RVA = "0xBCCB40", Offset = "0xBCBF40", VA = "0x10BCCB40", Slot = "90")]
	public void EKKAICAMEFJ(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Refreshed server list!");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("HAT");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.EPNJCPHBBBN();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.DFICNAJJDPN();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.JOKOKCEEFFB();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x0600212A RID: 8490 RVA: 0x000C93C4 File Offset: 0x000C75C4
	[Token(Token = "0x17000059")]
	public JEANMHBBIGP.EGOGMIHFJPJ GEHFKOCFGGE
	{
		[Token(Token = "0x600212A")]
		[Address(RVA = "0xBCACE0", Offset = "0xBCA0E0", VA = "0x10BCACE0")]
		get
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
			if (jbmogkfbfcg == 0)
			{
				JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
				this.JBMOGKFBFCG = jbmogkfbfcg2;
			}
			return jbmogkfbfcg;
		}
	}

	// Token: 0x0600212B RID: 8491 RVA: 0x000C93EC File Offset: 0x000C75EC
	[Token(Token = "0x600212B")]
	[Address(RVA = "0xBC8A90", Offset = "0xBC7E90", VA = "0x10BC8A90", Slot = "91")]
	public string ADMMPBGENAM()
	{
		return "FOG_EXP";
	}

	// Token: 0x0600212C RID: 8492 RVA: 0x000C9400 File Offset: 0x000C7600
	[Token(Token = "0x600212C")]
	[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70", Slot = "92")]
	public void KIAOFMIIEDN()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x0600212D RID: 8493 RVA: 0x000C9414 File Offset: 0x000C7614
	[Token(Token = "0x600212D")]
	[Address(RVA = "0xBCF460", Offset = "0xBCE860", VA = "0x10BCF460", Slot = "93")]
	public void IBNACPGBPFF(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Motion Blur");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_BloomSourceTex");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.BPKJLEOJEHA();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.AEJMNDEBMJJ();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.KHJAHDHHLJF;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x0600212E RID: 8494 RVA: 0x000C9670 File Offset: 0x000C7870
	[Token(Token = "0x600212E")]
	[Address(RVA = "0xBCA140", Offset = "0xBC9540", VA = "0x10BCA140")]
	public void HEOMHHEJLDD()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NNMHAFMIECG();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x0600212F RID: 8495 RVA: 0x000C9698 File Offset: 0x000C7898
	[Token(Token = "0x600212F")]
	[Address(RVA = "0xBCAB30", Offset = "0xBC9F30", VA = "0x10BCAB30")]
	public JEANMHBBIGP.EGOGMIHFJPJ BPKJLEOJEHA()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x06002130 RID: 8496 RVA: 0x000C96C0 File Offset: 0x000C78C0
	[Token(Token = "0x6002130")]
	[Address(RVA = "0xBC8BD0", Offset = "0xBC7FD0", VA = "0x10BC8BD0", Slot = "12")]
	public override void AFDNNAIDCFJ(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Motion Blur");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Blit");
			bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			RenderTextureFormat renderTextureFormat;
			renderTextureFormat.value__ = (value__ ? 1 : 0);
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 0, (FilterMode)((ulong)0L), renderTextureFormat);
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice != 0);
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice;
			int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice3 != 0);
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.GEHFKOCFGGE;
			int nameID = aifgimghhji;
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType2;
			builtinRenderTextureType2.value__ = depthSlice4;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType2;
			int depthSlice5 = renderTargetIdentifier4.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice5 != 0);
			IOJOAOAJMLA.ReleaseTemporaryRT(nameID);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002131 RID: 8497 RVA: 0x000C9924 File Offset: 0x000C7B24
	[Token(Token = "0x6002131")]
	[Address(RVA = "0xBCE2D0", Offset = "0xBCD6D0", VA = "0x10BCE2D0", Slot = "94")]
	public void GAODEPHLGBI()
	{
		if (this.JJGBIHEAIEC != 0)
		{
			return;
		}
	}

	// Token: 0x06002132 RID: 8498 RVA: 0x000C993C File Offset: 0x000C7B3C
	[Token(Token = "0x6002132")]
	[Address(RVA = "0xBCA960", Offset = "0xBC9D60", VA = "0x10BCA960", Slot = "95")]
	public bool BAHAKGOGOEP()
	{
		if (!this.EPNJCPHBBBN().FLGBDCDFAEO())
		{
		}
		return SystemInfo.graphicsDeviceType == GraphicsDeviceType.PlayStation3 || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002133 RID: 8499 RVA: 0x000C9978 File Offset: 0x000C7B78
	[Token(Token = "0x6002133")]
	[Address(RVA = "0xBCAC20", Offset = "0xBCA020", VA = "0x10BCAC20", Slot = "96")]
	public bool CECJAJDJMEA()
	{
		if (!this.OGMKJJDDEPH().FLGBDCDFAEO())
		{
		}
		if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Xbox360)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002134 RID: 8500 RVA: 0x000C99B4 File Offset: 0x000C7BB4
	[Token(Token = "0x6002134")]
	[Address(RVA = "0xBCAD80", Offset = "0xBCA180", VA = "0x10BCAD80")]
	public JEANMHBBIGP.AEKJPMEPMLB DFICNAJJDPN()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec == 0)
		{
			JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec2 = new JEANMHBBIGP.AEKJPMEPMLB();
			this.JJGBIHEAIEC = jjgbiheaiec2;
		}
		return jjgbiheaiec;
	}

	// Token: 0x06002135 RID: 8501 RVA: 0x000C99DC File Offset: 0x000C7BDC
	[Token(Token = "0x6002135")]
	[Address(RVA = "0xBCEC30", Offset = "0xBCE030", VA = "0x10BCEC30", Slot = "97")]
	public string GOHDCEMDKGE()
	{
		return "Small";
	}

	// Token: 0x06002136 RID: 8502 RVA: 0x000C99F0 File Offset: 0x000C7BF0
	[Token(Token = "0x6002136")]
	[Address(RVA = "0xBC9230", Offset = "0xBC8630", VA = "0x10BC9230", Slot = "98")]
	public bool AGFFNBNDGJG()
	{
		if (!this.EPNJCPHBBBN().FLGBDCDFAEO())
		{
		}
		if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002137 RID: 8503 RVA: 0x000C9A2C File Offset: 0x000C7C2C
	[Token(Token = "0x6002137")]
	[Address(RVA = "0xBCD2C0", Offset = "0xBCC6C0", VA = "0x10BCD2C0")]
	public JEANMHBBIGP.EGOGMIHFJPJ EOILMONGGLK()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x06002138 RID: 8504 RVA: 0x000C9A54 File Offset: 0x000C7C54
	[Token(Token = "0x6002138")]
	[Address(RVA = "0xBCEAD0", Offset = "0xBCDED0", VA = "0x10BCEAD0", Slot = "99")]
	public CameraEvent GANPOHEIANJ()
	{
		return (CameraEvent)(-10);
	}

	// Token: 0x06002139 RID: 8505 RVA: 0x000C9A64 File Offset: 0x000C7C64
	[Token(Token = "0x6002139")]
	[Address(RVA = "0xBD2C50", Offset = "0xBD2050", VA = "0x10BD2C50")]
	public JEANMHBBIGP.EGOGMIHFJPJ OAABMEMNMMB()
	{
		JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg = this.JBMOGKFBFCG;
		if (jbmogkfbfcg == 0)
		{
			JEANMHBBIGP.EGOGMIHFJPJ jbmogkfbfcg2 = new JEANMHBBIGP.EGOGMIHFJPJ();
			this.JBMOGKFBFCG = jbmogkfbfcg2;
		}
		return jbmogkfbfcg;
	}

	// Token: 0x0600213A RID: 8506 RVA: 0x000C9A8C File Offset: 0x000C7C8C
	[Token(Token = "0x600213A")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "100")]
	public DepthTextureMode NJGNGCHCNPO()
	{
	}

	// Token: 0x0600213B RID: 8507 RVA: 0x000C9A9C File Offset: 0x000C7C9C
	[Token(Token = "0x600213B")]
	[Address(RVA = "0xBC8BC0", Offset = "0xBC7FC0", VA = "0x10BC8BC0", Slot = "101")]
	public CameraEvent AEKLGOMDIDD()
	{
		return (CameraEvent)99;
	}

	// Token: 0x0600213C RID: 8508 RVA: 0x000C9AAC File Offset: 0x000C7CAC
	[Token(Token = "0x600213C")]
	[Address(RVA = "0xBCACD0", Offset = "0xBCA0D0", VA = "0x10BCACD0", Slot = "102")]
	public CameraEvent CEIOCHCHKJA()
	{
		return (CameraEvent)(-113);
	}

	// Token: 0x0600213D RID: 8509 RVA: 0x000C9ABC File Offset: 0x000C7CBC
	[Token(Token = "0x600213D")]
	[Address(RVA = "0xBD0AD0", Offset = "0xBCFED0", VA = "0x10BD0AD0", Slot = "103")]
	public bool KCONGLFMGCM()
	{
		if (!this.BPKJLEOJEHA().FLGBDCDFAEO())
		{
		}
		return SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x0600213E RID: 8510 RVA: 0x000C9AF8 File Offset: 0x000C7CF8
	[Token(Token = "0x600213E")]
	[Address(RVA = "0xBCAA80", Offset = "0xBC9E80", VA = "0x10BCAA80", Slot = "104")]
	public bool BKHKEBNDOOI()
	{
		if (!this.HDEDDKCKGNE().FLGBDCDFAEO())
		{
		}
		if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x0600213F RID: 8511 RVA: 0x000C9B34 File Offset: 0x000C7D34
	[Token(Token = "0x600213F")]
	[Address(RVA = "0xBCA1A0", Offset = "0xBC95A0", VA = "0x10BCA1A0")]
	public void ANEKMJIAKFJ()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.JKGOLACPAAB();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x06002140 RID: 8512 RVA: 0x000C9B5C File Offset: 0x000C7D5C
	[Token(Token = "0x6002140")]
	[Address(RVA = "0xBD3520", Offset = "0xBD2920", VA = "0x10BD3520", Slot = "105")]
	public string PDHBBLIOEJB()
	{
		return " for ";
	}

	// Token: 0x06002141 RID: 8513 RVA: 0x000C9B70 File Offset: 0x000C7D70
	[Token(Token = "0x6002141")]
	[Address(RVA = "0xBCA200", Offset = "0xBC9600", VA = "0x10BCA200")]
	public void BEACDFKJDLA()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NGJJAHBJBEO();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x06002142 RID: 8514 RVA: 0x000C9B98 File Offset: 0x000C7D98
	[Token(Token = "0x6002142")]
	[Address(RVA = "0xBD0CD0", Offset = "0xBD00D0", VA = "0x10BD0CD0", Slot = "106")]
	public bool LBPBMDAKIBD()
	{
		if (!this.EPNJCPHBBBN().FLGBDCDFAEO())
		{
		}
		return SystemInfo.graphicsDeviceType == (GraphicsDeviceType)7 || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002143 RID: 8515 RVA: 0x000C9BD4 File Offset: 0x000C7DD4
	[Token(Token = "0x6002143")]
	[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70", Slot = "107")]
	public void AJLNPLDBMLM()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002144 RID: 8516 RVA: 0x000C9BE8 File Offset: 0x000C7DE8
	[Token(Token = "0x6002144")]
	[Address(RVA = "0xBCA200", Offset = "0xBC9600", VA = "0x10BCA200")]
	public void LCFMKEJLPCF()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.NGJJAHBJBEO();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x06002145 RID: 8517 RVA: 0x000C9C10 File Offset: 0x000C7E10
	[Token(Token = "0x6002145")]
	[Address(RVA = "0x1F03C0", Offset = "0x1EF7C0", VA = "0x101F03C0", Slot = "108")]
	public DepthTextureMode CMJILBPACKE()
	{
		return DepthTextureMode.Depth | DepthTextureMode.DepthNormals | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06002146 RID: 8518 RVA: 0x000C9C20 File Offset: 0x000C7E20
	[Token(Token = "0x6002146")]
	[Address(RVA = "0xBD1640", Offset = "0xBD0A40", VA = "0x10BD1640", Slot = "109")]
	public void MKOFPHDKLCO(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("ALERT");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("!");
			bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			int nameID = aifgimghhji;
			RenderTextureFormat renderTextureFormat;
			renderTextureFormat.value__ = (value__ ? 1 : 0);
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, height, 0, (FilterMode)((ulong)1L), renderTextureFormat);
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.OAABMEMNMMB();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.BINHIFLMGAJ();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.JOKOKCEEFFB();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(nameID);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002147 RID: 8519 RVA: 0x000C9E9C File Offset: 0x000C809C
	[Token(Token = "0x6002147")]
	[Address(RVA = "0xBD1DC0", Offset = "0xBD11C0", VA = "0x10BD1DC0", Slot = "110")]
	public void NAONMIOFHPK(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_RT_REFRACTION");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Horizontal");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.EOILMONGGLK();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.AEJMNDEBMJJ();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.OADKLPNFDHI();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06002148 RID: 8520 RVA: 0x000CA0F8 File Offset: 0x000C82F8
	[Token(Token = "0x6002148")]
	[Address(RVA = "0xBC92E0", Offset = "0xBC86E0", VA = "0x10BC92E0", Slot = "111")]
	public void AHNOAIKGPIM(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_RimColor");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_ScaleOffsetRes");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.MPOLMHECJBK();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.KHJAHDHHLJF;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.AEJMNDEBMJJ();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06002149 RID: 8521 RVA: 0x000CA354 File Offset: 0x000C8554
	[Token(Token = "0x6002149")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "112")]
	public DepthTextureMode PNDEMFANHGF()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x0600214A RID: 8522 RVA: 0x000CA364 File Offset: 0x000C8564
	[Token(Token = "0x600214A")]
	[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "113")]
	public DepthTextureMode KMOJFFKGBJK()
	{
		return DepthTextureMode.Depth | DepthTextureMode.DepthNormals;
	}

	// Token: 0x0600214B RID: 8523 RVA: 0x000CA374 File Offset: 0x000C8574
	[Token(Token = "0x600214B")]
	[Address(RVA = "0xBD1610", Offset = "0xBD0A10", VA = "0x10BD1610", Slot = "114")]
	public string MFFOKOILCIP()
	{
		return "Host stopped";
	}

	// Token: 0x0600214C RID: 8524 RVA: 0x000CA388 File Offset: 0x000C8588
	[Token(Token = "0x600214C")]
	[Address(RVA = "0x9EAF70", Offset = "0x9EA370", VA = "0x109EAF70", Slot = "115")]
	public void JMJGBADMCNM()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x0600214D RID: 8525 RVA: 0x000CA39C File Offset: 0x000C859C
	[Token(Token = "0x600214D")]
	[Address(RVA = "0xBCADE0", Offset = "0xBCA1E0", VA = "0x10BCADE0", Slot = "116")]
	public void DGMDDGKGPNI(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("World Space Target for object ");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_Wavetint");
			bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			RenderTextureFormat renderTextureFormat;
			renderTextureFormat.value__ = (value__ ? 1 : 0);
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 0, (FilterMode)((ulong)0L), renderTextureFormat);
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.KALNMCLMCAL();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.CAAHJCNBHCK();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.BINHIFLMGAJ();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x0600214E RID: 8526 RVA: 0x000CA608 File Offset: 0x000C8808
	[Token(Token = "0x600214E")]
	[Address(RVA = "0xBCAD30", Offset = "0xBCA130", VA = "0x10BCAD30")]
	public void PDEMNNOKOFH()
	{
		JEANMHBBIGP.AEKJPMEPMLB jjgbiheaiec = this.JJGBIHEAIEC;
		if (jjgbiheaiec != 0)
		{
			jjgbiheaiec.CLKCFPGPFLJ();
		}
		this.JJGBIHEAIEC = (ulong)0L;
	}

	// Token: 0x0600214F RID: 8527 RVA: 0x000CA630 File Offset: 0x000C8830
	[Token(Token = "0x600214F")]
	[Address(RVA = "0xBCFBC0", Offset = "0xBCEFC0", VA = "0x10BCFBC0", Slot = "117")]
	public void JKEABODMDLC(CommandBuffer IOJOAOAJMLA)
	{
		if (!this.GMGJNENJPHJ)
		{
			Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("ROOM ");
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("PlayerData");
			bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
			int aifgimghhji = JEANMHBBIGP.IHPHEIJJLKK.AIFGIMGHHJI;
			int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			int height = dbfcebfamaf.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
			JEANMHBBIGP.EGOGMIHFJPJ egogmihfjpj = this.KALNMCLMCAL();
			BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2 = depthSlice;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb = this.OADKLPNFDHI();
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			BuiltinRenderTextureType builtinRenderTextureType;
			builtinRenderTextureType.value__ = depthSlice3;
			RenderTargetIdentifier renderTargetIdentifier4 = builtinRenderTextureType;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			JEANMHBBIGP.AEKJPMEPMLB aekjpmepmlb2 = this.DKPDEHAPPPI();
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
			return;
		}
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06002150 RID: 8528 RVA: 0x000CA88C File Offset: 0x000C8A8C
	[Token(Token = "0x6002150")]
	[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "4")]
	public override DepthTextureMode DHIHAAGINEO()
	{
		return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
	}

	// Token: 0x06002151 RID: 8529 RVA: 0x000CA89C File Offset: 0x000C8A9C
	[Token(Token = "0x6002151")]
	[Address(RVA = "0xBCDAA0", Offset = "0xBCCEA0", VA = "0x10BCDAA0", Slot = "118")]
	public bool FDIFNLDEOIP()
	{
		if (!this.HDEDDKCKGNE().FLGBDCDFAEO())
		{
		}
		return SystemInfo.graphicsDeviceType == (GraphicsDeviceType)7 || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002152 RID: 8530 RVA: 0x000CA8D8 File Offset: 0x000C8AD8
	[Token(Token = "0x6002152")]
	[Address(RVA = "0xBCABF0", Offset = "0xBC9FF0", VA = "0x10BCABF0", Slot = "119")]
	public string CCOCBBKAAFD()
	{
		return "profanity-whitelist";
	}

	// Token: 0x04000497 RID: 1175
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000497")]
	private JEANMHBBIGP.EGOGMIHFJPJ JBMOGKFBFCG;

	// Token: 0x04000498 RID: 1176
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000498")]
	private JEANMHBBIGP.AEKJPMEPMLB JJGBIHEAIEC;

	// Token: 0x04000499 RID: 1177
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000499")]
	private bool GMGJNENJPHJ = true;

	// Token: 0x020000B2 RID: 178
	[Token(Token = "0x20000B2")]
	private static class IHPHEIJJLKK
	{
		// Token: 0x06002153 RID: 8531 RVA: 0x000CA8EC File Offset: 0x000C8AEC
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002153")]
		[Address(RVA = "0x8AE830", Offset = "0x8ADC30", VA = "0x108AE830")]
		static IHPHEIJJLKK()
		{
		}

		// Token: 0x0400049A RID: 1178
		[Token(Token = "0x400049A")]
		internal static readonly int EJOJBCCBCGO = Shader.PropertyToID("_VelocityScale");

		// Token: 0x0400049B RID: 1179
		[Token(Token = "0x400049B")]
		internal static readonly int OBGIHCFLMKI = Shader.PropertyToID("_MaxBlurRadius");

		// Token: 0x0400049C RID: 1180
		[Token(Token = "0x400049C")]
		internal static readonly int JEPAIGHGIAF = Shader.PropertyToID("_RcpMaxBlurRadius");

		// Token: 0x0400049D RID: 1181
		[Token(Token = "0x400049D")]
		internal static readonly int LAPJBFPALKO = Shader.PropertyToID("_VelocityTex");

		// Token: 0x0400049E RID: 1182
		[Token(Token = "0x400049E")]
		internal static readonly int FGLPOICBLEL = Shader.PropertyToID("_MainTex");

		// Token: 0x0400049F RID: 1183
		[Token(Token = "0x400049F")]
		internal static readonly int OHJDLFNBAGA = Shader.PropertyToID("_Tile2RT");

		// Token: 0x040004A0 RID: 1184
		[Token(Token = "0x40004A0")]
		internal static readonly int IJNGEBKMFHO = Shader.PropertyToID("_Tile4RT");

		// Token: 0x040004A1 RID: 1185
		[Token(Token = "0x40004A1")]
		internal static readonly int CFCBKLKOGJK = Shader.PropertyToID("_Tile8RT");

		// Token: 0x040004A2 RID: 1186
		[Token(Token = "0x40004A2")]
		internal static readonly int FDDBMLHGHPF = Shader.PropertyToID("_TileMaxOffs");

		// Token: 0x040004A3 RID: 1187
		[Token(Token = "0x40004A3")]
		internal static readonly int ACGHCKAJCGP = Shader.PropertyToID("_TileMaxLoop");

		// Token: 0x040004A4 RID: 1188
		[Token(Token = "0x40004A4")]
		internal static readonly int EPODMNOJOPC = Shader.PropertyToID("_TileVRT");

		// Token: 0x040004A5 RID: 1189
		[Token(Token = "0x40004A5")]
		internal static readonly int HKPLBLFOMAH = Shader.PropertyToID("_NeighborMaxTex");

		// Token: 0x040004A6 RID: 1190
		[Token(Token = "0x40004A6")]
		internal static readonly int DDJLEHIJKAF = Shader.PropertyToID("_LoopCount");

		// Token: 0x040004A7 RID: 1191
		[Token(Token = "0x40004A7")]
		internal static readonly int AIFGIMGHHJI = Shader.PropertyToID("_TempRT");

		// Token: 0x040004A8 RID: 1192
		[Token(Token = "0x40004A8")]
		internal static readonly int DGGMBEDOMKN = Shader.PropertyToID("_History1LumaTex");

		// Token: 0x040004A9 RID: 1193
		[Token(Token = "0x40004A9")]
		internal static readonly int NKOAFOEOEHP = Shader.PropertyToID("_History2LumaTex");

		// Token: 0x040004AA RID: 1194
		[Token(Token = "0x40004AA")]
		internal static readonly int CHOJDBLNLJL = Shader.PropertyToID("_History3LumaTex");

		// Token: 0x040004AB RID: 1195
		[Token(Token = "0x40004AB")]
		internal static readonly int BBCPAMCAPLK = Shader.PropertyToID("_History4LumaTex");

		// Token: 0x040004AC RID: 1196
		[Token(Token = "0x40004AC")]
		internal static readonly int LBFHKLCCCNB = Shader.PropertyToID("_History1ChromaTex");

		// Token: 0x040004AD RID: 1197
		[Token(Token = "0x40004AD")]
		internal static readonly int LCNECANFOBE = Shader.PropertyToID("_History2ChromaTex");

		// Token: 0x040004AE RID: 1198
		[Token(Token = "0x40004AE")]
		internal static readonly int CPOOIIBBLGD = Shader.PropertyToID("_History3ChromaTex");

		// Token: 0x040004AF RID: 1199
		[Token(Token = "0x40004AF")]
		internal static readonly int LPINMOCBBKA = Shader.PropertyToID("_History4ChromaTex");

		// Token: 0x040004B0 RID: 1200
		[Token(Token = "0x40004B0")]
		internal static readonly int JKKLJPMBAOC = Shader.PropertyToID("_History1Weight");

		// Token: 0x040004B1 RID: 1201
		[Token(Token = "0x40004B1")]
		internal static readonly int HDGGHPMMLBO = Shader.PropertyToID("_History2Weight");

		// Token: 0x040004B2 RID: 1202
		[Token(Token = "0x40004B2")]
		internal static readonly int CCLFENODHEF = Shader.PropertyToID("_History3Weight");

		// Token: 0x040004B3 RID: 1203
		[Token(Token = "0x40004B3")]
		internal static readonly int NMGHANJPLPE = Shader.PropertyToID("_History4Weight");
	}

	// Token: 0x020000B3 RID: 179
	[Token(Token = "0x20000B3")]
	private enum MEFPJOMJMBP
	{
		// Token: 0x040004B5 RID: 1205
		[Token(Token = "0x40004B5")]
		VelocitySetup,
		// Token: 0x040004B6 RID: 1206
		[Token(Token = "0x40004B6")]
		TileMax1,
		// Token: 0x040004B7 RID: 1207
		[Token(Token = "0x40004B7")]
		TileMax2,
		// Token: 0x040004B8 RID: 1208
		[Token(Token = "0x40004B8")]
		TileMaxV,
		// Token: 0x040004B9 RID: 1209
		[Token(Token = "0x40004B9")]
		NeighborMax,
		// Token: 0x040004BA RID: 1210
		[Token(Token = "0x40004BA")]
		Reconstruction,
		// Token: 0x040004BB RID: 1211
		[Token(Token = "0x40004BB")]
		FrameCompression,
		// Token: 0x040004BC RID: 1212
		[Token(Token = "0x40004BC")]
		FrameBlendingChroma,
		// Token: 0x040004BD RID: 1213
		[Token(Token = "0x40004BD")]
		FrameBlendingRaw
	}

	// Token: 0x020000B4 RID: 180
	[Token(Token = "0x20000B4")]
	public class EGOGMIHFJPJ
	{
		// Token: 0x06002154 RID: 8532 RVA: 0x000CAA80 File Offset: 0x000C8C80
		[Token(Token = "0x6002154")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool FLGBDCDFAEO()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x000CAA94 File Offset: 0x000C8C94
		[Token(Token = "0x6002155")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void LKPIALBLFAC()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x000CAAB8 File Offset: 0x000C8CB8
		[Token(Token = "0x6002156")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool IKLNDJNFGHM()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002157 RID: 8535 RVA: 0x000CAACC File Offset: 0x000C8CCC
		[Token(Token = "0x6002157")]
		[Address(RVA = "0xE62780", Offset = "0xE61B80", VA = "0x10E62780")]
		public void NLLPKDNBOHF(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 = num3;
			num4 += this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, num4, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num6 = DBFCEBFAMAF.ABIPIDNFBOC();
			num6 += this;
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num7 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num9;
			num9 += num9;
			ulong num10;
			num10 += num10;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, (int)num10, (int)num9, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num10 * (float)num10;
			IOJOAOAJMLA.SetGlobalFloat((int)num9, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num12, num12, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num13 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num13 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num14 = DBFCEBFAMAF.ABIPIDNFBOC();
			num14 = num13;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num14, num14, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num15 = HGPDOONFFJK.sampleCount;
			num15 += this;
			Mathf.Clamp(num15, 1, 22).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002158 RID: 8536 RVA: 0x000CAD58 File Offset: 0x000C8F58
		[Token(Token = "0x6002158")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void PELNBOBBFOC()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x000CAD7C File Offset: 0x000C8F7C
		[Token(Token = "0x6002159")]
		[Address(RVA = "0xE52AF0", Offset = "0xE51EF0", VA = "0x10E52AF0")]
		public void BEAIKNABOAP(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num4 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			num5 += this;
			ulong num6;
			num6 += num6;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, (int)num6, num5, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num7 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 = (int)((ulong)num8 + num6);
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13 = HGPDOONFFJK.sampleCount;
			num13 += this;
			Mathf.Clamp(num13, 1, -64).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x000CAFC4 File Offset: 0x000C91C4
		[Token(Token = "0x600215A")]
		[Address(RVA = "0xE64A50", Offset = "0xE63E50", VA = "0x10E64A50")]
		public void PEBNFKEFLIE(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num4 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			num5 += this;
			num5 = num4;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num5, num5, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num6 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 = num7;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num8, num8, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num9 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num10, num10, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int sampleCount = HGPDOONFFJK.sampleCount;
			ulong num11;
			num11 += num11;
			Mathf.Clamp((int)num11, 1, -56).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = sampleCount;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x000CB210 File Offset: 0x000C9410
		[Token(Token = "0x600215B")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void ILFGEGDNBOL()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x000CB234 File Offset: 0x000C9434
		[Token(Token = "0x600215C")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool BGPGHINKJGN()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x000CB248 File Offset: 0x000C9448
		[Token(Token = "0x600215D")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool CLNKFIBJMOP()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x000CB25C File Offset: 0x000C945C
		[Token(Token = "0x600215E")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool IJHMGGLNBLG()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x000CB270 File Offset: 0x000C9470
		[Token(Token = "0x600215F")]
		[Address(RVA = "0xE63040", Offset = "0xE62440", VA = "0x10E63040")]
		public void NNKNHADPMOJ(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = 0;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 += this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num3, num4, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int width2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			width2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			num5 -= this;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, width2, num5, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int num6 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = num6;
			num7 += this;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num7, num7, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num9, num9, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num10 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num11, num11, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			Mathf.Clamp(HGPDOONFFJK.sampleCount, 1, -7).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002160 RID: 8544 RVA: 0x000CB4EC File Offset: 0x000C96EC
		[Token(Token = "0x6002160")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool ALKBNAMCCPA()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002161 RID: 8545 RVA: 0x000CB500 File Offset: 0x000C9700
		[Token(Token = "0x6002161")]
		[Address(RVA = "0xE5F310", Offset = "0xE5E710", VA = "0x10E5F310")]
		public void LGBNJGLJDAB(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 = num3;
			num4 += this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, num4, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num6 = DBFCEBFAMAF.ABIPIDNFBOC();
			num6 = num5;
			num6 += this;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num6, num6, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num7 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 = num7;
			num8 += this;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num8, num8, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			ulong num13;
			num13 += num13;
			Mathf.Clamp((int)num13, 0, -40).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002162 RID: 8546 RVA: 0x000CB780 File Offset: 0x000C9980
		[Token(Token = "0x6002162")]
		[Address(RVA = "0xE533E0", Offset = "0xE527E0", VA = "0x10E533E0")]
		public void BMELAENOBDL(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			num3 += this;
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num4 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			num5 = num4;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num5, num5, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num6 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID2 = 0;
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num9, num9, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num11, num11, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num12 = HGPDOONFFJK.sampleCount;
			num12 -= this;
			Mathf.Clamp(num12, 1, 110).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002163 RID: 8547 RVA: 0x000CB9D0 File Offset: 0x000C9BD0
		[Token(Token = "0x6002163")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void OPFGHEPACPD()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x000CB9F4 File Offset: 0x000C9BF4
		[Token(Token = "0x6002164")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void BFJLKCAOOAD()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x000CBA18 File Offset: 0x000C9C18
		[Token(Token = "0x6002165")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool HGDJKCIJGNG()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x000CBA2C File Offset: 0x000C9C2C
		[Token(Token = "0x6002166")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool GKLIMJOCHPJ()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x000CBA40 File Offset: 0x000C9C40
		[Token(Token = "0x6002167")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool LMANDMENKGE()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x000CBA54 File Offset: 0x000C9C54
		[Token(Token = "0x6002168")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void GKPBNGHFNCK()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x000CBA78 File Offset: 0x000C9C78
		[Token(Token = "0x6002169")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool EFPNAGFKDDN()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x000CBA8C File Offset: 0x000C9C8C
		[Token(Token = "0x600216A")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool NLJKPBEFJJM()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x000CBAA0 File Offset: 0x000C9CA0
		[Token(Token = "0x600216B")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool GODNMLBMKBH()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x000CBAB4 File Offset: 0x000C9CB4
		[Token(Token = "0x600216C")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void LNKENINCAIO()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x000CBAD8 File Offset: 0x000C9CD8
		[Token(Token = "0x600216D")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void OOKICCGOCJK()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x000CBAFC File Offset: 0x000C9CFC
		[Token(Token = "0x600216E")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void MPGPHCGIBKF()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x000CBB20 File Offset: 0x000C9D20
		[Token(Token = "0x600216F")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool HEHJEEGDKJK()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x000CBB34 File Offset: 0x000C9D34
		[Token(Token = "0x6002170")]
		[Address(RVA = "0xE5C750", Offset = "0xE5BB50", VA = "0x10E5C750")]
		public void JEDDPCFDDBC(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			num += num;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num4;
			num4 += num4;
			ulong num5;
			num5 += num5;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, (int)num5, (int)num4, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num6 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num8 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num9;
			num9 += num9;
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num9 * (float)num9;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num11, num11, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num12 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num12 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num13 = DBFCEBFAMAF.ABIPIDNFBOC();
			num13 = num12;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num13, num13, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			Mathf.Clamp(HGPDOONFFJK.sampleCount, 0, 55).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x000CBD84 File Offset: 0x000C9F84
		[Token(Token = "0x6002171")]
		[Address(RVA = "0xE638C0", Offset = "0xE62CC0", VA = "0x10E638C0")]
		public void OLHLHIJNJGF(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num4;
			num4 += num4;
			num3 = (int)((ulong)num3 + num4);
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num3, (int)num4, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			nameID = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num6;
			num6 += num6;
			ulong num7;
			num7 += num7;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, (int)num7, (int)num6, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num8 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			nameID = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num9;
			num9 += num9;
			num8 = (int)((ulong)num8 + num9);
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num8, (int)num9, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num9 * (float)num9;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num11, num11, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num12 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num12 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num13 = DBFCEBFAMAF.ABIPIDNFBOC();
			num13 = num12;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num13, num13, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int sampleCount = HGPDOONFFJK.sampleCount;
			int num14 = 0;
			int num15 = Mathf.Clamp(sampleCount, 1, -78);
			IOJOAOAJMLA.SetGlobalFloat(ddjlehijkaf, (float)num14);
			num15.m_value = DIJGMPMCAGF;
			num14.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x000CC044 File Offset: 0x000CA244
		[Token(Token = "0x6002172")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void KMEOBPGOJCD()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x000CC068 File Offset: 0x000CA268
		[Token(Token = "0x6002173")]
		[Address(RVA = "0xE5D8D0", Offset = "0xE5CCD0", VA = "0x10E5D8D0")]
		public void KMAENLMKMIC(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num2;
			num2 += num2;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num4 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num4, width, num3, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num3;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num6;
			num6 += num6;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, (int)num6, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num7 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num9 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = 0;
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num10, num10, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num12, num12, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num13 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num13 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num14 = DBFCEBFAMAF.ABIPIDNFBOC();
			num14 = num13;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num14, num14, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int sampleCount = HGPDOONFFJK.sampleCount;
			int num15 = 0;
			int num16 = Mathf.Clamp(sampleCount, 1, -85);
			IOJOAOAJMLA.SetGlobalFloat(ddjlehijkaf, (float)num15);
			num16.m_value = DIJGMPMCAGF;
			num15.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x000CC2F0 File Offset: 0x000CA4F0
		[Token(Token = "0x6002174")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool FGMHBAGFNFM()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x000CC304 File Offset: 0x000CA504
		[Token(Token = "0x6002175")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool DHKBIBLEMMK()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x000CC318 File Offset: 0x000CA518
		[Token(Token = "0x6002176")]
		[Address(RVA = "0xE641A0", Offset = "0xE635A0", VA = "0x10E641A0")]
		public void OLOMHFHENHC(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			num++;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int width2 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			width2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 -= this;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, width2, num4, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int width3 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			width3 = DBFCEBFAMAF.HCHOLDPOLHH();
			num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID2 = 0;
			ulong num5;
			num5 += num5;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, width3, (int)num5, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num5 * (float)num5;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = num6;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num7, num7, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num8 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num9, num9, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num10 = HGPDOONFFJK.sampleCount;
			num10 += this;
			Mathf.Clamp(num10, 0, -80).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x000CC594 File Offset: 0x000CA794
		[Token(Token = "0x6002177")]
		[Address(RVA = "0xE5BE90", Offset = "0xE5B290", VA = "0x10E5BE90")]
		public void IOMMCAGFDBL(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num2;
			num2 += num2;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num4 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num4, width, num3, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num3;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num6;
			num6 += num6;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, (int)num6, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num7 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = 0;
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num9 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 += this;
			num10 = num9;
			num10 -= this;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num10, num10, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num12, num12, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num13 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num13 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num14 = DBFCEBFAMAF.ABIPIDNFBOC();
			num14 = num13;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num14, num14, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num15 = HGPDOONFFJK.sampleCount;
			num15 -= this;
			Mathf.Clamp(num15, 1, -42).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x000CC814 File Offset: 0x000CAA14
		[Token(Token = "0x6002178")]
		[Address(RVA = "0xE55670", Offset = "0xE54A70", VA = "0x10E55670")]
		public void CJOKFAHAELM(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = 0;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID2 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID2, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int num4 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num5;
			num5 += num5;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, (int)num5, height, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int width2 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			width2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID3 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num6;
			num6 += num6;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, width2, (int)num6, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num6 * (float)num6;
			IOJOAOAJMLA.SetGlobalFloat(nameID3, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 = num7;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num8, num8, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num9 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num10, num10, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int sampleCount = HGPDOONFFJK.sampleCount;
			int num11 = 0;
			int num12 = Mathf.Clamp(sampleCount, 0, 38);
			IOJOAOAJMLA.SetGlobalFloat(ddjlehijkaf, (float)num11);
			num12.m_value = DIJGMPMCAGF;
			num11.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x000CCAAC File Offset: 0x000CACAC
		[Token(Token = "0x6002179")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool IKCIOMCIOFI()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x000CCAC0 File Offset: 0x000CACC0
		[Token(Token = "0x600217A")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool EMBAOMDENHP()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x000CCAD4 File Offset: 0x000CACD4
		[Token(Token = "0x600217B")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool OOMGBGJEAPK()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x000CCAE8 File Offset: 0x000CACE8
		[Token(Token = "0x600217C")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool DAMIJEPHCPH()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x000CCAFC File Offset: 0x000CACFC
		[Token(Token = "0x600217D")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool NKPKEEKPAAI()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x000CCB10 File Offset: 0x000CAD10
		[Token(Token = "0x600217E")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void LBHPPGBGAJP()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x000CCB34 File Offset: 0x000CAD34
		[Token(Token = "0x600217F")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool NLPMGBAGBCF()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x000CCB48 File Offset: 0x000CAD48
		[Token(Token = "0x6002180")]
		[Address(RVA = "0xE50840", Offset = "0xE4FC40", VA = "0x10E50840")]
		public void ABIMIMLEJJD(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int num2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, num2, num3, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num3;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 += this;
			num4 = num2;
			num4 += this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, num4, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num6;
			num6 += num6;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, (int)num6, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num7 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num9, num9, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num11, num11, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num12 = HGPDOONFFJK.sampleCount;
			num12 -= this;
			Mathf.Clamp(num12, 1, 111).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x000CCDB4 File Offset: 0x000CAFB4
		[Token(Token = "0x6002181")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void EGOBPAALIIM()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x000CCDD8 File Offset: 0x000CAFD8
		[Token(Token = "0x6002182")]
		[Address(RVA = "0xE578B0", Offset = "0xE56CB0", VA = "0x10E578B0")]
		public void FBAHAPKMDHI(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 -= this;
			num4 = num3;
			num4 -= this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, num4, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num6 = DBFCEBFAMAF.ABIPIDNFBOC();
			num6 += this;
			num6 = num5;
			num6 += this;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num6, num6, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num7 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 += this;
			num8 = num7;
			num8 += this;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num8, num8, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13 = HGPDOONFFJK.sampleCount;
			num13 -= this;
			Mathf.Clamp(num13, 1, 64).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x000CD06C File Offset: 0x000CB26C
		[Token(Token = "0x6002183")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool JFAILNFLOOE()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x000CD080 File Offset: 0x000CB280
		[Token(Token = "0x6002184")]
		[Address(RVA = "0xE5B5D0", Offset = "0xE5A9D0", VA = "0x10E5B5D0")]
		public void IKELGODGIOH(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = 0;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 = num3;
			num4 += this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, num4, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int num5 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num6 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int num7 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num8;
			num8 += num8;
			num7 = (int)((ulong)num7 + num8);
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num7, (int)num8, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num8 * (float)num8;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num11 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13 = HGPDOONFFJK.sampleCount;
			num13 += this;
			Mathf.Clamp(num13, 1, -70).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x000CD30C File Offset: 0x000CB50C
		[Token(Token = "0x6002185")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool FBGIBIJGJHB()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x000CD320 File Offset: 0x000CB520
		[Token(Token = "0x6002186")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void JCGMNDOMPIL()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x000CD344 File Offset: 0x000CB544
		[Token(Token = "0x6002187")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void ILCIGEJLPKD()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x000CD368 File Offset: 0x000CB568
		[Token(Token = "0x6002188")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool LJJGICBJOHN()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x000CD37C File Offset: 0x000CB57C
		[Token(Token = "0x6002189")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool EJHOIFPHNAM()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x000CD390 File Offset: 0x000CB590
		[Token(Token = "0x600218A")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void HNCEOMMKNAO()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x000CD3B4 File Offset: 0x000CB5B4
		[Token(Token = "0x600218B")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool NEHDDHLAOGD()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x000CD3C8 File Offset: 0x000CB5C8
		[Token(Token = "0x600218C")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool DAJKOHIEAFA()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x000CD3DC File Offset: 0x000CB5DC
		[Token(Token = "0x600218D")]
		[Address(RVA = "0xE5E180", Offset = "0xE5D580", VA = "0x10E5E180")]
		public void KOHJMNHOBHH(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num5;
			num5 += num5;
			num3 = (int)((ulong)num3 - num5);
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num3, (int)num5, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num6 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num7;
			num7 += num7;
			ulong num8;
			num8 += num8;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, (int)num8, (int)num7, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num9 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = 0;
			ulong num10;
			num10 += num10;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, (int)num10, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num10 * (float)num10;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num12, num12, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num13 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num13 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num14 = DBFCEBFAMAF.ABIPIDNFBOC();
			num14 = num13;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num14, num14, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			ulong num15;
			num15 += num15;
			Mathf.Clamp((int)num15, 1, 47).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x000CD67C File Offset: 0x000CB87C
		[Token(Token = "0x600218E")]
		[Address(RVA = "0xE54E00", Offset = "0xE54200", VA = "0x10E54E00")]
		public void CGKMIFNJCPB(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int num4 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num5;
			num5 += num5;
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int width2 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			width2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, width2, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = num6;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num7, num7, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num8 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			ulong nameID2;
			IOJOAOAJMLA.ReleaseTemporaryRT((int)nameID2);
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			int readWrite = 0;
			int num10 = 0;
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num9, num9, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)readWrite);
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num11 = Mathf.Clamp(HGPDOONFFJK.sampleCount, 0, 25);
			IOJOAOAJMLA.SetGlobalFloat(ddjlehijkaf, (float)num10);
			num11.m_value = DIJGMPMCAGF;
			num10.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x000CD8DC File Offset: 0x000CBADC
		[Token(Token = "0x600218F")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void JLKBGCBOMAN()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x000CD900 File Offset: 0x000CBB00
		[Token(Token = "0x6002190")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool OIOHJLFPJPA()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x000CD914 File Offset: 0x000CBB14
		[Token(Token = "0x6002191")]
		[Address(RVA = "0xE59B90", Offset = "0xE58F90", VA = "0x10E59B90")]
		public void GKPILEOMJCG(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num4 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num5;
			num5 += num5;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, (int)num5, height, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num6 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = (int)((ulong)num7 + num5);
			ulong num8;
			num8 += num8;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, (int)num8, num7, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num8 * (float)num8;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int sampleCount = HGPDOONFFJK.sampleCount;
			int num13 = 0;
			int num14 = Mathf.Clamp(sampleCount, 1, 84);
			IOJOAOAJMLA.SetGlobalFloat(ddjlehijkaf, (float)num13);
			num14.m_value = DIJGMPMCAGF;
			num13.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x000CDB98 File Offset: 0x000CBD98
		[Token(Token = "0x6002192")]
		[Address(RVA = "0xE58150", Offset = "0xE57550", VA = "0x10E58150")]
		public void FCNBAHCJAMJ(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			num++;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num5;
			num5 += num5;
			num3 = (int)((ulong)num3 + num5);
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num3, (int)num5, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num6 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = num6;
			num7 -= this;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num7, num7, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num8 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 += this;
			num9 = num8;
			num9 += this;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num9, num9, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num11, num11, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num12 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num12 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num13 = DBFCEBFAMAF.ABIPIDNFBOC();
			num13 = num12;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num13, num13, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num14 = HGPDOONFFJK.sampleCount;
			num14 += this;
			Mathf.Clamp(num14, 0, -104).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x000CDE28 File Offset: 0x000CC028
		[Token(Token = "0x6002193")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool IKLNLJJPLGE()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x000CDE3C File Offset: 0x000CC03C
		[Token(Token = "0x6002194")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool GMFMFKACJEL()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x000CDE50 File Offset: 0x000CC050
		[Token(Token = "0x6002195")]
		[Address(RVA = "0xE61EC0", Offset = "0xE612C0", VA = "0x10E61EC0")]
		public void NKKBGAFANII(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = 0;
			num += num;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID2 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID2, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num4;
			num4 += num4;
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int num5 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num6 = DBFCEBFAMAF.ABIPIDNFBOC();
			num6 += this;
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int num7 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num8;
			num8 += num8;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, (int)num8, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num8 * (float)num8;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num11 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13 = HGPDOONFFJK.sampleCount;
			num13 += this;
			Mathf.Clamp(num13, 1, 44).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x000CE0B8 File Offset: 0x000CC2B8
		[Token(Token = "0x6002196")]
		[Address(RVA = "0xE592E0", Offset = "0xE586E0", VA = "0x10E592E0")]
		public void GIJDOOACMCI(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			num += num;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int width2 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			width2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num5;
			num5 += num5;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, width2, (int)num5, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num6 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = (int)((ulong)num7 - num5);
			num7 = num6;
			num7 = (int)((ulong)num7 - num5);
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num7, num7, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num5 * (float)num5;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num9, num9, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num11, num11, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int sampleCount = HGPDOONFFJK.sampleCount;
			ulong num12;
			num12 += num12;
			Mathf.Clamp((int)num12, 0, 120).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = sampleCount;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x000CE334 File Offset: 0x000CC534
		[Token(Token = "0x6002197")]
		[Address(RVA = "0xE55F10", Offset = "0xE55310", VA = "0x10E55F10")]
		public void DOENMCOHKEB(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int width2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			width2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, width2, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int num4 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height2 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num5;
			num5 += num5;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, (int)num5, height2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num5 * (float)num5;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = num6;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num7, num7, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num8 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			ulong nameID2;
			IOJOAOAJMLA.ReleaseTemporaryRT((int)nameID2);
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num10 = 0;
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num9, num9, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)num10, (RenderTextureReadWrite)num10);
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num11 = HGPDOONFFJK.sampleCount;
			num11 = (int)((ulong)num11 + num5);
			Mathf.Clamp(num11, 1, -11).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x000CE5AC File Offset: 0x000CC7AC
		[Token(Token = "0x6002198")]
		[Address(RVA = "0xE65BB0", Offset = "0xE64FB0", VA = "0x10E65BB0")]
		public void PPJHDDPCCJD(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int width2 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			width2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, width2, height, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int num4 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID2 = 0;
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = num6;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num7, num7, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num8 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			ulong nameID3;
			IOJOAOAJMLA.ReleaseTemporaryRT((int)nameID3);
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			int readWrite = 0;
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num9, num9, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)readWrite);
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			Mathf.Clamp(HGPDOONFFJK.sampleCount, 0, -41).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x000CE7FC File Offset: 0x000CC9FC
		[Token(Token = "0x6002199")]
		[Address(RVA = "0xE60D40", Offset = "0xE60140", VA = "0x10E60D40")]
		public void MLJDJKNJKIK(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = 0;
			num++;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID2 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID2, width, num2, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num4;
			num4 += num4;
			ulong num5;
			num5 += num5;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, (int)num5, (int)num4, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int num6 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int num8 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID3 = 0;
			ulong num9;
			num9 += num9;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, (int)num9, height, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num9 * (float)num9;
			IOJOAOAJMLA.SetGlobalFloat(nameID3, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num11, num11, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num12 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num12 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num13 = DBFCEBFAMAF.ABIPIDNFBOC();
			num13 = num12;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num13, num13, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num14;
			num14.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x000CEA74 File Offset: 0x000CCC74
		[Token(Token = "0x600219A")]
		[Address(RVA = "0xE65310", Offset = "0xE64710", VA = "0x10E65310")]
		public void PFDLKFOHAHP(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			num += num;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 = num3;
			num4 -= this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, num4, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num6 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num7 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 = num7;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num8, num8, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13 = HGPDOONFFJK.sampleCount;
			num13 -= this;
			Mathf.Clamp(num13, 0, -16).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x000CECD8 File Offset: 0x000CCED8
		[Token(Token = "0x600219B")]
		[Address(RVA = "0xE5AD10", Offset = "0xE5A110", VA = "0x10E5AD10")]
		public void HNACFLLKJJN(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			num3 -= this;
			ulong num4;
			num4 += num4;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, (int)num4, num3, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num6 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num7 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num8;
			num8 += num8;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, (int)num8, height, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num8 * (float)num8;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13;
			num13.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x000CEF34 File Offset: 0x000CD134
		[Token(Token = "0x600219C")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool CGNICONCMLE()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x000CEF48 File Offset: 0x000CD148
		[Token(Token = "0x600219D")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void CPHIEIDBBHK()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x000CEF6C File Offset: 0x000CD16C
		[Token(Token = "0x600219E")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool CJBIPLIHKBF()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x000CEF80 File Offset: 0x000CD180
		[Token(Token = "0x600219F")]
		[Address(RVA = "0xE52250", Offset = "0xE51650", VA = "0x10E52250")]
		public void BDNCOEDCMPB(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = 0;
			num += num;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num3, height, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int num4 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int width2 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			width2 = DBFCEBFAMAF.HCHOLDPOLHH();
			nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num5;
			num5 += num5;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, width2, (int)num5, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num5 * (float)num5;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = num6;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num7, num7, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num8 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num9, num9, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num10 = HGPDOONFFJK.sampleCount;
			num10 -= this;
			Mathf.Clamp(num10, 1, -39).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x000CF200 File Offset: 0x000CD400
		[Token(Token = "0x60021A0")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void NMIKMCMEOCJ()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x000CF224 File Offset: 0x000CD424
		[Token(Token = "0x60021A1")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void FLHBACMBJEA()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x000CF248 File Offset: 0x000CD448
		[Token(Token = "0x60021A2")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool FKFKIKFJBJM()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x000CF25C File Offset: 0x000CD45C
		[Token(Token = "0x60021A3")]
		[Address(RVA = "0xE53C90", Offset = "0xE53090", VA = "0x10E53C90")]
		public void CBDPIEKEBDO(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num3;
			num3 += num3;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, (int)num3, height, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num4 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			num5 = num4;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num5, num5, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num6 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = (int)((ulong)num7 + num3);
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num9, num9, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num11, num11, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num12;
			num12.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x000CF4A4 File Offset: 0x000CD6A4
		[Token(Token = "0x60021A4")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void BCMGMFMKANC()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x000CF4C8 File Offset: 0x000CD6C8
		[Token(Token = "0x60021A5")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool KCGGDOONINN()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x000CF4DC File Offset: 0x000CD6DC
		[Token(Token = "0x60021A6")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void JMBKAHDKBKD()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x000CF500 File Offset: 0x000CD700
		[Token(Token = "0x60021A7")]
		[Address(RVA = "0xE5EA60", Offset = "0xE5DE60", VA = "0x10E5EA60")]
		public void KPMDLGOONMF(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num3;
			num3 += num3;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, (int)num3, height, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num4 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			num5 = (int)((ulong)num5 + num3);
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num6 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num9, num9, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num11, num11, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			Mathf.Clamp(HGPDOONFFJK.sampleCount, 1, 98).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x000CF73C File Offset: 0x000CD93C
		[Token(Token = "0x60021A8")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void LNADPPMIGMK()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x000CF760 File Offset: 0x000CD960
		[Token(Token = "0x60021A9")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void PEODHILCCFF()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x000CF784 File Offset: 0x000CD984
		[Token(Token = "0x60021AA")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void DPPKFCJOBEL()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x000CF7A8 File Offset: 0x000CD9A8
		[Token(Token = "0x60021AB")]
		[Address(RVA = "0xE56770", Offset = "0xE55B70", VA = "0x10E56770")]
		public void ENKLDJBKDBG(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num5;
			num5 += num5;
			num3 = (int)((ulong)num3 + num5);
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num3, (int)num5, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int num6 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = (int)((ulong)num7 + num5);
			num7 = num6;
			num7 = (int)((ulong)num7 + num5);
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num7, num7, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int num8 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = (int)((ulong)num9 + num5);
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num11, num11, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num12 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			ulong nameID;
			IOJOAOAJMLA.ReleaseTemporaryRT((int)nameID);
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num12 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num13 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num14 = 0;
			num13 = num12;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num13, num13, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)num14, (RenderTextureReadWrite)num14);
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int sampleCount = HGPDOONFFJK.sampleCount;
			int num15 = 0;
			int num16 = Mathf.Clamp(sampleCount, 0, -112);
			IOJOAOAJMLA.SetGlobalFloat(ddjlehijkaf, (float)num15);
			num16.m_value = DIJGMPMCAGF;
			num15.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x000CFA40 File Offset: 0x000CDC40
		[Token(Token = "0x60021AC")]
		[Address(RVA = "0xE519B0", Offset = "0xE50DB0", VA = "0x10E519B0")]
		public void BDBHDDFMBOE(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num2;
			num2 += (ulong)1L;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num3, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num3;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num6;
			num6 += num6;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, (int)num6, height, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num7 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 = num7;
			num8 = (int)((ulong)num8 + num6);
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num8, num8, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num6 * (float)num6;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13 = HGPDOONFFJK.sampleCount;
			num13 += this;
			Mathf.Clamp(num13, 1, -108).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x000CFCB8 File Offset: 0x000CDEB8
		[Token(Token = "0x60021AD")]
		[Address(RVA = "0xE510F0", Offset = "0xE504F0", VA = "0x10E510F0")]
		public void ABKGBCPONEF(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int depthSlice = num2.m_DepthSlice;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num3;
			num3 += num3;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, (int)num3, height, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier;
			int num4 = renderTargetIdentifier.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int num6 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice3 = renderTargetIdentifier4.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID2 = 0;
			ulong num7;
			num7 += num7;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, (int)num7, height2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice4 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice5 = renderTargetIdentifier6.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 vector = Vector2.one * (float)num7 * (float)num7;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num9, num9, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier7;
			int num10 = renderTargetIdentifier7.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice6 = renderTargetIdentifier8.m_DepthSlice;
			ulong nameID3;
			IOJOAOAJMLA.ReleaseTemporaryRT((int)nameID3);
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num12 = 0;
			int num13 = 0;
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num11, num11, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)num12, (RenderTextureReadWrite)num12);
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice7 = renderTargetIdentifier9.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice8 = renderTargetIdentifier10.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			ulong num14;
			num14 += num14;
			int num15 = Mathf.Clamp((int)num14, 0, -105);
			IOJOAOAJMLA.SetGlobalFloat(ddjlehijkaf, (float)num13);
			num15.m_value = DIJGMPMCAGF;
			num13.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x000CFF58 File Offset: 0x000CE158
		[Token(Token = "0x60021AE")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool CNBJMPGKANE()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x000CFF6C File Offset: 0x000CE16C
		[Token(Token = "0x60021AF")]
		[Address(RVA = "0xE58A10", Offset = "0xE57E10", VA = "0x10E58A10")]
		public void GCGCCJIKHIG(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 -= this;
			num4 = num3;
			num4 += this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, num4, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num6;
			num6 += num6;
			ulong num7;
			num7 += num7;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, (int)num7, (int)num6, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num8 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			nameID = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13 = HGPDOONFFJK.sampleCount;
			num13 += this;
			Mathf.Clamp(num13, 1, 112).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x000D01E0 File Offset: 0x000CE3E0
		[Token(Token = "0x60021B0")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool CCPEJOAOPFC()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x000D01F4 File Offset: 0x000CE3F4
		[Token(Token = "0x60021B1")]
		[Address(RVA = "0xE61600", Offset = "0xE60A00", VA = "0x10E61600")]
		public void NGHMIIDGJHE(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			num += num;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num3 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 += this;
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num5 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num6;
			num6 += num6;
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 = num7;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num8, num8, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num9 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num10, num10, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num11 = HGPDOONFFJK.sampleCount;
			num11 -= this;
			Mathf.Clamp(num11, 0, -17).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x000D042C File Offset: 0x000CE62C
		[Token(Token = "0x60021B2")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool CCBJEGJDADE()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x000D0440 File Offset: 0x000CE640
		[Token(Token = "0x60021B3")]
		[Address(RVA = "0xE4FFA0", Offset = "0xE4F3A0", VA = "0x10E4FFA0")]
		public void ABBENBIMEIB(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 = num3;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, num4, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int width2 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			width2 = DBFCEBFAMAF.HCHOLDPOLHH();
			int height = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, width2, height, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num5 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num6 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 = num7;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num8, num8, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num9 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num10, num10, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num11 = HGPDOONFFJK.sampleCount;
			num11 += this;
			Mathf.Clamp(num11, 1, -116).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x000D0694 File Offset: 0x000CE894
		[Token(Token = "0x60021B4")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void HNJFDJIEMLK()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x000D06B8 File Offset: 0x000CE8B8
		[Token(Token = "0x60021B5")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool FKHGFNELMOD()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x000D06CC File Offset: 0x000CE8CC
		[Token(Token = "0x60021B6")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void CMOMAFGLFEA()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x000D06F0 File Offset: 0x000CE8F0
		[Token(Token = "0x60021B7")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool KDPEFCGIIJF()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x000D0704 File Offset: 0x000CE904
		[Token(Token = "0x60021B8")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool DFCNPJKNBJN()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x000D0718 File Offset: 0x000CE918
		[Token(Token = "0x60021B9")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void AFDIMNGFBBA()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x000D073C File Offset: 0x000CE93C
		[Token(Token = "0x60021BA")]
		[Address(RVA = "0xE54540", Offset = "0xE53940", VA = "0x10E54540")]
		public void CCBAPEHINGM(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num4;
			num4 += num4;
			ulong num5;
			num5 += num5;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, (int)num5, (int)num4, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num6 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num8 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num11, num11, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num12 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num12 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num13 = DBFCEBFAMAF.ABIPIDNFBOC();
			num13 = num12;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num13, num13, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			Mathf.Clamp(HGPDOONFFJK.sampleCount, 0, -106).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x000D0970 File Offset: 0x000CEB70
		[Token(Token = "0x60021BB")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool NDNIEPAMLLI()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000D0984 File Offset: 0x000CEB84
		[Token(Token = "0x60021BC")]
		[Address(RVA = "0xE66410", Offset = "0xE65810", VA = "0x10E66410")]
		public EGOGMIHFJPJ()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000D09B8 File Offset: 0x000CEBB8
		[Token(Token = "0x60021BD")]
		[Address(RVA = "0xE56FE0", Offset = "0xE563E0", VA = "0x10E56FE0")]
		public void EOLKNGADMGO(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			nameID = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num3 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 += this;
			num4 = num3;
			num4 += this;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num4, num4, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num5 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			num7 = num6;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num7, num7, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num8 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num9, num9, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			ulong num10;
			num10 += num10;
			Mathf.Clamp((int)num10, 1, -45).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x000D0C04 File Offset: 0x000CEE04
		[Token(Token = "0x60021BE")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool GGEOAOOMICN()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x000D0C18 File Offset: 0x000CEE18
		[Token(Token = "0x60021BF")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool JDHGCFMDBMJ()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x000D0C2C File Offset: 0x000CEE2C
		[Token(Token = "0x60021C0")]
		[Address(RVA = "0xE5D010", Offset = "0xE5C410", VA = "0x10E5D010")]
		public void JJMBPIPKAOF(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num2;
			num2 += (ulong)1L;
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num4 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num4, width, num3, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num3;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			num5 = num4;
			num5 -= this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num5, num5, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num6 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num8;
			num8 += num8;
			num6 = (int)((ulong)num6 - num8);
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num6, (int)num8, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num9 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = (int)((ulong)num10 + num8);
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num12, num12, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num13 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num13 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num14 = DBFCEBFAMAF.ABIPIDNFBOC();
			num14 = num13;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num14, num14, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num15 = HGPDOONFFJK.sampleCount;
			num15 += this;
			Mathf.Clamp(num15, 1, -22).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x000D0EA0 File Offset: 0x000CF0A0
		[Token(Token = "0x60021C1")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void JHPDGGLADGL()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x000D0EC4 File Offset: 0x000CF0C4
		[Token(Token = "0x60021C2")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool BCKDFGMFKLA()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x000D0ED8 File Offset: 0x000CF0D8
		[Token(Token = "0x60021C3")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void JMDAGLIBHJF()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x000D0EFC File Offset: 0x000CF0FC
		[Token(Token = "0x60021C4")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool LBOJPDNGNKA()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x000D0F10 File Offset: 0x000CF110
		[Token(Token = "0x60021C5")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool KPNFHHCNLOJ()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x000D0F24 File Offset: 0x000CF124
		[Token(Token = "0x60021C6")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void DDCFINPLOJL()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000D0F48 File Offset: 0x000CF148
		[Token(Token = "0x60021C7")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void IINGGAGHNIN()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x000D0F6C File Offset: 0x000CF16C
		[Token(Token = "0x60021C8")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void ADBMOLGKCLH()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x000D0F90 File Offset: 0x000CF190
		[Token(Token = "0x60021C9")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool LEOGKNIFIJG()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x000D0FA4 File Offset: 0x000CF1A4
		[Token(Token = "0x60021CA")]
		[Address(RVA = "0xE5FBC0", Offset = "0xE5EFC0", VA = "0x10E5FBC0")]
		public void LLJFIDCJCHM(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int num3 = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(num3, width, num2, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			num3 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num4 = DBFCEBFAMAF.ABIPIDNFBOC();
			num4 -= this;
			num4 = num3;
			num4 += this;
			IOJOAOAJMLA.GetTemporaryRT(ohjdlfnbaga, num4, num4, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num6 = DBFCEBFAMAF.ABIPIDNFBOC();
			num6 = num5;
			num6 += this;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, num6, num6, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num7 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num7 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num8 = DBFCEBFAMAF.ABIPIDNFBOC();
			num8 -= this;
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13;
			num13.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x000D11FC File Offset: 0x000CF3FC
		[Token(Token = "0x60021CB")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void LNHNEICHHJG()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x000D1220 File Offset: 0x000CF420
		[Token(Token = "0x60021CC")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void JCMCGCOLFNF()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x000D1244 File Offset: 0x000CF444
		[Token(Token = "0x60021CD")]
		[Address(RVA = "0xE5A450", Offset = "0xE59850", VA = "0x10E5A450")]
		public void HBEOOLJGEKC(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num4 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num4 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num5 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num6 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			int cfcbklkogjk = JEANMHBBIGP.IHPHEIJJLKK.CFCBKLKOGJK;
			num6 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num7 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID2 = 0;
			num7 = num6;
			num7 -= this;
			IOJOAOAJMLA.GetTemporaryRT(cfcbklkogjk, num7, num7, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num9 = DBFCEBFAMAF.ABIPIDNFBOC();
			num9 = num8;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num9, num9, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num10 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num10 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num11 = DBFCEBFAMAF.ABIPIDNFBOC();
			num11 = num10;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num11, num11, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num12 = HGPDOONFFJK.sampleCount;
			num12 -= this;
			Mathf.Clamp(num12, 1, -62).m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x000D1498 File Offset: 0x000CF698
		[Token(Token = "0x60021CE")]
		[Address(RVA = "0xE533B0", Offset = "0xE527B0", VA = "0x10E533B0")]
		private void GFPNHCEKJKC()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)0L);
			}
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x000D14BC File Offset: 0x000CF6BC
		[Token(Token = "0x60021CF")]
		[Address(RVA = "0xE60470", Offset = "0xE5F870", VA = "0x10E60470")]
		public void MKNBLGJODLJ(BCNFDAKNMMG DBFCEBFAMAF, CommandBuffer IOJOAOAJMLA, ref MotionBlurModel.Settings HGPDOONFFJK, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			int num = DBFCEBFAMAF.ABIPIDNFBOC();
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			IOJOAOAJMLA.SetGlobalFloat(0, 0f);
			int lapjbfpalko = JEANMHBBIGP.IHPHEIJJLKK.LAPJBFPALKO;
			int width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int nameID = lapjbfpalko;
			IOJOAOAJMLA.GetTemporaryRT(nameID, width, num2, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			RenderTargetIdentifier renderTargetIdentifier = num2;
			int ohjdlfnbaga = JEANMHBBIGP.IHPHEIJJLKK.OHJDLFNBAGA;
			width = DBFCEBFAMAF.HCHOLDPOLHH();
			int num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num4;
			num4 += num4;
			int fglpoicblel = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier2;
			int num5 = renderTargetIdentifier2.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice = renderTargetIdentifier3.m_DepthSlice;
			int ijngebkmfho = JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO;
			num5 = DBFCEBFAMAF.HCHOLDPOLHH();
			num3 = DBFCEBFAMAF.ABIPIDNFBOC();
			ulong num6;
			num6 += num6;
			ulong num7;
			num7 += num7;
			IOJOAOAJMLA.GetTemporaryRT(ijngebkmfho, (int)num7, (int)num6, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel2 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier4;
			int num8 = renderTargetIdentifier4.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice2 = renderTargetIdentifier5.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ohjdlfnbaga);
			num8 = DBFCEBFAMAF.HCHOLDPOLHH();
			int nameID2 = DBFCEBFAMAF.ABIPIDNFBOC();
			int fglpoicblel3 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice3 = renderTargetIdentifier6.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice4 = renderTargetIdentifier7.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(ijngebkmfho);
			Vector2 one = Vector2.one;
			IOJOAOAJMLA.SetGlobalFloat(nameID2, 0f);
			int epodmnojopc = JEANMHBBIGP.IHPHEIJJLKK.EPODMNOJOPC;
			int num9 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num10 = DBFCEBFAMAF.ABIPIDNFBOC();
			num10 = num9;
			IOJOAOAJMLA.GetTemporaryRT(epodmnojopc, num10, num10, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel4 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier8;
			int num11 = renderTargetIdentifier8.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier9;
			int depthSlice5 = renderTargetIdentifier9.m_DepthSlice;
			int hkplblfomah = JEANMHBBIGP.IHPHEIJJLKK.HKPLBLFOMAH;
			num11 = DBFCEBFAMAF.HCHOLDPOLHH();
			int num12 = DBFCEBFAMAF.ABIPIDNFBOC();
			num12 = num11;
			IOJOAOAJMLA.GetTemporaryRT(hkplblfomah, num12, num12, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
			int fglpoicblel5 = JEANMHBBIGP.IHPHEIJJLKK.FGLPOICBLEL;
			RenderTargetIdentifier renderTargetIdentifier10;
			int depthSlice6 = renderTargetIdentifier10.m_DepthSlice.m_DepthSlice;
			RenderTargetIdentifier renderTargetIdentifier11;
			int depthSlice7 = renderTargetIdentifier11.m_DepthSlice;
			IOJOAOAJMLA.ReleaseTemporaryRT(epodmnojopc);
			int ddjlehijkaf = JEANMHBBIGP.IHPHEIJJLKK.DDJLEHIJKAF;
			int num13;
			num13.m_value = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = ddjlehijkaf;
			IOJOAOAJMLA.ReleaseTemporaryRT(lapjbfpalko);
		}

		// Token: 0x060021D0 RID: 8656 RVA: 0x000D16F8 File Offset: 0x000CF8F8
		[Token(Token = "0x60021D0")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool KOFGKNMKGGC()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x000D170C File Offset: 0x000CF90C
		[Token(Token = "0x60021D1")]
		[Address(RVA = "0xE519A0", Offset = "0xE50DA0", VA = "0x10E519A0")]
		public bool GKBKJIPAJFH()
		{
			return SystemInfo.supportsMotionVectors;
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x000D1720 File Offset: 0x000CF920
		[Token(Token = "0x60021D2")]
		[Address(RVA = "0xE51970", Offset = "0xE50D70", VA = "0x10E51970")]
		private void AILMIEDJDJN()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)0L)))
			{
				this.LCOKCALOOLG = (RenderTextureFormat)((ulong)1L);
			}
		}

		// Token: 0x040004BE RID: 1214
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004BE")]
		private RenderTextureFormat KDHEJOEKJNC = (RenderTextureFormat)((ulong)13L);

		// Token: 0x040004BF RID: 1215
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004BF")]
		private RenderTextureFormat LCOKCALOOLG = (RenderTextureFormat)((ulong)8L);
	}

	// Token: 0x020000B5 RID: 181
	[Token(Token = "0x20000B5")]
	public class AEKJPMEPMLB
	{
		// Token: 0x060021D3 RID: 8659 RVA: 0x000D1744 File Offset: 0x000CF944
		[Token(Token = "0x60021D3")]
		[Address(RVA = "0xE4BB80", Offset = "0xE4AF80", VA = "0x10E4BB80")]
		private static RenderTextureFormat FHAHFFBJELO()
		{
			RenderTextureFormat renderTextureFormat;
			do
			{
				RenderTextureFormat[] array = new RenderTextureFormat[0];
				RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.51A7A390CD6DE245186881400B18C9D822EFE240).FieldHandle);
				if (array.Length <= 0)
				{
					return RenderTextureFormat.ARGB4444;
				}
				renderTextureFormat = array[0];
			}
			while (!SystemInfo.SupportsRenderTextureFormat(renderTextureFormat));
			return renderTextureFormat;
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x000D1788 File Offset: 0x000CF988
		[Token(Token = "0x60021D4")]
		[Address(RVA = "0xE4C820", Offset = "0xE4BC20", VA = "0x10E4C820")]
		private static RenderTextureFormat KKBDICBIHJD()
		{
			RenderTextureFormat[] array = new RenderTextureFormat[2];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.51A7A390CD6DE245186881400B18C9D822EFE240).FieldHandle);
			int num = 0;
			int num2 = 0;
			int length = array.Length;
			if (num2 < length)
			{
				if (!SystemInfo.SupportsRenderTextureFormat(array))
				{
					num++;
				}
				return array;
			}
			throw new NullReferenceException();
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x000D17D4 File Offset: 0x000CF9D4
		[Token(Token = "0x60021D5")]
		[Address(RVA = "0xE4C280", Offset = "0xE4B680", VA = "0x10E4C280")]
		public void JKGOLACPAAB()
		{
			if (this.PAFPANFIKEO.Length > 1)
			{
			}
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x000D17FC File Offset: 0x000CF9FC
		[Token(Token = "0x60021D6")]
		[Address(RVA = "0xE4B000", Offset = "0xE4A400", VA = "0x10E4B000")]
		public void EHMBDLFNOFN(CommandBuffer IOJOAOAJMLA, float HOJNBFBKDCI, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			float time = Time.time;
			int num = Time.frameCount;
			int length = this.PAFPANFIKEO.Length;
			num += length;
			num += num;
			int num2 = Time.frameCount;
			int length2 = this.PAFPANFIKEO.Length;
			num2 += -105;
			num2 += length2;
			num2 += num2;
			int num3 = Time.frameCount;
			int length3 = this.PAFPANFIKEO.Length;
			num3 += -14;
			num3 += length3;
			num3 += num3;
			int num4 = Time.frameCount;
			int length4 = this.PAFPANFIKEO.Length;
			num4 += -64;
			num4 += length4;
			num4 += num4;
			int dggmbedomkn = JEANMHBBIGP.IHPHEIJJLKK.DGGMBEDOMKN;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			int nkoafoeoehp = JEANMHBBIGP.IHPHEIJJLKK.NKOAFOEOEHP;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int chojdblnljl = JEANMHBBIGP.IHPHEIJJLKK.CHOJDBLNLJL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			int bbcpamcaplk = JEANMHBBIGP.IHPHEIJJLKK.BBCPAMCAPLK;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			int lbfhklcccnb = JEANMHBBIGP.IHPHEIJJLKK.LBFHKLCCCNB;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int lcnecanfobe = JEANMHBBIGP.IHPHEIJJLKK.LCNECANFOBE;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
			int cpooiibblgd = JEANMHBBIGP.IHPHEIJJLKK.CPOOIIBBLGD;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice7 = renderTargetIdentifier7.m_DepthSlice;
			int lpinmocbbka = JEANMHBBIGP.IHPHEIJJLKK.LPINMOCBBKA;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice8 = renderTargetIdentifier8.m_DepthSlice;
			int jkkljpmbaoc = JEANMHBBIGP.IHPHEIJJLKK.JKKLJPMBAOC;
			IOJOAOAJMLA.SetGlobalFloat(jkkljpmbaoc, (float)length4);
			int hdgghpmmlbo = JEANMHBBIGP.IHPHEIJJLKK.HDGGHPMMLBO;
			IOJOAOAJMLA.SetGlobalFloat(hdgghpmmlbo, (float)length4);
			int cclfenodhef = JEANMHBBIGP.IHPHEIJJLKK.CCLFENODHEF;
			IOJOAOAJMLA.SetGlobalFloat(cclfenodhef, (float)length4);
			int nmghanjplpe = JEANMHBBIGP.IHPHEIJJLKK.NMGHANJPLPE;
			IOJOAOAJMLA.SetGlobalFloat(nmghanjplpe, (float)length4);
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = nmghanjplpe;
			uint num5;
			num5.m_value = DIJGMPMCAGF;
			num5.m_value = DIJGMPMCAGF;
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x000D199C File Offset: 0x000CFB9C
		[Token(Token = "0x60021D7")]
		[Address(RVA = "0xE4BB30", Offset = "0xE4AF30", VA = "0x10E4BB30")]
		private JEANMHBBIGP.AEKJPMEPMLB.BBJOBCNAMAN EOHIOAEEMGD(int LPFDJPOMAIE)
		{
			int num = Time.frameCount;
			num += LPFDJPOMAIE;
			num += num;
			throw new NullReferenceException();
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x000D19C4 File Offset: 0x000CFBC4
		[Token(Token = "0x60021D8")]
		[Address(RVA = "0xE4C300", Offset = "0xE4B700", VA = "0x10E4C300")]
		public void KIOEADCKPLN(CommandBuffer IOJOAOAJMLA, float HOJNBFBKDCI, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			float time = Time.time;
			int num = Time.frameCount;
			int length = this.PAFPANFIKEO.Length;
			num += length;
			num += num;
			int num2 = Time.frameCount;
			int length2 = this.PAFPANFIKEO.Length;
			num2 += -119;
			num2 += length2;
			num2 += num2;
			int num3 = Time.frameCount;
			int length3 = this.PAFPANFIKEO.Length;
			num3 += 39;
			num3 += length3;
			num3 += num3;
			int num4 = Time.frameCount;
			int length4 = this.PAFPANFIKEO.Length;
			num4 += 108;
			num4 += length4;
			num4 += num4;
			int dggmbedomkn = JEANMHBBIGP.IHPHEIJJLKK.DGGMBEDOMKN;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			int nkoafoeoehp = JEANMHBBIGP.IHPHEIJJLKK.NKOAFOEOEHP;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int chojdblnljl = JEANMHBBIGP.IHPHEIJJLKK.CHOJDBLNLJL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			int bbcpamcaplk = JEANMHBBIGP.IHPHEIJJLKK.BBCPAMCAPLK;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			int lbfhklcccnb = JEANMHBBIGP.IHPHEIJJLKK.LBFHKLCCCNB;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int lcnecanfobe = JEANMHBBIGP.IHPHEIJJLKK.LCNECANFOBE;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
			int cpooiibblgd = JEANMHBBIGP.IHPHEIJJLKK.CPOOIIBBLGD;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice7 = renderTargetIdentifier7.m_DepthSlice;
			int lpinmocbbka = JEANMHBBIGP.IHPHEIJJLKK.LPINMOCBBKA;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice8 = renderTargetIdentifier8.m_DepthSlice;
			int jkkljpmbaoc = JEANMHBBIGP.IHPHEIJJLKK.JKKLJPMBAOC;
			IOJOAOAJMLA.SetGlobalFloat(jkkljpmbaoc, (float)length4);
			int hdgghpmmlbo = JEANMHBBIGP.IHPHEIJJLKK.HDGGHPMMLBO;
			IOJOAOAJMLA.SetGlobalFloat(hdgghpmmlbo, (float)length4);
			int cclfenodhef = JEANMHBBIGP.IHPHEIJJLKK.CCLFENODHEF;
			IOJOAOAJMLA.SetGlobalFloat(cclfenodhef, (float)length4);
			int nmghanjplpe = JEANMHBBIGP.IHPHEIJJLKK.NMGHANJPLPE;
			IOJOAOAJMLA.SetGlobalFloat(nmghanjplpe, (float)length4);
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = nmghanjplpe;
			int num5 = 0;
			bool flag = (this.LEOFKPPOOBC ? 1 : 0) != num5;
			length4.m_value = DIJGMPMCAGF;
			flag.m_value = (DIJGMPMCAGF != null);
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x000D1B78 File Offset: 0x000CFD78
		[Token(Token = "0x60021D9")]
		[Address(RVA = "0xE4AF50", Offset = "0xE4A350", VA = "0x10E4AF50")]
		private static bool DGNMMHOLDFH()
		{
			return !SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-6L)) || SystemInfo.supportedRenderTargetCount > 1;
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x000D1B9C File Offset: 0x000CFD9C
		[Token(Token = "0x60021DA")]
		[Address(RVA = "0xE4CFC0", Offset = "0xE4C3C0", VA = "0x10E4CFC0")]
		private static RenderTextureFormat PLBNGBOECNI()
		{
			RenderTextureFormat[] array = new RenderTextureFormat[3];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.51A7A390CD6DE245186881400B18C9D822EFE240).FieldHandle);
			int num = 0;
			int num2 = 0;
			int length = array.Length;
			if (num2 < length)
			{
				if (!SystemInfo.SupportsRenderTextureFormat(array))
				{
					num++;
				}
				return array;
			}
			throw new NullReferenceException();
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x000D1BE4 File Offset: 0x000CFDE4
		[Token(Token = "0x60021DB")]
		[Address(RVA = "0xE4A940", Offset = "0xE49D40", VA = "0x10E4A940")]
		public void BNDDOHCNDNO(CommandBuffer IOJOAOAJMLA, float HOJNBFBKDCI, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			float time = Time.time;
			int num = Time.frameCount;
			int length = this.PAFPANFIKEO.Length;
			num += length;
			num += num;
			int num2 = Time.frameCount;
			int length2 = this.PAFPANFIKEO.Length;
			num2 += -2;
			num2 += length2;
			num2 += num2;
			int num3 = Time.frameCount;
			int length3 = this.PAFPANFIKEO.Length;
			num3 += -3;
			num3 += length3;
			num3 += num3;
			int num4 = Time.frameCount;
			int length4 = this.PAFPANFIKEO.Length;
			num4 += -4;
			num4 += length4;
			num4 += num4;
			int dggmbedomkn = JEANMHBBIGP.IHPHEIJJLKK.DGGMBEDOMKN;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			int nkoafoeoehp = JEANMHBBIGP.IHPHEIJJLKK.NKOAFOEOEHP;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int chojdblnljl = JEANMHBBIGP.IHPHEIJJLKK.CHOJDBLNLJL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			int bbcpamcaplk = JEANMHBBIGP.IHPHEIJJLKK.BBCPAMCAPLK;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			int lbfhklcccnb = JEANMHBBIGP.IHPHEIJJLKK.LBFHKLCCCNB;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int lcnecanfobe = JEANMHBBIGP.IHPHEIJJLKK.LCNECANFOBE;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
			int cpooiibblgd = JEANMHBBIGP.IHPHEIJJLKK.CPOOIIBBLGD;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice7 = renderTargetIdentifier7.m_DepthSlice;
			int lpinmocbbka = JEANMHBBIGP.IHPHEIJJLKK.LPINMOCBBKA;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice8 = renderTargetIdentifier8.m_DepthSlice;
			int jkkljpmbaoc = JEANMHBBIGP.IHPHEIJJLKK.JKKLJPMBAOC;
			IOJOAOAJMLA.SetGlobalFloat(jkkljpmbaoc, (float)length4);
			int hdgghpmmlbo = JEANMHBBIGP.IHPHEIJJLKK.HDGGHPMMLBO;
			IOJOAOAJMLA.SetGlobalFloat(hdgghpmmlbo, (float)length4);
			int cclfenodhef = JEANMHBBIGP.IHPHEIJJLKK.CCLFENODHEF;
			IOJOAOAJMLA.SetGlobalFloat(cclfenodhef, (float)length4);
			int nmghanjplpe = JEANMHBBIGP.IHPHEIJJLKK.NMGHANJPLPE;
			IOJOAOAJMLA.SetGlobalFloat(nmghanjplpe, (float)length4);
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = nmghanjplpe;
			int num5 = 0;
			bool flag = (this.LEOFKPPOOBC ? 1 : 0) == num5;
			length4.m_value = DIJGMPMCAGF;
			flag.m_value = (DIJGMPMCAGF != null);
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x000D1D94 File Offset: 0x000CFF94
		[Token(Token = "0x60021DC")]
		[Address(RVA = "0xE4BB30", Offset = "0xE4AF30", VA = "0x10E4BB30")]
		private JEANMHBBIGP.AEKJPMEPMLB.BBJOBCNAMAN GMNIKFCDDJC(int LPFDJPOMAIE)
		{
			int num = Time.frameCount;
			num += LPFDJPOMAIE;
			num += num;
			throw new NullReferenceException();
		}

		// Token: 0x060021DD RID: 8669 RVA: 0x000D1DBC File Offset: 0x000CFFBC
		[Token(Token = "0x60021DD")]
		[Address(RVA = "0xE4C190", Offset = "0xE4B590", VA = "0x10E4C190")]
		public void HFNPICFJLOA(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
		{
			int num = Time.frameCount;
			if (num != this.BOLOLNMEICD)
			{
				JEANMHBBIGP.AEKJPMEPMLB.BBJOBCNAMAN[] pafpanfikeo = this.PAFPANFIKEO;
				int length = pafpanfikeo.Length;
				if (!this.LEOFKPPOOBC)
				{
					length.m_value = DIJGMPMCAGF;
					num += pafpanfikeo;
					this.BOLOLNMEICD = num;
					return;
				}
				length.m_value = KBDHIDGLDKI;
				num += pafpanfikeo;
				this.BOLOLNMEICD = num;
			}
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x000D1E28 File Offset: 0x000D0028
		[Token(Token = "0x60021DE")]
		[Address(RVA = "0xE4CE60", Offset = "0xE4C260", VA = "0x10E4CE60")]
		public void NGJJAHBJBEO()
		{
			int num = 0;
			JEANMHBBIGP.AEKJPMEPMLB.BBJOBCNAMAN[] pafpanfikeo = this.PAFPANFIKEO;
			int num2 = 0;
			int length = pafpanfikeo.Length;
			if (num < length)
			{
				num2++;
			}
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x000D1E5C File Offset: 0x000D005C
		[Token(Token = "0x60021DF")]
		[Address(RVA = "0xE4BA40", Offset = "0xE4AE40", VA = "0x10E4BA40")]
		public void EMMECIOFHMP(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
		{
			int num = Time.frameCount;
			if (num != this.BOLOLNMEICD)
			{
				JEANMHBBIGP.AEKJPMEPMLB.BBJOBCNAMAN[] pafpanfikeo = this.PAFPANFIKEO;
				int length = pafpanfikeo.Length;
				if (!this.LEOFKPPOOBC)
				{
					length.m_value = DIJGMPMCAGF;
					num += pafpanfikeo;
					this.BOLOLNMEICD = num;
					return;
				}
				length.m_value = KBDHIDGLDKI;
				num += pafpanfikeo;
				this.BOLOLNMEICD = num;
			}
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x000D1EC8 File Offset: 0x000D00C8
		[Token(Token = "0x60021E0")]
		[Address(RVA = "0xE4CEC0", Offset = "0xE4C2C0", VA = "0x10E4CEC0")]
		public void NNMHAFMIECG()
		{
			if (this.PAFPANFIKEO.Length > 1)
			{
			}
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x000D1EF0 File Offset: 0x000D00F0
		[Token(Token = "0x60021E1")]
		[Address(RVA = "0xE4CDE0", Offset = "0xE4C1E0", VA = "0x10E4CDE0")]
		private static RenderTextureFormat MJAECCIBPOJ()
		{
			RenderTextureFormat renderTextureFormat;
			do
			{
				RenderTextureFormat[] array = new RenderTextureFormat[5];
				RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.51A7A390CD6DE245186881400B18C9D822EFE240).FieldHandle);
				if (array.Length <= 1)
				{
					return RenderTextureFormat.ARGBHalf;
				}
				renderTextureFormat = array[1];
			}
			while (!SystemInfo.SupportsRenderTextureFormat(renderTextureFormat));
			return renderTextureFormat;
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x000D1F38 File Offset: 0x000D0138
		[Token(Token = "0x60021E2")]
		[Address(RVA = "0xE4BBF0", Offset = "0xE4AFF0", VA = "0x10E4BBF0")]
		public void GAJMOFJNHHJ(CommandBuffer IOJOAOAJMLA, float HOJNBFBKDCI, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			float time = Time.time;
			int num = Time.frameCount;
			int length = this.PAFPANFIKEO.Length;
			num += length;
			num += num;
			int num2 = Time.frameCount;
			int length2 = this.PAFPANFIKEO.Length;
			num2 += 11;
			num2 += length2;
			num2 += num2;
			int num3 = Time.frameCount;
			int length3 = this.PAFPANFIKEO.Length;
			num3 += -104;
			num3 += length3;
			num3 += num3;
			int num4 = Time.frameCount;
			int length4 = this.PAFPANFIKEO.Length;
			num4 += -91;
			num4 += length4;
			num4 += num4;
			int dggmbedomkn = JEANMHBBIGP.IHPHEIJJLKK.DGGMBEDOMKN;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			int nkoafoeoehp = JEANMHBBIGP.IHPHEIJJLKK.NKOAFOEOEHP;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int chojdblnljl = JEANMHBBIGP.IHPHEIJJLKK.CHOJDBLNLJL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			int bbcpamcaplk = JEANMHBBIGP.IHPHEIJJLKK.BBCPAMCAPLK;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			int lbfhklcccnb = JEANMHBBIGP.IHPHEIJJLKK.LBFHKLCCCNB;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int lcnecanfobe = JEANMHBBIGP.IHPHEIJJLKK.LCNECANFOBE;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
			int cpooiibblgd = JEANMHBBIGP.IHPHEIJJLKK.CPOOIIBBLGD;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice7 = renderTargetIdentifier7.m_DepthSlice;
			int lpinmocbbka = JEANMHBBIGP.IHPHEIJJLKK.LPINMOCBBKA;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice8 = renderTargetIdentifier8.m_DepthSlice;
			int jkkljpmbaoc = JEANMHBBIGP.IHPHEIJJLKK.JKKLJPMBAOC;
			IOJOAOAJMLA.SetGlobalFloat(jkkljpmbaoc, (float)length4);
			int hdgghpmmlbo = JEANMHBBIGP.IHPHEIJJLKK.HDGGHPMMLBO;
			IOJOAOAJMLA.SetGlobalFloat(hdgghpmmlbo, (float)length4);
			int cclfenodhef = JEANMHBBIGP.IHPHEIJJLKK.CCLFENODHEF;
			IOJOAOAJMLA.SetGlobalFloat(cclfenodhef, (float)length4);
			int nmghanjplpe = JEANMHBBIGP.IHPHEIJJLKK.NMGHANJPLPE;
			IOJOAOAJMLA.SetGlobalFloat(nmghanjplpe, (float)length4);
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = nmghanjplpe;
			int num5 = 0;
			bool flag = (this.LEOFKPPOOBC ? 1 : 0) == num5;
			length4.m_value = DIJGMPMCAGF;
			flag.m_value = (DIJGMPMCAGF != null);
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x000D20E8 File Offset: 0x000D02E8
		[Token(Token = "0x60021E3")]
		[Address(RVA = "0xE4AF80", Offset = "0xE4A380", VA = "0x10E4AF80")]
		private static RenderTextureFormat DNBLNOHFOFN()
		{
			RenderTextureFormat renderTextureFormat;
			do
			{
				RenderTextureFormat[] array = new RenderTextureFormat[4];
				RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.51A7A390CD6DE245186881400B18C9D822EFE240).FieldHandle);
				if (array.Length <= 1)
				{
					return RenderTextureFormat.Shadowmap;
				}
				renderTextureFormat = array[1];
			}
			while (!SystemInfo.SupportsRenderTextureFormat(renderTextureFormat));
			return renderTextureFormat;
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x000D2130 File Offset: 0x000D0330
		[Token(Token = "0x60021E4")]
		[Address(RVA = "0xE4CF10", Offset = "0xE4C310", VA = "0x10E4CF10")]
		private static bool OGFGFOBEPAB()
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)16L));
			if (!flag)
			{
				return flag;
			}
			return SystemInfo.supportedRenderTargetCount > 1;
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x000D2158 File Offset: 0x000D0358
		[Token(Token = "0x60021E5")]
		[Address(RVA = "0xE4C110", Offset = "0xE4B510", VA = "0x10E4C110")]
		private static RenderTextureFormat GPPIGBFKNKP()
		{
			RenderTextureFormat renderTextureFormat;
			do
			{
				RenderTextureFormat[] array = new RenderTextureFormat[2];
				RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.51A7A390CD6DE245186881400B18C9D822EFE240).FieldHandle);
				if (array.Length <= 1)
				{
					return RenderTextureFormat.Depth;
				}
				renderTextureFormat = array[1];
			}
			while (!SystemInfo.SupportsRenderTextureFormat(renderTextureFormat));
			return renderTextureFormat;
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x000D21A0 File Offset: 0x000D03A0
		[Token(Token = "0x60021E6")]
		[Address(RVA = "0xE4AEA0", Offset = "0xE4A2A0", VA = "0x10E4AEA0")]
		private static RenderTextureFormat DBPLDBICDOF()
		{
			RenderTextureFormat[] array = new RenderTextureFormat[8];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.51A7A390CD6DE245186881400B18C9D822EFE240).FieldHandle);
			int length = array.Length;
			uint num;
			if (num < (uint)length)
			{
				if (!SystemInfo.SupportsRenderTextureFormat(array))
				{
					num += (uint)1;
				}
				return array;
			}
			throw new NullReferenceException();
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x000D21E8 File Offset: 0x000D03E8
		[Token(Token = "0x60021E7")]
		[Address(RVA = "0xE4C2D0", Offset = "0xE4B6D0", VA = "0x10E4C2D0")]
		private static bool KFLJDIJMBJD()
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-112L));
			if (!flag)
			{
				return flag;
			}
			return SystemInfo.supportedRenderTargetCount > 1;
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x000D2210 File Offset: 0x000D0410
		[Token(Token = "0x60021E8")]
		[Address(RVA = "0xE4CF40", Offset = "0xE4C340", VA = "0x10E4CF40")]
		private static RenderTextureFormat OHGNOADFPDB()
		{
			RenderTextureFormat renderTextureFormat;
			do
			{
				RenderTextureFormat[] array = new RenderTextureFormat[5];
				RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.51A7A390CD6DE245186881400B18C9D822EFE240).FieldHandle);
				if (array.Length <= 1)
				{
					return RenderTextureFormat.ARGB4444;
				}
				renderTextureFormat = array[1];
			}
			while (!SystemInfo.SupportsRenderTextureFormat(renderTextureFormat));
			return renderTextureFormat;
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x000D2258 File Offset: 0x000D0458
		[Token(Token = "0x60021E9")]
		[Address(RVA = "0xE4B520", Offset = "0xE4A920", VA = "0x10E4B520")]
		public void ELFGPIFJNMA(CommandBuffer IOJOAOAJMLA, float HOJNBFBKDCI, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			float time = Time.time;
			int num = Time.frameCount;
			int length = this.PAFPANFIKEO.Length;
			num += length;
			num += num;
			int num2 = Time.frameCount;
			int length2 = this.PAFPANFIKEO.Length;
			num2 += 44;
			num2 += length2;
			num2 += num2;
			int num3 = Time.frameCount;
			int length3 = this.PAFPANFIKEO.Length;
			num3 += -54;
			num3 += length3;
			num3 += num3;
			int num4 = Time.frameCount;
			int length4 = this.PAFPANFIKEO.Length;
			num4 += 25;
			num4 += length4;
			num4 += num4;
			int dggmbedomkn = JEANMHBBIGP.IHPHEIJJLKK.DGGMBEDOMKN;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			int nkoafoeoehp = JEANMHBBIGP.IHPHEIJJLKK.NKOAFOEOEHP;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int chojdblnljl = JEANMHBBIGP.IHPHEIJJLKK.CHOJDBLNLJL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			int bbcpamcaplk = JEANMHBBIGP.IHPHEIJJLKK.BBCPAMCAPLK;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			int lbfhklcccnb = JEANMHBBIGP.IHPHEIJJLKK.LBFHKLCCCNB;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int lcnecanfobe = JEANMHBBIGP.IHPHEIJJLKK.LCNECANFOBE;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
			int cpooiibblgd = JEANMHBBIGP.IHPHEIJJLKK.CPOOIIBBLGD;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice7 = renderTargetIdentifier7.m_DepthSlice;
			int lpinmocbbka = JEANMHBBIGP.IHPHEIJJLKK.LPINMOCBBKA;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice8 = renderTargetIdentifier8.m_DepthSlice;
			int jkkljpmbaoc = JEANMHBBIGP.IHPHEIJJLKK.JKKLJPMBAOC;
			IOJOAOAJMLA.SetGlobalFloat(jkkljpmbaoc, (float)length4);
			int hdgghpmmlbo = JEANMHBBIGP.IHPHEIJJLKK.HDGGHPMMLBO;
			IOJOAOAJMLA.SetGlobalFloat(hdgghpmmlbo, (float)length4);
			int cclfenodhef = JEANMHBBIGP.IHPHEIJJLKK.CCLFENODHEF;
			IOJOAOAJMLA.SetGlobalFloat(cclfenodhef, (float)length4);
			int nmghanjplpe = JEANMHBBIGP.IHPHEIJJLKK.NMGHANJPLPE;
			IOJOAOAJMLA.SetGlobalFloat(nmghanjplpe, (float)length4);
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = nmghanjplpe;
			int num5 = 0;
			bool flag = (this.LEOFKPPOOBC ? 1 : 0) != num5;
			length4.m_value = DIJGMPMCAGF;
			flag.m_value = (DIJGMPMCAGF != null);
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x000D240C File Offset: 0x000D060C
		[Token(Token = "0x60021EA")]
		[Address(RVA = "0xE4D060", Offset = "0xE4C460", VA = "0x10E4D060")]
		public AEKJPMEPMLB()
		{
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)16L)))
			{
			}
			bool leofkppoobc = SystemInfo.supportedRenderTargetCount > 1;
			this.LEOFKPPOOBC = leofkppoobc;
			RenderTextureFormat[] array = new RenderTextureFormat[3];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.51A7A390CD6DE245186881400B18C9D822EFE240).FieldHandle);
			int num = 0;
			int num2 = 0;
			int length = array.Length;
			if (num2 < length && !SystemInfo.SupportsRenderTextureFormat(array))
			{
				num++;
			}
			JEANMHBBIGP.AEKJPMEPMLB.BBJOBCNAMAN[] array2 = new JEANMHBBIGP.AEKJPMEPMLB.BBJOBCNAMAN[4];
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x000D247C File Offset: 0x000D067C
		[Token(Token = "0x60021EB")]
		[Address(RVA = "0xE4AE60", Offset = "0xE4A260", VA = "0x10E4AE60")]
		public void CLKCFPGPFLJ()
		{
			if (this.PAFPANFIKEO.Length > 0)
			{
			}
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x000D24A0 File Offset: 0x000D06A0
		[Token(Token = "0x60021EC")]
		[Address(RVA = "0xE4C8C0", Offset = "0xE4BCC0", VA = "0x10E4C8C0")]
		public void LOKLAONEMJE(CommandBuffer IOJOAOAJMLA, float HOJNBFBKDCI, RenderTargetIdentifier DIJGMPMCAGF, RenderTargetIdentifier IAEBEHKHHPL, Material GGAPELFPMPD)
		{
			float time = Time.time;
			int num = Time.frameCount;
			int length = this.PAFPANFIKEO.Length;
			num += length;
			num += num;
			int num2 = Time.frameCount;
			int length2 = this.PAFPANFIKEO.Length;
			num2 += 5;
			num2 += length2;
			num2 += num2;
			int num3 = Time.frameCount;
			int length3 = this.PAFPANFIKEO.Length;
			num3 += 2;
			num3 += length3;
			num3 += num3;
			int num4 = Time.frameCount;
			int length4 = this.PAFPANFIKEO.Length;
			num4 += 120;
			num4 += length4;
			num4 += num4;
			int dggmbedomkn = JEANMHBBIGP.IHPHEIJJLKK.DGGMBEDOMKN;
			RenderTargetIdentifier renderTargetIdentifier;
			int depthSlice = renderTargetIdentifier.m_DepthSlice;
			int nkoafoeoehp = JEANMHBBIGP.IHPHEIJJLKK.NKOAFOEOEHP;
			RenderTargetIdentifier renderTargetIdentifier2;
			int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
			int chojdblnljl = JEANMHBBIGP.IHPHEIJJLKK.CHOJDBLNLJL;
			RenderTargetIdentifier renderTargetIdentifier3;
			int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
			int bbcpamcaplk = JEANMHBBIGP.IHPHEIJJLKK.BBCPAMCAPLK;
			RenderTargetIdentifier renderTargetIdentifier4;
			int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
			int lbfhklcccnb = JEANMHBBIGP.IHPHEIJJLKK.LBFHKLCCCNB;
			RenderTargetIdentifier renderTargetIdentifier5;
			int depthSlice5 = renderTargetIdentifier5.m_DepthSlice;
			int lcnecanfobe = JEANMHBBIGP.IHPHEIJJLKK.LCNECANFOBE;
			RenderTargetIdentifier renderTargetIdentifier6;
			int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
			int cpooiibblgd = JEANMHBBIGP.IHPHEIJJLKK.CPOOIIBBLGD;
			RenderTargetIdentifier renderTargetIdentifier7;
			int depthSlice7 = renderTargetIdentifier7.m_DepthSlice;
			int lpinmocbbka = JEANMHBBIGP.IHPHEIJJLKK.LPINMOCBBKA;
			RenderTargetIdentifier renderTargetIdentifier8;
			int depthSlice8 = renderTargetIdentifier8.m_DepthSlice;
			int jkkljpmbaoc = JEANMHBBIGP.IHPHEIJJLKK.JKKLJPMBAOC;
			IOJOAOAJMLA.SetGlobalFloat(jkkljpmbaoc, (float)length4);
			int hdgghpmmlbo = JEANMHBBIGP.IHPHEIJJLKK.HDGGHPMMLBO;
			IOJOAOAJMLA.SetGlobalFloat(hdgghpmmlbo, (float)length4);
			int cclfenodhef = JEANMHBBIGP.IHPHEIJJLKK.CCLFENODHEF;
			IOJOAOAJMLA.SetGlobalFloat(cclfenodhef, (float)length4);
			int nmghanjplpe = JEANMHBBIGP.IHPHEIJJLKK.NMGHANJPLPE;
			IOJOAOAJMLA.SetGlobalFloat(nmghanjplpe, (float)length4);
			JEANMHBBIGP.IHPHEIJJLKK.EJOJBCCBCGO = DIJGMPMCAGF;
			JEANMHBBIGP.IHPHEIJJLKK.IJNGEBKMFHO = nmghanjplpe;
			int num5 = 0;
			bool flag = (this.LEOFKPPOOBC ? 1 : 0) == num5;
			length4.m_value = DIJGMPMCAGF;
			flag.m_value = (DIJGMPMCAGF != null);
		}

		// Token: 0x040004C0 RID: 1216
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004C0")]
		private bool LEOFKPPOOBC;

		// Token: 0x040004C1 RID: 1217
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004C1")]
		private RenderTextureFormat NMANBBDFFFO;

		// Token: 0x040004C2 RID: 1218
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004C2")]
		private JEANMHBBIGP.AEKJPMEPMLB.BBJOBCNAMAN[] PAFPANFIKEO;

		// Token: 0x040004C3 RID: 1219
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004C3")]
		private int BOLOLNMEICD;

		// Token: 0x020000B6 RID: 182
		[Token(Token = "0x20000B6")]
		private struct BBJOBCNAMAN
		{
			// Token: 0x060021ED RID: 8685 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021ED")]
			[Address(RVA = "0xE4EAE0", Offset = "0xE4DEE0", VA = "0x10E4EAE0")]
			public void IAPPMGEADFD(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN)
			{
			}

			// Token: 0x060021EE RID: 8686 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021EE")]
			[Address(RVA = "0xE4E600", Offset = "0xE4DA00", VA = "0x10E4E600")]
			public void FJHLCFEADLN()
			{
			}

			// Token: 0x060021EF RID: 8687 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021EF")]
			[Address(RVA = "0xE4E6C0", Offset = "0xE4DAC0", VA = "0x10E4E6C0")]
			public void GFGEGMKLHII()
			{
			}

			// Token: 0x060021F0 RID: 8688 RVA: 0x000D2650 File Offset: 0x000D0850
			[Token(Token = "0x60021F0")]
			[Address(RVA = "0xE4DAA0", Offset = "0xE4CEA0", VA = "0x10E4DAA0")]
			public float BNGNJMMHFPH(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x060021F1 RID: 8689 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021F1")]
			[Address(RVA = "0xE4DB90", Offset = "0xE4CF90", VA = "0x10E4DB90")]
			public void CLAFJAJIBHB(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
			{
			}

			// Token: 0x060021F2 RID: 8690 RVA: 0x000D2668 File Offset: 0x000D0868
			[Token(Token = "0x60021F2")]
			[Address(RVA = "0xE4E210", Offset = "0xE4D610", VA = "0x10E4E210")]
			public float FDJMPPIMIGM(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x060021F3 RID: 8691 RVA: 0x000D2680 File Offset: 0x000D0880
			[Token(Token = "0x60021F3")]
			[Address(RVA = "0xE4D6E0", Offset = "0xE4CAE0", VA = "0x10E4D6E0")]
			public float AJNMIOOPPON(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x060021F4 RID: 8692 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021F4")]
			[Address(RVA = "0xE4D7D0", Offset = "0xE4CBD0", VA = "0x10E4D7D0")]
			public void BHLJABPLECH(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN)
			{
			}

			// Token: 0x060021F5 RID: 8693 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021F5")]
			[Address(RVA = "0xE4F9E0", Offset = "0xE4EDE0", VA = "0x10E4F9E0")]
			public void NJIFGNPBACB(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
			{
			}

			// Token: 0x060021F6 RID: 8694 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021F6")]
			[Address(RVA = "0xE4D250", Offset = "0xE4C650", VA = "0x10E4D250")]
			public void ABHOAPFLPFD()
			{
			}

			// Token: 0x060021F7 RID: 8695 RVA: 0x000D2698 File Offset: 0x000D0898
			[Token(Token = "0x60021F7")]
			[Address(RVA = "0xE4F270", Offset = "0xE4E670", VA = "0x10E4F270")]
			public float MBBFONJCMPE(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x060021F8 RID: 8696 RVA: 0x000D26B0 File Offset: 0x000D08B0
			[Token(Token = "0x60021F8")]
			[Address(RVA = "0xE4E300", Offset = "0xE4D700", VA = "0x10E4E300")]
			public float FDMEEDLHJIF(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x060021F9 RID: 8697 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021F9")]
			[Address(RVA = "0xE4E960", Offset = "0xE4DD60", VA = "0x10E4E960")]
			public void HDLDKCALLOO()
			{
			}

			// Token: 0x060021FA RID: 8698 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021FA")]
			[Address(RVA = "0xE4EC00", Offset = "0xE4E000", VA = "0x10E4EC00")]
			public void KINMCLLIGEE(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
			{
			}

			// Token: 0x060021FB RID: 8699 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021FB")]
			[Address(RVA = "0xE4DFC0", Offset = "0xE4D3C0", VA = "0x10E4DFC0")]
			public void FBJMEOAPPOF(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
			{
			}

			// Token: 0x060021FC RID: 8700 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021FC")]
			[Address(RVA = "0xE4F360", Offset = "0xE4E760", VA = "0x10E4F360")]
			public void MBGMJAPPILC()
			{
			}

			// Token: 0x060021FD RID: 8701 RVA: 0x000D26C8 File Offset: 0x000D08C8
			[Token(Token = "0x60021FD")]
			[Address(RVA = "0xE4E510", Offset = "0xE4D910", VA = "0x10E4E510")]
			public float FHMCPEEJFKJ(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x060021FE RID: 8702 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021FE")]
			[Address(RVA = "0xE4DEA0", Offset = "0xE4D2A0", VA = "0x10E4DEA0")]
			public void ECCJBEBKMJN(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN)
			{
			}

			// Token: 0x060021FF RID: 8703 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x60021FF")]
			[Address(RVA = "0xE4D560", Offset = "0xE4C960", VA = "0x10E4D560")]
			public void AIMOJGCECDP()
			{
			}

			// Token: 0x06002200 RID: 8704 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x6002200")]
			[Address(RVA = "0xE4D9E0", Offset = "0xE4CDE0", VA = "0x10E4D9E0")]
			public void BKMIJFEBGNE()
			{
			}

			// Token: 0x06002201 RID: 8705 RVA: 0x000D26E0 File Offset: 0x000D08E0
			[Token(Token = "0x6002201")]
			[Address(RVA = "0xE4D160", Offset = "0xE4C560", VA = "0x10E4D160")]
			public float ABEOHOEEKCB(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x06002202 RID: 8706 RVA: 0x000D26F8 File Offset: 0x000D08F8
			[Token(Token = "0x6002202")]
			[Address(RVA = "0xE4F060", Offset = "0xE4E460", VA = "0x10E4F060")]
			public float LHNMPIKHLCC(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x06002203 RID: 8707 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x6002203")]
			[Address(RVA = "0xE4FC30", Offset = "0xE4F030", VA = "0x10E4FC30")]
			public void OBLDAGJEGHD(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
			{
			}

			// Token: 0x06002204 RID: 8708 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x6002204")]
			[Address(RVA = "0xE4FE80", Offset = "0xE4F280", VA = "0x10E4FE80")]
			public void ODJEKBFICLK(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN)
			{
			}

			// Token: 0x06002205 RID: 8709 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x6002205")]
			[Address(RVA = "0xE4F790", Offset = "0xE4EB90", VA = "0x10E4F790")]
			public void NBPEFLCHAIL(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
			{
			}

			// Token: 0x06002206 RID: 8710 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x6002206")]
			[Address(RVA = "0xE4F670", Offset = "0xE4EA70", VA = "0x10E4F670")]
			public void MFMPDAJHFBJ(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN)
			{
			}

			// Token: 0x06002207 RID: 8711 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x6002207")]
			[Address(RVA = "0xE4E780", Offset = "0xE4DB80", VA = "0x10E4E780")]
			public void HACKJLGLDMJ()
			{
			}

			// Token: 0x06002208 RID: 8712 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x6002208")]
			[Address(RVA = "0xE4D620", Offset = "0xE4CA20", VA = "0x10E4D620")]
			public void AIODGFOGJDO()
			{
			}

			// Token: 0x06002209 RID: 8713 RVA: 0x000D2710 File Offset: 0x000D0910
			[Token(Token = "0x6002209")]
			[Address(RVA = "0xE4EE50", Offset = "0xE4E250", VA = "0x10E4EE50")]
			public float KJDCNKPHCNN(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x0600220A RID: 8714 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x600220A")]
			[Address(RVA = "0xE4F420", Offset = "0xE4E820", VA = "0x10E4F420")]
			public void MDHLLMPEKNI(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
			{
			}

			// Token: 0x0600220B RID: 8715 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x600220B")]
			[Address(RVA = "0xE4DDE0", Offset = "0xE4D1E0", VA = "0x10E4DDE0")]
			public void DBEKMPDFIBN()
			{
			}

			// Token: 0x0600220C RID: 8716 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x600220C")]
			[Address(RVA = "0xE4E3F0", Offset = "0xE4D7F0", VA = "0x10E4E3F0")]
			public void FEGFLFAPMLA(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN)
			{
			}

			// Token: 0x0600220D RID: 8717 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x600220D")]
			[Address(RVA = "0xE4D310", Offset = "0xE4C710", VA = "0x10E4D310")]
			public void AIGIJMAJAPA(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, Material GGAPELFPMPD)
			{
			}

			// Token: 0x0600220E RID: 8718 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x600220E")]
			[Address(RVA = "0xE4E840", Offset = "0xE4DC40", VA = "0x10E4E840")]
			public void HBMILBCGCHP(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN)
			{
			}

			// Token: 0x0600220F RID: 8719 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x600220F")]
			[Address(RVA = "0xE4EF40", Offset = "0xE4E340", VA = "0x10E4EF40")]
			public void LHIBBGDJBLL(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN)
			{
			}

			// Token: 0x06002210 RID: 8720 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x6002210")]
			[Address(RVA = "0xE4EA20", Offset = "0xE4DE20", VA = "0x10E4EA20")]
			public void HJKCDCFFJNP()
			{
			}

			// Token: 0x06002211 RID: 8721 RVA: 0x000D2728 File Offset: 0x000D0928
			[Token(Token = "0x6002211")]
			[Address(RVA = "0xE4D8F0", Offset = "0xE4CCF0", VA = "0x10E4D8F0")]
			public float BJOELAIBAOM(float HOJNBFBKDCI, float FIMAHIIAKLC)
			{
				return 0f;
			}

			// Token: 0x06002212 RID: 8722 RVA: 0x000D264C File Offset: 0x000D084C
			[Token(Token = "0x6002212")]
			[Address(RVA = "0xE4F150", Offset = "0xE4E550", VA = "0x10E4F150")]
			public void LNMEMFMJLPG(CommandBuffer IOJOAOAJMLA, RenderTargetIdentifier DIJGMPMCAGF, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN)
			{
			}

			// Token: 0x040004C4 RID: 1220
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40004C4")]
			public RenderTexture ICLPGJGONHH;

			// Token: 0x040004C5 RID: 1221
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40004C5")]
			public RenderTexture LDOCJNFJODI;

			// Token: 0x040004C6 RID: 1222
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40004C6")]
			private float FBFGHBPIPML;

			// Token: 0x040004C7 RID: 1223
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40004C7")]
			private RenderTargetIdentifier[] MDOKMJEBMNL;
		}
	}
}
