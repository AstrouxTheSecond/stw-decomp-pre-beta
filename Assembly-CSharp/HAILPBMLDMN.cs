using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.PostProcessing;

// Token: 0x0200009B RID: 155
[Token(Token = "0x200009B")]
public sealed class HAILPBMLDMN : OAMBEMJPJAD<BloomModel>
{
	// Token: 0x06001D72 RID: 7538 RVA: 0x000B2394 File Offset: 0x000B0594
	[Token(Token = "0x6001D72")]
	[Address(RVA = "0x534300", Offset = "0x533700", VA = "0x10534300", Slot = "11")]
	public bool ANIGJIDGBOA()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D73 RID: 7539 RVA: 0x000B23B8 File Offset: 0x000B05B8
	[Token(Token = "0x6001D73")]
	[Address(RVA = "0x5430D0", Offset = "0x5424D0", VA = "0x105430D0")]
	public void PIOOCKLLMNC(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Hidden/Post FX/Temporal Anti-aliasing");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int p = 0;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num2 = Mathf.Log(0f, (float)p);
		uint num3;
		material.SetFloatImpl((int)num3, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num3;
		RenderTexture dest = pljgiefdnnd.HDEJCOLHEED(0, kbdhidgldki, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "Player");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 1);
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
		int num5;
		int num4 = num5;
		num4 += (int)num3;
		if (hckndkgimjh.Length > 0)
		{
			RenderTexture renderTexture;
			hckndkgimjh[0] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D74 RID: 7540 RVA: 0x000B2524 File Offset: 0x000B0724
	[Token(Token = "0x6001D74")]
	[Address(RVA = "0x53C280", Offset = "0x53B680", VA = "0x1053C280", Slot = "12")]
	public bool HKJBKOCABBI()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D75 RID: 7541 RVA: 0x000B2548 File Offset: 0x000B0748
	[Token(Token = "0x6001D75")]
	[Address(RVA = "0x543810", Offset = "0x542C10", VA = "0x10543810")]
	public void PNNIAEFGCLH(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_Rimfalloff");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint num4;
		material.SetFloatImpl((int)num4, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("(Missing)");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
		num4 += num4;
		if (hckndkgimjh.Length > 1)
		{
			RenderTexture renderTexture;
			hckndkgimjh[1] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D76 RID: 7542 RVA: 0x000B26F8 File Offset: 0x000B08F8
	[Token(Token = "0x6001D76")]
	[Address(RVA = "0x5355A0", Offset = "0x5349A0", VA = "0x105355A0")]
	public void DFMFNEGKDGM(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("AO 2b - Combine");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ulong num2;
		num2 += num2;
		int num3 = dbfcebfamaf.ABIPIDNFBOC();
		ulong num4;
		num4 += num4;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num5 = Mathf.Log(0f, 0f);
		uint num6;
		material.SetFloatImpl((int)num6, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("Prefab Name: ");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num6;
		RenderTexture dest = pljgiefdnnd.NFKPFKOJCMC((int)num2, (int)num4, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "System.Void Actor::RequestTeleport()");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf2.PLJGIEFDNND;
		int num8;
		int num7 = num8;
		num7 += (int)num6;
		if (hckndkgimjh.Length > 1)
		{
			RenderTexture renderTexture;
			hckndkgimjh[1] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D77 RID: 7543 RVA: 0x000B28E4 File Offset: 0x000B0AE4
	[Token(Token = "0x6001D77")]
	[Address(RVA = "0x539180", Offset = "0x538580", VA = "0x10539180")]
	public void EMBBHHAIOKM(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("UNITY_COLORSPACE_GAMMA");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ulong num3;
		num3 += num3;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num4 = Mathf.Log(0f, 0f);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		int name2 = ohjmnglpnoc;
		material.SetFloatImpl(name2, 0f);
		material.SetFloatImpl(name2, 0f);
		material.EnableKeyword("Prefab Name: ");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		int num6;
		int num5 = num6;
		int num7 = 0;
		if (num5 > 0)
		{
			RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
			ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture[] array = hckndkgimjh;
			RenderTexture renderTexture;
			RenderTexture[] array2;
			RenderTexture value;
			if (renderTexture != 0)
			{
				if (array == 0)
				{
					goto IL_1E2;
				}
				array2 = hckndkgimjh;
				value = renderTexture;
			}
			if (num7 < array2.Length)
			{
				ohjmnglpnoc.m_value = value;
				RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
				throw new IndexOutOfRangeException();
			}
			goto IL_1E8;
		}
		else
		{
			RenderTexture[] hckndkgimjh3 = this.HCKNDKGIMJH;
			if (num7 >= hckndkgimjh3.Length)
			{
				goto IL_1E8;
			}
			RenderTexture renderTexture2 = hckndkgimjh3[num7];
			RenderTexture[] nfmjdfnlbfo = this.NFMJDFNLBFO;
			ELILNPLGGEF pljgiefdnnd3 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture renderTexture3;
			if (renderTexture3 == 0 || renderTexture3 != 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		IL_1E2:
		throw new ArrayTypeMismatchException();
		IL_1E8:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D78 RID: 7544 RVA: 0x000B2AE0 File Offset: 0x000B0CE0
	[Token(Token = "0x6001D78")]
	[Address(RVA = "0x53E100", Offset = "0x53D500", VA = "0x1053E100", Slot = "13")]
	public bool LGLBFJIJELE()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x000B2B04 File Offset: 0x000B0D04
	[Token(Token = "0x6001D79")]
	[Address(RVA = "0x53EC90", Offset = "0x53E090", VA = "0x1053EC90")]
	public void NNFDBEHIHAO(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("e");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int p = 0;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num2 = Mathf.Log(0f, (float)p);
		uint num3;
		material.SetFloatImpl((int)num3, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("OnLand");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num3;
		RenderTexture dest = pljgiefdnnd.EAECBFOIKJM(0, kbdhidgldki, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "AO 2 - Blur");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 1);
		int num5;
		int num4 = num5;
		int num6 = 0;
		if (num4 > 0)
		{
			RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
			ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
			num3 += num3;
			RenderTexture[] array = hckndkgimjh;
			RenderTexture renderTexture;
			RenderTexture[] array2;
			if (renderTexture != 0)
			{
				if (array == 0)
				{
					goto IL_1FA;
				}
				array2 = hckndkgimjh;
			}
			if (num6 < array2.Length)
			{
				RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
				throw new IndexOutOfRangeException();
			}
			goto IL_200;
		}
		else
		{
			RenderTexture[] hckndkgimjh3 = this.HCKNDKGIMJH;
			int num7;
			if (num7 >= hckndkgimjh3.Length)
			{
				goto IL_200;
			}
			RenderTexture renderTexture2 = hckndkgimjh3[num7];
			RenderTexture[] nfmjdfnlbfo = this.NFMJDFNLBFO;
			ELILNPLGGEF pljgiefdnnd3 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture renderTexture3;
			if (renderTexture3 == 0 || renderTexture3 != 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		IL_1FA:
		throw new ArrayTypeMismatchException();
		IL_200:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D7A RID: 7546 RVA: 0x000B2D18 File Offset: 0x000B0F18
	[Token(Token = "0x6001D7A")]
	[Address(RVA = "0x541DD0", Offset = "0x5411D0", VA = "0x10541DD0")]
	public void PBMAEDBBGAF(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("RPC SyncTeleport called on server.");
		int bkmlejiecfg = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ulong num2;
		num2 += num2;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint num4;
		material.SetFloatImpl((int)num4, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		int name;
		material.SetFloatImpl(name, 0f);
		material.SetFloatImpl(name, 0f);
		material.EnableKeyword("Player ");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num4;
		RenderTexture dest = pljgiefdnnd.FFHHCALOGBE(bkmlejiecfg, (int)num2, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "BEAUTIFY_DIRT");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		int num5;
		uint num6;
		if (num5 > (int)num6)
		{
			RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
			ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture[] array = hckndkgimjh;
			RenderTexture renderTexture;
			if (renderTexture == 0 || renderTexture != 0)
			{
				if (num6 < (uint)array.Length)
				{
					RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
					throw new IndexOutOfRangeException();
				}
				goto IL_202;
			}
		}
		else
		{
			RenderTexture[] hckndkgimjh3 = this.HCKNDKGIMJH;
			IndexOutOfRangeException ex;
			if (ex >= hckndkgimjh3.Length)
			{
				goto IL_202;
			}
			RenderTexture[] nfmjdfnlbfo = this.NFMJDFNLBFO;
			ELILNPLGGEF pljgiefdnnd3 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture renderTexture2;
			if (renderTexture2 == 0 || renderTexture2 != 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		throw new ArrayTypeMismatchException();
		IL_202:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D7B RID: 7547 RVA: 0x000B2F2C File Offset: 0x000B112C
	[Token(Token = "0x6001D7B")]
	[Address(RVA = "0x534DF0", Offset = "0x5341F0", VA = "0x10534DF0", Slot = "14")]
	public bool CECJAJDJMEA()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D7C RID: 7548 RVA: 0x000B2F50 File Offset: 0x000B1150
	[Token(Token = "0x6001D7C")]
	[Address(RVA = "0x53A850", Offset = "0x539C50", VA = "0x1053A850", Slot = "15")]
	public bool FJOAOOGCPDD()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D7D RID: 7549 RVA: 0x000B2F74 File Offset: 0x000B1174
	[Token(Token = "0x6001D7D")]
	[Address(RVA = "0x5343E0", Offset = "0x5337E0", VA = "0x105343E0")]
	public void BEFPCEENBOI(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("KickButton");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int p = 0;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, (float)p);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("Changed to ");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
		ulong num4;
		num4 += num4;
		RenderTexture[] array = hckndkgimjh;
		RenderTexture renderTexture;
		RenderTexture[] array2;
		RenderTexture value;
		if (renderTexture != 0)
		{
			if (array == 0)
			{
				throw new ArrayTypeMismatchException();
			}
			array2 = hckndkgimjh;
			value = renderTexture;
		}
		uint num5;
		if (num5 < (uint)array2.Length)
		{
			num2.m_value = value;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D7E RID: 7550 RVA: 0x000B3214 File Offset: 0x000B1414
	[Token(Token = "0x6001D7E")]
	[Address(RVA = "0x53E410", Offset = "0x53D810", VA = "0x1053E410")]
	public void NIONHDODELN(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("HideChat");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		num = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ulong num2;
		num2 += num2;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint num4;
		material.SetFloatImpl((int)num4, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("BEAUTIFY_BLOOM");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
		num4 += num4;
		RenderTexture[] array = hckndkgimjh;
		RenderTexture renderTexture;
		RenderTexture[] array2;
		if (renderTexture != 0)
		{
			if (array == 0)
			{
				throw new ArrayTypeMismatchException();
			}
			array2 = hckndkgimjh;
		}
		uint num5;
		if (num5 < (uint)array2.Length)
		{
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D7F RID: 7551 RVA: 0x000B3438 File Offset: 0x000B1638
	[Token(Token = "0x6001D7F")]
	[Address(RVA = "0x53FD00", Offset = "0x53F100", VA = "0x1053FD00")]
	public void OBJGAHJGNJF(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("BlurLength");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ulong num2;
		num2 += num2;
		int kbdhidgldki = dbfcebfamaf.ABIPIDNFBOC();
		int p = 0;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, (float)p);
		uint num4;
		material.SetFloatImpl((int)num4, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("CameraFilterPack/Drawing_Manga_FlashWhite");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num4;
		RenderTexture dest = pljgiefdnnd.FFNPPNEKNNF((int)num2, kbdhidgldki, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "_Green_R");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf2.PLJGIEFDNND;
		if (hckndkgimjh.Length > 0)
		{
			RenderTexture renderTexture;
			hckndkgimjh[0] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D80 RID: 7552 RVA: 0x000B35A4 File Offset: 0x000B17A4
	[Token(Token = "0x6001D80")]
	[Address(RVA = "0x537550", Offset = "0x536950", VA = "0x10537550")]
	public void DKBNCMCAHFA(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("ROOM ");
		int bkmlejiecfg = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool value__ = Application.isMobilePlatform;
		float num2 = Mathf.Log(0f, 0f);
		int num3;
		num = num3;
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		RenderTexture renderTexture = pljgiefdnnd.FKOGFOHBLPL(bkmlejiecfg, num, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "_FoamOpacity");
		if (num > 0)
		{
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
			ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
			RenderTexture renderTexture2;
			RenderTexture renderTexture3;
			if (renderTexture2 != 0)
			{
				if (renderTexture2 == 0)
				{
					goto IL_258;
				}
				renderTexture3 = renderTexture2;
			}
			if (hckndkgimjh.Length > 0)
			{
				hckndkgimjh[0] = renderTexture3;
				RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
				throw new IndexOutOfRangeException();
			}
			goto IL_25E;
		}
		else
		{
			RenderTexture[] hckndkgimjh3 = this.HCKNDKGIMJH;
			IndexOutOfRangeException ex;
			if (ex >= hckndkgimjh3.Length)
			{
				goto IL_25E;
			}
			RenderTexture renderTexture4 = hckndkgimjh3[ex];
			RenderTexture[] nfmjdfnlbfo = this.NFMJDFNLBFO;
			ELILNPLGGEF pljgiefdnnd3 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture renderTexture5;
			if (renderTexture5 == 0 || renderTexture5 != 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		IL_258:
		throw new ArrayTypeMismatchException();
		IL_25E:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D81 RID: 7553 RVA: 0x000B3814 File Offset: 0x000B1A14
	[Token(Token = "0x6001D81")]
	[Address(RVA = "0x53E330", Offset = "0x53D730", VA = "0x1053E330", Slot = "16")]
	public bool MKHKGFCJKMN()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D82 RID: 7554 RVA: 0x000B3838 File Offset: 0x000B1A38
	[Token(Token = "0x6001D82")]
	[Address(RVA = "0x533FF0", Offset = "0x5333F0", VA = "0x10533FF0", Slot = "17")]
	public bool ACIMKBGMHPN()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x000B385C File Offset: 0x000B1A5C
	[Token(Token = "0x6001D83")]
	[Address(RVA = "0x53F510", Offset = "0x53E910", VA = "0x1053F510")]
	public void NONCNPLMGPD(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_CompareTex");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		int name2 = ohjmnglpnoc;
		material.SetFloatImpl(name2, 0f);
		material.SetFloatImpl(name2, 0f);
		material.EnableKeyword("Menu");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture[] array = hckndkgimjh;
		RenderTexture renderTexture;
		RenderTexture[] array2;
		if (renderTexture != 0)
		{
			if (array == 0)
			{
				throw new ArrayTypeMismatchException();
			}
			array2 = hckndkgimjh;
		}
		uint num4;
		if (num4 < (uint)array2.Length)
		{
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x000B3A94 File Offset: 0x000B1C94
	[Token(Token = "0x6001D84")]
	[Address(RVA = "0x5341B0", Offset = "0x5335B0", VA = "0x105341B0", Slot = "18")]
	public bool AIBCEBOIIAG()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D85 RID: 7557 RVA: 0x000B3AB8 File Offset: 0x000B1CB8
	[Token(Token = "0x6001D85")]
	[Address(RVA = "0x53D710", Offset = "0x53CB10", VA = "0x1053D710", Slot = "19")]
	public bool KBCDPCONEFG()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x000B3ADC File Offset: 0x000B1CDC
	[Token(Token = "0x6001D86")]
	[Address(RVA = "0x53E250", Offset = "0x53D650", VA = "0x1053E250", Slot = "20")]
	public bool MCBFGCIKMGC()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D87 RID: 7559 RVA: 0x000B3B00 File Offset: 0x000B1D00
	[Token(Token = "0x6001D87")]
	[Address(RVA = "0x53A770", Offset = "0x539B70", VA = "0x1053A770", Slot = "21")]
	public bool FAEMDLFGLAP()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x000B3B24 File Offset: 0x000B1D24
	[Token(Token = "0x6001D88")]
	[Address(RVA = "0x535C00", Offset = "0x535000", VA = "0x10535C00")]
	public void DFNNOANBGBL(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Starting client");
		int bkmlejiecfg = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ulong num2;
		num2 += num2;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint num4;
		material.SetFloatImpl((int)num4, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("[WEBGL-OPTIMIZATION]");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num4;
		RenderTexture renderTexture = pljgiefdnnd.IHLLPCHLDJE(bkmlejiecfg, (int)num2, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "Command RequestCollect called on client.");
		RenderTexture dest = renderTexture;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		int num5;
		if (num5 > 1)
		{
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
			ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
			if (hckndkgimjh.Length > 1)
			{
				RenderTexture renderTexture2;
				hckndkgimjh[1] = renderTexture2;
				RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
				throw new IndexOutOfRangeException();
			}
		}
		else
		{
			RenderTexture[] hckndkgimjh3 = this.HCKNDKGIMJH;
			IndexOutOfRangeException ex;
			if (ex < hckndkgimjh3.Length)
			{
				RenderTexture[] nfmjdfnlbfo = this.NFMJDFNLBFO;
				ELILNPLGGEF pljgiefdnnd3 = this.DBFCEBFAMAF.PLJGIEFDNND;
				RenderTexture renderTexture3;
				if (renderTexture3 == 0 || renderTexture3 != 0)
				{
					throw new IndexOutOfRangeException();
				}
				throw new ArrayTypeMismatchException();
			}
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x000B3D20 File Offset: 0x000B1F20
	[Token(Token = "0x6001D89")]
	[Address(RVA = "0x5403E0", Offset = "0x53F7E0", VA = "0x105403E0")]
	public void ODACEDOGBAL(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Shaders/EyeHistogram");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		ulong num2;
		num2 += num2;
		num = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		int num4;
		if (num4 > 1)
		{
			BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
			RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
			ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
			ulong num5;
			num5 += num5;
			num5 -= num5;
			RenderTextureFormat renderTextureFormat;
			uint value__;
			renderTextureFormat.value__ = (int)value__;
			RenderTexture renderTexture = pljgiefdnnd2.HDEJCOLHEED((int)num5, (int)num5, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "_Rimfalloff");
			RenderTexture renderTexture2;
			if (renderTexture != 0)
			{
				if (renderTexture == 0)
				{
					goto IL_1AE;
				}
				renderTexture2 = renderTexture;
			}
			if (hckndkgimjh.Length > 1)
			{
				hckndkgimjh[1] = renderTexture2;
				RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
				throw new IndexOutOfRangeException();
			}
			goto IL_1B4;
		}
		else
		{
			RenderTexture[] hckndkgimjh3 = this.HCKNDKGIMJH;
			IndexOutOfRangeException ex;
			if (ex >= hckndkgimjh3.Length)
			{
				goto IL_1B4;
			}
			RenderTexture renderTexture3 = hckndkgimjh3[ex];
			RenderTexture[] nfmjdfnlbfo = this.NFMJDFNLBFO;
			ELILNPLGGEF pljgiefdnnd3 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture renderTexture4;
			if (renderTexture4 == 0 || renderTexture4 != 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		IL_1AE:
		throw new ArrayTypeMismatchException();
		IL_1B4:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D8A RID: 7562 RVA: 0x000B3EE8 File Offset: 0x000B20E8
	[Token(Token = "0x6001D8A")]
	[Address(RVA = "0x543E60", Offset = "0x543260", VA = "0x10543E60")]
	public HAILPBMLDMN()
	{
		RenderTexture[] hckndkgimjh = new RenderTexture[16];
		this.HCKNDKGIMJH = hckndkgimjh;
		RenderTexture[] nfmjdfnlbfo = new RenderTexture[16];
		this.NFMJDFNLBFO = nfmjdfnlbfo;
	}

	// Token: 0x06001D8B RID: 7563 RVA: 0x000B3F14 File Offset: 0x000B2114
	[Token(Token = "0x6001D8B")]
	[Address(RVA = "0x541350", Offset = "0x540750", VA = "0x10541350")]
	public void OLIGEILJOHA(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Player");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		int name2 = ohjmnglpnoc;
		material.SetFloatImpl(name2, 0f);
		material.SetFloatImpl(name2, 0f);
		material.EnableKeyword("_RT_REFRACTION");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture[] array = hckndkgimjh;
		RenderTexture renderTexture;
		RenderTexture[] array2;
		RenderTexture value;
		if (renderTexture != 0)
		{
			if (array == 0)
			{
				throw new ArrayTypeMismatchException();
			}
			array2 = hckndkgimjh;
			value = renderTexture;
		}
		uint num4;
		if (num4 < (uint)array2.Length)
		{
			ohjmnglpnoc.m_value = value;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D8C RID: 7564 RVA: 0x000B41B4 File Offset: 0x000B23B4
	[Token(Token = "0x6001D8C")]
	[Address(RVA = "0x53D630", Offset = "0x53CA30", VA = "0x1053D630", Slot = "22")]
	public bool JOGJAKEIHNC()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D8D RID: 7565 RVA: 0x000B41D8 File Offset: 0x000B23D8
	[Token(Token = "0x6001D8D")]
	[Address(RVA = "0x53CBF0", Offset = "0x53BFF0", VA = "0x1053CBF0", Slot = "23")]
	public bool IFGKNMLEHFP()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D8E RID: 7566 RVA: 0x000B41FC File Offset: 0x000B23FC
	[Token(Token = "0x6001D8E")]
	[Address(RVA = "0x534ED0", Offset = "0x5342D0", VA = "0x10534ED0")]
	public void DCNBIKFEBOJ(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("AO 3 - ApplyDebug");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int p = 0;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, (float)p);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("Enemy");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 1);
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
		if (hckndkgimjh.Length > 0)
		{
			RenderTexture renderTexture;
			hckndkgimjh[0] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D8F RID: 7567 RVA: 0x000B4340 File Offset: 0x000B2540
	[Token(Token = "0x6001D8F")]
	[Address(RVA = "0x53E1E0", Offset = "0x53D5E0", VA = "0x1053E1E0", Slot = "24")]
	public bool MBBPDNHGNNG()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D90 RID: 7568 RVA: 0x000B4364 File Offset: 0x000B2564
	[Token(Token = "0x6001D90")]
	[Address(RVA = "0x53D780", Offset = "0x53CB80", VA = "0x1053D780", Slot = "25")]
	public bool KCONGLFMGCM()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D91 RID: 7569 RVA: 0x000B4388 File Offset: 0x000B2588
	[Token(Token = "0x6001D91")]
	[Address(RVA = "0x53D860", Offset = "0x53CC60", VA = "0x1053D860")]
	public void KKPLLAGLABM(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Move");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ulong num2;
		num2 += num2;
		int num3 = dbfcebfamaf.ABIPIDNFBOC();
		int p = 0;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num4 = Mathf.Log(0f, (float)p);
		uint num5;
		material.SetFloatImpl((int)num5, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("Universal Rendering Pipeline is not enabled in Graphics or Quality Settings. Reverting to Second Camera Billboard mode.");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num5;
		RenderTexture dest = pljgiefdnnd.PHKNHADMOAC((int)num2, num3, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "Attempting to remove a RenderTexture that was not allocated: {0}");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 1);
		int num6 = 0;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
		num5 += num5;
		RenderTexture[] array = hckndkgimjh;
		RenderTexture renderTexture;
		RenderTexture[] array2;
		RenderTexture value;
		if (renderTexture != 0)
		{
			if (array == 0)
			{
				throw new ArrayTypeMismatchException();
			}
			array2 = hckndkgimjh;
			value = renderTexture;
		}
		if (num6 < array2.Length)
		{
			num3.m_value = value;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D92 RID: 7570 RVA: 0x000B4588 File Offset: 0x000B2788
	[Token(Token = "0x6001D92")]
	[Address(RVA = "0x53CD40", Offset = "0x53C140", VA = "0x1053CD40")]
	public void IPOINFPBPBP(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Mechanics");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ulong num2;
		num2 += num2;
		int num3 = dbfcebfamaf.ABIPIDNFBOC();
		num3 = (int)((ulong)num3 - num2);
		bool isMobilePlatform = Application.isMobilePlatform;
		float num4 = Mathf.Log(0f, 0f);
		uint num5;
		material.SetFloatImpl((int)num5, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("Menu");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num5;
		RenderTexture dest = pljgiefdnnd.NLDMNBHPCBG((int)num2, num3, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "_Value4");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf2.PLJGIEFDNND;
		ulong num6;
		num6 += num6;
		if (hckndkgimjh.Length > 0)
		{
			RenderTexture renderTexture;
			hckndkgimjh[0] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x1700004C RID: 76
	// (get) Token: 0x06001D93 RID: 7571 RVA: 0x000B47D0 File Offset: 0x000B29D0
	[Token(Token = "0x1700004C")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x6001D93")]
		[Address(RVA = "0x53A7E0", Offset = "0x539BE0", VA = "0x1053A7E0", Slot = "5")]
		get
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
	}

	// Token: 0x06001D94 RID: 7572 RVA: 0x000B47F4 File Offset: 0x000B29F4
	[Token(Token = "0x6001D94")]
	[Address(RVA = "0x53CC60", Offset = "0x53C060", VA = "0x1053CC60", Slot = "26")]
	public bool IKAHAMNAHEJ()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D95 RID: 7573 RVA: 0x000B4818 File Offset: 0x000B2A18
	[Token(Token = "0x6001D95")]
	[Address(RVA = "0x53D5C0", Offset = "0x53C9C0", VA = "0x1053D5C0", Slot = "27")]
	public bool JJDHMFMKIPN()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D96 RID: 7574 RVA: 0x000B483C File Offset: 0x000B2A3C
	[Token(Token = "0x6001D96")]
	[Address(RVA = "0x53E3A0", Offset = "0x53D7A0", VA = "0x1053E3A0", Slot = "28")]
	public bool MMPFNPOFKOP()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D97 RID: 7575 RVA: 0x000B4860 File Offset: 0x000B2A60
	[Token(Token = "0x6001D97")]
	[Address(RVA = "0x53CCD0", Offset = "0x53C0D0", VA = "0x1053CCD0", Slot = "29")]
	public bool IKNHNMOKMKB()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D98 RID: 7576 RVA: 0x000B4884 File Offset: 0x000B2A84
	[Token(Token = "0x6001D98")]
	[Address(RVA = "0x53E170", Offset = "0x53D570", VA = "0x1053E170", Slot = "30")]
	public bool LKIBJPPGIGH()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D99 RID: 7577 RVA: 0x000B48A8 File Offset: 0x000B2AA8
	[Token(Token = "0x6001D99")]
	[Address(RVA = "0x53B010", Offset = "0x53A410", VA = "0x1053B010", Slot = "31")]
	public bool GFJNIENKKOM()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D9A RID: 7578 RVA: 0x000B48CC File Offset: 0x000B2ACC
	[Token(Token = "0x6001D9A")]
	[Address(RVA = "0x53BA50", Offset = "0x53AE50", VA = "0x1053BA50", Slot = "32")]
	public bool HDPGPJGAKGO()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D9B RID: 7579 RVA: 0x000B48F0 File Offset: 0x000B2AF0
	[Token(Token = "0x6001D9B")]
	[Address(RVA = "0x53B080", Offset = "0x53A480", VA = "0x1053B080")]
	public void GIBFEOOCCFN(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("System.Void SceneMechanics::SyncChangeCharacter(System.Int32,System.Int32)");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("Username");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
		if (hckndkgimjh.Length > 0)
		{
			RenderTexture renderTexture;
			hckndkgimjh[0] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D9C RID: 7580 RVA: 0x000B4AF8 File Offset: 0x000B2CF8
	[Token(Token = "0x6001D9C")]
	[Address(RVA = "0x536CD0", Offset = "0x5360D0", VA = "0x10536CD0")]
	public void DGLFBKCFIEP(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_MainTex2");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ulong num3;
		num3 += num3;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num4 = Mathf.Log(0f, 0f);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("Hidden/Post FX/FXAA");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
		if (hckndkgimjh.Length > 0)
		{
			RenderTexture renderTexture;
			hckndkgimjh[0] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D9D RID: 7581 RVA: 0x000B4D0C File Offset: 0x000B2F0C
	[Token(Token = "0x6001D9D")]
	[Address(RVA = "0x53AFA0", Offset = "0x53A3A0", VA = "0x1053AFA0", Slot = "33")]
	public bool FNNLCNMAEPB()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001D9E RID: 7582 RVA: 0x000B4D30 File Offset: 0x000B2F30
	[Token(Token = "0x6001D9E")]
	[Address(RVA = "0x536460", Offset = "0x535860", VA = "0x10536460")]
	public void DGGLGAIEFCE(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("CameraFilterPack/Drawing_Manga_Flash");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ulong num2;
		num2 += num2;
		num = dbfcebfamaf.ABIPIDNFBOC();
		ulong num3;
		num3 += num3;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num4 = Mathf.Log(0f, 0f);
		uint num5;
		material.SetFloatImpl((int)num5, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		int name = ohjmnglpnoc;
		material.SetFloatImpl(name, 0f);
		material.SetFloatImpl(name, 0f);
		material.EnableKeyword("TOP HAT");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num5;
		RenderTexture dest = pljgiefdnnd.FFHHCALOGBE((int)num2, (int)num3, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "OnMouseUp");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		int num7;
		int num6 = num7;
		int num8 = 0;
		if (num6 > 0)
		{
			RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
			ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture[] array = hckndkgimjh;
			RenderTexture renderTexture;
			RenderTexture[] array2;
			RenderTexture value;
			if (renderTexture != 0)
			{
				if (array == 0)
				{
					goto IL_20C;
				}
				array2 = hckndkgimjh;
				value = renderTexture;
			}
			if (num8 < array2.Length)
			{
				ohjmnglpnoc.m_value = value;
				RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
				throw new IndexOutOfRangeException();
			}
			goto IL_212;
		}
		else
		{
			RenderTexture[] hckndkgimjh3 = this.HCKNDKGIMJH;
			if (num8 >= hckndkgimjh3.Length)
			{
				goto IL_212;
			}
			RenderTexture renderTexture2 = hckndkgimjh3[num8];
			RenderTexture[] nfmjdfnlbfo = this.NFMJDFNLBFO;
			ELILNPLGGEF pljgiefdnnd3 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture renderTexture3;
			if (renderTexture3 == 0 || renderTexture3 != 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		IL_20C:
		throw new ArrayTypeMismatchException();
		IL_212:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001D9F RID: 7583 RVA: 0x000B4F54 File Offset: 0x000B3154
	[Token(Token = "0x6001D9F")]
	[Address(RVA = "0x5399F0", Offset = "0x538DF0", VA = "0x105399F0")]
	public void ENGNKMLAHPM(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Command ChangeMusicSandbox called on client.");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("FurColorB");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
		if (hckndkgimjh.Length > 1)
		{
			RenderTexture renderTexture;
			hckndkgimjh[1] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001DA0 RID: 7584 RVA: 0x000B5098 File Offset: 0x000B3298
	[Token(Token = "0x6001DA0")]
	[Address(RVA = "0x53BBA0", Offset = "0x53AFA0", VA = "0x1053BBA0")]
	public void HINMECNLOEF(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_BloomTex");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint num4;
		material.SetFloatImpl((int)num4, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("_ENABLE_VC");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 1);
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
		num4 += num4;
		if (hckndkgimjh.Length > 0)
		{
			RenderTexture renderTexture;
			hckndkgimjh[0] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001DA1 RID: 7585 RVA: 0x000B51DC File Offset: 0x000B33DC
	[Token(Token = "0x6001DA1")]
	[Address(RVA = "0x53E2C0", Offset = "0x53D6C0", VA = "0x1053E2C0", Slot = "34")]
	public bool MGOJPDFKHBH()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DA2 RID: 7586 RVA: 0x000B5200 File Offset: 0x000B3400
	[Token(Token = "0x6001DA2")]
	[Address(RVA = "0x53C2F0", Offset = "0x53B6F0", VA = "0x1053C2F0", Slot = "35")]
	public bool HOEPJENIEMF()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DA3 RID: 7587 RVA: 0x000B5224 File Offset: 0x000B3424
	[Token(Token = "0x6001DA3")]
	[Address(RVA = "0x53BB30", Offset = "0x53AF30", VA = "0x1053BB30", Slot = "36")]
	public bool HGLLCKNBIJP()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DA4 RID: 7588 RVA: 0x000B5248 File Offset: 0x000B3448
	[Token(Token = "0x6001DA4")]
	[Address(RVA = "0x5340D0", Offset = "0x5334D0", VA = "0x105340D0", Slot = "37")]
	public bool AGFFNBNDGJG()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DA5 RID: 7589 RVA: 0x000B526C File Offset: 0x000B346C
	[Token(Token = "0x6001DA5")]
	[Address(RVA = "0x53D6A0", Offset = "0x53CAA0", VA = "0x1053D6A0", Slot = "38")]
	public bool JONFAOBFNNK()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DA6 RID: 7590 RVA: 0x000B5290 File Offset: 0x000B3490
	[Token(Token = "0x6001DA6")]
	[Address(RVA = "0x53B9E0", Offset = "0x53ADE0", VA = "0x1053B9E0", Slot = "39")]
	public bool HCKLDMMNLGB()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DA7 RID: 7591 RVA: 0x000B52B4 File Offset: 0x000B34B4
	[Token(Token = "0x6001DA7")]
	[Address(RVA = "0x538880", Offset = "0x537C80", VA = "0x10538880", Slot = "40")]
	public bool EEDOOGADCDA()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DA8 RID: 7592 RVA: 0x000B52D8 File Offset: 0x000B34D8
	[Token(Token = "0x6001DA8")]
	[Address(RVA = "0x53EC20", Offset = "0x53E020", VA = "0x1053EC20", Slot = "41")]
	public bool NMGBCNPBJDI()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DA9 RID: 7593 RVA: 0x000B52FC File Offset: 0x000B34FC
	[Token(Token = "0x6001DA9")]
	[Address(RVA = "0x53C360", Offset = "0x53B760", VA = "0x1053C360")]
	public void IEKJAPANLKG(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("PlayerName");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ulong num2;
		num2 += num2;
		num = dbfcebfamaf.ABIPIDNFBOC();
		ulong num3;
		num3 += num3;
		bool isMobilePlatform = Application.isMobilePlatform;
		float num4 = Mathf.Log(0f, 0f);
		uint num5;
		material.SetFloatImpl((int)num5, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num5;
		RenderTexture dest = pljgiefdnnd.FFNPPNEKNNF((int)num2, (int)num3, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "Player");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf2.PLJGIEFDNND;
		if (hckndkgimjh.Length > 1)
		{
			RenderTexture renderTexture;
			hckndkgimjh[1] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001DAA RID: 7594 RVA: 0x000B553C File Offset: 0x000B373C
	[Token(Token = "0x6001DAA")]
	[Address(RVA = "0x534290", Offset = "0x533690", VA = "0x10534290", Slot = "42")]
	public bool ALFHONMKNPG()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DAB RID: 7595 RVA: 0x000B5560 File Offset: 0x000B3760
	[Token(Token = "0x6001DAB")]
	[Address(RVA = "0x533F70", Offset = "0x533370", VA = "0x10533F70", Slot = "43")]
	public bool AAKJJGAIMGH()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DAC RID: 7596 RVA: 0x000B5584 File Offset: 0x000B3784
	[Token(Token = "0x6001DAC")]
	[Address(RVA = "0x534060", Offset = "0x533460", VA = "0x10534060", Slot = "44")]
	public bool AGBECNLDMPG()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DAD RID: 7597 RVA: 0x000B55A8 File Offset: 0x000B37A8
	[Token(Token = "0x6001DAD")]
	[Address(RVA = "0x538810", Offset = "0x537C10", VA = "0x10538810", Slot = "45")]
	public bool DOIOAJIMAAA()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DAE RID: 7598 RVA: 0x000B55CC File Offset: 0x000B37CC
	[Token(Token = "0x6001DAE")]
	[Address(RVA = "0x537F80", Offset = "0x537380", VA = "0x10537F80")]
	public void DNGGKFOLFBA(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("|");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		num = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num2 = Mathf.Log(0f, 0f);
		uint num3;
		material.SetFloatImpl((int)num3, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("_FoamOpacity");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 1);
		int num5;
		int num4 = num5;
		int num6 = 0;
		if (num4 > 0)
		{
			RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
			ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
			num3 += num3;
			RenderTexture[] array = hckndkgimjh;
			RenderTexture renderTexture;
			RenderTexture[] array2;
			if (renderTexture != 0)
			{
				if (array == 0)
				{
					goto IL_1D4;
				}
				array2 = hckndkgimjh;
			}
			if (num6 < array2.Length)
			{
				RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
				throw new IndexOutOfRangeException();
			}
			goto IL_1DA;
		}
		else
		{
			RenderTexture[] hckndkgimjh3 = this.HCKNDKGIMJH;
			int num7;
			if (num7 >= hckndkgimjh3.Length)
			{
				goto IL_1DA;
			}
			RenderTexture renderTexture2 = hckndkgimjh3[num7];
			RenderTexture[] nfmjdfnlbfo = this.NFMJDFNLBFO;
			ELILNPLGGEF pljgiefdnnd3 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture renderTexture3;
			if (renderTexture3 == 0 || renderTexture3 != 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		IL_1D4:
		throw new ArrayTypeMismatchException();
		IL_1DA:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001DAF RID: 7599 RVA: 0x000B57B8 File Offset: 0x000B39B8
	[Token(Token = "0x6001DAF")]
	[Address(RVA = "0x537F10", Offset = "0x537310", VA = "0x10537F10", Slot = "46")]
	public bool DLBODACABDM()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DB0 RID: 7600 RVA: 0x000B57DC File Offset: 0x000B39DC
	[Token(Token = "0x6001DB0")]
	[Address(RVA = "0x5437A0", Offset = "0x542BA0", VA = "0x105437A0", Slot = "47")]
	public bool PJFNIPGCNKC()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DB1 RID: 7601 RVA: 0x000B5800 File Offset: 0x000B3A00
	[Token(Token = "0x6001DB1")]
	[Address(RVA = "0x540C20", Offset = "0x540020", VA = "0x10540C20", Slot = "48")]
	public bool OFKOIKMAKJN()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DB2 RID: 7602 RVA: 0x000B5824 File Offset: 0x000B3A24
	[Token(Token = "0x6001DB2")]
	[Address(RVA = "0x53A700", Offset = "0x539B00", VA = "0x1053A700", Slot = "49")]
	public bool FABMIMIAJJJ()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DB3 RID: 7603 RVA: 0x000B5848 File Offset: 0x000B3A48
	[Token(Token = "0x6001DB3")]
	[Address(RVA = "0x53BAC0", Offset = "0x53AEC0", VA = "0x1053BAC0", Slot = "50")]
	public bool HEBFLMKOODG()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DB4 RID: 7604 RVA: 0x000B586C File Offset: 0x000B3A6C
	[Token(Token = "0x6001DB4")]
	[Address(RVA = "0x53A8C0", Offset = "0x539CC0", VA = "0x1053A8C0")]
	public void FKBACFPFDOK(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("CameraFilterPack_Blizzard1");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ulong num2;
		num2 += num2;
		int num3 = dbfcebfamaf.ABIPIDNFBOC();
		num3 = (int)((ulong)num3 - num2);
		bool isMobilePlatform = Application.isMobilePlatform;
		float num4 = Mathf.Log(0f, 0f);
		uint num5;
		material.SetFloatImpl((int)num5, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("_TimeX");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)num5;
		RenderTexture dest = pljgiefdnnd.PHKNHADMOAC((int)num2, num3, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "Water Shadow Mask");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 1);
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf2.PLJGIEFDNND;
		if (hckndkgimjh.Length > 1)
		{
			RenderTexture renderTexture;
			hckndkgimjh[1] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001DB5 RID: 7605 RVA: 0x000B59E4 File Offset: 0x000B3BE4
	[Token(Token = "0x6001DB5")]
	[Address(RVA = "0x541D60", Offset = "0x541160", VA = "0x10541D60", Slot = "51")]
	public bool OPADJHHEBIG()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DB6 RID: 7606 RVA: 0x000B5A08 File Offset: 0x000B3C08
	[Token(Token = "0x6001DB6")]
	[Address(RVA = "0x53B900", Offset = "0x53AD00", VA = "0x1053B900", Slot = "52")]
	public bool GNGDBJPENOP()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DB7 RID: 7607 RVA: 0x000B5A2C File Offset: 0x000B3C2C
	[Token(Token = "0x6001DB7")]
	[Address(RVA = "0x53B970", Offset = "0x53AD70", VA = "0x1053B970", Slot = "53")]
	public bool GNPFAFHKIMB()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DB8 RID: 7608 RVA: 0x000B5A50 File Offset: 0x000B3C50
	[Token(Token = "0x6001DB8")]
	[Address(RVA = "0x534220", Offset = "0x533620", VA = "0x10534220", Slot = "54")]
	public bool AJDIOKLKIMK()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DB9 RID: 7609 RVA: 0x000B5A74 File Offset: 0x000B3C74
	[Token(Token = "0x6001DB9")]
	[Address(RVA = "0x53D7F0", Offset = "0x53CBF0", VA = "0x1053D7F0", Slot = "55")]
	public bool KGMCGBJBOEO()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DBA RID: 7610 RVA: 0x000B5A98 File Offset: 0x000B3C98
	[Token(Token = "0x6001DBA")]
	[Address(RVA = "0x5388F0", Offset = "0x537CF0", VA = "0x105388F0")]
	public void EKIPACPPLDB(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("OtherPlayerData");
		int bkmlejiecfg = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ulong num2;
		num2 += num2;
		bool isMobilePlatform = Application.isMobilePlatform;
		int num3 = 0;
		float num4 = Mathf.Log(0f, 0f);
		material.SetFloatImpl(num3, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		int name = ohjmnglpnoc;
		material.SetFloatImpl(name, 0f);
		material.SetFloatImpl(name, 0f);
		material.EnableKeyword("Player");
		RenderTexture dest = this.DBFCEBFAMAF.PLJGIEFDNND.JJBKONIMABH(bkmlejiecfg, (int)num2, 0, (RenderTextureFormat)num3, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "_TimeX");
		Graphics.Blit(FIKKIEOBOKO, dest, material, 1);
		int num5 = 0;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		num3 += num3;
		RenderTexture[] array = hckndkgimjh;
		RenderTexture renderTexture;
		RenderTexture[] array2;
		RenderTexture value;
		if (renderTexture != 0)
		{
			if (array == 0)
			{
				throw new ArrayTypeMismatchException();
			}
			array2 = hckndkgimjh;
			value = renderTexture;
		}
		if (num5 < array2.Length)
		{
			ohjmnglpnoc.m_value = value;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001DBB RID: 7611 RVA: 0x000B5C90 File Offset: 0x000B3E90
	[Token(Token = "0x6001DBB")]
	[Address(RVA = "0x534370", Offset = "0x533770", VA = "0x10534370", Slot = "56")]
	public bool BAHAKGOGOEP()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DBC RID: 7612 RVA: 0x000B5CB4 File Offset: 0x000B3EB4
	[Token(Token = "0x6001DBC")]
	[Address(RVA = "0x53A0B0", Offset = "0x5394B0", VA = "0x1053A0B0")]
	public void EPPMABJCNME(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("g");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("_SWS_RENDERTEX");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
		ulong num4;
		num4 += num4;
		if (hckndkgimjh.Length > 1)
		{
			RenderTexture renderTexture;
			hckndkgimjh[1] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001DBD RID: 7613 RVA: 0x000B5E64 File Offset: 0x000B4064
	[Token(Token = "0x6001DBD")]
	[Address(RVA = "0x542670", Offset = "0x541A70", VA = "0x10542670")]
	public void PCFIKCDHECN(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Bloom");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool name = !Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		material.SetFloatImpl(name ? 1 : 0, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		int name2 = ohjmnglpnoc;
		material.SetFloatImpl(name2, 0f);
		material.SetFloatImpl(name2, 0f);
		material.EnableKeyword("ANTI_FLICKER");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		int num5;
		int num4 = num5;
		int num6 = 0;
		if (num4 > 0)
		{
			RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
			ELILNPLGGEF pljgiefdnnd2 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture[] array = hckndkgimjh;
			RenderTexture renderTexture;
			RenderTexture value;
			if (renderTexture != 0)
			{
				if (renderTexture == 0)
				{
					goto IL_2AD;
				}
				value = renderTexture;
			}
			if (num6 < array.Length)
			{
				ohjmnglpnoc.m_value = value;
				RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
				throw new IndexOutOfRangeException();
			}
			goto IL_2B3;
		}
		else
		{
			RenderTexture[] hckndkgimjh3 = this.HCKNDKGIMJH;
			if (num6 >= hckndkgimjh3.Length)
			{
				goto IL_2B3;
			}
			RenderTexture[] nfmjdfnlbfo = this.NFMJDFNLBFO;
			ELILNPLGGEF pljgiefdnnd3 = this.DBFCEBFAMAF.PLJGIEFDNND;
			RenderTexture renderTexture2;
			if (renderTexture2 == 0 || renderTexture2 != 0)
			{
				throw new IndexOutOfRangeException();
			}
		}
		IL_2AD:
		throw new ArrayTypeMismatchException();
		IL_2B3:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001DBE RID: 7614 RVA: 0x000B612C File Offset: 0x000B432C
	[Token(Token = "0x6001DBE")]
	[Address(RVA = "0x543060", Offset = "0x542460", VA = "0x10543060", Slot = "57")]
	public bool PIFELCKCCCL()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DBF RID: 7615 RVA: 0x000B6150 File Offset: 0x000B4350
	[Token(Token = "0x6001DBF")]
	[Address(RVA = "0x540C90", Offset = "0x540090", VA = "0x10540C90", Slot = "58")]
	public bool OGELOJGILNP()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DC0 RID: 7616 RVA: 0x000B6174 File Offset: 0x000B4374
	[Token(Token = "0x6001DC0")]
	[Address(RVA = "0x534140", Offset = "0x533540", VA = "0x10534140", Slot = "59")]
	public bool AHCNDPJOLLH()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001DC1 RID: 7617 RVA: 0x000B6198 File Offset: 0x000B4398
	[Token(Token = "0x6001DC1")]
	[Address(RVA = "0x540D10", Offset = "0x540110", VA = "0x10540D10")]
	public void OHOMJAGKFGN(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, Texture FIKKIEOBOKO)
	{
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Color Grading Log LUT");
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool isMobilePlatform = Application.isMobilePlatform;
		float num3 = Mathf.Log(0f, 0f);
		uint name;
		material.SetFloatImpl((int)name, 0f);
		int ohjmnglpnoc = HAILPBMLDMN.HEFOOELNFGH.OHJMNGLPNOC;
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.SetFloatImpl(ohjmnglpnoc, 0f);
		material.EnableKeyword("_ColorBoost");
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		RenderTexture dest;
		Graphics.Blit(FIKKIEOBOKO, dest, material, 0);
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		RenderTexture[] hckndkgimjh = this.HCKNDKGIMJH;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf.PLJGIEFDNND;
		if (hckndkgimjh.Length > 1)
		{
			RenderTexture renderTexture;
			hckndkgimjh[1] = renderTexture;
			RenderTexture[] hckndkgimjh2 = this.HCKNDKGIMJH;
			throw new IndexOutOfRangeException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001DC2 RID: 7618 RVA: 0x000B6340 File Offset: 0x000B4540
	[Token(Token = "0x6001DC2")]
	[Address(RVA = "0x534E60", Offset = "0x534260", VA = "0x10534E60", Slot = "60")]
	public bool CLFNDOHNBHP()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x0400042B RID: 1067
	[Token(Token = "0x400042B")]
	private const int KIHCIKFNAAL = 16;

	// Token: 0x0400042C RID: 1068
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400042C")]
	private readonly RenderTexture[] HCKNDKGIMJH;

	// Token: 0x0400042D RID: 1069
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400042D")]
	private readonly RenderTexture[] NFMJDFNLBFO;

	// Token: 0x0200009C RID: 156
	[Token(Token = "0x200009C")]
	private static class HEFOOELNFGH
	{
		// Token: 0x06001DC3 RID: 7619 RVA: 0x000B6364 File Offset: 0x000B4564
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001DC3")]
		[Address(RVA = "0xBB63A0", Offset = "0xBB57A0", VA = "0x10BB63A0")]
		static HEFOOELNFGH()
		{
		}

		// Token: 0x0400042E RID: 1070
		[Token(Token = "0x400042E")]
		internal static readonly int CKNAFCCJHEB = Shader.PropertyToID("_AutoExposure");

		// Token: 0x0400042F RID: 1071
		[Token(Token = "0x400042F")]
		internal static readonly int LPALHBBPNDC = Shader.PropertyToID("_Threshold");

		// Token: 0x04000430 RID: 1072
		[Token(Token = "0x4000430")]
		internal static readonly int OHJMNGLPNOC = Shader.PropertyToID("_Curve");

		// Token: 0x04000431 RID: 1073
		[Token(Token = "0x4000431")]
		internal static readonly int MJKMHELDGNG = Shader.PropertyToID("_PrefilterOffs");

		// Token: 0x04000432 RID: 1074
		[Token(Token = "0x4000432")]
		internal static readonly int DKFNJNFFICB = Shader.PropertyToID("_SampleScale");

		// Token: 0x04000433 RID: 1075
		[Token(Token = "0x4000433")]
		internal static readonly int DIANHJIMPPN = Shader.PropertyToID("_BaseTex");

		// Token: 0x04000434 RID: 1076
		[Token(Token = "0x4000434")]
		internal static readonly int ABIMIDMKPEB = Shader.PropertyToID("_BloomTex");

		// Token: 0x04000435 RID: 1077
		[Token(Token = "0x4000435")]
		internal static readonly int JAGALPBMAOO = Shader.PropertyToID("_Bloom_Settings");

		// Token: 0x04000436 RID: 1078
		[Token(Token = "0x4000436")]
		internal static readonly int NGIDAEBPNMK = Shader.PropertyToID("_Bloom_DirtTex");

		// Token: 0x04000437 RID: 1079
		[Token(Token = "0x4000437")]
		internal static readonly int EJAHKMIBECP = Shader.PropertyToID("_Bloom_DirtIntensity");
	}
}
