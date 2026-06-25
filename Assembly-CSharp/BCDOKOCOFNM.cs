using System;
using Cpp2IlInjected;
using HorizonBasedAmbientOcclusion;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityEngine.Rendering;

// Token: 0x020000AB RID: 171
[Token(Token = "0x20000AB")]
public sealed class BCDOKOCOFNM : BDEMFHAJHNH<FogModel>
{
	// Token: 0x06001F95 RID: 8085 RVA: 0x000C0474 File Offset: 0x000BE674
	[Token(Token = "0x6001F95")]
	[Address(RVA = "0xDB7390", Offset = "0xDB6790", VA = "0x10DB7390", Slot = "13")]
	public bool FNNLCNMAEPB()
	{
		return !this.DBFCEBFAMAF.ACBEEAIIOGB() || !RenderSettings.fog || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x000C04B0 File Offset: 0x000BE6B0
	[Token(Token = "0x6001F96")]
	[Address(RVA = "0xDB9C00", Offset = "0xDB9000", VA = "0x10DB9C00", Slot = "14")]
	public string KKNBCJHGPBD()
	{
		return "System.Void Actor::RequestDeathOrRespawn(System.Boolean)";
	}

	// Token: 0x06001F97 RID: 8087 RVA: 0x000C04C4 File Offset: 0x000BE6C4
	[Token(Token = "0x6001F97")]
	[Address(RVA = "0x244BF0", Offset = "0x243FF0", VA = "0x10244BF0", Slot = "15")]
	public CameraEvent NPNFHJFHNJC()
	{
		return (CameraEvent)61;
	}

	// Token: 0x06001F98 RID: 8088 RVA: 0x000C04D4 File Offset: 0x000BE6D4
	[Token(Token = "0x6001F98")]
	[Address(RVA = "0xDB72D0", Offset = "0xDB66D0", VA = "0x10DB72D0", Slot = "16")]
	public string FGBPDCFAEEM()
	{
		return "CharLight";
	}

	// Token: 0x06001F99 RID: 8089 RVA: 0x000C04E8 File Offset: 0x000BE6E8
	[Token(Token = "0x6001F99")]
	[Address(RVA = "0xDBBD50", Offset = "0xDBB150", VA = "0x10DBBD50", Slot = "17")]
	public void PIBFKIDKAKF(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Command SpawnSandboxAI called on client.");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("_LIGHTING_ON");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001F9A RID: 8090 RVA: 0x000C05F4 File Offset: 0x000BE7F4
	[Token(Token = "0x6001F9A")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "18")]
	public DepthTextureMode MMBDIBGIHOM()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001F9B RID: 8091 RVA: 0x000C0604 File Offset: 0x000BE804
	[Token(Token = "0x6001F9B")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "19")]
	public DepthTextureMode KAJHPFOOJJD()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x000C0614 File Offset: 0x000BE814
	[Token(Token = "0x6001F9C")]
	[Address(RVA = "0xDB42B0", Offset = "0xDB36B0", VA = "0x10DB42B0", Slot = "12")]
	public override void AFDNNAIDCFJ(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Fog");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int width = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("FOG_LINEAR");
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		width = num;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 24, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x000C073C File Offset: 0x000BE93C
	[Token(Token = "0x6001F9D")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "20")]
	public DepthTextureMode OMFAHOKCHIJ()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001F9E RID: 8094 RVA: 0x000C074C File Offset: 0x000BE94C
	[Token(Token = "0x6001F9E")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "21")]
	public DepthTextureMode ENJMGIAALEN()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001F9F RID: 8095 RVA: 0x000C075C File Offset: 0x000BE95C
	[Token(Token = "0x6001F9F")]
	[Address(RVA = "0xDBA610", Offset = "0xDB9A10", VA = "0x10DBA610", Slot = "22")]
	public void MJIKALECAAB(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Player");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("_Value");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FA0 RID: 8096 RVA: 0x000C0868 File Offset: 0x000BEA68
	[Token(Token = "0x6001FA0")]
	[Address(RVA = "0xDB9C30", Offset = "0xDB9030", VA = "0x10DB9C30", Slot = "23")]
	public bool KLFOBLABEKA()
	{
		return !this.DBFCEBFAMAF.IMHPKKCLKFJ || !RenderSettings.fog || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FA1 RID: 8097 RVA: 0x000C08A4 File Offset: 0x000BEAA4
	[Token(Token = "0x6001FA1")]
	[Address(RVA = "0xDB9DC0", Offset = "0xDB91C0", VA = "0x10DB9DC0", Slot = "24")]
	public CameraEvent LIINPENPJOF()
	{
		return (CameraEvent)(-126);
	}

	// Token: 0x06001FA2 RID: 8098 RVA: 0x000C08B4 File Offset: 0x000BEAB4
	[Token(Token = "0x6001FA2")]
	[Address(RVA = "0xDB9D80", Offset = "0xDB9180", VA = "0x10DB9D80", Slot = "25")]
	public CameraEvent LECIKCENBGG()
	{
		return (CameraEvent)(-58);
	}

	// Token: 0x06001FA3 RID: 8099 RVA: 0x000C08C4 File Offset: 0x000BEAC4
	[Token(Token = "0x6001FA3")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "26")]
	public DepthTextureMode NJCHMEHAHBI()
	{
	}

	// Token: 0x06001FA4 RID: 8100 RVA: 0x000C08D4 File Offset: 0x000BEAD4
	[Token(Token = "0x6001FA4")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "27")]
	public DepthTextureMode HMIOKLEGLED()
	{
	}

	// Token: 0x06001FA5 RID: 8101 RVA: 0x000C08E4 File Offset: 0x000BEAE4
	[Token(Token = "0x6001FA5")]
	[Address(RVA = "0xDB9360", Offset = "0xDB8760", VA = "0x10DB9360", Slot = "28")]
	public string JKBENFNJDFH()
	{
		return "FurColorB";
	}

	// Token: 0x06001FA6 RID: 8102 RVA: 0x000C08F8 File Offset: 0x000BEAF8
	[Token(Token = "0x6001FA6")]
	[Address(RVA = "0xDB9CB0", Offset = "0xDB90B0", VA = "0x10DB9CB0", Slot = "29")]
	public string KLHJCNLLKOA()
	{
		return "Disconnected from relay!";
	}

	// Token: 0x06001FA7 RID: 8103 RVA: 0x000C090C File Offset: 0x000BEB0C
	[Token(Token = "0x6001FA7")]
	[Address(RVA = "0xDB6BA0", Offset = "0xDB5FA0", VA = "0x10DB6BA0", Slot = "30")]
	public void FEFAECLKLAK(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Command RequestAttack called on client.");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("_Red_C");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 2, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FA8 RID: 8104 RVA: 0x000C0A2C File Offset: 0x000BEC2C
	[Token(Token = "0x6001FA8")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "31")]
	public DepthTextureMode LLMOJKFOLGB()
	{
	}

	// Token: 0x06001FA9 RID: 8105 RVA: 0x000C0A3C File Offset: 0x000BEC3C
	[Token(Token = "0x6001FA9")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "32")]
	public DepthTextureMode EBAFIBGOALM()
	{
	}

	// Token: 0x06001FAA RID: 8106 RVA: 0x000C0A4C File Offset: 0x000BEC4C
	[Token(Token = "0x6001FAA")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "33")]
	public DepthTextureMode BKLGGHFBHDM()
	{
	}

	// Token: 0x06001FAB RID: 8107 RVA: 0x000C0A5C File Offset: 0x000BEC5C
	[Token(Token = "0x6001FAB")]
	[Address(RVA = "0xDBB1C0", Offset = "0xDBA5C0", VA = "0x10DBB1C0", Slot = "34")]
	public CameraEvent NEHHFGCFILD()
	{
		return (CameraEvent)90;
	}

	// Token: 0x06001FAC RID: 8108 RVA: 0x000C0A6C File Offset: 0x000BEC6C
	[Token(Token = "0x6001FAC")]
	[Address(RVA = "0xDBA5B0", Offset = "0xDB99B0", VA = "0x10DBA5B0", Slot = "35")]
	public string MGHGPFECMHI()
	{
		return "FactoryTempTexture";
	}

	// Token: 0x06001FAD RID: 8109 RVA: 0x000C0A80 File Offset: 0x000BEC80
	[Token(Token = "0x6001FAD")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "36")]
	public DepthTextureMode IDGMPNBIALL()
	{
	}

	// Token: 0x06001FAE RID: 8110 RVA: 0x000C0A90 File Offset: 0x000BEC90
	[Token(Token = "0x6001FAE")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "37")]
	public DepthTextureMode LDGAEDGFCIJ()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FAF RID: 8111 RVA: 0x000C0AA0 File Offset: 0x000BECA0
	[Token(Token = "0x6001FAF")]
	[Address(RVA = "0xDB8FC0", Offset = "0xDB83C0", VA = "0x10DB8FC0", Slot = "38")]
	public void JJKGAHCBDBH(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Command RequestMovement called on client.");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("_BlurScale");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, -19, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FB0 RID: 8112 RVA: 0x000C0BC0 File Offset: 0x000BEDC0
	[Token(Token = "0x6001FB0")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
	public override DepthTextureMode DHIHAAGINEO()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FB1 RID: 8113 RVA: 0x000C0BD0 File Offset: 0x000BEDD0
	[Token(Token = "0x6001FB1")]
	[Address(RVA = "0xDB8210", Offset = "0xDB7610", VA = "0x10DB8210", Slot = "39")]
	public string HPJHADKBJFK()
	{
		return "_AutoExposure";
	}

	// Token: 0x06001FB2 RID: 8114 RVA: 0x000C0BE4 File Offset: 0x000BEDE4
	[Token(Token = "0x6001FB2")]
	[Address(RVA = "0xDB5380", Offset = "0xDB4780", VA = "0x10DB5380", Slot = "40")]
	public CameraEvent BIMGLOEOKDG()
	{
		return (CameraEvent)97;
	}

	// Token: 0x06001FB3 RID: 8115 RVA: 0x000C0BF4 File Offset: 0x000BEDF4
	[Token(Token = "0x6001FB3")]
	[Address(RVA = "0xDB5870", Offset = "0xDB4C70", VA = "0x10DB5870", Slot = "41")]
	public string CMNJHKMNDGK()
	{
		return "MRTBlending";
	}

	// Token: 0x06001FB4 RID: 8116 RVA: 0x000C0C08 File Offset: 0x000BEE08
	[Token(Token = "0x6001FB4")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "42")]
	public DepthTextureMode GGOPLDIPLEL()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FB5 RID: 8117 RVA: 0x000C0C18 File Offset: 0x000BEE18
	[Token(Token = "0x6001FB5")]
	[Address(RVA = "0xDB57E0", Offset = "0xDB4BE0", VA = "0x10DB57E0", Slot = "43")]
	public bool CECJAJDJMEA()
	{
		if (this.DBFCEBFAMAF.OOAKEFNAODE() && RenderSettings.fog)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001FB6 RID: 8118 RVA: 0x000C0C54 File Offset: 0x000BEE54
	[Token(Token = "0x6001FB6")]
	[Address(RVA = "0xDB7D80", Offset = "0xDB7180", VA = "0x10DB7D80", Slot = "44")]
	public string HEIDNLBHPCK()
	{
		return "Location";
	}

	// Token: 0x06001FB7 RID: 8119 RVA: 0x000C0C68 File Offset: 0x000BEE68
	[Token(Token = "0x6001FB7")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "45")]
	public DepthTextureMode CENGABPFCCA()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FB8 RID: 8120 RVA: 0x000C0C78 File Offset: 0x000BEE78
	[Token(Token = "0x6001FB8")]
	[Address(RVA = "0xDBAD60", Offset = "0xDBA160", VA = "0x10DBAD60", Slot = "46")]
	public string MNKJNCCNLOJ()
	{
		return "FurColorB";
	}

	// Token: 0x06001FB9 RID: 8121 RVA: 0x000C0C8C File Offset: 0x000BEE8C
	[Token(Token = "0x6001FB9")]
	[Address(RVA = "0xDB9390", Offset = "0xDB8790", VA = "0x10DB9390", Slot = "47")]
	public CameraEvent JLFEPNJHLMP()
	{
		return (CameraEvent)(-12);
	}

	// Token: 0x06001FBA RID: 8122 RVA: 0x000C0C9C File Offset: 0x000BEE9C
	[Token(Token = "0x6001FBA")]
	[Address(RVA = "0xDB4B70", Offset = "0xDB3F70", VA = "0x10DB4B70", Slot = "48")]
	public string ANHNIAKFEJI()
	{
		return "Command RequestMessage called on client.";
	}

	// Token: 0x06001FBB RID: 8123 RVA: 0x000C0CB0 File Offset: 0x000BEEB0
	[Token(Token = "0x6001FBB")]
	[Address(RVA = "0x453170", Offset = "0x452570", VA = "0x10453170", Slot = "49")]
	public CameraEvent MCEJJNACEKC()
	{
		return (CameraEvent)51;
	}

	// Token: 0x06001FBC RID: 8124 RVA: 0x000C0CC0 File Offset: 0x000BEEC0
	[Token(Token = "0x6001FBC")]
	[Address(RVA = "0xDB9CE0", Offset = "0xDB90E0", VA = "0x10DB9CE0", Slot = "50")]
	public CameraEvent PNHNFEJMMOO()
	{
		return (CameraEvent)(-86);
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x06001FBD RID: 8125 RVA: 0x000C0CD0 File Offset: 0x000BEED0
	[Token(Token = "0x17000056")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x6001FBD")]
		[Address(RVA = "0xDB7300", Offset = "0xDB6700", VA = "0x10DB7300", Slot = "5")]
		get
		{
			if (this.DBFCEBFAMAF.IMHPKKCLKFJ && RenderSettings.fog)
			{
				return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
			}
			throw new NullReferenceException();
		}
	}

	// Token: 0x06001FBE RID: 8126 RVA: 0x000C0D0C File Offset: 0x000BEF0C
	[Token(Token = "0x6001FBE")]
	[Address(RVA = "0xDB8270", Offset = "0xDB7670", VA = "0x10DB8270", Slot = "51")]
	public void IFJCNGGOMBH(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_AO_TmpMip_");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("_FresnelColor");
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FBF RID: 8127 RVA: 0x000C0E18 File Offset: 0x000BF018
	[Token(Token = "0x6001FBF")]
	[Address(RVA = "0xDB6B10", Offset = "0xDB5F10", VA = "0x10DB6B10", Slot = "52")]
	public bool FAEMDLFGLAP()
	{
		if (this.DBFCEBFAMAF.OCGGAHLJODE() && RenderSettings.fog)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001FC0 RID: 8128 RVA: 0x000C0E54 File Offset: 0x000BF054
	[Token(Token = "0x6001FC0")]
	[Address(RVA = "0xDB9D00", Offset = "0xDB9100", VA = "0x10DB9D00", Slot = "53")]
	public bool LEBNCGECLAI()
	{
		if (this.DBFCEBFAMAF.IMHPKKCLKFJ && RenderSettings.fog)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001FC1 RID: 8129 RVA: 0x000C0E90 File Offset: 0x000BF090
	[Token(Token = "0x6001FC1")]
	[Address(RVA = "0xDBADC0", Offset = "0xDBA1C0", VA = "0x10DBADC0", Slot = "54")]
	public string NCMEEJPMPLE()
	{
		return "SWS_OpacityMask";
	}

	// Token: 0x06001FC2 RID: 8130 RVA: 0x000C0EA4 File Offset: 0x000BF0A4
	[Token(Token = "0x6001FC2")]
	[Address(RVA = "0x3FB360", Offset = "0x3FA760", VA = "0x103FB360", Slot = "55")]
	public CameraEvent FCHCNCHOEKA()
	{
		return CameraEvent.BeforeForwardOpaque;
	}

	// Token: 0x06001FC3 RID: 8131 RVA: 0x000C0EB4 File Offset: 0x000BF0B4
	[Token(Token = "0x6001FC3")]
	[Address(RVA = "0xDB93B0", Offset = "0xDB87B0", VA = "0x10DB93B0", Slot = "56")]
	public bool JMHHEFNGPII()
	{
		return !this.DBFCEBFAMAF.ACBEEAIIOGB() || !RenderSettings.fog || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FC4 RID: 8132 RVA: 0x000C0EF0 File Offset: 0x000BF0F0
	[Token(Token = "0x6001FC4")]
	[Address(RVA = "0x81C890", Offset = "0x81BC90", VA = "0x1081C890", Slot = "57")]
	public CameraEvent CFAAJBLHOKB()
	{
		return (CameraEvent)39;
	}

	// Token: 0x06001FC5 RID: 8133 RVA: 0x000C0F00 File Offset: 0x000BF100
	[Token(Token = "0x6001FC5")]
	[Address(RVA = "0xDB7E60", Offset = "0xDB7260", VA = "0x10DB7E60", Slot = "58")]
	public void HKJHBNGJHEN(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("TargetRPC SendActorObject called on server.");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("LOBBY - ");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FC6 RID: 8134 RVA: 0x000C100C File Offset: 0x000BF20C
	[Token(Token = "0x6001FC6")]
	[Address(RVA = "0xDB7E30", Offset = "0xDB7230", VA = "0x10DB7E30", Slot = "59")]
	public string HJMCJIPDADO()
	{
		return "Mechanics";
	}

	// Token: 0x06001FC7 RID: 8135 RVA: 0x000C1020 File Offset: 0x000BF220
	[Token(Token = "0x6001FC7")]
	[Address(RVA = "0xDB5350", Offset = "0xDB4750", VA = "0x10DB5350", Slot = "60")]
	public string BDPIPPBNBBJ()
	{
		return "Command SetTeamID called on client.";
	}

	// Token: 0x06001FC8 RID: 8136 RVA: 0x000C1034 File Offset: 0x000BF234
	[Token(Token = "0x6001FC8")]
	[Address(RVA = "0xDB9860", Offset = "0xDB8C60", VA = "0x10DB9860", Slot = "61")]
	public void KHCCNNKPEGH(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("_SunHalo");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("FOG_OFF");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 32, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FC9 RID: 8137 RVA: 0x000C1154 File Offset: 0x000BF354
	[Token(Token = "0x6001FC9")]
	[Address(RVA = "0xDB4AF0", Offset = "0xDB3EF0", VA = "0x10DB4AF0", Slot = "62")]
	public bool AJJJAJMCIBN()
	{
		return !this.DBFCEBFAMAF.OOAKEFNAODE() || !RenderSettings.fog || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FCA RID: 8138 RVA: 0x000C1190 File Offset: 0x000BF390
	[Token(Token = "0x6001FCA")]
	[Address(RVA = "0xDBAE20", Offset = "0xDBA220", VA = "0x10DBAE20", Slot = "63")]
	public void NEGENJIPMLP(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Text");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("SWS_IntersectionMask");
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 56, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FCB RID: 8139 RVA: 0x000C12B0 File Offset: 0x000BF4B0
	[Token(Token = "0x6001FCB")]
	[Address(RVA = "0x244960", Offset = "0x243D60", VA = "0x10244960", Slot = "64")]
	public CameraEvent HDPIFKOJMPJ()
	{
		return (CameraEvent)(-53);
	}

	// Token: 0x06001FCC RID: 8140 RVA: 0x000C12C0 File Offset: 0x000BF4C0
	[Token(Token = "0x6001FCC")]
	[Address(RVA = "0xDB81F0", Offset = "0xDB75F0", VA = "0x10DB81F0", Slot = "65")]
	public CameraEvent HKLNKFCCMEC()
	{
		return (CameraEvent)65;
	}

	// Token: 0x06001FCD RID: 8141 RVA: 0x000C12D0 File Offset: 0x000BF4D0
	[Token(Token = "0x6001FCD")]
	[Address(RVA = "0xDB8240", Offset = "0xDB7640", VA = "0x10DB8240", Slot = "66")]
	public string IAECJIFECJG()
	{
		return "Refraction Camera ";
	}

	// Token: 0x06001FCE RID: 8142 RVA: 0x000C12E4 File Offset: 0x000BF4E4
	[Token(Token = "0x6001FCE")]
	[Address(RVA = "0xDB6760", Offset = "0xDB5B60", VA = "0x10DB6760", Slot = "67")]
	public CameraEvent EKHFMNANIKK()
	{
		return (CameraEvent)(-84);
	}

	// Token: 0x06001FCF RID: 8143 RVA: 0x000C12F4 File Offset: 0x000BF4F4
	[Token(Token = "0x6001FCF")]
	[Address(RVA = "0xDBA500", Offset = "0xDB9900", VA = "0x10DBA500", Slot = "68")]
	public bool MBBPNECBICI()
	{
		return !this.DBFCEBFAMAF.OOAKEFNAODE() || !RenderSettings.fog || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FD0 RID: 8144 RVA: 0x000C1330 File Offset: 0x000BF530
	[Token(Token = "0x6001FD0")]
	[Address(RVA = "0x40AF90", Offset = "0x40A390", VA = "0x1040AF90", Slot = "10")]
	public override CameraEvent LPEIJJPAAPP()
	{
		return CameraEvent.AfterImageEffectsOpaque;
	}

	// Token: 0x06001FD1 RID: 8145 RVA: 0x000C1340 File Offset: 0x000BF540
	[Token(Token = "0x6001FD1")]
	[Address(RVA = "0xDB8F40", Offset = "0xDB8340", VA = "0x10DB8F40", Slot = "69")]
	public bool JJDHMFMKIPN()
	{
		if (this.DBFCEBFAMAF.LAFGDJHEHPA() && RenderSettings.fog)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001FD2 RID: 8146 RVA: 0x000C137C File Offset: 0x000BF57C
	[Token(Token = "0x6001FD2")]
	[Address(RVA = "0xDB5440", Offset = "0xDB4840", VA = "0x10DB5440", Slot = "70")]
	public void CBACJELECAL(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("|");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("_Histogram");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 0, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FD3 RID: 8147 RVA: 0x000C149C File Offset: 0x000BF69C
	[Token(Token = "0x6001FD3")]
	[Address(RVA = "0xDB4650", Offset = "0xDB3A50", VA = "0x10DB4650", Slot = "71")]
	public bool AGOGKJBALDP()
	{
		return !this.DBFCEBFAMAF.OJDLKNAANPO() || !RenderSettings.fog || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FD4 RID: 8148 RVA: 0x000C14D8 File Offset: 0x000BF6D8
	[Token(Token = "0x6001FD4")]
	[Address(RVA = "0xDB8A90", Offset = "0xDB7E90", VA = "0x10DB8A90", Slot = "72")]
	public CameraEvent INGFFHNEDON()
	{
		return (CameraEvent)103;
	}

	// Token: 0x06001FD5 RID: 8149 RVA: 0x000C14E8 File Offset: 0x000BF6E8
	[Token(Token = "0x6001FD5")]
	[Address(RVA = "0xDBB1D0", Offset = "0xDBA5D0", VA = "0x10DBB1D0", Slot = "73")]
	public string NJGIEIAPCHK()
	{
		return "l";
	}

	// Token: 0x06001FD6 RID: 8150 RVA: 0x000C14FC File Offset: 0x000BF6FC
	[Token(Token = "0x6001FD6")]
	[Address(RVA = "0xDB8680", Offset = "0xDB7A80", VA = "0x10DB8680", Slot = "74")]
	public bool IKFBIDDDKKK()
	{
		return !this.DBFCEBFAMAF.OCGGAHLJODE() || !RenderSettings.fog || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FD7 RID: 8151 RVA: 0x000C1538 File Offset: 0x000BF738
	[Token(Token = "0x6001FD7")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "75")]
	public DepthTextureMode FPIKBMLILIL()
	{
	}

	// Token: 0x06001FD8 RID: 8152 RVA: 0x000C1548 File Offset: 0x000BF748
	[Token(Token = "0x6001FD8")]
	[Address(RVA = "0xDB4BA0", Offset = "0xDB3FA0", VA = "0x10DB4BA0", Slot = "76")]
	public void AOBMGDFFJJF(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_BloomLayerZBias");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("BLOOM");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FD9 RID: 8153 RVA: 0x000C1654 File Offset: 0x000BF854
	[Token(Token = "0x6001FD9")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "77")]
	public DepthTextureMode JFCIOPPHAND()
	{
	}

	// Token: 0x06001FDA RID: 8154 RVA: 0x000C1664 File Offset: 0x000BF864
	[Token(Token = "0x6001FDA")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "78")]
	public DepthTextureMode CBEJFFKLOCC()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FDB RID: 8155 RVA: 0x000C1674 File Offset: 0x000BF874
	[Token(Token = "0x6001FDB")]
	[Address(RVA = "0xDB46D0", Offset = "0xDB3AD0", VA = "0x10DB46D0", Slot = "79")]
	public bool AIBCEBOIIAG()
	{
		return !this.DBFCEBFAMAF.OJDLKNAANPO() || !RenderSettings.fog || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FDC RID: 8156 RVA: 0x000C16B0 File Offset: 0x000BF8B0
	[Token(Token = "0x6001FDC")]
	[Address(RVA = "0x822B80", Offset = "0x821F80", VA = "0x10822B80", Slot = "80")]
	public CameraEvent DDBIMDIDFGC()
	{
		return (CameraEvent)33;
	}

	// Token: 0x06001FDD RID: 8157 RVA: 0x000C16C0 File Offset: 0x000BF8C0
	[Token(Token = "0x6001FDD")]
	[Address(RVA = "0xDB5C50", Offset = "0xDB5050", VA = "0x10DB5C50", Slot = "81")]
	public CameraEvent EAGGJBADFAN()
	{
		return (CameraEvent)(-26);
	}

	// Token: 0x06001FDE RID: 8158 RVA: 0x000C16D0 File Offset: 0x000BF8D0
	[Token(Token = "0x6001FDE")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "82")]
	public DepthTextureMode PMAKEKMGNPM()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FDF RID: 8159 RVA: 0x000C16E0 File Offset: 0x000BF8E0
	[Token(Token = "0x6001FDF")]
	[Address(RVA = "0xDBAD90", Offset = "0xDBA190", VA = "0x10DBAD90", Slot = "83")]
	public string MONHONJLOLH()
	{
		return "_MacroBlendDistance";
	}

	// Token: 0x06001FE0 RID: 8160 RVA: 0x000C16F4 File Offset: 0x000BF8F4
	[Token(Token = "0x6001FE0")]
	[Address(RVA = "0x8231A0", Offset = "0x8225A0", VA = "0x108231A0", Slot = "84")]
	public CameraEvent KHHLNHPNEHC()
	{
		return (CameraEvent)42;
	}

	// Token: 0x06001FE1 RID: 8161 RVA: 0x000C1704 File Offset: 0x000BF904
	[Token(Token = "0x6001FE1")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "85")]
	public DepthTextureMode KCDPHJIHMHH()
	{
	}

	// Token: 0x06001FE2 RID: 8162 RVA: 0x000C1714 File Offset: 0x000BF914
	[Token(Token = "0x6001FE2")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "86")]
	public DepthTextureMode OFIDMGAKCJI()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FE3 RID: 8163 RVA: 0x000C1724 File Offset: 0x000BF924
	[Token(Token = "0x6001FE3")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "87")]
	public DepthTextureMode NEELIOLOIBK()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FE4 RID: 8164 RVA: 0x000C1734 File Offset: 0x000BF934
	[Token(Token = "0x6001FE4")]
	[Address(RVA = "0x405030", Offset = "0x404430", VA = "0x10405030", Slot = "88")]
	public CameraEvent MBOMFIEDBLO()
	{
		return (CameraEvent)125;
	}

	// Token: 0x06001FE5 RID: 8165 RVA: 0x000C1744 File Offset: 0x000BF944
	[Token(Token = "0x6001FE5")]
	[Address(RVA = "0xDBA9D0", Offset = "0xDB9DD0", VA = "0x10DBA9D0", Slot = "89")]
	public void MKOFPHDKLCO(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("PlayerName");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("Custom...");
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FE6 RID: 8166 RVA: 0x000C1850 File Offset: 0x000BFA50
	[Token(Token = "0x6001FE6")]
	[Address(RVA = "0xDB9CE0", Offset = "0xDB90E0", VA = "0x10DB9CE0", Slot = "90")]
	public CameraEvent KONJKBLELIL()
	{
		return (CameraEvent)(-86);
	}

	// Token: 0x06001FE7 RID: 8167 RVA: 0x000C1860 File Offset: 0x000BFA60
	[Token(Token = "0x6001FE7")]
	[Address(RVA = "0xDBB940", Offset = "0xDBAD40", VA = "0x10DBB940", Slot = "91")]
	public bool OPADJHHEBIG()
	{
		return !this.DBFCEBFAMAF.IMHPKKCLKFJ || !RenderSettings.fog || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FE8 RID: 8168 RVA: 0x000C189C File Offset: 0x000BFA9C
	[Token(Token = "0x6001FE8")]
	[Address(RVA = "0xDB6770", Offset = "0xDB5B70", VA = "0x10DB6770", Slot = "92")]
	public void FAAKMNOJFHB(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_Val");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("PostFX - {0}");
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, -88, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FE9 RID: 8169 RVA: 0x000C19BC File Offset: 0x000BFBBC
	[Token(Token = "0x6001FE9")]
	[Address(RVA = "0xDB5C30", Offset = "0xDB5030", VA = "0x10DB5C30", Slot = "93")]
	public CameraEvent CPCEPDKBKFH()
	{
		return (CameraEvent)64;
	}

	// Token: 0x06001FEA RID: 8170 RVA: 0x000C19CC File Offset: 0x000BFBCC
	[Token(Token = "0x6001FEA")]
	[Address(RVA = "0xDB63D0", Offset = "0xDB57D0", VA = "0x10DB63D0", Slot = "94")]
	public void EHILAIDKFGH(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("FurColorB");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("Custard");
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FEB RID: 8171 RVA: 0x000C1AD8 File Offset: 0x000BFCD8
	[Token(Token = "0x6001FEB")]
	[Address(RVA = "0xDB4F30", Offset = "0xDB4330", VA = "0x10DB4F30", Slot = "95")]
	public bool APIEDBEGLGF()
	{
		return !this.DBFCEBFAMAF.OCGGAHLJODE() || !RenderSettings.fog || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FEC RID: 8172 RVA: 0x000C1B14 File Offset: 0x000BFD14
	[Token(Token = "0x6001FEC")]
	[Address(RVA = "0xDB5860", Offset = "0xDB4C60", VA = "0x10DB5860", Slot = "96")]
	public CameraEvent CGJINCBJAPD()
	{
		return (CameraEvent)(-74);
	}

	// Token: 0x06001FED RID: 8173 RVA: 0x000C1B24 File Offset: 0x000BFD24
	[Token(Token = "0x6001FED")]
	[Address(RVA = "0xDB5C60", Offset = "0xDB5060", VA = "0x10DB5C60", Slot = "97")]
	public void EAJOHONJANG(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Custards");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("HideChat");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, -41, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FEE RID: 8174 RVA: 0x000C1C44 File Offset: 0x000BFE44
	[Token(Token = "0x6001FEE")]
	[Address(RVA = "0xDB9D90", Offset = "0xDB9190", VA = "0x10DB9D90", Slot = "98")]
	public string LIHMMHNCLIK()
	{
		return "";
	}

	// Token: 0x06001FEF RID: 8175 RVA: 0x000C1C58 File Offset: 0x000BFE58
	[Token(Token = "0x6001FEF")]
	[Address(RVA = "0xDB4750", Offset = "0xDB3B50", VA = "0x10DB4750", Slot = "99")]
	public void AJIAPADHJAD(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Mechanics found on relay!");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("Prefab Name: ");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 11, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FF0 RID: 8176 RVA: 0x000C1D78 File Offset: 0x000BFF78
	[Token(Token = "0x6001FF0")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "100")]
	public DepthTextureMode OKPBIHHFFNB()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FF1 RID: 8177 RVA: 0x000C1D88 File Offset: 0x000BFF88
	[Token(Token = "0x6001FF1")]
	[Address(RVA = "0xDB7850", Offset = "0xDB6C50", VA = "0x10DB7850", Slot = "101")]
	public bool GKMEMJMLKMG()
	{
		return !this.DBFCEBFAMAF.LIAEDBLPFIK() || !RenderSettings.fog || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001FF2 RID: 8178 RVA: 0x000C1DC4 File Offset: 0x000BFFC4
	[Token(Token = "0x6001FF2")]
	[Address(RVA = "0xDB5410", Offset = "0xDB4810", VA = "0x10DB5410", Slot = "102")]
	public string CANKPLHJBOP()
	{
		return "_TimeX";
	}

	// Token: 0x06001FF3 RID: 8179 RVA: 0x000C1DD8 File Offset: 0x000BFFD8
	[Token(Token = "0x6001FF3")]
	[Address(RVA = "0xDBB9C0", Offset = "0xDBADC0", VA = "0x10DBB9C0", Slot = "103")]
	public void PEBLJFBONHG(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("FurColorB");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("RPC SetExpression called on server.");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FF4 RID: 8180 RVA: 0x000C1EE4 File Offset: 0x000C00E4
	[Token(Token = "0x6001FF4")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "104")]
	public DepthTextureMode MLMKJMFGDOH()
	{
	}

	// Token: 0x06001FF5 RID: 8181 RVA: 0x000C1EF4 File Offset: 0x000C00F4
	[Token(Token = "0x6001FF5")]
	[Address(RVA = "0xDB93A0", Offset = "0xDB87A0", VA = "0x10DB93A0", Slot = "105")]
	public CameraEvent KGFCHGMKNJC()
	{
		return (CameraEvent)(-55);
	}

	// Token: 0x06001FF6 RID: 8182 RVA: 0x000C1F04 File Offset: 0x000C0104
	[Token(Token = "0x6001FF6")]
	[Address(RVA = "0xDB4FB0", Offset = "0xDB43B0", VA = "0x10DB4FB0", Slot = "106")]
	public void BDKGPEHHLCK(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Refreshed server list!");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("NetworkManager");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, -55, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FF7 RID: 8183 RVA: 0x000C2024 File Offset: 0x000C0224
	[Token(Token = "0x6001FF7")]
	[Address(RVA = "0xDB7940", Offset = "0xDB6D40", VA = "0x10DB7940", Slot = "107")]
	public void GNMPABKNCNO(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Fog");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("Stopped Server!");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06001FF8 RID: 8184 RVA: 0x000C2130 File Offset: 0x000C0330
	[Token(Token = "0x6001FF8")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "108")]
	public DepthTextureMode GCMAAPHMMKI()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001FF9 RID: 8185 RVA: 0x000C2140 File Offset: 0x000C0340
	[Token(Token = "0x6001FF9")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "109")]
	public DepthTextureMode FFMOHGAFNOF()
	{
	}

	// Token: 0x06001FFA RID: 8186 RVA: 0x000C2150 File Offset: 0x000C0350
	[Token(Token = "0x6001FFA")]
	[Address(RVA = "0xDB9430", Offset = "0xDB8830", VA = "0x10DB9430", Slot = "110")]
	public CameraEvent JMOAMJHJIIP()
	{
		return (CameraEvent)91;
	}

	// Token: 0x06001FFB RID: 8187 RVA: 0x000C2160 File Offset: 0x000C0360
	[Token(Token = "0x6001FFB")]
	[Address(RVA = "0x451A20", Offset = "0x450E20", VA = "0x10451A20", Slot = "111")]
	public CameraEvent HIHGAEEDDNA()
	{
		return (CameraEvent)47;
	}

	// Token: 0x06001FFC RID: 8188 RVA: 0x000C2170 File Offset: 0x000C0370
	[Token(Token = "0x6001FFC")]
	[Address(RVA = "0xDB6000", Offset = "0xDB5400", VA = "0x10DB6000", Slot = "112")]
	public string EAKMIBHDOJF()
	{
		return "Mountains";
	}

	// Token: 0x06001FFD RID: 8189 RVA: 0x000C2184 File Offset: 0x000C0384
	[Token(Token = "0x6001FFD")]
	[Address(RVA = "0xDB5390", Offset = "0xDB4790", VA = "0x10DB5390", Slot = "113")]
	public bool BKHKEBNDOOI()
	{
		if (this.DBFCEBFAMAF.ACBEEAIIOGB() && RenderSettings.fog)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001FFE RID: 8190 RVA: 0x000C21C0 File Offset: 0x000C03C0
	[Token(Token = "0x6001FFE")]
	[Address(RVA = "0xDBA9A0", Offset = "0xDB9DA0", VA = "0x10DBA9A0", Slot = "114")]
	public string MKHMALIBEDP()
	{
		return "_Amount";
	}

	// Token: 0x06001FFF RID: 8191 RVA: 0x000C21D4 File Offset: 0x000C03D4
	[Token(Token = "0x6001FFF")]
	[Address(RVA = "0xDB7DB0", Offset = "0xDB71B0", VA = "0x10DB7DB0", Slot = "115")]
	public bool HHLJGPGEEOM()
	{
		if (this.DBFCEBFAMAF.LAFGDJHEHPA() && RenderSettings.fog)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002000 RID: 8192 RVA: 0x000C2210 File Offset: 0x000C0410
	[Token(Token = "0x6002000")]
	[Address(RVA = "0xDB7D50", Offset = "0xDB7150", VA = "0x10DB7D50", Slot = "116")]
	public string HBMDFMJGEID()
	{
		return "_BlurScale";
	}

	// Token: 0x06002001 RID: 8193 RVA: 0x000C2224 File Offset: 0x000C0424
	[Token(Token = "0x6002001")]
	[Address(RVA = "0xDB77A0", Offset = "0xDB6BA0", VA = "0x10DB77A0", Slot = "117")]
	public string FPJKHPBBEPM()
	{
		return "_AccumOrig";
	}

	// Token: 0x06002002 RID: 8194 RVA: 0x000C2238 File Offset: 0x000C0438
	[Token(Token = "0x6002002")]
	[Address(RVA = "0xDB7380", Offset = "0xDB6780", VA = "0x10DB7380", Slot = "118")]
	public CameraEvent FMFNAOBACJH()
	{
		return (CameraEvent)(-124);
	}

	// Token: 0x06002003 RID: 8195 RVA: 0x000C2248 File Offset: 0x000C0448
	[Token(Token = "0x6002003")]
	[Address(RVA = "0xDBA5E0", Offset = "0xDB99E0", VA = "0x10DBA5E0", Slot = "119")]
	public string MHIHKPEHNPB()
	{
		return "SaturationValue";
	}

	// Token: 0x06002004 RID: 8196 RVA: 0x000C225C File Offset: 0x000C045C
	[Token(Token = "0x6002004")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "120")]
	public DepthTextureMode CEIMOEHODEF()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06002005 RID: 8197 RVA: 0x000C226C File Offset: 0x000C046C
	[Token(Token = "0x6002005")]
	[Address(RVA = "0xDB7910", Offset = "0xDB6D10", VA = "0x10DB7910", Slot = "121")]
	public string GMEACGPEJNA()
	{
		return " Custards Remaining...";
	}

	// Token: 0x06002006 RID: 8198 RVA: 0x000C2280 File Offset: 0x000C0480
	[Token(Token = "0x6002006")]
	[Address(RVA = "0xDB77D0", Offset = "0xDB6BD0", VA = "0x10DB77D0", Slot = "122")]
	public bool FPPNKICIELL()
	{
		if (this.DBFCEBFAMAF.LAFGDJHEHPA() && RenderSettings.fog)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002007 RID: 8199 RVA: 0x000C22BC File Offset: 0x000C04BC
	[Token(Token = "0x6002007")]
	[Address(RVA = "0xDBC4F0", Offset = "0xDBB8F0", VA = "0x10DBC4F0")]
	public BCDOKOCOFNM()
	{
	}

	// Token: 0x06002008 RID: 8200 RVA: 0x000C22D0 File Offset: 0x000C04D0
	[Token(Token = "0x6002008")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "123")]
	public DepthTextureMode EHKDMMIPGNP()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06002009 RID: 8201 RVA: 0x000C22E0 File Offset: 0x000C04E0
	[Token(Token = "0x6002009")]
	[Address(RVA = "0xDB78D0", Offset = "0xDB6CD0", VA = "0x10DB78D0", Slot = "11")]
	public override string GKNNEAPDOGG()
	{
		return "Fog";
	}

	// Token: 0x0600200A RID: 8202 RVA: 0x000C22F4 File Offset: 0x000C04F4
	[Token(Token = "0x600200A")]
	[Address(RVA = "0xDB6030", Offset = "0xDB5430", VA = "0x10DB6030", Slot = "124")]
	public void EFLOHJIAFGG(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("XFrame/XFrame Default");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("Custards");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, -13, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x0600200B RID: 8203 RVA: 0x000C2414 File Offset: 0x000C0614
	[Token(Token = "0x600200B")]
	[Address(RVA = "0x823C30", Offset = "0x823030", VA = "0x10823C30", Slot = "125")]
	public CameraEvent CLCBMNBNGNE()
	{
		return CameraEvent.AfterImageEffects;
	}

	// Token: 0x0600200C RID: 8204 RVA: 0x000C2424 File Offset: 0x000C0624
	[Token(Token = "0x600200C")]
	[Address(RVA = "0xDBA170", Offset = "0xDB9570", VA = "0x10DBA170", Slot = "126")]
	public void LMBNDCOCIBJ(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Prefab Name: ");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x0600200D RID: 8205 RVA: 0x000C2530 File Offset: 0x000C0730
	[Token(Token = "0x600200D")]
	[Address(RVA = "0xDB9440", Offset = "0xDB8840", VA = "0x10DB9440", Slot = "127")]
	public void KBIFKNLKILP(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Shader not found ({0})");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("XFrameCamera");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, -66, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x0600200E RID: 8206 RVA: 0x000C2650 File Offset: 0x000C0850
	[Token(Token = "0x600200E")]
	[Address(RVA = "0xDBADF0", Offset = "0xDBA1F0", VA = "0x10DBADF0", Slot = "128")]
	public string NDMKMJFFLCL()
	{
		return "";
	}

	// Token: 0x0600200F RID: 8207 RVA: 0x000C2664 File Offset: 0x000C0864
	[Token(Token = "0x600200F")]
	[Address(RVA = "0xDB8200", Offset = "0xDB7600", VA = "0x10DB8200", Slot = "129")]
	public CameraEvent HOHGPLMNDEK()
	{
		return (CameraEvent)95;
	}

	// Token: 0x06002010 RID: 8208 RVA: 0x000C2674 File Offset: 0x000C0874
	[Token(Token = "0x6002010")]
	[Address(RVA = "0xDB8700", Offset = "0xDB7B00", VA = "0x10DB8700", Slot = "130")]
	public void ILAJMGBLDIO(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Prefabs/XFrameBillboard");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("VIGNETTE_MASKED");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06002011 RID: 8209 RVA: 0x000C2780 File Offset: 0x000C0980
	[Token(Token = "0x6002011")]
	[Address(RVA = "0xDBA580", Offset = "0xDB9980", VA = "0x10DBA580", Slot = "131")]
	public string MFFOKOILCIP()
	{
		return "_ScreenResolution";
	}

	// Token: 0x06002012 RID: 8210 RVA: 0x000C2794 File Offset: 0x000C0994
	[Token(Token = "0x6002012")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "132")]
	public DepthTextureMode HOLIJGMKODO()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06002013 RID: 8211 RVA: 0x000C27A4 File Offset: 0x000C09A4
	[Token(Token = "0x6002013")]
	[Address(RVA = "0xDB8AA0", Offset = "0xDB7EA0", VA = "0x10DB8AA0", Slot = "133")]
	public void JCNAKDFDGDG(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Hidden/Post FX/Lut Generator");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("|");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 54, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06002014 RID: 8212 RVA: 0x000C28C4 File Offset: 0x000C0AC4
	[Token(Token = "0x6002014")]
	[Address(RVA = "0xDB9430", Offset = "0xDB8830", VA = "0x10DB9430", Slot = "134")]
	public CameraEvent PECHCEMDLLF()
	{
		return (CameraEvent)91;
	}

	// Token: 0x06002015 RID: 8213 RVA: 0x000C28D4 File Offset: 0x000C0AD4
	[Token(Token = "0x6002015")]
	[Address(RVA = "0xDB7CD0", Offset = "0xDB70D0", VA = "0x10DB7CD0", Slot = "135")]
	public bool GOOBJEGJCHD()
	{
		if (this.DBFCEBFAMAF.OCGGAHLJODE() && RenderSettings.fog)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002016 RID: 8214 RVA: 0x000C2910 File Offset: 0x000C0B10
	[Token(Token = "0x6002016")]
	[Address(RVA = "0xDB8600", Offset = "0xDB7A00", VA = "0x10DB8600", Slot = "136")]
	public bool IGOIPPLKLHE()
	{
		if (this.DBFCEBFAMAF.IMHPKKCLKFJ && RenderSettings.fog)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002017 RID: 8215 RVA: 0x000C294C File Offset: 0x000C0B4C
	[Token(Token = "0x6002017")]
	[Address(RVA = "0xDB8E40", Offset = "0xDB8240", VA = "0x10DB8E40", Slot = "137")]
	public bool JEMEHBHIIOP()
	{
		return !this.DBFCEBFAMAF.OOAKEFNAODE() || !RenderSettings.fog || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002018 RID: 8216 RVA: 0x000C2988 File Offset: 0x000C0B88
	[Token(Token = "0x6002018")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "138")]
	public DepthTextureMode MKNAOCLCBHG()
	{
	}

	// Token: 0x06002019 RID: 8217 RVA: 0x000C2998 File Offset: 0x000C0B98
	[Token(Token = "0x6002019")]
	[Address(RVA = "0xDB9DD0", Offset = "0xDB91D0", VA = "0x10DB9DD0", Slot = "139")]
	public void LKDMBGPPFIM(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_TimeX");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("PlayerData");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 65, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x0600201A RID: 8218 RVA: 0x000C2AB8 File Offset: 0x000C0CB8
	[Token(Token = "0x600201A")]
	[Address(RVA = "0xDB5C40", Offset = "0xDB5040", VA = "0x10DB5C40", Slot = "140")]
	public CameraEvent DEONNDNNDNL()
	{
		return (CameraEvent)(-32);
	}

	// Token: 0x0600201B RID: 8219 RVA: 0x000C2AC8 File Offset: 0x000C0CC8
	[Token(Token = "0x600201B")]
	[Address(RVA = "0xDB8EC0", Offset = "0xDB82C0", VA = "0x10DB8EC0", Slot = "141")]
	public bool JHHKBFGEHNN()
	{
		return !this.DBFCEBFAMAF.OCGGAHLJODE() || !RenderSettings.fog || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x0600201C RID: 8220 RVA: 0x000C2B04 File Offset: 0x000C0D04
	[Token(Token = "0x600201C")]
	[Address(RVA = "0xDB6B90", Offset = "0xDB5F90", VA = "0x10DB6B90", Slot = "142")]
	public CameraEvent FAFHOFBELAJ()
	{
		return (CameraEvent)(-116);
	}

	// Token: 0x0600201D RID: 8221 RVA: 0x000C2B14 File Offset: 0x000C0D14
	[Token(Token = "0x600201D")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "143")]
	public DepthTextureMode PHAKBKEBPBG()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x0600201E RID: 8222 RVA: 0x000C2B24 File Offset: 0x000C0D24
	[Token(Token = "0x600201E")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "144")]
	public DepthTextureMode NDFFCDKEKJG()
	{
	}

	// Token: 0x0600201F RID: 8223 RVA: 0x000C2B34 File Offset: 0x000C0D34
	[Token(Token = "0x600201F")]
	[Address(RVA = "0xDB97E0", Offset = "0xDB8BE0", VA = "0x10DB97E0", Slot = "145")]
	public bool KDHGGJDMPLP()
	{
		if (this.DBFCEBFAMAF.OJDLKNAANPO() && RenderSettings.fog)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002020 RID: 8224 RVA: 0x000C2B70 File Offset: 0x000C0D70
	[Token(Token = "0x6002020")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "146")]
	public DepthTextureMode OBGNIKPKPBC()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06002021 RID: 8225 RVA: 0x000C2B80 File Offset: 0x000C0D80
	[Token(Token = "0x6002021")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "147")]
	public DepthTextureMode DIDBFPLNDDG()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06002022 RID: 8226 RVA: 0x000C2B90 File Offset: 0x000C0D90
	[Token(Token = "0x6002022")]
	[Address(RVA = "0x3FB490", Offset = "0x3FA890", VA = "0x103FB490", Slot = "148")]
	public CameraEvent GGMDDMHLAGP()
	{
		return (CameraEvent)(-103);
	}

	// Token: 0x06002023 RID: 8227 RVA: 0x000C2BA0 File Offset: 0x000C0DA0
	[Token(Token = "0x6002023")]
	[Address(RVA = "0xDBC470", Offset = "0xDBB870", VA = "0x10DBC470", Slot = "149")]
	public bool PMAEIHLPGJF()
	{
		if (this.DBFCEBFAMAF.MPMAFJJHLAF() && RenderSettings.fog)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002024 RID: 8228 RVA: 0x000C2BDC File Offset: 0x000C0DDC
	[Token(Token = "0x6002024")]
	[Address(RVA = "0xDB58A0", Offset = "0xDB4CA0", VA = "0x10DB58A0", Slot = "150")]
	public void COKIONJACDM(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Box/Text");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06002025 RID: 8229 RVA: 0x000C2CE8 File Offset: 0x000C0EE8
	[Token(Token = "0x6002025")]
	[Address(RVA = "0xDBB5B0", Offset = "0xDBA9B0", VA = "0x10DBB5B0", Slot = "151")]
	public void OLDCPBAPCEP(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("NetworkManager");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("Sprint");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06002026 RID: 8230 RVA: 0x000C2DF4 File Offset: 0x000C0FF4
	[Token(Token = "0x6002026")]
	[Address(RVA = "0xDB93A0", Offset = "0xDB87A0", VA = "0x10DB93A0", Slot = "152")]
	public CameraEvent JLMJJLAJGII()
	{
		return (CameraEvent)(-55);
	}

	// Token: 0x06002027 RID: 8231 RVA: 0x000C2E04 File Offset: 0x000C1004
	[Token(Token = "0x6002027")]
	[Address(RVA = "0xDB7900", Offset = "0xDB6D00", VA = "0x10DB7900", Slot = "153")]
	public CameraEvent GLHIJLBIOLH()
	{
		return (CameraEvent)(-15);
	}

	// Token: 0x06002028 RID: 8232 RVA: 0x000C2E14 File Offset: 0x000C1014
	[Token(Token = "0x6002028")]
	[Address(RVA = "0xDBB210", Offset = "0xDBA610", VA = "0x10DBB210", Slot = "154")]
	public void OKLKFECCKBO(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("_Green_G");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int height = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(aifgimghhji, width, height, 46, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x06002029 RID: 8233 RVA: 0x000C2F34 File Offset: 0x000C1134
	[Token(Token = "0x6002029")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "155")]
	public DepthTextureMode IJJLIPJPIML()
	{
	}

	// Token: 0x0600202A RID: 8234 RVA: 0x000C2F44 File Offset: 0x000C1144
	[Token(Token = "0x600202A")]
	[Address(RVA = "0xDBC0E0", Offset = "0xDBB4E0", VA = "0x10DBC0E0", Slot = "156")]
	public void PJJAJOMGMMC(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Actor ID requested");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("Actor ID requested");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x0600202B RID: 8235 RVA: 0x000C3050 File Offset: 0x000C1250
	[Token(Token = "0x600202B")]
	[Address(RVA = "0xDB6F40", Offset = "0xDB6340", VA = "0x10DB6F40", Slot = "157")]
	public void FFKOOFIPLDG(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_TimeX");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("Legacy Shaders/Transparent/Diffuse");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x0600202C RID: 8236 RVA: 0x000C315C File Offset: 0x000C135C
	[Token(Token = "0x600202C")]
	[Address(RVA = "0xDB9CF0", Offset = "0xDB90F0", VA = "0x10DB9CF0", Slot = "158")]
	public CameraEvent LBMHFBDBKOA()
	{
		return (CameraEvent)(-78);
	}

	// Token: 0x0600202D RID: 8237 RVA: 0x000C316C File Offset: 0x000C136C
	[Token(Token = "0x600202D")]
	[Address(RVA = "0xDBB200", Offset = "0xDBA600", VA = "0x10DBB200", Slot = "159")]
	public CameraEvent NMOAJDKDNNK()
	{
		return (CameraEvent)124;
	}

	// Token: 0x0600202E RID: 8238 RVA: 0x000C317C File Offset: 0x000C137C
	[Token(Token = "0x600202E")]
	[Address(RVA = "0xDB7410", Offset = "0xDB6810", VA = "0x10DB7410", Slot = "160")]
	public void FPFCNOBJLAD(CommandBuffer IOJOAOAJMLA)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("3");
		bool isLinearColorSpace = HBAO.isLinearColorSpace;
		if (isLinearColorSpace)
		{
			Color linear = RenderSettings.fogColor.linear;
		}
		Color fogColor = RenderSettings.fogColor;
		Color color;
		color.r = isLinearColorSpace;
		material.SetColor(0, color);
		int dpadeaegcdc = BCDOKOCOFNM.NKJKBCADGPM.DPADEAEGCDC;
		float fogDensity = RenderSettings.fogDensity;
		int bbgngikahjp = BCDOKOCOFNM.NKJKBCADGPM.BBGNGIKAHJP;
		float fogStartDistance = RenderSettings.fogStartDistance;
		int hfogmolepbg = BCDOKOCOFNM.NKJKBCADGPM.HFOGMOLEPBG;
		float fogEndDistance = RenderSettings.fogEndDistance;
		FogMode fogMode = RenderSettings.fogMode;
		material.EnableKeyword("_Green_C");
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int aifgimghhji = BCDOKOCOFNM.NKJKBCADGPM.AIFGIMGHHJI;
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		int num2 = dbfcebfamaf.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice2 != 0);
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice3 = renderTargetIdentifier3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice4 = renderTargetIdentifier4.m_DepthSlice;
		dbfcebfamaf.<KCDIDAFBGFP>k__BackingField = (depthSlice4 != 0);
		IOJOAOAJMLA.ReleaseTemporaryRT(0);
	}

	// Token: 0x0400048A RID: 1162
	[Token(Token = "0x400048A")]
	private const string OILBLNILALA = "Hidden/Post FX/Fog";

	// Token: 0x020000AC RID: 172
	[Token(Token = "0x20000AC")]
	private static class NKJKBCADGPM
	{
		// Token: 0x0600202F RID: 8239 RVA: 0x000C3288 File Offset: 0x000C1488
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600202F")]
		[Address(RVA = "0xA0C040", Offset = "0xA0B440", VA = "0x10A0C040")]
		static NKJKBCADGPM()
		{
		}

		// Token: 0x0400048B RID: 1163
		[Token(Token = "0x400048B")]
		internal static readonly int DGKOADKAILL = Shader.PropertyToID("_FogColor");

		// Token: 0x0400048C RID: 1164
		[Token(Token = "0x400048C")]
		internal static readonly int DPADEAEGCDC = Shader.PropertyToID("_Density");

		// Token: 0x0400048D RID: 1165
		[Token(Token = "0x400048D")]
		internal static readonly int BBGNGIKAHJP = Shader.PropertyToID("_Start");

		// Token: 0x0400048E RID: 1166
		[Token(Token = "0x400048E")]
		internal static readonly int HFOGMOLEPBG = Shader.PropertyToID("_End");

		// Token: 0x0400048F RID: 1167
		[Token(Token = "0x400048F")]
		internal static readonly int AIFGIMGHHJI = Shader.PropertyToID("_TempRT");
	}
}
