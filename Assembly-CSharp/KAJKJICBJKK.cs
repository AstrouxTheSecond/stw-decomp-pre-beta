using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.PostProcessing;

// Token: 0x020000A9 RID: 169
[Token(Token = "0x20000A9")]
public sealed class KAJKJICBJKK : OAMBEMJPJAD<EyeAdaptationModel>
{
	// Token: 0x06001F3F RID: 7999 RVA: 0x000BE244 File Offset: 0x000BC444
	[Token(Token = "0x6001F3F")]
	[Address(RVA = "0x8AF150", Offset = "0x8AE550", VA = "0x108AF150", Slot = "11")]
	public bool APLAAODIMDA()
	{
		if (SystemInfo.supportsComputeShaders)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001F40 RID: 8000 RVA: 0x000BE270 File Offset: 0x000BC470
	[Token(Token = "0x6001F40")]
	[Address(RVA = "0x8B06D0", Offset = "0x8AFAD0", VA = "0x108B06D0", Slot = "12")]
	public bool GFJNIENKKOM()
	{
		if (SystemInfo.supportsComputeShaders)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001F41 RID: 8001 RVA: 0x000BE29C File Offset: 0x000BC49C
	[Token(Token = "0x6001F41")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "13")]
	public void FCMNGMOMLND()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F42 RID: 8002 RVA: 0x000BE2B0 File Offset: 0x000BC4B0
	[Token(Token = "0x6001F42")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "14")]
	public void ICKCPPOELCD()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F43 RID: 8003 RVA: 0x000BE2C4 File Offset: 0x000BC4C4
	[Token(Token = "0x6001F43")]
	[Address(RVA = "0x8B0140", Offset = "0x8AF540", VA = "0x108B0140")]
	public void FMFINFNEALP()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F44 RID: 8004 RVA: 0x000BE324 File Offset: 0x000BC524
	[Token(Token = "0x6001F44")]
	[Address(RVA = "0x8B17D0", Offset = "0x8B0BD0", VA = "0x108B17D0")]
	private Vector4 HLPODNABIDC()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F45 RID: 8005 RVA: 0x000BE340 File Offset: 0x000BC540
	[Token(Token = "0x6001F45")]
	[Address(RVA = "0x8B13D0", Offset = "0x8B07D0", VA = "0x108B13D0")]
	private Vector4 HAOEBJPKHPP()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F46 RID: 8006 RVA: 0x000BE35C File Offset: 0x000BC55C
	[Token(Token = "0x6001F46")]
	[Address(RVA = "0x8B2E20", Offset = "0x8B2220", VA = "0x108B2E20")]
	public Texture LPEHCFPDOAM(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN)
	{
		ComputeShader fnlbliopffh = this.FNLBLIOPFFH;
		bool flag;
		if (flag)
		{
			ComputeShader fnlbliopffh2 = Resources.Load<ComputeShader>("Prefabs/XFrameBillboard");
			this.FNLBLIOPFFH = fnlbliopffh2;
		}
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("XFrame/XFrame Default");
		if (this.HFBOMPCDFCN == (ulong)0L)
		{
			ComputeBuffer hfbompcdfcn = new ComputeBuffer(-124, 4);
			this.HFBOMPCDFCN = hfbompcdfcn;
		}
		KAJKJICBJKK.DNCFDKMJBNM = new uint[-35];
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		if (this.LMLDDHNDOHM.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		bool flag2;
		if (!flag2)
		{
			RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
			if (lmlddhndohm.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			if (lmlddhndohm[1].IsCreated())
			{
				goto IL_E2;
			}
		}
		RenderTexture[] lmlddhndohm2 = this.LMLDDHNDOHM;
		RenderTexture renderTexture = new RenderTexture(0, 1, 0, (RenderTextureFormat)((ulong)68L));
		RenderTexture[] array;
		RenderTexture renderTexture2;
		if (renderTexture != 0)
		{
			array = lmlddhndohm2;
			renderTexture2 = renderTexture;
		}
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = renderTexture2;
		IL_E2:
		if (this.LMLDDHNDOHM.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		bool flag3;
		if (!flag3)
		{
			RenderTexture[] lmlddhndohm3 = this.LMLDDHNDOHM;
			if (lmlddhndohm3.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			if (lmlddhndohm3[0].IsCreated())
			{
				goto IL_15B;
			}
		}
		RenderTexture[] lmlddhndohm4 = this.LMLDDHNDOHM;
		RenderTexture renderTexture3 = new RenderTexture(0, 0, 1, (RenderTextureFormat)((ulong)-109L));
		RenderTexture[] array2;
		RenderTexture renderTexture4;
		if (renderTexture3 != 0)
		{
			array2 = lmlddhndohm4;
			renderTexture4 = renderTexture3;
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = renderTexture4;
		IL_15B:
		ComputeBuffer hfbompcdfcn2 = this.HFBOMPCDFCN;
		int num = this.FNLBLIOPFFH.FindKernel("_BokehData");
		ComputeShader fnlbliopffh3 = this.FNLBLIOPFFH;
		RenderTexture renderTexture5;
		this.FNLBLIOPFFH.SetTexture(num, "5", renderTexture5);
		ComputeShader fnlbliopffh4 = this.FNLBLIOPFFH;
		ComputeShader fnlbliopffh5 = this.FNLBLIOPFFH;
		this.DBFCEBFAMAF.PLJGIEFDNND.FDHLLKJGDFI(renderTexture5);
		float num2 = Mathf.Clamp(0f, 0f, (float)num);
		int nhhanipahlk = 0;
		int nhhanipahlk2 = KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK;
		KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK = nhhanipahlk;
		int offielfhaha = KAJKJICBJKK.FOAOANBDKGI.OFFIELFHAHA;
		int name;
		material.SetFloatImpl(name, 0f);
		material.EnableKeyword("_AO_ApplyOcclusionTexture");
		if (!this.GMGJNENJPHJ && Application.isPlaying)
		{
			RenderTexture[] lmlddhndohm5 = this.LMLDDHNDOHM;
			int num3 = this.ANEHKFMJFNB;
			num3++;
			num3++;
			if (num3 >= lmlddhndohm5.Length)
			{
				throw new IndexOutOfRangeException();
			}
			RenderTexture renderTexture6 = lmlddhndohm5[num3];
			ulong num4;
			num4 += num4;
			num3 = (int)((ulong)num3 - num4);
			if (num3 >= lmlddhndohm5.Length)
			{
				throw new IndexOutOfRangeException();
			}
			RenderTexture renderTexture7 = lmlddhndohm5[num3];
			num3++;
			this.ANEHKFMJFNB = num3;
			RenderTexture ckkilnabhjl;
			this.CKKILNABHJL = ckkilnabhjl;
		}
		RenderTexture[] lmlddhndohm6 = this.LMLDDHNDOHM;
		if (lmlddhndohm6.Length > 0)
		{
			RenderTexture ckkilnabhjl2 = lmlddhndohm6[0];
			this.CKKILNABHJL = ckkilnabhjl2;
			int length = this.LMLDDHNDOHM.Length;
			if (this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)5L)))
			{
				RenderTexture cdjabkobdan = this.CDJABKOBDAN;
				bool flag4;
				if (flag4 || !this.CDJABKOBDAN.IsCreated())
				{
					this.CDJABKOBDAN = new RenderTexture(-1610612736, -21, 1, (RenderTextureFormat)((ulong)1L))
					{
						filterMode = (FilterMode)((ulong)1L),
						wrapMode = (TextureWrapMode)((ulong)1L)
					};
				}
				RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
				int llhohmclgjf = KAJKJICBJKK.FOAOANBDKGI.LLHOHMCLGJF;
				RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			}
			RenderTexture ckkilnabhjl3 = this.CKKILNABHJL;
			this.GMGJNENJPHJ = true;
			throw new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001F47 RID: 8007 RVA: 0x000BE6F8 File Offset: 0x000BC8F8
	[Token(Token = "0x6001F47")]
	[Address(RVA = "0x8B3A70", Offset = "0x8B2E70", VA = "0x108B3A70", Slot = "15")]
	public void NNLLFLNCCKE()
	{
		if (this.LMLDDHNDOHM.Length > 0)
		{
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F48 RID: 8008 RVA: 0x000BE754 File Offset: 0x000BC954
	[Token(Token = "0x6001F48")]
	[Address(RVA = "0x8B29E0", Offset = "0x8B1DE0", VA = "0x108B29E0", Slot = "16")]
	public void JNDLHEDHFLN()
	{
		if (this.LMLDDHNDOHM.Length > 0)
		{
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F49 RID: 8009 RVA: 0x000BE7B0 File Offset: 0x000BC9B0
	[Token(Token = "0x6001F49")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140")]
	public void LAGMCNGKAKG()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F4A RID: 8010 RVA: 0x000BE7C4 File Offset: 0x000BC9C4
	[Token(Token = "0x6001F4A")]
	[Address(RVA = "0x8AF290", Offset = "0x8AE690", VA = "0x108AF290")]
	public void CGCAACOFDFB()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F4B RID: 8011 RVA: 0x000BE824 File Offset: 0x000BCA24
	[Token(Token = "0x6001F4B")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "17")]
	public void ONEEKODCAIJ()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F4C RID: 8012 RVA: 0x000BE838 File Offset: 0x000BCA38
	[Token(Token = "0x6001F4C")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0")]
	public void ANLAPPEKCPN()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F4D RID: 8013 RVA: 0x000BE84C File Offset: 0x000BCA4C
	[Token(Token = "0x6001F4D")]
	[Address(RVA = "0x8B2840", Offset = "0x8B1C40", VA = "0x108B2840")]
	private Vector4 ILBLPABKNHM()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F4E RID: 8014 RVA: 0x000BE868 File Offset: 0x000BCA68
	[Token(Token = "0x6001F4E")]
	[Address(RVA = "0x8AF750", Offset = "0x8AEB50", VA = "0x108AF750", Slot = "18")]
	public void DHICKIBOPGA()
	{
		RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
		uint num;
		int num2;
		if (num < (uint)num2)
		{
			num += (uint)1;
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x06001F4F RID: 8015 RVA: 0x000BE8CC File Offset: 0x000BCACC
	[Token(Token = "0x17000055")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x6001F4F")]
		[Address(RVA = "0x8AFF40", Offset = "0x8AF340", VA = "0x108AFF40", Slot = "5")]
		get
		{
			if (SystemInfo.supportsComputeShaders)
			{
				return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
			}
			throw new NullReferenceException();
		}
	}

	// Token: 0x06001F50 RID: 8016 RVA: 0x000BE8F8 File Offset: 0x000BCAF8
	[Token(Token = "0x6001F50")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0")]
	public void LMOBFBLFKGI()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F51 RID: 8017 RVA: 0x000BE90C File Offset: 0x000BCB0C
	[Token(Token = "0x6001F51")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140")]
	public void DOHNKDOJPME()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F52 RID: 8018 RVA: 0x000BE920 File Offset: 0x000BCB20
	[Token(Token = "0x6001F52")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140")]
	public void AMNMIAHGCFD()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F53 RID: 8019 RVA: 0x000BE934 File Offset: 0x000BCB34
	[Token(Token = "0x6001F53")]
	[Address(RVA = "0x8B2DC0", Offset = "0x8B21C0", VA = "0x108B2DC0", Slot = "19")]
	public bool LKIBJPPGIGH()
	{
		return !SystemInfo.supportsComputeShaders || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001F54 RID: 8020 RVA: 0x000BE960 File Offset: 0x000BCB60
	[Token(Token = "0x6001F54")]
	[Address(RVA = "0x8AEDD0", Offset = "0x8AE1D0", VA = "0x108AEDD0", Slot = "20")]
	public void AEKIKCCFKOB()
	{
		if (this.LMLDDHNDOHM.Length > 0)
		{
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F55 RID: 8021 RVA: 0x000BE9BC File Offset: 0x000BCBBC
	[Token(Token = "0x6001F55")]
	[Address(RVA = "0x8AED60", Offset = "0x8AE160", VA = "0x108AED60", Slot = "21")]
	public bool ACIMKBGMHPN()
	{
		return !SystemInfo.supportsComputeShaders || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001F56 RID: 8022 RVA: 0x000BE9E8 File Offset: 0x000BCBE8
	[Token(Token = "0x6001F56")]
	[Address(RVA = "0x8B0610", Offset = "0x8AFA10", VA = "0x108B0610", Slot = "22")]
	public void GCGFJMNAEDO()
	{
		if (this.LMLDDHNDOHM.Length > 0)
		{
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F57 RID: 8023 RVA: 0x000BEA44 File Offset: 0x000BCC44
	[Token(Token = "0x6001F57")]
	[Address(RVA = "0x8AFCF0", Offset = "0x8AF0F0", VA = "0x108AFCF0")]
	public void EKHNHBJLGHE()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F58 RID: 8024 RVA: 0x000BEAA4 File Offset: 0x000BCCA4
	[Token(Token = "0x6001F58")]
	[Address(RVA = "0x8B1570", Offset = "0x8B0970", VA = "0x108B1570", Slot = "23")]
	public bool HCKLDMMNLGB()
	{
		return !SystemInfo.supportsComputeShaders || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001F59 RID: 8025 RVA: 0x000BEAD0 File Offset: 0x000BCCD0
	[Token(Token = "0x6001F59")]
	[Address(RVA = "0x8B3B30", Offset = "0x8B2F30", VA = "0x108B3B30")]
	private Vector4 OFAKBBCAEDJ()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F5A RID: 8026 RVA: 0x000BEAEC File Offset: 0x000BCCEC
	[Token(Token = "0x6001F5A")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140")]
	public void POAPGKIAEFF()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F5B RID: 8027 RVA: 0x000BEB00 File Offset: 0x000BCD00
	[Token(Token = "0x6001F5B")]
	[Address(RVA = "0x8AF1B0", Offset = "0x8AE5B0", VA = "0x108AF1B0", Slot = "7")]
	public override void BIOPDIPANOP()
	{
		int num = 0;
		int num2 = 0;
		RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
		int num3;
		if (num < num3)
		{
			num2++;
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F5C RID: 8028 RVA: 0x000BEB6C File Offset: 0x000BCD6C
	[Token(Token = "0x6001F5C")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0")]
	public void LBONPLEHNLJ()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F5D RID: 8029 RVA: 0x000BEB80 File Offset: 0x000BCD80
	[Token(Token = "0x6001F5D")]
	[Address(RVA = "0x8AF830", Offset = "0x8AEC30", VA = "0x108AF830")]
	private Vector4 DOPMLGKEHHH()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F5E RID: 8030 RVA: 0x000BEB9C File Offset: 0x000BCD9C
	[Token(Token = "0x6001F5E")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0")]
	public void CIEBJPOPILE()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F5F RID: 8031 RVA: 0x000BEBB0 File Offset: 0x000BCDB0
	[Token(Token = "0x6001F5F")]
	[Address(RVA = "0x8B4C10", Offset = "0x8B4010", VA = "0x108B4C10")]
	public Texture PJOAFJDJPKJ(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN)
	{
		ComputeShader fnlbliopffh = this.FNLBLIOPFFH;
		bool flag;
		if (flag)
		{
			ComputeShader fnlbliopffh2 = Resources.Load<ComputeShader>("_Value4");
			this.FNLBLIOPFFH = fnlbliopffh2;
		}
		LGABBHMEPDF kbiaimhkhoi = this.DBFCEBFAMAF.KBIAIMHKHOI;
		Dictionary<string, Material> bdealmiafkd = kbiaimhkhoi.BDEALMIAFKD;
		bool flag2;
		if (!flag2)
		{
			Shader shader = Shader.Find("|");
			bool flag3;
			if (!flag3)
			{
				Material material = new Material(shader);
				int num;
				num++;
				string arg;
				string text = string.Format("Hidden/Post FX/Screen Space Reflection", arg);
				Dictionary<string, Material> bdealmiafkd2 = kbiaimhkhoi.BDEALMIAFKD;
				throw new NullReferenceException();
			}
			RenderTexture cdjabkobdan;
			ArgumentException ex = new ArgumentException(string.Format("Respawning in ", cdjabkobdan));
		}
		else
		{
			if (this.HFBOMPCDFCN == (ulong)0L)
			{
				ComputeBuffer hfbompcdfcn = new ComputeBuffer(-37, 4);
				this.HFBOMPCDFCN = hfbompcdfcn;
			}
			KAJKJICBJKK.DNCFDKMJBNM = new uint[-22];
			ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
			if (this.LMLDDHNDOHM.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			bool flag4;
			if (!flag4)
			{
				RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
				if (lmlddhndohm.Length <= 1)
				{
					goto IL_39F;
				}
				if (lmlddhndohm[1].IsCreated())
				{
					goto IL_123;
				}
			}
			RenderTexture[] lmlddhndohm2 = this.LMLDDHNDOHM;
			RenderTexture renderTexture = new RenderTexture(0, 1, 0, (RenderTextureFormat)((ulong)6L));
			RenderTexture[] array;
			RenderTexture renderTexture2;
			if (renderTexture != 0)
			{
				array = lmlddhndohm2;
				renderTexture2 = renderTexture;
			}
			if (array.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[0] = renderTexture2;
			IL_123:
			if (this.LMLDDHNDOHM.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			bool flag5;
			if (!flag5)
			{
				RenderTexture[] lmlddhndohm3 = this.LMLDDHNDOHM;
				if (lmlddhndohm3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				if (lmlddhndohm3[0].IsCreated())
				{
					goto IL_19C;
				}
			}
			RenderTexture[] lmlddhndohm4 = this.LMLDDHNDOHM;
			RenderTexture renderTexture3 = new RenderTexture(1, 1, 0, (RenderTextureFormat)((ulong)123L));
			RenderTexture[] array2;
			RenderTexture renderTexture4;
			if (renderTexture3 != 0)
			{
				array2 = lmlddhndohm4;
				renderTexture4 = renderTexture3;
			}
			if (array2.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			array2[0] = renderTexture4;
			IL_19C:
			ComputeBuffer hfbompcdfcn2 = this.HFBOMPCDFCN;
			int num2 = this.FNLBLIOPFFH.FindKernel("|");
			ComputeShader fnlbliopffh3 = this.FNLBLIOPFFH;
			RenderTexture renderTexture5;
			this.FNLBLIOPFFH.SetTexture(num2, "Universal Rendering Pipeline is not enabled in Graphics or Quality Settings. Reverting to Second Camera Billboard mode.", renderTexture5);
			ComputeShader fnlbliopffh4 = this.FNLBLIOPFFH;
			ComputeShader fnlbliopffh5 = this.FNLBLIOPFFH;
			this.DBFCEBFAMAF.PLJGIEFDNND.EBPKFOHMFJG(renderTexture5);
			float num3 = Mathf.Clamp(0f, 0f, (float)num2);
			int nhhanipahlk = 0;
			int nhhanipahlk2 = KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK;
			KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK = nhhanipahlk;
			int offielfhaha = KAJKJICBJKK.FOAOANBDKGI.OFFIELFHAHA;
			Material material2;
			int name;
			material2.SetFloatImpl(name, 0f);
			material2.EnableKeyword("NetworkManager");
			if (!this.GMGJNENJPHJ && Application.isPlaying)
			{
				int anehkfmjfnb = this.ANEHKFMJFNB;
				ulong num4;
				num4 += num4;
				RenderTexture[] lmlddhndohm5 = this.LMLDDHNDOHM;
				int length = lmlddhndohm5.Length;
				if (anehkfmjfnb >= length)
				{
					throw new IndexOutOfRangeException();
				}
				RenderTexture source = lmlddhndohm5[anehkfmjfnb];
				if (anehkfmjfnb >= length)
				{
					throw new IndexOutOfRangeException();
				}
				RenderTexture renderTexture6 = lmlddhndohm5[anehkfmjfnb];
				Graphics.Blit(source, renderTexture6, material2, 0);
				int anehkfmjfnb2 = anehkfmjfnb + 1;
				this.ANEHKFMJFNB = anehkfmjfnb2;
				RenderTexture ckkilnabhjl = renderTexture6;
				this.CKKILNABHJL = ckkilnabhjl;
			}
			RenderTexture[] lmlddhndohm6 = this.LMLDDHNDOHM;
			if (lmlddhndohm6.Length > 0)
			{
				RenderTexture ckkilnabhjl2 = lmlddhndohm6[0];
				this.CKKILNABHJL = ckkilnabhjl2;
				RenderTexture renderTexture7 = this.LMLDDHNDOHM[0];
				Graphics.Blit(renderTexture7, renderTexture7);
				if (this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)3L)))
				{
					RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
					bool flag6;
					if (flag6 || !this.CDJABKOBDAN.IsCreated())
					{
						this.CDJABKOBDAN = new RenderTexture(24, -99, 0, (RenderTextureFormat)((ulong)0L))
						{
							filterMode = (FilterMode)((ulong)0L),
							wrapMode = (TextureWrapMode)((ulong)0L)
						};
					}
					RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
					int llhohmclgjf = KAJKJICBJKK.FOAOANBDKGI.LLHOHMCLGJF;
					RenderTexture cdjabkobdan = this.CDJABKOBDAN;
				}
				RenderTexture ckkilnabhjl3 = this.CKKILNABHJL;
				this.GMGJNENJPHJ = true;
				throw new NullReferenceException();
			}
			throw new IndexOutOfRangeException();
		}
		IL_39F:
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001F60 RID: 8032 RVA: 0x000BEFA0 File Offset: 0x000BD1A0
	[Token(Token = "0x6001F60")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140")]
	public void AKNIIMOFBGI()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F61 RID: 8033 RVA: 0x000BEFB4 File Offset: 0x000BD1B4
	[Token(Token = "0x6001F61")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140")]
	public void CELKFAJKPHI()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x000BEFC8 File Offset: 0x000BD1C8
	[Token(Token = "0x6001F62")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "24")]
	public void EJCFOMDGFJD()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x000BEFDC File Offset: 0x000BD1DC
	[Token(Token = "0x6001F63")]
	[Address(RVA = "0x8B39B0", Offset = "0x8B2DB0", VA = "0x108B39B0", Slot = "25")]
	public bool NAHBLNOFGPL()
	{
		return !SystemInfo.supportsComputeShaders || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x000BF008 File Offset: 0x000BD208
	[Token(Token = "0x6001F64")]
	[Address(RVA = "0x8B2D00", Offset = "0x8B2100", VA = "0x108B2D00", Slot = "26")]
	public void LCIHBFKEPEL()
	{
		if (this.LMLDDHNDOHM.Length > 0)
		{
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F65 RID: 8037 RVA: 0x000BF064 File Offset: 0x000BD264
	[Token(Token = "0x6001F65")]
	[Address(RVA = "0x8AEBD0", Offset = "0x8ADFD0", VA = "0x108AEBD0")]
	public void ABNHPNEBCNN()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F66 RID: 8038 RVA: 0x000BF0C4 File Offset: 0x000BD2C4
	[Token(Token = "0x6001F66")]
	[Address(RVA = "0x8B5930", Offset = "0x8B4D30", VA = "0x108B5930", Slot = "27")]
	public void PPPLNJCEDBM()
	{
		int num = 0;
		int num2 = 0;
		RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
		int num3;
		if (num < num3)
		{
			num2++;
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F67 RID: 8039 RVA: 0x000BF130 File Offset: 0x000BD330
	[Token(Token = "0x6001F67")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0")]
	public void KNBHFNKPGGJ()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F68 RID: 8040 RVA: 0x000BF144 File Offset: 0x000BD344
	[Token(Token = "0x6001F68")]
	[Address(RVA = "0x8AF020", Offset = "0x8AE420", VA = "0x108AF020", Slot = "28")]
	public bool AGBECNLDMPG()
	{
		return !SystemInfo.supportsComputeShaders || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001F69 RID: 8041 RVA: 0x000BF170 File Offset: 0x000BD370
	[Token(Token = "0x6001F69")]
	[Address(RVA = "0x8B0730", Offset = "0x8AFB30", VA = "0x108B0730")]
	public Texture GIBFEOOCCFN(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN)
	{
		ComputeShader fnlbliopffh = this.FNLBLIOPFFH;
		bool flag;
		if (flag)
		{
			ComputeShader fnlbliopffh2 = Resources.Load<ComputeShader>("Mechanics");
			this.FNLBLIOPFFH = fnlbliopffh2;
		}
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("BEAUTIFY_FRAME");
		if (this.HFBOMPCDFCN == (ulong)0L)
		{
			ComputeBuffer hfbompcdfcn = new ComputeBuffer(-77, 4);
			this.HFBOMPCDFCN = hfbompcdfcn;
		}
		KAJKJICBJKK.DNCFDKMJBNM = new uint[-38];
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num3 = 0;
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		if (this.LMLDDHNDOHM.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		bool flag2;
		if (!flag2)
		{
			RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
			if (lmlddhndohm.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			if (lmlddhndohm[0].IsCreated())
			{
				goto IL_FF;
			}
		}
		RenderTexture[] lmlddhndohm2 = this.LMLDDHNDOHM;
		RenderTexture renderTexture = new RenderTexture(0, 1, 1, (RenderTextureFormat)((ulong)-44L));
		RenderTexture[] array;
		RenderTexture renderTexture2;
		if (renderTexture != 0)
		{
			array = lmlddhndohm2;
			renderTexture2 = renderTexture;
		}
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array[0] = renderTexture2;
		IL_FF:
		if (this.LMLDDHNDOHM.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		bool flag3;
		if (!flag3)
		{
			RenderTexture[] lmlddhndohm3 = this.LMLDDHNDOHM;
			if (lmlddhndohm3.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			if (lmlddhndohm3[0].IsCreated())
			{
				goto IL_178;
			}
		}
		RenderTexture[] lmlddhndohm4 = this.LMLDDHNDOHM;
		RenderTexture renderTexture3 = new RenderTexture(0, 1, 1, (RenderTextureFormat)((ulong)-54L));
		RenderTexture[] array2;
		RenderTexture renderTexture4;
		if (renderTexture3 != 0)
		{
			array2 = lmlddhndohm4;
			renderTexture4 = renderTexture3;
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = renderTexture4;
		IL_178:
		ComputeBuffer hfbompcdfcn2 = this.HFBOMPCDFCN;
		int kernelIndex = this.FNLBLIOPFFH.FindKernel(" for ");
		ComputeShader fnlbliopffh3 = this.FNLBLIOPFFH;
		RenderTexture renderTexture5;
		this.FNLBLIOPFFH.SetTexture(kernelIndex, "_ColorG", renderTexture5);
		ComputeShader fnlbliopffh4 = this.FNLBLIOPFFH;
		this.DBFCEBFAMAF.PLJGIEFDNND.HJCGPILMDCJ(renderTexture5);
		float num4 = Mathf.Clamp(0f, 0f, 0f);
		int nhhanipahlk = 0;
		int nhhanipahlk2 = KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK;
		KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK = nhhanipahlk;
		int offielfhaha = KAJKJICBJKK.FOAOANBDKGI.OFFIELFHAHA;
		int x = num3;
		Vector4 vector;
		vector.x = (float)x;
		int name;
		material.SetFloatImpl(name, 0f);
		material.EnableKeyword(" for ");
		if (!this.GMGJNENJPHJ && Application.isPlaying)
		{
			RenderTexture[] lmlddhndohm5 = this.LMLDDHNDOHM;
			int num5 = this.ANEHKFMJFNB;
			num5++;
			ulong num6;
			num6 += num6;
			num5 = (int)((ulong)num5 - num6);
			int length = lmlddhndohm5.Length;
			if (num5 >= length)
			{
				throw new IndexOutOfRangeException();
			}
			RenderTexture renderTexture6 = lmlddhndohm5[num5];
			ulong num7;
			num7 += num7;
			RenderTexture renderTexture7 = this.LMLDDHNDOHM[num5];
			int num8 = num5 + 1;
			num8++;
			this.ANEHKFMJFNB = num8;
			RenderTexture ckkilnabhjl;
			this.CKKILNABHJL = ckkilnabhjl;
		}
		RenderTexture[] lmlddhndohm6 = this.LMLDDHNDOHM;
		if (lmlddhndohm6.Length > 0)
		{
			RenderTexture ckkilnabhjl2 = lmlddhndohm6[0];
			this.CKKILNABHJL = ckkilnabhjl2;
			RenderTexture renderTexture8 = this.LMLDDHNDOHM[1];
			Graphics.Blit(renderTexture8, renderTexture8);
			if (this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)3L)))
			{
				RenderTexture cdjabkobdan = this.CDJABKOBDAN;
				bool flag4;
				if (flag4 || !this.CDJABKOBDAN.IsCreated())
				{
					this.CDJABKOBDAN = new RenderTexture(193, 97, 1, (RenderTextureFormat)((ulong)1L))
					{
						filterMode = (FilterMode)((ulong)1L),
						wrapMode = (TextureWrapMode)((ulong)1L)
					};
				}
				RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
				int llhohmclgjf = KAJKJICBJKK.FOAOANBDKGI.LLHOHMCLGJF;
				RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			}
			RenderTexture ckkilnabhjl3 = this.CKKILNABHJL;
			this.GMGJNENJPHJ = true;
			throw new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x000BF538 File Offset: 0x000BD738
	[Token(Token = "0x6001F6A")]
	[Address(RVA = "0x8AF5C0", Offset = "0x8AE9C0", VA = "0x108AF5C0")]
	public void DEBJGANPKOK()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F6B RID: 8043 RVA: 0x000BF598 File Offset: 0x000BD798
	[Token(Token = "0x6001F6B")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140")]
	public void BCIKOPGBDBE()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F6C RID: 8044 RVA: 0x000BF5AC File Offset: 0x000BD7AC
	[Token(Token = "0x6001F6C")]
	[Address(RVA = "0x8AEAF0", Offset = "0x8ADEF0", VA = "0x108AEAF0", Slot = "29")]
	public void ABENJHLDICP()
	{
		RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
		uint num;
		int num2;
		if (num < (uint)num2)
		{
			num += (uint)1;
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F6D RID: 8045 RVA: 0x000BF610 File Offset: 0x000BD810
	[Token(Token = "0x6001F6D")]
	[Address(RVA = "0x8B2B60", Offset = "0x8B1F60", VA = "0x108B2B60")]
	private Vector4 LAONEDLGOBO()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F6E RID: 8046 RVA: 0x000BF62C File Offset: 0x000BD82C
	[Token(Token = "0x6001F6E")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140")]
	public void BAPHGAJPKOB()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F6F RID: 8047 RVA: 0x000BF640 File Offset: 0x000BD840
	[Token(Token = "0x6001F6F")]
	[Address(RVA = "0x8B3870", Offset = "0x8B2C70", VA = "0x108B3870", Slot = "30")]
	public void MBDBLMJMMDM()
	{
		RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
		uint num;
		int num2;
		if (num < (uint)num2)
		{
			num += (uint)1;
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F70 RID: 8048 RVA: 0x000BF6A4 File Offset: 0x000BD8A4
	[Token(Token = "0x6001F70")]
	[Address(RVA = "0x8B02D0", Offset = "0x8AF6D0", VA = "0x108B02D0")]
	private Vector4 FNFJKCKIBEC()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F71 RID: 8049 RVA: 0x000BF6C0 File Offset: 0x000BD8C0
	[Token(Token = "0x6001F71")]
	[Address(RVA = "0x8AF420", Offset = "0x8AE820", VA = "0x108AF420")]
	private Vector4 CGIPIDNPHNP()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F72 RID: 8050 RVA: 0x000BF6DC File Offset: 0x000BD8DC
	[Token(Token = "0x6001F72")]
	[Address(RVA = "0x8B3CD0", Offset = "0x8B30D0", VA = "0x108B3CD0", Slot = "31")]
	public bool OGELOJGILNP()
	{
		return !SystemInfo.supportsComputeShaders || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001F73 RID: 8051 RVA: 0x000BF708 File Offset: 0x000BD908
	[Token(Token = "0x6001F73")]
	[Address(RVA = "0x8B12F0", Offset = "0x8B06F0", VA = "0x108B12F0", Slot = "32")]
	public void GOIBDLDAIOF()
	{
		RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
		uint num;
		int num2;
		if (num < (uint)num2)
		{
			num += (uint)1;
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F74 RID: 8052 RVA: 0x000BF76C File Offset: 0x000BD96C
	[Token(Token = "0x6001F74")]
	[Address(RVA = "0x8AEE90", Offset = "0x8AE290", VA = "0x108AEE90")]
	public void AFHHHALGAGF()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F75 RID: 8053 RVA: 0x000BF7CC File Offset: 0x000BD9CC
	[Token(Token = "0x6001F75")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "33")]
	public void IEGIFENALGE()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F76 RID: 8054 RVA: 0x000BF7E0 File Offset: 0x000BD9E0
	[Token(Token = "0x6001F76")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "34")]
	public void ADHFMJNBCDF()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F77 RID: 8055 RVA: 0x000BF7F4 File Offset: 0x000BD9F4
	[Token(Token = "0x6001F77")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "35")]
	public void NCHJDAFLDLE()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F78 RID: 8056 RVA: 0x000BF808 File Offset: 0x000BDA08
	[Token(Token = "0x6001F78")]
	[Address(RVA = "0x8AFFA0", Offset = "0x8AF3A0", VA = "0x108AFFA0")]
	private Vector4 FKNLKCOHJKL()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F79 RID: 8057 RVA: 0x000BF824 File Offset: 0x000BDA24
	[Token(Token = "0x6001F79")]
	[Address(RVA = "0x8B15D0", Offset = "0x8B09D0", VA = "0x108B15D0")]
	private Vector4 HDPGGLDHCCG()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F7A RID: 8058 RVA: 0x000BF840 File Offset: 0x000BDA40
	[Token(Token = "0x6001F7A")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0")]
	public void DNDNJKBBJBN()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F7B RID: 8059 RVA: 0x000BF854 File Offset: 0x000BDA54
	[Token(Token = "0x6001F7B")]
	[Address(RVA = "0x8B1970", Offset = "0x8B0D70", VA = "0x108B1970")]
	private Vector4 HOGJHJHKFEN()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F7C RID: 8060 RVA: 0x000BF870 File Offset: 0x000BDA70
	[Token(Token = "0x6001F7C")]
	[Address(RVA = "0x8B4A80", Offset = "0x8B3E80", VA = "0x108B4A80")]
	public void PEHCNIIPGCE()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F7D RID: 8061 RVA: 0x000BF8D0 File Offset: 0x000BDAD0
	[Token(Token = "0x6001F7D")]
	[Address(RVA = "0x8B3D30", Offset = "0x8B3130", VA = "0x108B3D30")]
	private Vector4 OHJHMGCBBPB()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F7E RID: 8062 RVA: 0x000BF8EC File Offset: 0x000BDAEC
	[Token(Token = "0x6001F7E")]
	[Address(RVA = "0x8B5790", Offset = "0x8B4B90", VA = "0x108B5790")]
	private Vector4 PLNHGOMPJHA()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F7F RID: 8063 RVA: 0x000BF908 File Offset: 0x000BDB08
	[Token(Token = "0x6001F7F")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "36")]
	public void NKCEBNFMEKP()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F80 RID: 8064 RVA: 0x000BF91C File Offset: 0x000BDB1C
	[Token(Token = "0x6001F80")]
	[Address(RVA = "0x8AFB60", Offset = "0x8AEF60", VA = "0x108AFB60")]
	public void EDHPDKIFCMK()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F81 RID: 8065 RVA: 0x000BF97C File Offset: 0x000BDB7C
	[Token(Token = "0x6001F81")]
	[Address(RVA = "0x8AFE80", Offset = "0x8AF280", VA = "0x108AFE80", Slot = "37")]
	public void FGCCHKBEKEH()
	{
		if (this.LMLDDHNDOHM.Length > 1)
		{
		}
		ComputeBuffer hfbompcdfcn = this.HFBOMPCDFCN;
		if (hfbompcdfcn != 0)
		{
			hfbompcdfcn.Dispose();
		}
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		this.HFBOMPCDFCN = (ulong)0L;
		bool flag;
		if (flag)
		{
			this.CDJABKOBDAN.Release();
		}
		this.CDJABKOBDAN = (ulong)0L;
	}

	// Token: 0x06001F82 RID: 8066 RVA: 0x000BF9DC File Offset: 0x000BDBDC
	[Token(Token = "0x6001F82")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "38")]
	public void HHIBCEKCCJC()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F83 RID: 8067 RVA: 0x000BF9F0 File Offset: 0x000BDBF0
	[Token(Token = "0x6001F83")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140", Slot = "39")]
	public void DIJCEKNMMOF()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F84 RID: 8068 RVA: 0x000BFA04 File Offset: 0x000BDC04
	[Token(Token = "0x6001F84")]
	[Address(RVA = "0x8B26B0", Offset = "0x8B1AB0", VA = "0x108B26B0")]
	public void IGEINIHAECL()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F85 RID: 8069 RVA: 0x000BFA64 File Offset: 0x000BDC64
	[Token(Token = "0x6001F85")]
	[Address(RVA = "0x8B1B10", Offset = "0x8B0F10", VA = "0x108B1B10")]
	public Texture IEKJAPANLKG(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN)
	{
		ComputeShader fnlbliopffh = this.FNLBLIOPFFH;
		bool flag;
		if (flag)
		{
			ComputeShader fnlbliopffh2 = Resources.Load<ComputeShader>("Vertical");
			this.FNLBLIOPFFH = fnlbliopffh2;
		}
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_ScreenResolution");
		if (this.HFBOMPCDFCN == (ulong)0L)
		{
			ComputeBuffer hfbompcdfcn = new ComputeBuffer(-69, 3);
			this.HFBOMPCDFCN = hfbompcdfcn;
		}
		KAJKJICBJKK.DNCFDKMJBNM = new uint[75];
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num3 = 0;
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		if (this.LMLDDHNDOHM.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		bool flag2;
		if (!flag2)
		{
			RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
			if (lmlddhndohm.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			if (lmlddhndohm[1].IsCreated())
			{
				goto IL_FF;
			}
		}
		RenderTexture[] lmlddhndohm2 = this.LMLDDHNDOHM;
		RenderTexture renderTexture = new RenderTexture(1, 0, 1, (RenderTextureFormat)((ulong)46L));
		RenderTexture[] array;
		RenderTexture renderTexture2;
		if (renderTexture != 0)
		{
			array = lmlddhndohm2;
			renderTexture2 = renderTexture;
		}
		if (array.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array[1] = renderTexture2;
		IL_FF:
		if (this.LMLDDHNDOHM.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		bool flag3;
		if (!flag3)
		{
			RenderTexture[] lmlddhndohm3 = this.LMLDDHNDOHM;
			if (lmlddhndohm3.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			if (lmlddhndohm3[1].IsCreated())
			{
				goto IL_178;
			}
		}
		RenderTexture[] lmlddhndohm4 = this.LMLDDHNDOHM;
		RenderTexture renderTexture3 = new RenderTexture(1, 0, 0, (RenderTextureFormat)((ulong)-27L));
		RenderTexture[] array2;
		RenderTexture renderTexture4;
		if (renderTexture3 != 0)
		{
			array2 = lmlddhndohm4;
			renderTexture4 = renderTexture3;
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = renderTexture4;
		IL_178:
		ComputeBuffer hfbompcdfcn2 = this.HFBOMPCDFCN;
		int kernelIndex = this.FNLBLIOPFFH.FindKernel("Player");
		ComputeShader fnlbliopffh3 = this.FNLBLIOPFFH;
		RenderTexture renderTexture5;
		this.FNLBLIOPFFH.SetTexture(kernelIndex, "5", renderTexture5);
		ComputeShader fnlbliopffh4 = this.FNLBLIOPFFH;
		this.DBFCEBFAMAF.PLJGIEFDNND.OCJBHDPCEIH(renderTexture5);
		float num4 = Mathf.Clamp(0f, 0f, 0f);
		int nhhanipahlk = 0;
		int nhhanipahlk2 = KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK;
		KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK = nhhanipahlk;
		int num5 = KAJKJICBJKK.FOAOANBDKGI.OFFIELFHAHA;
		int x = num3;
		Vector4 vector;
		vector.x = (float)x;
		int name;
		material.SetFloatImpl(name, 0f);
		material.EnableKeyword("HideChat");
		if (!this.GMGJNENJPHJ && Application.isPlaying)
		{
			RenderTexture[] lmlddhndohm5 = this.LMLDDHNDOHM;
			int num6 = this.ANEHKFMJFNB + 1;
			num6++;
			if (num6 >= lmlddhndohm5.Length)
			{
				throw new IndexOutOfRangeException();
			}
			RenderTexture renderTexture6 = lmlddhndohm5[num6];
			ulong num7;
			num7 += num7;
			num5 = (int)((ulong)num5 - num7);
			if (num5 >= lmlddhndohm5.Length)
			{
				throw new IndexOutOfRangeException();
			}
			RenderTexture ckkilnabhjl = lmlddhndohm5[num5];
			int num8 = num5;
			num8++;
			this.CKKILNABHJL = ckkilnabhjl;
			this.ANEHKFMJFNB = num8;
		}
		RenderTexture[] lmlddhndohm6 = this.LMLDDHNDOHM;
		if (lmlddhndohm6.Length > 0)
		{
			RenderTexture ckkilnabhjl2 = lmlddhndohm6[0];
			this.CKKILNABHJL = ckkilnabhjl2;
			RenderTexture[] lmlddhndohm7 = this.LMLDDHNDOHM;
			if (this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)0L)))
			{
				RenderTexture cdjabkobdan = this.CDJABKOBDAN;
				bool flag4;
				if (flag4 || !this.CDJABKOBDAN.IsCreated())
				{
					this.CDJABKOBDAN = new RenderTexture(121, -126, 0, (RenderTextureFormat)((ulong)0L))
					{
						filterMode = (FilterMode)((ulong)0L),
						wrapMode = (TextureWrapMode)((ulong)1L)
					};
				}
				RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
				int llhohmclgjf = KAJKJICBJKK.FOAOANBDKGI.LLHOHMCLGJF;
				RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			}
			RenderTexture ckkilnabhjl3 = this.CKKILNABHJL;
			this.GMGJNENJPHJ = false;
			throw new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001F86 RID: 8070 RVA: 0x000BFE1C File Offset: 0x000BE01C
	[Token(Token = "0x6001F86")]
	[Address(RVA = "0x8B3ED0", Offset = "0x8B32D0", VA = "0x108B3ED0")]
	public Texture PCFIKCDHECN(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN)
	{
		ComputeShader fnlbliopffh = this.FNLBLIOPFFH;
		bool flag;
		if (flag)
		{
			ComputeShader fnlbliopffh2 = Resources.Load<ComputeShader>("Shaders/EyeHistogram");
			this.FNLBLIOPFFH = fnlbliopffh2;
		}
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Eye Adaptation");
		if (this.HFBOMPCDFCN == (ulong)0L)
		{
			ComputeBuffer hfbompcdfcn = new ComputeBuffer(64, 4);
			this.HFBOMPCDFCN = hfbompcdfcn;
		}
		KAJKJICBJKK.DNCFDKMJBNM = new uint[64];
		int num = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num3 = 0;
		ELILNPLGGEF pljgiefdnnd = this.DBFCEBFAMAF.PLJGIEFDNND;
		if (this.LMLDDHNDOHM.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		bool flag2;
		if (!flag2)
		{
			RenderTexture[] lmlddhndohm = this.LMLDDHNDOHM;
			if (lmlddhndohm.Length <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			if (lmlddhndohm[0].IsCreated())
			{
				goto IL_FF;
			}
		}
		RenderTexture[] lmlddhndohm2 = this.LMLDDHNDOHM;
		RenderTexture renderTexture = new RenderTexture(1, 1, 0, (RenderTextureFormat)((ulong)14L));
		RenderTexture[] array;
		RenderTexture renderTexture2;
		if (renderTexture != 0)
		{
			array = lmlddhndohm2;
			renderTexture2 = renderTexture;
		}
		if (array.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		array[0] = renderTexture2;
		IL_FF:
		if (this.LMLDDHNDOHM.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		bool flag3;
		if (!flag3)
		{
			RenderTexture[] lmlddhndohm3 = this.LMLDDHNDOHM;
			if (lmlddhndohm3.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			if (lmlddhndohm3[1].IsCreated())
			{
				goto IL_178;
			}
		}
		RenderTexture[] lmlddhndohm4 = this.LMLDDHNDOHM;
		RenderTexture renderTexture3 = new RenderTexture(1, 1, 0, (RenderTextureFormat)((ulong)14L));
		RenderTexture[] array2;
		RenderTexture renderTexture4;
		if (renderTexture3 != 0)
		{
			array2 = lmlddhndohm4;
			renderTexture4 = renderTexture3;
		}
		if (array2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		array2[1] = renderTexture4;
		IL_178:
		ComputeBuffer hfbompcdfcn2 = this.HFBOMPCDFCN;
		int kernelIndex = this.FNLBLIOPFFH.FindKernel("KEyeHistogram");
		ComputeShader fnlbliopffh3 = this.FNLBLIOPFFH;
		RenderTexture renderTexture5;
		this.FNLBLIOPFFH.SetTexture(kernelIndex, "_Source", renderTexture5);
		ComputeShader fnlbliopffh4 = this.FNLBLIOPFFH;
		this.DBFCEBFAMAF.PLJGIEFDNND.HDLDKCALLOO(renderTexture5);
		float num4 = Mathf.Clamp(0f, 0f, 0f);
		int num5 = 0;
		int nhhanipahlk = KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK;
		KAJKJICBJKK.FOAOANBDKGI.NHHANIPAHLK = num5;
		int offielfhaha = KAJKJICBJKK.FOAOANBDKGI.OFFIELFHAHA;
		int x = num3;
		Vector4 vector;
		vector.x = (float)x;
		int name;
		material.SetFloatImpl(name, 0f);
		material.EnableKeyword("AUTO_KEY_VALUE");
		if (!this.GMGJNENJPHJ && Application.isPlaying)
		{
			RenderTexture[] lmlddhndohm5 = this.LMLDDHNDOHM;
			int num6 = this.ANEHKFMJFNB;
			int num7 = num6 + 1;
			num7++;
			int length = lmlddhndohm5.Length;
			if (num7 >= length)
			{
				throw new IndexOutOfRangeException();
			}
			RenderTexture renderTexture6 = lmlddhndohm5[num7];
			num6 += 2;
			num6++;
			if (num6 >= length)
			{
				throw new IndexOutOfRangeException();
			}
			RenderTexture renderTexture7 = lmlddhndohm5[num6];
			RenderTexture source;
			Graphics.Blit(source, renderTexture7, material, num5);
			int num8 = num6;
			num8++;
			num8++;
			this.ANEHKFMJFNB = num8;
			this.CKKILNABHJL = renderTexture7;
		}
		RenderTexture[] lmlddhndohm6 = this.LMLDDHNDOHM;
		if (lmlddhndohm6.Length > 0)
		{
			RenderTexture ckkilnabhjl = lmlddhndohm6[0];
			this.CKKILNABHJL = ckkilnabhjl;
			int length2 = this.LMLDDHNDOHM.Length;
			if (this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)5L)))
			{
				RenderTexture cdjabkobdan = this.CDJABKOBDAN;
				bool flag4;
				if (flag4 || !this.CDJABKOBDAN.IsCreated())
				{
					this.CDJABKOBDAN = new RenderTexture(256, 128, 0, (RenderTextureFormat)((ulong)0L))
					{
						filterMode = (FilterMode)((ulong)0L),
						wrapMode = (TextureWrapMode)((ulong)1L)
					};
				}
				RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
				int llhohmclgjf = KAJKJICBJKK.FOAOANBDKGI.LLHOHMCLGJF;
				RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			}
			RenderTexture ckkilnabhjl2 = this.CKKILNABHJL;
			this.GMGJNENJPHJ = false;
			throw new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001F87 RID: 8071 RVA: 0x000C01FC File Offset: 0x000BE3FC
	[Token(Token = "0x6001F87")]
	[Address(RVA = "0x8B2AA0", Offset = "0x8B1EA0", VA = "0x108B2AA0", Slot = "40")]
	public bool KBCDPCONEFG()
	{
		return !SystemInfo.supportsComputeShaders || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001F88 RID: 8072 RVA: 0x000C0228 File Offset: 0x000BE428
	[Token(Token = "0x6001F88")]
	[Address(RVA = "0x8AF140", Offset = "0x8AE540", VA = "0x108AF140", Slot = "41")]
	public void MICDHENNAMK()
	{
		this.GMGJNENJPHJ = false;
	}

	// Token: 0x06001F89 RID: 8073 RVA: 0x000C023C File Offset: 0x000BE43C
	[Token(Token = "0x6001F89")]
	[Address(RVA = "0x8B0470", Offset = "0x8AF870", VA = "0x108B0470")]
	private Vector4 GAHNHOCGKLC()
	{
		int <LBMEDLCEGIG>k__BackingField = 0;
		this.<LBMEDLCEGIG>k__BackingField = <LBMEDLCEGIG>k__BackingField;
		throw new NullReferenceException();
	}

	// Token: 0x06001F8A RID: 8074 RVA: 0x000C0258 File Offset: 0x000BE458
	[Token(Token = "0x6001F8A")]
	[Address(RVA = "0x8B3A10", Offset = "0x8B2E10", VA = "0x108B3A10", Slot = "42")]
	public bool NMGBCNPBJDI()
	{
		if (SystemInfo.supportsComputeShaders)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001F8B RID: 8075 RVA: 0x000C0284 File Offset: 0x000BE484
	[Token(Token = "0x6001F8B")]
	[Address(RVA = "0x8B3950", Offset = "0x8B2D50", VA = "0x108B3950", Slot = "43")]
	public bool MGOJPDFKHBH()
	{
		if (SystemInfo.supportsComputeShaders)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001F8C RID: 8076 RVA: 0x000C02B0 File Offset: 0x000BE4B0
	[Token(Token = "0x6001F8C")]
	[Address(RVA = "0x8AF9D0", Offset = "0x8AEDD0", VA = "0x108AF9D0")]
	public void EAMNDNNAFMO()
	{
		RenderTexture cdjabkobdan = this.CDJABKOBDAN;
		bool flag;
		if (!flag && this.CDJABKOBDAN.IsCreated())
		{
			float x = this.DBFCEBFAMAF.ACPPENOOIDN().x;
			int width = Screen.width;
			RenderTexture cdjabkobdan2 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan3 = this.CDJABKOBDAN;
			RenderTexture cdjabkobdan4 = this.CDJABKOBDAN;
		}
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x000C0310 File Offset: 0x000BE510
	[Token(Token = "0x6001F8D")]
	[Address(RVA = "0x8B1770", Offset = "0x8B0B70", VA = "0x108B1770", Slot = "44")]
	public bool HGLLCKNBIJP()
	{
		if (SystemInfo.supportsComputeShaders)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001F8E RID: 8078 RVA: 0x000C033C File Offset: 0x000BE53C
	[Token(Token = "0x6001F8E")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "45")]
	public void ACKGBBDOFHF()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F8F RID: 8079 RVA: 0x000C0350 File Offset: 0x000BE550
	[Token(Token = "0x6001F8F")]
	[Address(RVA = "0x8AF080", Offset = "0x8AE480", VA = "0x108AF080", Slot = "46")]
	public bool AGFFNBNDGJG()
	{
		if (SystemInfo.supportsComputeShaders)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001F90 RID: 8080 RVA: 0x000C037C File Offset: 0x000BE57C
	[Token(Token = "0x6001F90")]
	[Address(RVA = "0x8AEDC0", Offset = "0x8AE1C0", VA = "0x108AEDC0", Slot = "6")]
	public override void BJFHOCNDOIO()
	{
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x06001F91 RID: 8081 RVA: 0x000C0390 File Offset: 0x000BE590
	[Token(Token = "0x6001F91")]
	[Address(RVA = "0x8AF0E0", Offset = "0x8AE4E0", VA = "0x108AF0E0", Slot = "47")]
	public bool AIBCEBOIIAG()
	{
		if (SystemInfo.supportsComputeShaders)
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001F92 RID: 8082 RVA: 0x000C03BC File Offset: 0x000BE5BC
	[Token(Token = "0x6001F92")]
	[Address(RVA = "0x8B2B00", Offset = "0x8B1F00", VA = "0x108B2B00", Slot = "48")]
	public bool KCONGLFMGCM()
	{
		if (SystemInfo.supportsComputeShaders)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x000C03E8 File Offset: 0x000BE5E8
	[Token(Token = "0x6001F93")]
	[Address(RVA = "0x8B5A10", Offset = "0x8B4E10", VA = "0x108B5A10")]
	public KAJKJICBJKK()
	{
		RenderTexture[] lmlddhndohm = new RenderTexture[2];
		this.LMLDDHNDOHM = lmlddhndohm;
		this.GMGJNENJPHJ = true;
	}

	// Token: 0x04000479 RID: 1145
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000479")]
	private ComputeShader FNLBLIOPFFH;

	// Token: 0x0400047A RID: 1146
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400047A")]
	private ComputeBuffer HFBOMPCDFCN;

	// Token: 0x0400047B RID: 1147
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400047B")]
	private readonly RenderTexture[] LMLDDHNDOHM;

	// Token: 0x0400047C RID: 1148
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400047C")]
	private int ANEHKFMJFNB;

	// Token: 0x0400047D RID: 1149
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400047D")]
	private RenderTexture CKKILNABHJL;

	// Token: 0x0400047E RID: 1150
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400047E")]
	private RenderTexture CDJABKOBDAN;

	// Token: 0x0400047F RID: 1151
	[Token(Token = "0x400047F")]
	private static uint[] DNCFDKMJBNM;

	// Token: 0x04000480 RID: 1152
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000480")]
	private bool GMGJNENJPHJ;

	// Token: 0x04000481 RID: 1153
	[Token(Token = "0x4000481")]
	private const int BKIHEJGIAHK = 64;

	// Token: 0x04000482 RID: 1154
	[Token(Token = "0x4000482")]
	private const int MNBDNNGOFLP = 16;

	// Token: 0x04000483 RID: 1155
	[Token(Token = "0x4000483")]
	private const int BPJJKMHLMID = 16;

	// Token: 0x020000AA RID: 170
	[Token(Token = "0x20000AA")]
	private static class FOAOANBDKGI
	{
		// Token: 0x06001F94 RID: 8084 RVA: 0x000C040C File Offset: 0x000BE60C
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001F94")]
		[Address(RVA = "0x8AE750", Offset = "0x8ADB50", VA = "0x108AE750")]
		static FOAOANBDKGI()
		{
		}

		// Token: 0x04000484 RID: 1156
		[Token(Token = "0x4000484")]
		internal static readonly int NHHANIPAHLK = Shader.PropertyToID("_Params");

		// Token: 0x04000485 RID: 1157
		[Token(Token = "0x4000485")]
		internal static readonly int OFFIELFHAHA = Shader.PropertyToID("_Speed");

		// Token: 0x04000486 RID: 1158
		[Token(Token = "0x4000486")]
		internal static readonly int CDHDBHAAMHH = Shader.PropertyToID("_ScaleOffsetRes");

		// Token: 0x04000487 RID: 1159
		[Token(Token = "0x4000487")]
		internal static readonly int EMLLFFILCHJ = Shader.PropertyToID("_ExposureCompensation");

		// Token: 0x04000488 RID: 1160
		[Token(Token = "0x4000488")]
		internal static readonly int CKNAFCCJHEB = Shader.PropertyToID("_AutoExposure");

		// Token: 0x04000489 RID: 1161
		[Token(Token = "0x4000489")]
		internal static readonly int LLHOHMCLGJF = Shader.PropertyToID("_DebugWidth");
	}
}
