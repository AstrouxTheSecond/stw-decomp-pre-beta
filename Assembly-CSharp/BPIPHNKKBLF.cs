using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityEngine.Rendering;

// Token: 0x0200009D RID: 157
[Token(Token = "0x200009D")]
public sealed class BPIPHNKKBLF : BDEMFHAJHNH<BuiltinDebugViewsModel>
{
	// Token: 0x06001DC4 RID: 7620 RVA: 0x000B6408 File Offset: 0x000B4608
	[Token(Token = "0x6001DC4")]
	[Address(RVA = "0xA00260", Offset = "0x9FF660", VA = "0x10A00260")]
	private void NGJOHKIFCOO()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DC5 RID: 7621 RVA: 0x000B6454 File Offset: 0x000B4654
	[Token(Token = "0x6001DC5")]
	[Address(RVA = "0x9FCD10", Offset = "0x9FC110", VA = "0x109FCD10")]
	private void GIGDNFMEOLD()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DC6 RID: 7622 RVA: 0x000B64A0 File Offset: 0x000B46A0
	[Token(Token = "0x6001DC6")]
	[Address(RVA = "0xA000F0", Offset = "0x9FF4F0", VA = "0x10A000F0", Slot = "10")]
	public override CameraEvent LPEIJJPAAPP()
	{
		return CameraEvent.BeforeImageEffects;
	}

	// Token: 0x06001DC7 RID: 7623 RVA: 0x000B64B8 File Offset: 0x000B46B8
	[Token(Token = "0x6001DC7")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "13")]
	public void ABENJHLDICP()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001DC8 RID: 7624 RVA: 0x000B64E4 File Offset: 0x000B46E4
	[Token(Token = "0x6001DC8")]
	[Address(RVA = "0x9FAA40", Offset = "0x9F9E40", VA = "0x109FAA40")]
	private void DCOGGNNCGJJ(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("PlayerName");
		int aifgimghhji = BPIPHNKKBLF.BFGLEBFDJIN.AIFGIMGHHJI;
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L));
		int fglpoicblel = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		int fedmeldojpm = BPIPHNKKBLF.BFGLEBFDJIN.FEDMELDOJPM;
		int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(fedmeldojpm, pixelWidth2, pixelHeight2, 0, (FilterMode)((ulong)1L));
		int fglpoicblel2 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier3;
		int num = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
		num = Screen.width;
		int height = Screen.height;
		int num2 = height * num;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		if (agcgoachiaj.<JBLNPOCIAHE>k__BackingField == num2)
		{
			int num3 = height;
			if (agcgoachiaj.<PCPDINILMNJ>k__BackingField == num3)
			{
				goto IL_144;
			}
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		this.AGCGOACHIAJ.LNBFJCFDJLA(num2, height);
		IL_144:
		int pixelHeight3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int pixelWidth3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int edkghkkdhlb = BPIPHNKKBLF.BFGLEBFDJIN.EDKGHKKDHLB;
		Mesh <JFKILJDCHJB>k__BackingField = this.AGCGOACHIAJ.<JFKILJDCHJB>k__BackingField;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		float m2 = identity.m02;
		float m3 = identity.m03;
		int fglpoicblel3 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice5 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
	}

	// Token: 0x06001DC9 RID: 7625 RVA: 0x000B66C0 File Offset: 0x000B48C0
	[Token(Token = "0x6001DC9")]
	[Address(RVA = "0x9FB410", Offset = "0x9FA810", VA = "0x109FB410", Slot = "4")]
	public override DepthTextureMode DHIHAAGINEO()
	{
		if (this == 0 || this == 0 || this == 0)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001DCA RID: 7626 RVA: 0x000B66E0 File Offset: 0x000B48E0
	[Token(Token = "0x6001DCA")]
	[Address(RVA = "0x9FB170", Offset = "0x9FA570", VA = "0x109FB170", Slot = "14")]
	public void DENBCIGGNNH(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_FresnelColor");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.VertexLit)
		{
			material.EnableKeyword("A NEWBORN INVASION HAS BEGUN");
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			if (actualRenderingPath != RenderingPath.VertexLit)
			{
				if (actualRenderingPath != RenderingPath.VertexLit)
				{
					goto IL_57;
				}
				this.DCOGGNNCGJJ(IOJOAOAJMLA);
			}
			this.KBPLJPHMGFD(IOJOAOAJMLA);
		}
		this.FPLMJFJHMKG(IOJOAOAJMLA);
		IL_57:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = false;
	}

	// Token: 0x06001DCB RID: 7627 RVA: 0x000B6758 File Offset: 0x000B4958
	[Token(Token = "0x6001DCB")]
	[Address(RVA = "0xA00670", Offset = "0x9FFA70", VA = "0x10A00670")]
	private void OOFILBNOIKC(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("System.Void PlayerData::SendActorObject(Mirror.NetworkConnection,Mirror.NetworkIdentity,System.String,System.Boolean)");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DCC RID: 7628 RVA: 0x000B6794 File Offset: 0x000B4994
	[Token(Token = "0x6001DCC")]
	[Address(RVA = "0x9FFD90", Offset = "0x9FF190", VA = "0x109FFD90")]
	private void KMIKDEDMCBF(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("FurColorR");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DCD RID: 7629 RVA: 0x000B67D0 File Offset: 0x000B49D0
	[Token(Token = "0x6001DCD")]
	[Address(RVA = "0x9FC130", Offset = "0x9FB530", VA = "0x109FC130", Slot = "15")]
	public string FAEAANHLEEJ()
	{
		return "4";
	}

	// Token: 0x06001DCE RID: 7630 RVA: 0x000B67E4 File Offset: 0x000B49E4
	[Token(Token = "0x6001DCE")]
	[Address(RVA = "0x9FA9B0", Offset = "0x9F9DB0", VA = "0x109FA9B0", Slot = "16")]
	public CameraEvent CPCEPDKBKFH()
	{
		return (CameraEvent)105;
	}

	// Token: 0x06001DCF RID: 7631 RVA: 0x000B67FC File Offset: 0x000B49FC
	[Token(Token = "0x6001DCF")]
	[Address(RVA = "0xA00590", Offset = "0x9FF990", VA = "0x10A00590", Slot = "17")]
	public DepthTextureMode OIOAHKDHNPA()
	{
		if (this == 0 || this != 0)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001DD0 RID: 7632 RVA: 0x000B6818 File Offset: 0x000B4A18
	[Token(Token = "0x6001DD0")]
	[Address(RVA = "0x9FC9F0", Offset = "0x9FBDF0", VA = "0x109FC9F0", Slot = "18")]
	public CameraEvent FKOIHFHIJEK()
	{
		return (CameraEvent)(-55);
	}

	// Token: 0x06001DD1 RID: 7633 RVA: 0x000B6830 File Offset: 0x000B4A30
	[Token(Token = "0x6001DD1")]
	[Address(RVA = "0x9FDA70", Offset = "0x9FCE70", VA = "0x109FDA70")]
	private void HJKCNJGIDPD(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Mechanics");
		int aifgimghhji = BPIPHNKKBLF.BFGLEBFDJIN.AIFGIMGHHJI;
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L));
		int fglpoicblel = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		int fedmeldojpm = BPIPHNKKBLF.BFGLEBFDJIN.FEDMELDOJPM;
		int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(fedmeldojpm, pixelWidth2, pixelHeight2, 1, (FilterMode)((ulong)1L));
		int fglpoicblel2 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier3;
		int num = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
		num = Screen.width;
		int height = Screen.height;
		int num2 = height * num;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		if (agcgoachiaj.<JBLNPOCIAHE>k__BackingField == num2)
		{
			int num3 = height;
			if (agcgoachiaj.<PCPDINILMNJ>k__BackingField == num3)
			{
				goto IL_144;
			}
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		this.AGCGOACHIAJ.PDOPEIOJOBJ(num2, height);
		IL_144:
		int pixelHeight3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int pixelWidth3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int edkghkkdhlb = BPIPHNKKBLF.BFGLEBFDJIN.EDKGHKKDHLB;
		Mesh <JFKILJDCHJB>k__BackingField = this.AGCGOACHIAJ.<JFKILJDCHJB>k__BackingField;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		float m2 = identity.m02;
		float m3 = identity.m03;
		int fglpoicblel3 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice5 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
	}

	// Token: 0x06001DD2 RID: 7634 RVA: 0x000B6A0C File Offset: 0x000B4C0C
	[Token(Token = "0x6001DD2")]
	[Address(RVA = "0x9FFF90", Offset = "0x9FF390", VA = "0x109FFF90", Slot = "19")]
	public DepthTextureMode LCGKOIJOPFE()
	{
		if (this == 0 || this == 0)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001DD3 RID: 7635 RVA: 0x000B6A28 File Offset: 0x000B4C28
	[Token(Token = "0x6001DD3")]
	[Address(RVA = "0x9FFAD0", Offset = "0x9FEED0", VA = "0x109FFAD0")]
	private void KBPLJPHMGFD(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("VerticalSpeed");
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DD4 RID: 7636 RVA: 0x000B6A58 File Offset: 0x000B4C58
	[Token(Token = "0x6001DD4")]
	[Address(RVA = "0xA00420", Offset = "0x9FF820", VA = "0x10A00420", Slot = "20")]
	public string OCODFJEGFOO()
	{
		return "THE MILITARY ARE PATROLING THE AREA";
	}

	// Token: 0x06001DD5 RID: 7637 RVA: 0x000B6A6C File Offset: 0x000B4C6C
	[Token(Token = "0x6001DD5")]
	[Address(RVA = "0x9FFB70", Offset = "0x9FEF70", VA = "0x109FFB70", Slot = "21")]
	public bool KCONGLFMGCM()
	{
		throw new NullReferenceException();
	}

	// Token: 0x06001DD6 RID: 7638 RVA: 0x000B6A80 File Offset: 0x000B4C80
	[Token(Token = "0x6001DD6")]
	[Address(RVA = "0x9FBB80", Offset = "0x9FAF80", VA = "0x109FBB80", Slot = "22")]
	public DepthTextureMode DNDCNKALAKP()
	{
		if (this == 0 || this == 0 || this == 0)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001DD7 RID: 7639 RVA: 0x000B6AA0 File Offset: 0x000B4CA0
	[Token(Token = "0x6001DD7")]
	[Address(RVA = "0x9F9310", Offset = "0x9F8710", VA = "0x109F9310", Slot = "23")]
	public DepthTextureMode AMJOBAGBBCB()
	{
		if (this == 0 || this == 0 || this == 0)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001DD8 RID: 7640 RVA: 0x000B6AC0 File Offset: 0x000B4CC0
	[Token(Token = "0x6001DD8")]
	[Address(RVA = "0x9FBFD0", Offset = "0x9FB3D0", VA = "0x109FBFD0")]
	private void EKOOIGHOJCB()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DD9 RID: 7641 RVA: 0x000B6B0C File Offset: 0x000B4D0C
	[Token(Token = "0x6001DD9")]
	[Address(RVA = "0x9FD800", Offset = "0x9FCC00", VA = "0x109FD800", Slot = "24")]
	public CameraEvent HBGOFMJMCBC()
	{
		return (CameraEvent)50;
	}

	// Token: 0x06001DDA RID: 7642 RVA: 0x000B6B24 File Offset: 0x000B4D24
	[Token(Token = "0x6001DDA")]
	[Address(RVA = "0x9FFBF0", Offset = "0x9FEFF0", VA = "0x109FFBF0")]
	private void KHBFGHEPHGO(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("System.Void Actor::SetPlayerName(System.Int32)");
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DDB RID: 7643 RVA: 0x000B6B54 File Offset: 0x000B4D54
	[Token(Token = "0x6001DDB")]
	[Address(RVA = "0x9FD860", Offset = "0x9FCC60", VA = "0x109FD860")]
	private void HDJAPBMDHOM(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_ScreenResolution");
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DDC RID: 7644 RVA: 0x000B6B84 File Offset: 0x000B4D84
	[Token(Token = "0x6001DDC")]
	[Address(RVA = "0x9FCA50", Offset = "0x9FBE50", VA = "0x109FCA50")]
	private void FNFGPFDIBOH()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DDD RID: 7645 RVA: 0x000B6BD0 File Offset: 0x000B4DD0
	[Token(Token = "0x6001DDD")]
	[Address(RVA = "0x9F9110", Offset = "0x9F8510", VA = "0x109F9110", Slot = "25")]
	public void AKAABLEEJNF(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Player");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7)
		{
			material.EnableKeyword("Hidden/Post FX/Temporal Anti-aliasing");
		}
		if (actualRenderingPath != (RenderingPath)7)
		{
			if (actualRenderingPath != (RenderingPath)7)
			{
				if (actualRenderingPath != (RenderingPath)7)
				{
					goto IL_72;
				}
				this.BOJKAMFALGF(IOJOAOAJMLA);
			}
			this.FGBCGCGHOJO(IOJOAOAJMLA);
		}
		Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("FurColorR");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		IL_72:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = true;
	}

	// Token: 0x06001DDE RID: 7646 RVA: 0x000B6C64 File Offset: 0x000B4E64
	[Token(Token = "0x6001DDE")]
	[Address(RVA = "0x9FCB30", Offset = "0x9FBF30", VA = "0x109FCB30")]
	private void FPLMJFJHMKG(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Is server, gotta disconnect everyone.");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DDF RID: 7647 RVA: 0x000B6CA0 File Offset: 0x000B4EA0
	[Token(Token = "0x6001DDF")]
	[Address(RVA = "0x9FB3B0", Offset = "0x9FA7B0", VA = "0x109FB3B0", Slot = "26")]
	public CameraEvent DFOJHLECOFH()
	{
		return (CameraEvent)62;
	}

	// Token: 0x06001DE0 RID: 7648 RVA: 0x000B6CB8 File Offset: 0x000B4EB8
	[Token(Token = "0x6001DE0")]
	[Address(RVA = "0x9FF030", Offset = "0x9FE430", VA = "0x109FF030", Slot = "27")]
	public CameraEvent JLFEPNJHLMP()
	{
		return (CameraEvent)(-55);
	}

	// Token: 0x06001DE1 RID: 7649 RVA: 0x000B6CD0 File Offset: 0x000B4ED0
	[Token(Token = "0x6001DE1")]
	[Address(RVA = "0x9FC200", Offset = "0x9FB600", VA = "0x109FC200")]
	private void FGPPJAMFFHD(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Terrain");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DE2 RID: 7650 RVA: 0x000B6D0C File Offset: 0x000B4F0C
	[Token(Token = "0x6001DE2")]
	[Address(RVA = "0x9FBD50", Offset = "0x9FB150", VA = "0x109FBD50")]
	private void EEOLGLCCKBM()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x000B6D58 File Offset: 0x000B4F58
	[Token(Token = "0x6001DE3")]
	[Address(RVA = "0x9FBBF0", Offset = "0x9FAFF0", VA = "0x109FBBF0", Slot = "28")]
	public bool ECENKJDPJPN()
	{
		throw new NullReferenceException();
	}

	// Token: 0x06001DE4 RID: 7652 RVA: 0x000B6D6C File Offset: 0x000B4F6C
	[Token(Token = "0x6001DE4")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "29")]
	public void JMFLEIEHBGO()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001DE5 RID: 7653 RVA: 0x000B6D98 File Offset: 0x000B4F98
	[Token(Token = "0x6001DE5")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "30")]
	public void PBMHAHCNLLF()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001DE6 RID: 7654 RVA: 0x000B6DC4 File Offset: 0x000B4FC4
	[Token(Token = "0x6001DE6")]
	[Address(RVA = "0x9FCC30", Offset = "0x9FC030", VA = "0x109FCC30", Slot = "31")]
	public DepthTextureMode GAKNJPPHMIL()
	{
		if (this == 0 || this == 0 || this == 0)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001DE7 RID: 7655 RVA: 0x000B6DE4 File Offset: 0x000B4FE4
	[Token(Token = "0x6001DE7")]
	[Address(RVA = "0xA00510", Offset = "0x9FF910", VA = "0x10A00510", Slot = "32")]
	public bool OGELOJGILNP()
	{
		throw new NullReferenceException();
	}

	// Token: 0x06001DE8 RID: 7656 RVA: 0x000B6DF8 File Offset: 0x000B4FF8
	[Token(Token = "0x6001DE8")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "33")]
	public void NNLLFLNCCKE()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001DE9 RID: 7657 RVA: 0x000B6E24 File Offset: 0x000B5024
	[Token(Token = "0x6001DE9")]
	[Address(RVA = "0x9FE700", Offset = "0x9FDB00", VA = "0x109FE700")]
	private void IOOABADILBO(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("");
		int aifgimghhji = BPIPHNKKBLF.BFGLEBFDJIN.AIFGIMGHHJI;
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L));
		int fglpoicblel = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		int fedmeldojpm = BPIPHNKKBLF.BFGLEBFDJIN.FEDMELDOJPM;
		int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(fedmeldojpm, pixelWidth2, pixelHeight2, 1, (FilterMode)((ulong)0L));
		int fglpoicblel2 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier3;
		int num = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
		num = Screen.width;
		int height = Screen.height;
		int num2 = height * num;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		if (agcgoachiaj.<JBLNPOCIAHE>k__BackingField == num2)
		{
			int num3 = height;
			if (agcgoachiaj.<PCPDINILMNJ>k__BackingField == num3)
			{
				goto IL_144;
			}
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		this.AGCGOACHIAJ.PDOPEIOJOBJ(num2, height);
		IL_144:
		int pixelHeight3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int pixelWidth3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int edkghkkdhlb = BPIPHNKKBLF.BFGLEBFDJIN.EDKGHKKDHLB;
		Mesh <JFKILJDCHJB>k__BackingField = this.AGCGOACHIAJ.<JFKILJDCHJB>k__BackingField;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		float m2 = identity.m02;
		float m3 = identity.m03;
		int fglpoicblel3 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice5 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
	}

	// Token: 0x06001DEA RID: 7658 RVA: 0x000B7000 File Offset: 0x000B5200
	[Token(Token = "0x6001DEA")]
	[Address(RVA = "0x9FD760", Offset = "0x9FCB60", VA = "0x109FD760")]
	private void GPNNKNLHEJD(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("4");
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DEB RID: 7659 RVA: 0x000B7030 File Offset: 0x000B5230
	[Token(Token = "0x6001DEB")]
	[Address(RVA = "0x9FC0B0", Offset = "0x9FB4B0", VA = "0x109FC0B0", Slot = "34")]
	public bool EPNALBJNIDD()
	{
		throw new NullReferenceException();
	}

	// Token: 0x06001DEC RID: 7660 RVA: 0x000B7044 File Offset: 0x000B5244
	[Token(Token = "0x6001DEC")]
	[Address(RVA = "0x9FCF00", Offset = "0x9FC300", VA = "0x109FCF00")]
	private void GKFHACLBLLG(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("|");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DED RID: 7661 RVA: 0x000B7080 File Offset: 0x000B5280
	[Token(Token = "0x6001DED")]
	[Address(RVA = "0x9FF2A0", Offset = "0x9FE6A0", VA = "0x109FF2A0")]
	private void JPCHHMNPDNA(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Requesting Actor ID, waiting response...");
		int aifgimghhji = BPIPHNKKBLF.BFGLEBFDJIN.AIFGIMGHHJI;
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)0L));
		int fglpoicblel = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		int fedmeldojpm = BPIPHNKKBLF.BFGLEBFDJIN.FEDMELDOJPM;
		int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(fedmeldojpm, pixelWidth2, pixelHeight2, 0, (FilterMode)((ulong)0L));
		int fglpoicblel2 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice5 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
		this.EDGAIJGHBJA();
		int pixelHeight3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int pixelWidth3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int edkghkkdhlb = BPIPHNKKBLF.BFGLEBFDJIN.EDKGHKKDHLB;
		Mesh <JFKILJDCHJB>k__BackingField = this.AGCGOACHIAJ.<JFKILJDCHJB>k__BackingField;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		float m2 = identity.m02;
		float m3 = identity.m03;
		int fglpoicblel3 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice6 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice7 = renderTargetIdentifier6.m_DepthSlice;
	}

	// Token: 0x06001DEE RID: 7662 RVA: 0x000B71FC File Offset: 0x000B53FC
	[Token(Token = "0x6001DEE")]
	[Address(RVA = "0x9FA210", Offset = "0x9F9610", VA = "0x109FA210")]
	private void CHFIDKOKCLM()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x000B7248 File Offset: 0x000B5448
	[Token(Token = "0x6001DEF")]
	[Address(RVA = "0x9FBE30", Offset = "0x9FB230", VA = "0x109FBE30", Slot = "35")]
	public string EFKKAPGKIKE()
	{
		return "HideChat";
	}

	// Token: 0x06001DF0 RID: 7664 RVA: 0x000B725C File Offset: 0x000B545C
	[Token(Token = "0x6001DF0")]
	[Address(RVA = "0x9FF9F0", Offset = "0x9FEDF0", VA = "0x109FF9F0")]
	private void KAINBKIAIOK()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DF1 RID: 7665 RVA: 0x000B72A8 File Offset: 0x000B54A8
	[Token(Token = "0x6001DF1")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "36")]
	public void LCIHBFKEPEL()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001DF2 RID: 7666 RVA: 0x000B72D4 File Offset: 0x000B54D4
	[Token(Token = "0x6001DF2")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "37")]
	public void NFAIINOFCNL()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001DF3 RID: 7667 RVA: 0x000B7300 File Offset: 0x000B5500
	[Token(Token = "0x6001DF3")]
	[Address(RVA = "0x9F9490", Offset = "0x9F8890", VA = "0x109F9490", Slot = "38")]
	public CameraEvent BHLJCMJJJDK()
	{
		return (CameraEvent)94;
	}

	// Token: 0x06001DF4 RID: 7668 RVA: 0x000B7318 File Offset: 0x000B5518
	[Token(Token = "0x6001DF4")]
	[Address(RVA = "0x9FF910", Offset = "0x9FED10", VA = "0x109FF910")]
	private void JPDDKKABNAI()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DF5 RID: 7669 RVA: 0x000B7364 File Offset: 0x000B5564
	[Token(Token = "0x6001DF5")]
	[Address(RVA = "0x9FE580", Offset = "0x9FD980", VA = "0x109FE580", Slot = "39")]
	public void IJGFHGJINMG(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_SunGhosts1");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.VertexLit)
		{
			material.EnableKeyword("Menu");
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			if (actualRenderingPath != RenderingPath.VertexLit)
			{
				if (actualRenderingPath != RenderingPath.VertexLit)
				{
					goto IL_57;
				}
				this.HJKCNJGIDPD(IOJOAOAJMLA);
			}
			this.LLJGLNAEAAM(IOJOAOAJMLA);
		}
		this.JNEGJKKOHPP(IOJOAOAJMLA);
		IL_57:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = true;
	}

	// Token: 0x06001DF6 RID: 7670 RVA: 0x000B73DC File Offset: 0x000B55DC
	[Token(Token = "0x6001DF6")]
	[Address(RVA = "0xA00340", Offset = "0x9FF740", VA = "0x10A00340")]
	private void OBCPLJKBKEN()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DF7 RID: 7671 RVA: 0x000B7428 File Offset: 0x000B5628
	[Token(Token = "0x6001DF7")]
	[Address(RVA = "0x9F94F0", Offset = "0x9F88F0", VA = "0x109F94F0", Slot = "40")]
	public void BJPPDJIEPLK(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_AO_tmpAlbedo");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.VertexLit)
		{
			material.EnableKeyword("NetworkManager");
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			if (actualRenderingPath != RenderingPath.VertexLit)
			{
				if (actualRenderingPath != RenderingPath.VertexLit)
				{
					goto IL_82;
				}
				this.BOJKAMFALGF(IOJOAOAJMLA);
			}
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("4");
		}
		Material material3 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_AO_ApplyOcclusionTexture");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		IL_82:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = false;
	}

	// Token: 0x06001DF8 RID: 7672 RVA: 0x000B74CC File Offset: 0x000B56CC
	[Token(Token = "0x6001DF8")]
	[Address(RVA = "0xA00150", Offset = "0x9FF550", VA = "0x10A00150")]
	private void NDHBOFPNBCI()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x000B7518 File Offset: 0x000B5718
	[Token(Token = "0x6001DF9")]
	[Address(RVA = "0x9FE470", Offset = "0x9FD870", VA = "0x109FE470")]
	private void IEIIADIDOHK()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001DFA RID: 7674 RVA: 0x000B7564 File Offset: 0x000B5764
	[Token(Token = "0x6001DFA")]
	[Address(RVA = "0x9FEE30", Offset = "0x9FE230", VA = "0x109FEE30", Slot = "41")]
	public void JKEABODMDLC(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_BlueAmplifier");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)8)
		{
			material.EnableKeyword("Hidden/Post FX/Temporal Anti-aliasing");
		}
		if (actualRenderingPath != (RenderingPath)8)
		{
			if (actualRenderingPath != (RenderingPath)8)
			{
				if (actualRenderingPath != (RenderingPath)8)
				{
					goto IL_72;
				}
				this.GMENPGFBDML(IOJOAOAJMLA);
			}
			this.LLJGLNAEAAM(IOJOAOAJMLA);
		}
		Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("System.Void PlayerData::SendActorObject(Mirror.NetworkConnection,Mirror.NetworkIdentity,System.String,System.Boolean)");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		IL_72:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = true;
	}

	// Token: 0x06001DFB RID: 7675 RVA: 0x000B75F8 File Offset: 0x000B57F8
	[Token(Token = "0x6001DFB")]
	[Address(RVA = "0x9FFFF0", Offset = "0x9FF3F0", VA = "0x109FFFF0")]
	private void LLJGLNAEAAM(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("[Connecting]");
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001DFC RID: 7676 RVA: 0x000B7628 File Offset: 0x000B5828
	[Token(Token = "0x6001DFC")]
	[Address(RVA = "0x9FBED0", Offset = "0x9FB2D0", VA = "0x109FBED0", Slot = "42")]
	public void EJGNGFOEDCJ(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("CameraFilterPack/TV_Old_Movie_2");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.VertexLit)
		{
			material.EnableKeyword("VerticalSpeed");
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			if (actualRenderingPath != RenderingPath.VertexLit)
			{
				if (actualRenderingPath != RenderingPath.VertexLit)
				{
					goto IL_57;
				}
				this.GMENPGFBDML(IOJOAOAJMLA);
			}
			this.KBPLJPHMGFD(IOJOAOAJMLA);
		}
		this.BLMKLNGEAOK(IOJOAOAJMLA);
		IL_57:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = false;
	}

	// Token: 0x06001DFD RID: 7677 RVA: 0x000B76A0 File Offset: 0x000B58A0
	[Token(Token = "0x6001DFD")]
	[Address(RVA = "0x9FBE60", Offset = "0x9FB260", VA = "0x109FBE60", Slot = "43")]
	public DepthTextureMode EGPEMPBLEHF()
	{
		if (this == 0 || this == 0 || this == 0)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x000B76C0 File Offset: 0x000B58C0
	[Token(Token = "0x6001DFE")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "44")]
	public void APAHOIALPOB()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x000B76EC File Offset: 0x000B58EC
	[Token(Token = "0x6001DFF")]
	[Address(RVA = "0xA00480", Offset = "0x9FF880", VA = "0x10A00480", Slot = "45")]
	public CameraEvent OFALMPLINMH()
	{
		return (CameraEvent)(-58);
	}

	// Token: 0x06001E00 RID: 7680 RVA: 0x000B7704 File Offset: 0x000B5904
	[Token(Token = "0x6001E00")]
	[Address(RVA = "0x9F9380", Offset = "0x9F8780", VA = "0x109F9380", Slot = "46")]
	public void APILBIGMBDL(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)8)
		{
			material.EnableKeyword("FurColorR");
		}
		if (actualRenderingPath != (RenderingPath)8)
		{
			if (actualRenderingPath != (RenderingPath)8)
			{
				if (actualRenderingPath != (RenderingPath)8)
				{
					goto IL_57;
				}
				this.CLBKOHKLANI(IOJOAOAJMLA);
			}
			this.KBPLJPHMGFD(IOJOAOAJMLA);
		}
		this.JNEGJKKOHPP(IOJOAOAJMLA);
		IL_57:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = true;
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x000B777C File Offset: 0x000B597C
	[Token(Token = "0x6001E01")]
	[Address(RVA = "0x9FE1A0", Offset = "0x9FD5A0", VA = "0x109FE1A0", Slot = "47")]
	public void HKJHBNGJHEN(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Menu");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.VertexLit)
		{
			material.EnableKeyword("HideSpeechBubbles");
		}
		if (actualRenderingPath != RenderingPath.VertexLit)
		{
			if (actualRenderingPath != RenderingPath.VertexLit)
			{
				if (actualRenderingPath != RenderingPath.VertexLit)
				{
					goto IL_57;
				}
				this.HJKCNJGIDPD(IOJOAOAJMLA);
			}
			this.KBPLJPHMGFD(IOJOAOAJMLA);
		}
		this.BLMKLNGEAOK(IOJOAOAJMLA);
		IL_57:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = false;
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x000B77F4 File Offset: 0x000B59F4
	[Token(Token = "0x6001E02")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "48")]
	public void NNFOHMPDJID()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x000B7820 File Offset: 0x000B5A20
	[Token(Token = "0x6001E03")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "49")]
	public void DDFHIDLLHLG()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x000B784C File Offset: 0x000B5A4C
	[Token(Token = "0x6001E04")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "50")]
	public void OFIAINIOACF()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001E05 RID: 7685 RVA: 0x000B7878 File Offset: 0x000B5A78
	[Token(Token = "0x6001E05")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "51")]
	public void HKHIBHNDGCF()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x000B78A4 File Offset: 0x000B5AA4
	[Token(Token = "0x6001E06")]
	[Address(RVA = "0x9FC380", Offset = "0x9FB780", VA = "0x109FC380")]
	private void FJDHJFIGCMI(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Attempting reconnect!");
		int aifgimghhji = BPIPHNKKBLF.BFGLEBFDJIN.AIFGIMGHHJI;
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)1L));
		int fglpoicblel = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		int fedmeldojpm = BPIPHNKKBLF.BFGLEBFDJIN.FEDMELDOJPM;
		int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(fedmeldojpm, pixelWidth2, pixelHeight2, 0, (FilterMode)((ulong)1L));
		int fglpoicblel2 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice5 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
		this.GIGDNFMEOLD();
		int pixelHeight3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int pixelWidth3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int edkghkkdhlb = BPIPHNKKBLF.BFGLEBFDJIN.EDKGHKKDHLB;
		Mesh <JFKILJDCHJB>k__BackingField = this.AGCGOACHIAJ.<JFKILJDCHJB>k__BackingField;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		float m2 = identity.m02;
		float m3 = identity.m03;
		int fglpoicblel3 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice6 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice7 = renderTargetIdentifier6.m_DepthSlice;
	}

	// Token: 0x06001E07 RID: 7687 RVA: 0x000B7A20 File Offset: 0x000B5C20
	[Token(Token = "0x6001E07")]
	[Address(RVA = "0x9FB2D0", Offset = "0x9FA6D0", VA = "0x109FB2D0")]
	private void DFNHDBMLOHN()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001E08 RID: 7688 RVA: 0x000B7A6C File Offset: 0x000B5C6C
	[Token(Token = "0x6001E08")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "52")]
	public void MPJHJOFDAII()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001E09 RID: 7689 RVA: 0x000B7A98 File Offset: 0x000B5C98
	[Token(Token = "0x6001E09")]
	[Address(RVA = "0x9FA080", Offset = "0x9F9480", VA = "0x109FA080", Slot = "53")]
	public void CDFLJLEPLGB(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("HAT");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)8)
		{
			material.EnableKeyword("_Unlit");
		}
		if (actualRenderingPath != (RenderingPath)8)
		{
			if (actualRenderingPath != (RenderingPath)8)
			{
				if (actualRenderingPath != (RenderingPath)8)
				{
					goto IL_66;
				}
				this.DLBFEPMLLCI(IOJOAOAJMLA);
			}
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("System.Void Actor::SetPlayerName(System.Int32)");
		}
		this.FPLMJFJHMKG(IOJOAOAJMLA);
		IL_66:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = true;
	}

	// Token: 0x06001E0A RID: 7690 RVA: 0x000B7B20 File Offset: 0x000B5D20
	[Token(Token = "0x6001E0A")]
	[Address(RVA = "0xA00230", Offset = "0x9FF630", VA = "0x10A00230", Slot = "54")]
	public string NGHBFIALJEA()
	{
		return "[0-9]";
	}

	// Token: 0x06001E0B RID: 7691 RVA: 0x000B7B34 File Offset: 0x000B5D34
	[Token(Token = "0x6001E0B")]
	[Address(RVA = "0x9FFE90", Offset = "0x9FF290", VA = "0x109FFE90")]
	private void KMKNEBHBKND(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Builtin Debug Views");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001E0C RID: 7692 RVA: 0x000B7B70 File Offset: 0x000B5D70
	[Token(Token = "0x6001E0C")]
	[Address(RVA = "0x9FE680", Offset = "0x9FDA80", VA = "0x109FE680", Slot = "55")]
	public bool IKAHAMNAHEJ()
	{
		throw new NullReferenceException();
	}

	// Token: 0x06001E0D RID: 7693 RVA: 0x000B7B84 File Offset: 0x000B5D84
	[Token(Token = "0x6001E0D")]
	[Address(RVA = "0x9FB270", Offset = "0x9FA670", VA = "0x109FB270", Slot = "56")]
	public CameraEvent DEONNDNNDNL()
	{
		return (CameraEvent)63;
	}

	// Token: 0x06001E0E RID: 7694 RVA: 0x000B7B9C File Offset: 0x000B5D9C
	[Token(Token = "0x6001E0E")]
	[Address(RVA = "0x9FE320", Offset = "0x9FD720", VA = "0x109FE320", Slot = "57")]
	public DepthTextureMode ICGEPDGGAON()
	{
		if (this == 0 || this == 0 || this == 0)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001E0F RID: 7695 RVA: 0x000B7BBC File Offset: 0x000B5DBC
	[Token(Token = "0x6001E0F")]
	[Address(RVA = "0x9FBC70", Offset = "0x9FB070", VA = "0x109FBC70")]
	private void EDGAIJGHBJA()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x06001E10 RID: 7696 RVA: 0x000B7C08 File Offset: 0x000B5E08
	[Token(Token = "0x1700004D")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x6001E10")]
		[Address(RVA = "0x9FC300", Offset = "0x9FB700", VA = "0x109FC300", Slot = "5")]
		get
		{
			return true;
		}
	}

	// Token: 0x06001E11 RID: 7697 RVA: 0x000B7C1C File Offset: 0x000B5E1C
	[Token(Token = "0x6001E11")]
	[Address(RVA = "0x9FF090", Offset = "0x9FE490", VA = "0x109FF090")]
	private void JNEGJKKOHPP(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Command SyncDamage called on client.");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001E12 RID: 7698 RVA: 0x000B7C58 File Offset: 0x000B5E58
	[Token(Token = "0x6001E12")]
	[Address(RVA = "0xA00890", Offset = "0x9FFC90", VA = "0x10A00890")]
	public BPIPHNKKBLF()
	{
	}

	// Token: 0x06001E13 RID: 7699 RVA: 0x000B7C6C File Offset: 0x000B5E6C
	[Token(Token = "0x6001E13")]
	[Address(RVA = "0x9FE390", Offset = "0x9FD790", VA = "0x109FE390")]
	private void IDFAENHFKMH()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001E14 RID: 7700 RVA: 0x000B7CB8 File Offset: 0x000B5EB8
	[Token(Token = "0x6001E14")]
	[Address(RVA = "0x9F9750", Offset = "0x9F8B50", VA = "0x109F9750")]
	private void BLMKLNGEAOK(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("System.Void SceneMechanics::SyncCollectTimeIsUp()");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001E15 RID: 7701 RVA: 0x000B7CF4 File Offset: 0x000B5EF4
	[Token(Token = "0x6001E15")]
	[Address(RVA = "0xA00830", Offset = "0x9FFC30", VA = "0x10A00830", Slot = "58")]
	public string PHAJOCLDFPH()
	{
		return "System.Void Actor::RequestDeathOrRespawn(System.Boolean)";
	}

	// Token: 0x06001E16 RID: 7702 RVA: 0x000B7D08 File Offset: 0x000B5F08
	[Token(Token = "0x6001E16")]
	[Address(RVA = "0x9FAA10", Offset = "0x9F9E10", VA = "0x109FAA10", Slot = "59")]
	public string DBPLINOGIEJ()
	{
		return "_USEINTERSECTIONFOAM_ON";
	}

	// Token: 0x06001E17 RID: 7703 RVA: 0x000B7D1C File Offset: 0x000B5F1C
	[Token(Token = "0x6001E17")]
	[Address(RVA = "0x9FFC90", Offset = "0x9FF090", VA = "0x109FFC90")]
	private void KJBMJJENIHJ(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_AO_ApplyOcclusionTexture");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001E18 RID: 7704 RVA: 0x000B7D58 File Offset: 0x000B5F58
	[Token(Token = "0x6001E18")]
	[Address(RVA = "0x9FD030", Offset = "0x9FC430", VA = "0x109FD030")]
	private void GMENPGFBDML(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("4");
		int aifgimghhji = BPIPHNKKBLF.BFGLEBFDJIN.AIFGIMGHHJI;
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, pixelWidth, pixelHeight, 0, (FilterMode)((ulong)1L));
		int fglpoicblel = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		int fedmeldojpm = BPIPHNKKBLF.BFGLEBFDJIN.FEDMELDOJPM;
		int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(fedmeldojpm, pixelWidth2, pixelHeight2, 0, (FilterMode)((ulong)1L));
		int fglpoicblel2 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier3;
		int num = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
		num = Screen.width;
		int height = Screen.height;
		int num2 = height * num;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		if (agcgoachiaj.<JBLNPOCIAHE>k__BackingField == num2)
		{
			int num3 = height;
			if (agcgoachiaj.<PCPDINILMNJ>k__BackingField == num3)
			{
				goto IL_144;
			}
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		this.AGCGOACHIAJ.LNBFJCFDJLA(num2, height);
		IL_144:
		int pixelHeight3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int pixelWidth3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int edkghkkdhlb = BPIPHNKKBLF.BFGLEBFDJIN.EDKGHKKDHLB;
		Mesh <JFKILJDCHJB>k__BackingField = this.AGCGOACHIAJ.<JFKILJDCHJB>k__BackingField;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		float m2 = identity.m02;
		float m3 = identity.m03;
		int fglpoicblel3 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice5 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
	}

	// Token: 0x06001E19 RID: 7705 RVA: 0x000B7F34 File Offset: 0x000B6134
	[Token(Token = "0x6001E19")]
	[Address(RVA = "0x9F8F00", Offset = "0x9F8300", VA = "0x109F8F00", Slot = "60")]
	public bool AGFFNBNDGJG()
	{
		throw new NullReferenceException();
	}

	// Token: 0x06001E1A RID: 7706 RVA: 0x000B7F48 File Offset: 0x000B6148
	[Token(Token = "0x6001E1A")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "7")]
	public override void BIOPDIPANOP()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001E1B RID: 7707 RVA: 0x000B7F74 File Offset: 0x000B6174
	[Token(Token = "0x6001E1B")]
	[Address(RVA = "0xA007D0", Offset = "0x9FFBD0", VA = "0x10A007D0", Slot = "61")]
	public CameraEvent PECHCEMDLLF()
	{
		return (CameraEvent)(-67);
	}

	// Token: 0x06001E1C RID: 7708 RVA: 0x000B7F8C File Offset: 0x000B618C
	[Token(Token = "0x6001E1C")]
	[Address(RVA = "0x9FD930", Offset = "0x9FCD30", VA = "0x109FD930", Slot = "62")]
	public CameraEvent HEPMGPGNENK()
	{
		return CameraEvent.AfterLighting;
	}

	// Token: 0x06001E1D RID: 7709 RVA: 0x000B7FA0 File Offset: 0x000B61A0
	[Token(Token = "0x6001E1D")]
	[Address(RVA = "0x9F8F80", Offset = "0x9F8380", VA = "0x109F8F80", Slot = "63")]
	public void AJHHLPPGJJO(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Map");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7)
		{
			material.EnableKeyword("FurColorR");
		}
		if (actualRenderingPath != (RenderingPath)7)
		{
			if (actualRenderingPath != (RenderingPath)7)
			{
				if (actualRenderingPath != (RenderingPath)7)
				{
					goto IL_66;
				}
				this.CLBKOHKLANI(IOJOAOAJMLA);
			}
			Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_ScreenResolution");
		}
		this.FPLMJFJHMKG(IOJOAOAJMLA);
		IL_66:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = false;
	}

	// Token: 0x06001E1E RID: 7710 RVA: 0x000B8028 File Offset: 0x000B6228
	[Token(Token = "0x6001E1E")]
	[Address(RVA = "0x9FD990", Offset = "0x9FCD90", VA = "0x109FD990")]
	private void HIMPMANFBIF()
	{
		int width = Screen.width;
		int num = Screen.height * width;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj3 = this.AGCGOACHIAJ;
	}

	// Token: 0x06001E1F RID: 7711 RVA: 0x000B8074 File Offset: 0x000B6274
	[Token(Token = "0x6001E1F")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "64")]
	public void PKCDHGGFFFA()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001E20 RID: 7712 RVA: 0x000B80A0 File Offset: 0x000B62A0
	[Token(Token = "0x6001E20")]
	[Address(RVA = "0x9FCC90", Offset = "0x9FC090", VA = "0x109FCC90", Slot = "65")]
	public bool GFJNIENKKOM()
	{
		throw new NullReferenceException();
	}

	// Token: 0x06001E21 RID: 7713 RVA: 0x000B80B4 File Offset: 0x000B62B4
	[Token(Token = "0x6001E21")]
	[Address(RVA = "0x9FE550", Offset = "0x9FD950", VA = "0x109FE550", Slot = "66")]
	public string IEKLCEPFBEE()
	{
		return "x";
	}

	// Token: 0x06001E22 RID: 7714 RVA: 0x000B80C8 File Offset: 0x000B62C8
	[Token(Token = "0x6001E22")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "67")]
	public void BFFKEGIKMEO()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001E23 RID: 7715 RVA: 0x000B80F4 File Offset: 0x000B62F4
	[Token(Token = "0x6001E23")]
	[Address(RVA = "0x9FD000", Offset = "0x9FC400", VA = "0x109FD000", Slot = "11")]
	public override string GKNNEAPDOGG()
	{
		return "Builtin Debug Views";
	}

	// Token: 0x06001E24 RID: 7716 RVA: 0x000B8108 File Offset: 0x000B6308
	[Token(Token = "0x6001E24")]
	[Address(RVA = "0xA00090", Offset = "0x9FF490", VA = "0x10A00090", Slot = "68")]
	public CameraEvent LOGEOFEJBND()
	{
		return (CameraEvent)85;
	}

	// Token: 0x06001E25 RID: 7717 RVA: 0x000B8120 File Offset: 0x000B6320
	[Token(Token = "0x6001E25")]
	[Address(RVA = "0x9F9F80", Offset = "0x9F9380", VA = "0x109F9F80")]
	private void CAGCCNKENDN(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_ScreenResolution");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001E26 RID: 7718 RVA: 0x000B815C File Offset: 0x000B635C
	[Token(Token = "0x6001E26")]
	[Address(RVA = "0x9F8D00", Offset = "0x9F8100", VA = "0x109F8D00", Slot = "12")]
	public override void AFDNNAIDCFJ(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Builtin Debug Views");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == RenderingPath.DeferredShading)
		{
			material.EnableKeyword("SOURCE_GBUFFER");
		}
		if (actualRenderingPath != RenderingPath.DeferredShading)
		{
			if (actualRenderingPath != RenderingPath.DeferredShading)
			{
				if (actualRenderingPath != RenderingPath.DeferredShading)
				{
					goto IL_72;
				}
				this.CLBKOHKLANI(IOJOAOAJMLA);
			}
			this.FGBCGCGHOJO(IOJOAOAJMLA);
		}
		Material material2 = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Builtin Debug Views");
		IOJOAOAJMLA.SetGlobalFloat(0, 0f);
		IL_72:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = true;
	}

	// Token: 0x06001E27 RID: 7719 RVA: 0x000B81F0 File Offset: 0x000B63F0
	[Token(Token = "0x6001E27")]
	[Address(RVA = "0x9FC160", Offset = "0x9FB560", VA = "0x109FC160")]
	private void FGBCGCGHOJO(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Builtin Debug Views");
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
	}

	// Token: 0x06001E28 RID: 7720 RVA: 0x000B8220 File Offset: 0x000B6420
	[Token(Token = "0x6001E28")]
	[Address(RVA = "0x9FF190", Offset = "0x9FE590", VA = "0x109FF190", Slot = "69")]
	public void JPBNNINIKNJ(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Custards");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)5)
		{
			material.EnableKeyword("TONEMAPPING_FILMIC");
		}
		if (actualRenderingPath != (RenderingPath)5)
		{
			if (actualRenderingPath != (RenderingPath)5)
			{
				if (actualRenderingPath != (RenderingPath)5)
				{
					goto IL_57;
				}
				this.GMENPGFBDML(IOJOAOAJMLA);
			}
			this.KBPLJPHMGFD(IOJOAOAJMLA);
		}
		this.FPLMJFJHMKG(IOJOAOAJMLA);
		IL_57:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = true;
	}

	// Token: 0x06001E29 RID: 7721 RVA: 0x000B8298 File Offset: 0x000B6498
	[Token(Token = "0x6001E29")]
	[Address(RVA = "0x9F9850", Offset = "0x9F8C50", VA = "0x109F9850")]
	private void BOJKAMFALGF(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("HideChat");
		int aifgimghhji = BPIPHNKKBLF.BFGLEBFDJIN.AIFGIMGHHJI;
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)1L));
		int fglpoicblel = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		int fedmeldojpm = BPIPHNKKBLF.BFGLEBFDJIN.FEDMELDOJPM;
		int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(fedmeldojpm, pixelWidth2, pixelHeight2, 1, (FilterMode)((ulong)1L));
		int fglpoicblel2 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier3;
		int num = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
		num = Screen.width;
		int height = Screen.height;
		int num2 = height * num;
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj == 0)
		{
			BPIPHNKKBLF.EICINBFBDDI agcgoachiaj2 = new BPIPHNKKBLF.EICINBFBDDI();
			this.AGCGOACHIAJ = agcgoachiaj2;
		}
		if (agcgoachiaj.<JBLNPOCIAHE>k__BackingField == num2)
		{
			int num3 = height;
			if (agcgoachiaj.<PCPDINILMNJ>k__BackingField == num3)
			{
				goto IL_144;
			}
		}
		agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		this.AGCGOACHIAJ.LNBFJCFDJLA(num2, height);
		IL_144:
		int pixelHeight3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int pixelWidth3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int edkghkkdhlb = BPIPHNKKBLF.BFGLEBFDJIN.EDKGHKKDHLB;
		Mesh <JFKILJDCHJB>k__BackingField = this.AGCGOACHIAJ.<JFKILJDCHJB>k__BackingField;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		float m2 = identity.m02;
		float m3 = identity.m03;
		int fglpoicblel3 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice5 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice6 = renderTargetIdentifier6.m_DepthSlice;
	}

	// Token: 0x06001E2A RID: 7722 RVA: 0x000B8474 File Offset: 0x000B6674
	[Token(Token = "0x6001E2A")]
	[Address(RVA = "0x9FBB00", Offset = "0x9FAF00", VA = "0x109FBB00", Slot = "70")]
	public bool DLBODACABDM()
	{
		return true;
	}

	// Token: 0x06001E2B RID: 7723 RVA: 0x000B8488 File Offset: 0x000B6688
	[Token(Token = "0x6001E2B")]
	[Address(RVA = "0x9FA950", Offset = "0x9F9D50", VA = "0x109FA950", Slot = "71")]
	public CameraEvent CLCBMNBNGNE()
	{
		return (CameraEvent)(-55);
	}

	// Token: 0x06001E2C RID: 7724 RVA: 0x000B84A0 File Offset: 0x000B66A0
	[Token(Token = "0x6001E2C")]
	[Address(RVA = "0xA004E0", Offset = "0x9FF8E0", VA = "0x10A004E0", Slot = "72")]
	public string OFMJIABOGIJ()
	{
		return "_ScreenResolution";
	}

	// Token: 0x06001E2D RID: 7725 RVA: 0x000B84B4 File Offset: 0x000B66B4
	[Token(Token = "0x6001E2D")]
	[Address(RVA = "0xA00860", Offset = "0x9FFC60", VA = "0x10A00860", Slot = "73")]
	public string PJPKLBLNCMG()
	{
		return "Welcome back ";
	}

	// Token: 0x06001E2E RID: 7726 RVA: 0x000B84C8 File Offset: 0x000B66C8
	[Token(Token = "0x6001E2E")]
	[Address(RVA = "0x9FA2F0", Offset = "0x9F96F0", VA = "0x109FA2F0")]
	private void CLBKOHKLANI(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Builtin Debug Views");
		int aifgimghhji = BPIPHNKKBLF.BFGLEBFDJIN.AIFGIMGHHJI;
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int fglpoicblel = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		int fedmeldojpm = BPIPHNKKBLF.BFGLEBFDJIN.FEDMELDOJPM;
		int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(fedmeldojpm, pixelWidth2, pixelHeight2, 0, (FilterMode)((ulong)1L));
		int fglpoicblel2 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice5 = renderTargetIdentifier4.m_DepthSlice;
		this.GIGDNFMEOLD();
		int pixelHeight3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int pixelWidth3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int edkghkkdhlb = BPIPHNKKBLF.BFGLEBFDJIN.EDKGHKKDHLB;
		Mesh <JFKILJDCHJB>k__BackingField = this.AGCGOACHIAJ.<JFKILJDCHJB>k__BackingField;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		float m2 = identity.m02;
		float m3 = identity.m03;
		int fglpoicblel3 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice6 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice7 = renderTargetIdentifier6.m_DepthSlice;
	}

	// Token: 0x06001E2F RID: 7727 RVA: 0x000B8634 File Offset: 0x000B6834
	[Token(Token = "0x6001E2F")]
	[Address(RVA = "0x9F8CD0", Offset = "0x9F80D0", VA = "0x109F8CD0", Slot = "74")]
	public void JCLDPOFBBDK()
	{
		BPIPHNKKBLF.EICINBFBDDI agcgoachiaj = this.AGCGOACHIAJ;
		if (agcgoachiaj != 0)
		{
			agcgoachiaj.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}
		this.AGCGOACHIAJ = (ulong)0L;
	}

	// Token: 0x06001E30 RID: 7728 RVA: 0x000B8660 File Offset: 0x000B6860
	[Token(Token = "0x6001E30")]
	[Address(RVA = "0xA005F0", Offset = "0x9FF9F0", VA = "0x10A005F0", Slot = "75")]
	public bool OOADILCPGMO()
	{
		throw new NullReferenceException();
	}

	// Token: 0x06001E31 RID: 7729 RVA: 0x000B8674 File Offset: 0x000B6874
	[Token(Token = "0x6001E31")]
	[Address(RVA = "0x9FB490", Offset = "0x9FA890", VA = "0x109FB490")]
	private void DLBFEPMLLCI(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("SOLDIER HELMET");
		int aifgimghhji = BPIPHNKKBLF.BFGLEBFDJIN.AIFGIMGHHJI;
		int pixelWidth = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, pixelWidth, pixelHeight, 1, (FilterMode)((ulong)1L));
		int fglpoicblel = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice;
		int depthSlice2 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice3 = renderTargetIdentifier2.m_DepthSlice;
		int fedmeldojpm = BPIPHNKKBLF.BFGLEBFDJIN.FEDMELDOJPM;
		int pixelWidth2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int pixelHeight2 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(fedmeldojpm, pixelWidth2, pixelHeight2, 1, (FilterMode)((ulong)0L));
		int fglpoicblel2 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice5 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(aifgimghhji);
		this.EDGAIJGHBJA();
		int pixelHeight3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelHeight;
		int pixelWidth3 = this.DBFCEBFAMAF.PENOLHJOHED.pixelWidth;
		int edkghkkdhlb = BPIPHNKKBLF.BFGLEBFDJIN.EDKGHKKDHLB;
		Mesh <JFKILJDCHJB>k__BackingField = this.AGCGOACHIAJ.<JFKILJDCHJB>k__BackingField;
		Matrix4x4 identity = Matrix4x4.identity;
		float m = identity.m01;
		float m2 = identity.m02;
		float m3 = identity.m03;
		int fglpoicblel3 = BPIPHNKKBLF.BFGLEBFDJIN.FGLPOICBLEL;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice6 = renderTargetIdentifier5.m_DepthSlice.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice7 = renderTargetIdentifier6.m_DepthSlice;
	}

	// Token: 0x06001E32 RID: 7730 RVA: 0x000B87F0 File Offset: 0x000B69F0
	[Token(Token = "0x6001E32")]
	[Address(RVA = "0x9FD900", Offset = "0x9FCD00", VA = "0x109FD900", Slot = "76")]
	public string HEIDNLBHPCK()
	{
		return "Command RequestActorObject called on client.";
	}

	// Token: 0x06001E33 RID: 7731 RVA: 0x000B8804 File Offset: 0x000B6A04
	[Token(Token = "0x6001E33")]
	[Address(RVA = "0xA00450", Offset = "0x9FF850", VA = "0x10A00450", Slot = "77")]
	public string ODCJJDKMMBB()
	{
		return "FOG_EXP";
	}

	// Token: 0x06001E34 RID: 7732 RVA: 0x000B8818 File Offset: 0x000B6A18
	[Token(Token = "0x6001E34")]
	[Address(RVA = "0xA00770", Offset = "0x9FFB70", VA = "0x10A00770", Slot = "78")]
	public DepthTextureMode PAMMLFCBFFB()
	{
		if (this == 0 || this == 0 || this == 0)
		{
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001E35 RID: 7733 RVA: 0x000B8838 File Offset: 0x000B6A38
	[Token(Token = "0x6001E35")]
	[Address(RVA = "0x9FCDF0", Offset = "0x9FC1F0", VA = "0x109FCDF0", Slot = "79")]
	public void GJCLFKGFDCC(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_FXColor");
		RenderingPath actualRenderingPath = this.DBFCEBFAMAF.PENOLHJOHED.actualRenderingPath;
		if (actualRenderingPath == (RenderingPath)7)
		{
			material.EnableKeyword("NEWSID");
		}
		if (actualRenderingPath != (RenderingPath)7)
		{
			if (actualRenderingPath != (RenderingPath)7)
			{
				if (actualRenderingPath != (RenderingPath)7)
				{
					goto IL_57;
				}
				this.IOOABADILBO(IOJOAOAJMLA);
			}
			this.FGBCGCGHOJO(IOJOAOAJMLA);
		}
		this.FPLMJFJHMKG(IOJOAOAJMLA);
		IL_57:
		this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField = false;
	}

	// Token: 0x06001E36 RID: 7734 RVA: 0x000B88B0 File Offset: 0x000B6AB0
	[Token(Token = "0x6001E36")]
	[Address(RVA = "0x9FE2A0", Offset = "0x9FD6A0", VA = "0x109FE2A0", Slot = "80")]
	public bool HOEPJENIEMF()
	{
		throw new NullReferenceException();
	}

	// Token: 0x04000438 RID: 1080
	[Token(Token = "0x4000438")]
	private const string OILBLNILALA = "Hidden/Post FX/Builtin Debug Views";

	// Token: 0x04000439 RID: 1081
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000439")]
	private BPIPHNKKBLF.EICINBFBDDI AGCGOACHIAJ;

	// Token: 0x0200009E RID: 158
	[Token(Token = "0x200009E")]
	private static class BFGLEBFDJIN
	{
		// Token: 0x06001E37 RID: 7735 RVA: 0x000B88C4 File Offset: 0x000B6AC4
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001E37")]
		[Address(RVA = "0x9F8C00", Offset = "0x9F8000", VA = "0x109F8C00")]
		static BFGLEBFDJIN()
		{
		}

		// Token: 0x0400043A RID: 1082
		[Token(Token = "0x400043A")]
		internal static readonly int AJKHJFNFOLO = Shader.PropertyToID("_DepthScale");

		// Token: 0x0400043B RID: 1083
		[Token(Token = "0x400043B")]
		internal static readonly int AIFGIMGHHJI = Shader.PropertyToID("_TempRT");

		// Token: 0x0400043C RID: 1084
		[Token(Token = "0x400043C")]
		internal static readonly int IJGDKMMHBBM = Shader.PropertyToID("_Opacity");

		// Token: 0x0400043D RID: 1085
		[Token(Token = "0x400043D")]
		internal static readonly int FGLPOICBLEL = Shader.PropertyToID("_MainTex");

		// Token: 0x0400043E RID: 1086
		[Token(Token = "0x400043E")]
		internal static readonly int FEDMELDOJPM = Shader.PropertyToID("_TempRT2");

		// Token: 0x0400043F RID: 1087
		[Token(Token = "0x400043F")]
		internal static readonly int HJJNCEEDEEJ = Shader.PropertyToID("_Amplitude");

		// Token: 0x04000440 RID: 1088
		[Token(Token = "0x4000440")]
		internal static readonly int EDKGHKKDHLB = Shader.PropertyToID("_Scale");
	}

	// Token: 0x0200009F RID: 159
	[Token(Token = "0x200009F")]
	private enum NBEKDFKNALC
	{
		// Token: 0x04000442 RID: 1090
		[Token(Token = "0x4000442")]
		Depth,
		// Token: 0x04000443 RID: 1091
		[Token(Token = "0x4000443")]
		Normals,
		// Token: 0x04000444 RID: 1092
		[Token(Token = "0x4000444")]
		MovecOpacity,
		// Token: 0x04000445 RID: 1093
		[Token(Token = "0x4000445")]
		MovecImaging,
		// Token: 0x04000446 RID: 1094
		[Token(Token = "0x4000446")]
		MovecArrows
	}

	// Token: 0x020000A0 RID: 160
	[Token(Token = "0x20000A0")]
	private class EICINBFBDDI
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x000B893C File Offset: 0x000B6B3C
		// (set) Token: 0x06001E43 RID: 7747 RVA: 0x000B8C10 File Offset: 0x000B6E10
		[Token(Token = "0x1700004E")]
		public Mesh JILOGJPOJJH
		{
			[Token(Token = "0x6001E38")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return this.<JFKILJDCHJB>k__BackingField;
			}
			[Token(Token = "0x6001E43")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			private set
			{
				this.<JFKILJDCHJB>k__BackingField = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x000B8950 File Offset: 0x000B6B50
		// (set) Token: 0x06001E41 RID: 7745 RVA: 0x000B8BE8 File Offset: 0x000B6DE8
		[Token(Token = "0x1700004F")]
		public int PAGKKMKEHCC
		{
			[Token(Token = "0x6001E39")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return this.<JBLNPOCIAHE>k__BackingField;
			}
			[Token(Token = "0x6001E41")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			private set
			{
				this.<JBLNPOCIAHE>k__BackingField = value;
			}
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x000B8964 File Offset: 0x000B6B64
		[Token(Token = "0x6001E3A")]
		[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
		private void FNFLLOGOOCJ(int JEHJNPJOLCO)
		{
			this.<JBLNPOCIAHE>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x000B8978 File Offset: 0x000B6B78
		[Token(Token = "0x6001E3B")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EICINBFBDDI()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000B898C File Offset: 0x000B6B8C
		[Token(Token = "0x6001E3C")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		private void IIEFHDDHINO(Mesh JEHJNPJOLCO)
		{
			this.<JFKILJDCHJB>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x000B89A0 File Offset: 0x000B6BA0
		[Token(Token = "0x6001E3D")]
		[Address(RVA = "0xA0B680", Offset = "0xA0AA80", VA = "0x10A0B680")]
		public void LNBFJCFDJLA(int HIOBKEMGIID, int NFIBIDENHPB)
		{
			Vector3[] array = new Vector3[2];
			array[2] = array;
			ulong num2;
			ulong num = num2;
			array[5] = num;
			array[20] = num;
			array[26] = num;
			array[5] = num;
			if (array.Length > 4)
			{
				array[14] = num;
				int num3 = HIOBKEMGIID * NFIBIDENHPB;
				List<Vector3> vertices = new List(num3);
				List<Vector2> list = new List(num3);
				if (NFIBIDENHPB > 1)
				{
					while (HIOBKEMGIID <= 0)
					{
					}
				}
				int[] array2 = new int[num3];
				uint num4;
				if (num3 > (int)num4)
				{
					if (num4 >= (uint)array2.Length)
					{
						goto IL_FC;
					}
					array2[1] = (int)num4;
					num4 += (uint)1;
				}
				Mesh mesh = new Mesh
				{
					hideFlags = (HideFlags)((ulong)-71L)
				};
				mesh.SetVertices(vertices);
				mesh.SetUVs(1, list);
				mesh.SetIndices(array2, (MeshTopology)((ulong)4L), 0);
				mesh.UploadMeshData(false);
				return;
			}
			IL_FC:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000B8AB0 File Offset: 0x000B6CB0
		[Token(Token = "0x6001E3E")]
		[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
		private void MPCIICPELJM(int JEHJNPJOLCO)
		{
			this.<PCPDINILMNJ>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x000B8AC4 File Offset: 0x000B6CC4
		[Token(Token = "0x6001E3F")]
		[Address(RVA = "0xA0BA70", Offset = "0xA0AE70", VA = "0x10A0BA70")]
		public void PDOPEIOJOBJ(int HIOBKEMGIID, int NFIBIDENHPB)
		{
			Vector3[] array = new Vector3[6];
			ulong num2;
			ulong num = num2;
			array[2] = num;
			array[5] = num;
			array[8] = num;
			array[11] = num;
			array[14] = num;
			if (array.Length > 5)
			{
				array[17] = num;
				array += array;
				int num3 = 0;
				if (NFIBIDENHPB > 0)
				{
					if (HIOBKEMGIID > 0)
					{
						throw new IndexOutOfRangeException();
					}
					num3++;
				}
				int[] array2 = new int[array];
				Vector3[] array3 = array;
				int num4 = 0;
				if (array3 > 0)
				{
					if (num4 >= array2.Length)
					{
						goto IL_FD;
					}
					array2[0] = num4;
					num4++;
				}
				List<Vector3> vertices;
				new Mesh
				{
					hideFlags = (HideFlags)((ulong)52L)
				}.SetVertices(vertices);
				return;
			}
			IL_FD:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x000B8BD4 File Offset: 0x000B6DD4
		[Token(Token = "0x6001E40")]
		[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
		private void MMJMCDHACLB(int JEHJNPJOLCO)
		{
			this.<JBLNPOCIAHE>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x000B8BFC File Offset: 0x000B6DFC
		[Token(Token = "0x6001E42")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		private void INJFNPDKFGP(Mesh JEHJNPJOLCO)
		{
			this.<JFKILJDCHJB>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000B8C24 File Offset: 0x000B6E24
		[Token(Token = "0x6001E44")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
		public int FBAHDLCMJGA()
		{
			return this.<JBLNPOCIAHE>k__BackingField;
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x000B8C38 File Offset: 0x000B6E38
		[Token(Token = "0x6001E45")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		private void IENCKBLOIJM(Mesh JEHJNPJOLCO)
		{
			this.<JFKILJDCHJB>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x000B8C4C File Offset: 0x000B6E4C
		[Token(Token = "0x6001E46")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
		public int FHGNNKMFKNA()
		{
			return this.<JBLNPOCIAHE>k__BackingField;
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000B8C60 File Offset: 0x000B6E60
		[Token(Token = "0x6001E47")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
		public int NIOGPCMEBMP()
		{
			return this.<PCPDINILMNJ>k__BackingField;
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x000B8C74 File Offset: 0x000B6E74
		[Token(Token = "0x6001E48")]
		[Address(RVA = "0xA0B660", Offset = "0xA0AA60", VA = "0x10A0B660")]
		public void ABHOAPFLPFD()
		{
			this.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000B8C8C File Offset: 0x000B6E8C
		[Token(Token = "0x6001E49")]
		[Address(RVA = "0xA0B660", Offset = "0xA0AA60", VA = "0x10A0B660")]
		public void HDLDKCALLOO()
		{
			this.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000B8CA4 File Offset: 0x000B6EA4
		[Token(Token = "0x6001E4A")]
		[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
		private void DBJGKMOICJJ(int JEHJNPJOLCO)
		{
			this.<PCPDINILMNJ>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x000B8CCC File Offset: 0x000B6ECC
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x000B8CB8 File Offset: 0x000B6EB8
		[Token(Token = "0x17000050")]
		public int NDDMCGMOPLE
		{
			[Token(Token = "0x6001E4C")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return this.<PCPDINILMNJ>k__BackingField;
			}
			[Token(Token = "0x6001E4B")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			private set
			{
				this.<PCPDINILMNJ>k__BackingField = value;
			}
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000B8CE0 File Offset: 0x000B6EE0
		[Token(Token = "0x6001E4D")]
		[Address(RVA = "0xA0B660", Offset = "0xA0AA60", VA = "0x10A0B660")]
		public void LFCABKGCGFO()
		{
			this.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000B8CF8 File Offset: 0x000B6EF8
		[Token(Token = "0x6001E4E")]
		[Address(RVA = "0xA0B660", Offset = "0xA0AA60", VA = "0x10A0B660")]
		public void FLEMMIJLIOG()
		{
			this.<JFKILJDCHJB>k__BackingField = (ulong)0L;
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x000B8D10 File Offset: 0x000B6F10
		[Token(Token = "0x6001E4F")]
		[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
		private void PNACBJECBMC(int JEHJNPJOLCO)
		{
			this.<PCPDINILMNJ>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x04000447 RID: 1095
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000447")]
		[CompilerGenerated]
		private Mesh <JFKILJDCHJB>k__BackingField;

		// Token: 0x04000448 RID: 1096
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000448")]
		[CompilerGenerated]
		private int <JBLNPOCIAHE>k__BackingField;

		// Token: 0x04000449 RID: 1097
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000449")]
		[CompilerGenerated]
		private int <PCPDINILMNJ>k__BackingField;
	}
}
