using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.PostProcessing;

// Token: 0x020000A5 RID: 165
[Token(Token = "0x20000A5")]
public sealed class NCPBOALBHKE : OAMBEMJPJAD<DepthOfFieldModel>
{
	// Token: 0x06001EC5 RID: 7877 RVA: 0x000BAE28 File Offset: 0x000B9028
	[Token(Token = "0x6001EC5")]
	[Address(RVA = "0xC8ADE0", Offset = "0xC8A1E0", VA = "0x10C8ADE0")]
	public void HMIPDHOJNHK(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-54L)))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)90L));
		}
		float num = this.HLHCPADDGDL();
		float num2 = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("FOG_LINEAR");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.FFNPPNEKNNF(bkmlejiecfg, kbdhidgldki, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "/");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.HKNCLDPFPIJ(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat2);
		Graphics.Blit(this.JKJCMKJILME, temporary, mat, 0);
		this.DBFCEBFAMAF.PLJGIEFDNND.JIDGCBDIOHC(pgnedejdekn);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag2;
		if (flag2)
		{
		}
		RenderTexture jkjcmkjilme2 = temporary;
		this.JKJCMKJILME = jkjcmkjilme2;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num3 = dbfcebfamaf3.HCHOLDPOLHH();
		int num4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ulong num5;
		num5 += num5;
		num5 += num5;
		RenderTexture renderTexture = pljgiefdnnd2.GFAKPCMJEON((int)num5, (int)num5, 1, (RenderTextureFormat)((ulong)48L), (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "_Amount");
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num6 = dbfcebfamaf4.HCHOLDPOLHH();
		int num7 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd3;
		num7 = (int)((ulong)num7 + num5);
		int num8 = num6;
		num8 = (int)((ulong)num8 + num5);
		RenderTexture pgnedejdekn2 = elilnplggef2.FFNPPNEKNNF(num8, num7, 1, (RenderTextureFormat)((ulong)48L), (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "_ENABLE_SHADOWS");
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		elilnplggef2.NKFELINNCFD = typeof(Vector4).TypeHandle;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
		{
		}
		this.DBFCEBFAMAF.LIIPAPHHMJM();
		this.DBFCEBFAMAF.PLJGIEFDNND.HDLDKCALLOO(pgnedejdekn2);
	}

	// Token: 0x06001EC6 RID: 7878 RVA: 0x000BB08C File Offset: 0x000B928C
	[Token(Token = "0x6001EC6")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "11")]
	public DepthTextureMode AMIELAJKCOG()
	{
	}

	// Token: 0x06001EC7 RID: 7879 RVA: 0x000BB09C File Offset: 0x000B929C
	[Token(Token = "0x6001EC7")]
	[Address(RVA = "0xC879F0", Offset = "0xC86DF0", VA = "0x10C879F0")]
	public void CAJJNDOENMC(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-111L));
		if (!flag)
		{
			bool flag2 = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)29L));
		}
		Camera penolhjohed;
		if (flag)
		{
			penolhjohed = this.DBFCEBFAMAF.PENOLHJOHED;
			float fieldOfView = penolhjohed.fieldOfView;
		}
		float num = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("LOBBY - ");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.FKDFCPPBABP(bkmlejiecfg, kbdhidgldki, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "|");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.MBHCFONHGCD(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat2);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		RenderTexture dest = temporary;
		Graphics.Blit(jkjcmkjilme, dest, mat, 0);
		this.DBFCEBFAMAF.PLJGIEFDNND.NPEMMKNNHJN(pgnedejdekn);
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		bool flag3;
		if (flag3)
		{
		}
		RenderTexture jkjcmkjilme3 = temporary;
		this.JKJCMKJILME = jkjcmkjilme3;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num2 = dbfcebfamaf3.HCHOLDPOLHH();
		int kbdhidgldki3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		uint bkmlejiecfg3;
		RenderTexture renderTexture = pljgiefdnnd2.IHLLPCHLDJE((int)bkmlejiecfg3, kbdhidgldki3, 0, (RenderTextureFormat)((ulong)-31L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "NEWSID");
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num3 = dbfcebfamaf4.HCHOLDPOLHH();
		int num4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd3;
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		Camera nkfelinncfd = penolhjohed;
		elilnplggef2.NKFELINNCFD = nkfelinncfd;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)2L)))
		{
		}
		this.DBFCEBFAMAF.AGMKADOGBMA();
		RenderTexture pgnedejdekn2;
		this.DBFCEBFAMAF.PLJGIEFDNND.HDLDKCALLOO(pgnedejdekn2);
	}

	// Token: 0x06001EC8 RID: 7880 RVA: 0x000BB2D4 File Offset: 0x000B94D4
	[Token(Token = "0x6001EC8")]
	[Address(RVA = "0xC88E10", Offset = "0xC88210", VA = "0x10C88E10", Slot = "12")]
	public bool ECENKJDPJPN()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return !dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001EC9 RID: 7881 RVA: 0x000BB2F8 File Offset: 0x000B94F8
	[Token(Token = "0x6001EC9")]
	[Address(RVA = "0xC86F80", Offset = "0xC86380", VA = "0x10C86F80")]
	public void BHGOIHONPOJ(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)65L));
		if (!flag)
		{
			bool flag2 = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)79L));
		}
		Camera penolhjohed;
		if (flag)
		{
			penolhjohed = this.DBFCEBFAMAF.PENOLHJOHED;
			float fieldOfView = penolhjohed.fieldOfView;
		}
		float num = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("Custard Amount: ");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.HDEJCOLHEED(bkmlejiecfg, kbdhidgldki, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "Connecting");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.PAMNPGPEKBA(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat2);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		RenderTexture dest = temporary;
		Graphics.Blit(jkjcmkjilme, dest, mat, 0);
		this.DBFCEBFAMAF.PLJGIEFDNND.JIDGCBDIOHC(pgnedejdekn);
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		bool flag3;
		if (flag3)
		{
		}
		RenderTexture jkjcmkjilme3 = temporary;
		this.JKJCMKJILME = jkjcmkjilme3;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int bkmlejiecfg3 = dbfcebfamaf3.HCHOLDPOLHH();
		int kbdhidgldki3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTexture renderTexture = pljgiefdnnd2.JCLMJGPBPKC(bkmlejiecfg3, kbdhidgldki3, 1, (RenderTextureFormat)((ulong)106L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)");
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num2 = dbfcebfamaf4.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd3;
		ulong num4;
		num4 += num4;
		num4 += num4;
		RenderTexture pgnedejdekn2 = elilnplggef2.JJBKONIMABH((int)num4, (int)num4, 1, (RenderTextureFormat)((ulong)106L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "New scene! Do all requests here for syncing...");
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		Camera nkfelinncfd = penolhjohed;
		elilnplggef2.NKFELINNCFD = nkfelinncfd;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)2L)))
		{
		}
		this.DBFCEBFAMAF.LIIPAPHHMJM();
		this.DBFCEBFAMAF.PLJGIEFDNND.BOPGMIOHCIK(pgnedejdekn2);
	}

	// Token: 0x06001ECA RID: 7882 RVA: 0x000BB558 File Offset: 0x000B9758
	[Token(Token = "0x6001ECA")]
	[Address(RVA = "0xC8CF50", Offset = "0xC8C350", VA = "0x10C8CF50")]
	private RenderTextureFormat MGHPPDFNGIK(RenderTextureFormat DEIMABJKMCI, RenderTextureFormat FMKPLAPGJFD)
	{
		if (!SystemInfo.SupportsRenderTextureFormat(DEIMABJKMCI))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat(FMKPLAPGJFD);
		}
		return DEIMABJKMCI;
	}

	// Token: 0x06001ECB RID: 7883 RVA: 0x000BB578 File Offset: 0x000B9778
	[Token(Token = "0x6001ECB")]
	[Address(RVA = "0xC8AD10", Offset = "0xC8A110", VA = "0x10C8AD10")]
	private float HLHCPADDGDL()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001ECC RID: 7884 RVA: 0x000BB59C File Offset: 0x000B979C
	[Token(Token = "0x6001ECC")]
	[Address(RVA = "0xC8D270", Offset = "0xC8C670", VA = "0x10C8D270")]
	private float ODHGAFLNIBJ()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001ECD RID: 7885 RVA: 0x000BB5C0 File Offset: 0x000B97C0
	[Token(Token = "0x6001ECD")]
	[Address(RVA = "0xC8A1F0", Offset = "0xC895F0", VA = "0x10C8A1F0", Slot = "13")]
	public bool HDPGPJGAKGO()
	{
		return true;
	}

	// Token: 0x06001ECE RID: 7886 RVA: 0x000BB5E4 File Offset: 0x000B97E4
	[Token(Token = "0x6001ECE")]
	[Address(RVA = "0xC8DCC0", Offset = "0xC8D0C0", VA = "0x10C8DCC0")]
	private bool PAMNPGPEKBA(int BKMLEJIECFG, int KBDHIDGLDKI)
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag = this.JKJCMKJILME.IsCreated();
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		RenderTexture jkjcmkjilme3 = this.JKJCMKJILME;
		bool result;
		return result;
	}

	// Token: 0x06001ECF RID: 7887 RVA: 0x000BB620 File Offset: 0x000B9820
	[Token(Token = "0x6001ECF")]
	[Address(RVA = "0xC8DD80", Offset = "0xC8D180", VA = "0x10C8DD80")]
	private float PCCIDLBDEED()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001ED0 RID: 7888 RVA: 0x000BB644 File Offset: 0x000B9844
	[Token(Token = "0x6001ED0")]
	[Address(RVA = "0xC8D0B0", Offset = "0xC8C4B0", VA = "0x10C8D0B0")]
	private bool NIHNAECLKON(int BKMLEJIECFG, int KBDHIDGLDKI)
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag = this.JKJCMKJILME.IsCreated();
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		RenderTexture jkjcmkjilme3 = this.JKJCMKJILME;
		bool result;
		return result;
	}

	// Token: 0x06001ED1 RID: 7889 RVA: 0x000BB680 File Offset: 0x000B9880
	[Token(Token = "0x6001ED1")]
	[Address(RVA = "0xC8D1C0", Offset = "0xC8C5C0", VA = "0x10C8D1C0")]
	private float NPGPHKCAJHK(int GAJCGIHCHPI)
	{
		float result;
		return result;
	}

	// Token: 0x06001ED2 RID: 7890 RVA: 0x000BB694 File Offset: 0x000B9894
	[Token(Token = "0x6001ED2")]
	[Address(RVA = "0xC8A240", Offset = "0xC89640", VA = "0x10C8A240")]
	public void HINMECNLOEF(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-44L));
		if (!flag)
		{
			bool flag2 = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)90L));
		}
		if (flag)
		{
			Camera penolhjohed = this.DBFCEBFAMAF.PENOLHJOHED;
			float fieldOfView = penolhjohed.fieldOfView;
		}
		float num = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("v");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.GFAKPCMJEON(bkmlejiecfg, kbdhidgldki, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "BEAUTIFY_FRAME_MASK");
		int num2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		bool flag3;
		RenderTexture jkjcmkjilme2;
		if (flag3 && this.JKJCMKJILME.IsCreated())
		{
			RenderTexture jkjcmkjilme = this.JKJCMKJILME;
			jkjcmkjilme2 = this.JKJCMKJILME;
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		jkjcmkjilme2.m_CachedPtr = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 1, renderTextureFormat2);
		RenderTexture jkjcmkjilme3 = this.JKJCMKJILME;
		RenderTexture dest = temporary;
		Graphics.Blit(jkjcmkjilme3, dest, mat, 0);
		this.DBFCEBFAMAF.PLJGIEFDNND.AAKBGLDFHMB(pgnedejdekn);
		RenderTexture jkjcmkjilme4 = this.JKJCMKJILME;
		bool flag4;
		if (flag4)
		{
		}
		RenderTexture jkjcmkjilme5 = temporary;
		this.JKJCMKJILME = jkjcmkjilme5;
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf2.PLJGIEFDNND;
		int num4 = dbfcebfamaf2.HCHOLDPOLHH();
		int kbdhidgldki2 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd2;
		int bkmlejiecfg2 = num4;
		RenderTexture renderTexture = elilnplggef2.HDEJCOLHEED(bkmlejiecfg2, kbdhidgldki2, 1, (RenderTextureFormat)((ulong)-85L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "_SECONDARY_WAVES_ON");
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf3.PLJGIEFDNND;
		int num5 = dbfcebfamaf3.HCHOLDPOLHH();
		int num6 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)4L)))
		{
		}
		this.DBFCEBFAMAF.AGMKADOGBMA();
		RenderTexture pgnedejdekn2;
		this.DBFCEBFAMAF.PLJGIEFDNND.INCFPCMIIGE(pgnedejdekn2);
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x000BB8D4 File Offset: 0x000B9AD4
	[Token(Token = "0x6001ED3")]
	[Address(RVA = "0xC86E10", Offset = "0xC86210", VA = "0x10C86E10", Slot = "14")]
	public void ABENJHLDICP()
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag;
		if (flag)
		{
		}
		this.JKJCMKJILME = (ulong)0L;
	}

	// Token: 0x06001ED4 RID: 7892 RVA: 0x000BB8F8 File Offset: 0x000B9AF8
	[Token(Token = "0x6001ED4")]
	[Address(RVA = "0xC8E8A0", Offset = "0xC8DCA0", VA = "0x10C8E8A0", Slot = "15")]
	public bool PMAEIHLPGJF()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001ED5 RID: 7893 RVA: 0x000BB91C File Offset: 0x000B9B1C
	[Token(Token = "0x6001ED5")]
	[Address(RVA = "0xC8CB20", Offset = "0xC8BF20", VA = "0x10C8CB20", Slot = "16")]
	public bool KLPIDAADIAJ()
	{
		return true;
	}

	// Token: 0x06001ED6 RID: 7894 RVA: 0x000BB940 File Offset: 0x000B9B40
	[Token(Token = "0x6001ED6")]
	[Address(RVA = "0xC8ABE0", Offset = "0xC89FE0", VA = "0x10C8ABE0", Slot = "17")]
	public void HKIMNJMJPFD()
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag;
		if (flag)
		{
		}
		this.JKJCMKJILME = (ulong)0L;
	}

	// Token: 0x06001ED7 RID: 7895 RVA: 0x000BB964 File Offset: 0x000B9B64
	[Token(Token = "0x6001ED7")]
	[Address(RVA = "0xC8C000", Offset = "0xC8B400", VA = "0x10C8C000", Slot = "18")]
	public bool IFGKNMLEHFP()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001ED8 RID: 7896 RVA: 0x000BB988 File Offset: 0x000B9B88
	[Token(Token = "0x6001ED8")]
	[Address(RVA = "0xC86F30", Offset = "0xC86330", VA = "0x10C86F30", Slot = "19")]
	public bool BAHAKGOGOEP()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001ED9 RID: 7897 RVA: 0x000BB9AC File Offset: 0x000B9BAC
	[Token(Token = "0x6001ED9")]
	[Address(RVA = "0xC88DC0", Offset = "0xC881C0", VA = "0x10C88DC0", Slot = "20")]
	public bool DLBODACABDM()
	{
		BCNFDAKNMMG dbfcebfamaf;
		do
		{
			dbfcebfamaf = this.DBFCEBFAMAF;
		}
		while (dbfcebfamaf == 0);
		return dbfcebfamaf.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001EDA RID: 7898 RVA: 0x000BB9D0 File Offset: 0x000B9BD0
	[Token(Token = "0x6001EDA")]
	[Address(RVA = "0xC8E720", Offset = "0xC8DB20", VA = "0x10C8E720")]
	private float PHGHAFFDBGG()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001EDB RID: 7899 RVA: 0x000BB9F4 File Offset: 0x000B9BF4
	[Token(Token = "0x6001EDB")]
	[Address(RVA = "0xC8C960", Offset = "0xC8BD60", VA = "0x10C8C960")]
	private RenderTextureFormat MLKGLPMIJMM(RenderTextureFormat DEIMABJKMCI, RenderTextureFormat FMKPLAPGJFD)
	{
		if (!SystemInfo.SupportsRenderTextureFormat(DEIMABJKMCI))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat(FMKPLAPGJFD);
		}
		return DEIMABJKMCI;
	}

	// Token: 0x06001EDC RID: 7900 RVA: 0x000BBA14 File Offset: 0x000B9C14
	[Token(Token = "0x6001EDC")]
	[Address(RVA = "0xC86E80", Offset = "0xC86280", VA = "0x10C86E80", Slot = "21")]
	public void AJEDJMMHPBG()
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag;
		if (flag)
		{
		}
		this.JKJCMKJILME = (ulong)0L;
	}

	// Token: 0x06001EDD RID: 7901 RVA: 0x000BBA38 File Offset: 0x000B9C38
	[Token(Token = "0x6001EDD")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "22")]
	public DepthTextureMode CBANIGCMCFD()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001EDE RID: 7902 RVA: 0x000BBA48 File Offset: 0x000B9C48
	[Token(Token = "0x6001EDE")]
	[Address(RVA = "0xC88E60", Offset = "0xC88260", VA = "0x10C88E60")]
	public void EJFEGBKNLEK(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)50L)))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-108L));
		}
		float num = this.ODHGAFLNIBJ();
		float num2 = Mathf.Max(0f, 0f);
		float num3 = Mathf.Min(0f, JPALCDIAFCP);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("_BlendDst");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.FKDFCPPBABP(bkmlejiecfg, kbdhidgldki, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "CameraFilterPack/FX_8bits");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.MBHCFONHGCD(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat2);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		RenderTexture dest = temporary;
		Graphics.Blit(jkjcmkjilme, dest, mat, 1);
		this.DBFCEBFAMAF.PLJGIEFDNND.JIDGCBDIOHC(pgnedejdekn);
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		bool flag2;
		if (flag2)
		{
		}
		RenderTexture jkjcmkjilme3 = temporary;
		this.JKJCMKJILME = jkjcmkjilme3;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num4 = dbfcebfamaf3.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd2;
		ulong num6;
		num6 += num6;
		num6 += num6;
		RenderTexture renderTexture = elilnplggef2.JCLMJGPBPKC((int)num6, (int)num6, 0, (RenderTextureFormat)((ulong)82L), (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "CameraFilterPack/Drawing_Comics");
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num7 = dbfcebfamaf4.HCHOLDPOLHH();
		int num8 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef3 = pljgiefdnnd3;
		num8 = (int)((ulong)num8 + num6);
		int num9 = num7;
		num9 = (int)((ulong)num9 + num6);
		RenderTexture pgnedejdekn2 = elilnplggef3.PHKNHADMOAC(num9, num8, 0, (RenderTextureFormat)((ulong)82L), (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "No camera target transform has been assigned.");
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		elilnplggef3.NKFELINNCFD = typeof(Vector4).TypeHandle;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
		{
		}
		this.DBFCEBFAMAF.AGMKADOGBMA();
		this.DBFCEBFAMAF.PLJGIEFDNND.FDHLLKJGDFI(pgnedejdekn2);
	}

	// Token: 0x06001EDF RID: 7903 RVA: 0x000BBCC0 File Offset: 0x000B9EC0
	[Token(Token = "0x6001EDF")]
	[Address(RVA = "0xC8DE50", Offset = "0xC8D250", VA = "0x10C8DE50")]
	public void PCFIKCDHECN(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)16L)))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)15L));
		}
		float num = this.HLHCPADDGDL();
		float num2 = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Depth Of Field");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.NLDMNBHPCBG(bkmlejiecfg, kbdhidgldki, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "FactoryTempTexture");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.PAMNPGPEKBA(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat2);
		Graphics.Blit(this.JKJCMKJILME, temporary, mat, 1);
		this.DBFCEBFAMAF.PLJGIEFDNND.HDLDKCALLOO(pgnedejdekn);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag2;
		if (flag2)
		{
		}
		RenderTexture jkjcmkjilme2 = temporary;
		this.JKJCMKJILME = jkjcmkjilme2;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num3 = dbfcebfamaf3.HCHOLDPOLHH();
		int kbdhidgldki3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd2;
		int bkmlejiecfg3 = num3;
		RenderTexture renderTexture = elilnplggef2.NLDMNBHPCBG(bkmlejiecfg3, kbdhidgldki3, 0, (RenderTextureFormat)((ulong)9L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "FactoryTempTexture");
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num4 = dbfcebfamaf4.HCHOLDPOLHH();
		int kbdhidgldki4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef3 = pljgiefdnnd3;
		int bkmlejiecfg4 = num4;
		RenderTexture pgnedejdekn2 = elilnplggef3.NLDMNBHPCBG(bkmlejiecfg4, kbdhidgldki4, 0, (RenderTextureFormat)((ulong)9L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "FactoryTempTexture");
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		elilnplggef3.NKFELINNCFD = typeof(Vector4).TypeHandle;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)6L)))
		{
		}
		this.DBFCEBFAMAF.AGMKADOGBMA();
		this.DBFCEBFAMAF.PLJGIEFDNND.HDLDKCALLOO(pgnedejdekn2);
	}

	// Token: 0x06001EE0 RID: 7904 RVA: 0x000BBF10 File Offset: 0x000BA110
	[Token(Token = "0x6001EE0")]
	[Address(RVA = "0xC88480", Offset = "0xC87880", VA = "0x10C88480")]
	public void DFMFNEGKDGM(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-125L));
		if (!flag)
		{
			bool flag2 = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)72L));
		}
		Camera penolhjohed;
		if (flag)
		{
			penolhjohed = this.DBFCEBFAMAF.PENOLHJOHED;
			float fieldOfView = penolhjohed.fieldOfView;
		}
		float num = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("System.Void SceneMechanics::SyncCollectTimeIsUp()");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.FKDFCPPBABP(bkmlejiecfg, kbdhidgldki, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "Beautify/BeautifyMobile");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.HKNCLDPFPIJ(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 1, renderTextureFormat2);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		RenderTexture dest = temporary;
		Graphics.Blit(jkjcmkjilme, dest, mat, 1);
		this.DBFCEBFAMAF.PLJGIEFDNND.MJGNGFPJIHM(pgnedejdekn);
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		bool flag3;
		if (flag3)
		{
		}
		RenderTexture jkjcmkjilme3 = temporary;
		this.JKJCMKJILME = jkjcmkjilme3;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num2 = dbfcebfamaf3.HCHOLDPOLHH();
		int kbdhidgldki3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		uint bkmlejiecfg3;
		RenderTexture renderTexture = pljgiefdnnd2.FKDFCPPBABP((int)bkmlejiecfg3, kbdhidgldki3, 0, (RenderTextureFormat)((ulong)122L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "_LUTTex");
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num3 = dbfcebfamaf4.HCHOLDPOLHH();
		int num4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd3;
		ulong num5;
		num5 += num5;
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		Camera nkfelinncfd = penolhjohed;
		elilnplggef2.NKFELINNCFD = nkfelinncfd;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)8L)))
		{
		}
		this.DBFCEBFAMAF.AGMKADOGBMA();
		RenderTexture pgnedejdekn2;
		this.DBFCEBFAMAF.PLJGIEFDNND.INCFPCMIIGE(pgnedejdekn2);
	}

	// Token: 0x06001EE1 RID: 7905 RVA: 0x000BC14C File Offset: 0x000BA34C
	[Token(Token = "0x6001EE1")]
	[Address(RVA = "0xC8B620", Offset = "0xC8AA20", VA = "0x10C8B620")]
	public void HPKDFLJPDFC(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)78L)))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-50L));
		}
		float num = this.LKBABNHGJKA();
		float num2 = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("[ACTOR]");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.GLJMMKDPPIK(bkmlejiecfg, kbdhidgldki, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "Untagged");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.MBHCFONHGCD(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 1, renderTextureFormat2);
		Graphics.Blit(this.JKJCMKJILME, temporary, mat, 0);
		this.DBFCEBFAMAF.PLJGIEFDNND.LKNBDKLIJPI(pgnedejdekn);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag2;
		if (flag2)
		{
		}
		RenderTexture jkjcmkjilme2 = temporary;
		this.JKJCMKJILME = jkjcmkjilme2;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num3 = dbfcebfamaf3.HCHOLDPOLHH();
		int kbdhidgldki3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd2;
		int bkmlejiecfg3 = num3;
		RenderTexture renderTexture = elilnplggef2.DCHEOJADKGP(bkmlejiecfg3, kbdhidgldki3, 1, (RenderTextureFormat)((ulong)89L), (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "_WaveDirection");
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num4 = dbfcebfamaf4.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef3 = pljgiefdnnd3;
		ulong num6;
		num6 += num6;
		num6 += num6;
		RenderTexture pgnedejdekn2 = elilnplggef3.LAKCMEHOBEK((int)num6, (int)num6, 0, (RenderTextureFormat)((ulong)89L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "[ACTORS]");
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		elilnplggef3.NKFELINNCFD = typeof(Vector4).TypeHandle;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)0L)))
		{
		}
		this.DBFCEBFAMAF.AGMKADOGBMA();
		this.DBFCEBFAMAF.PLJGIEFDNND.MJGNGFPJIHM(pgnedejdekn2);
	}

	// Token: 0x06001EE2 RID: 7906 RVA: 0x000BC3A4 File Offset: 0x000BA5A4
	[Token(Token = "0x6001EE2")]
	[Address(RVA = "0xC8CF90", Offset = "0xC8C390", VA = "0x10C8CF90")]
	private float MHNILBNKOJI(int GAJCGIHCHPI)
	{
		float result;
		return result;
	}

	// Token: 0x06001EE3 RID: 7907 RVA: 0x000BC3B8 File Offset: 0x000BA5B8
	[Token(Token = "0x6001EE3")]
	[Address(RVA = "0xC8E670", Offset = "0xC8DA70", VA = "0x10C8E670")]
	private float PHCLKECJHEB(int GAJCGIHCHPI)
	{
		float result;
		return result;
	}

	// Token: 0x06001EE4 RID: 7908 RVA: 0x000BC3CC File Offset: 0x000BA5CC
	[Token(Token = "0x6001EE4")]
	[Address(RVA = "0xC8BF30", Offset = "0xC8B330", VA = "0x10C8BF30")]
	private float ICFMFKGLHGF()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001EE5 RID: 7909 RVA: 0x000BC3F0 File Offset: 0x000BA5F0
	[Token(Token = "0x6001EE5")]
	[Address(RVA = "0xC8A0D0", Offset = "0xC894D0", VA = "0x10C8A0D0", Slot = "23")]
	public void GCGFJMNAEDO()
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag;
		if (flag)
		{
		}
		this.JKJCMKJILME = (ulong)0L;
	}

	// Token: 0x06001EE6 RID: 7910 RVA: 0x000BC414 File Offset: 0x000BA614
	[Token(Token = "0x6001EE6")]
	[Address(RVA = "0xC8CC20", Offset = "0xC8C020", VA = "0x10C8CC20")]
	private float LKBABNHGJKA()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001EE7 RID: 7911 RVA: 0x000BC438 File Offset: 0x000BA638
	[Token(Token = "0x6001EE7")]
	[Address(RVA = "0xC8C050", Offset = "0xC8B450", VA = "0x10C8C050")]
	public void IPIFOGNPEJD(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)19L)))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-114L));
		}
		float num = this.ODHGAFLNIBJ();
		float num2 = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("|");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.NFKPFKOJCMC(bkmlejiecfg, kbdhidgldki, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "_TimeX");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.HKNCLDPFPIJ(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat2);
		Graphics.Blit(this.JKJCMKJILME, temporary, mat, 0);
		this.DBFCEBFAMAF.PLJGIEFDNND.HJKCDCFFJNP(pgnedejdekn);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag2;
		if (flag2)
		{
		}
		RenderTexture jkjcmkjilme2 = temporary;
		this.JKJCMKJILME = jkjcmkjilme2;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num3 = dbfcebfamaf3.HCHOLDPOLHH();
		int kbdhidgldki3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		uint bkmlejiecfg3;
		RenderTexture renderTexture = pljgiefdnnd2.FFHHCALOGBE((int)bkmlejiecfg3, kbdhidgldki3, 1, (RenderTextureFormat)((ulong)-126L), (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "Command SetPlayerName called on client.");
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num4 = dbfcebfamaf4.HCHOLDPOLHH();
		int kbdhidgldki4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd3;
		int bkmlejiecfg4 = num4;
		RenderTexture pgnedejdekn2 = elilnplggef2.FFHHCALOGBE(bkmlejiecfg4, kbdhidgldki4, 1, (RenderTextureFormat)((ulong)-126L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)1L), "Menu");
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		elilnplggef2.NKFELINNCFD = typeof(Vector4).TypeHandle;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)3L)))
		{
		}
		this.DBFCEBFAMAF.AGMKADOGBMA();
		this.DBFCEBFAMAF.PLJGIEFDNND.MCDKFFHMJBB(pgnedejdekn2);
	}

	// Token: 0x06001EE8 RID: 7912 RVA: 0x000BC680 File Offset: 0x000BA880
	[Token(Token = "0x6001EE8")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
	public override DepthTextureMode DHIHAAGINEO()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001EE9 RID: 7913 RVA: 0x000BC690 File Offset: 0x000BA890
	[Token(Token = "0x6001EE9")]
	[Address(RVA = "0xC8D040", Offset = "0xC8C440", VA = "0x10C8D040", Slot = "24")]
	public void NEFMIPCAHGI()
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag;
		if (flag)
		{
		}
		this.JKJCMKJILME = (ulong)0L;
	}

	// Token: 0x06001EEA RID: 7914 RVA: 0x000BC6B4 File Offset: 0x000BA8B4
	[Token(Token = "0x6001EEA")]
	[Address(RVA = "0xC8E7F0", Offset = "0xC8DBF0", VA = "0x10C8E7F0")]
	private float PKHPKKNBNDJ(int GAJCGIHCHPI)
	{
		float result;
		return result;
	}

	// Token: 0x06001EEB RID: 7915 RVA: 0x000BC6C8 File Offset: 0x000BA8C8
	[Token(Token = "0x6001EEB")]
	[Address(RVA = "0xC8D170", Offset = "0xC8C570", VA = "0x10C8D170", Slot = "25")]
	public bool NMGBCNPBJDI()
	{
		return true;
	}

	// Token: 0x06001EEC RID: 7916 RVA: 0x000BC6EC File Offset: 0x000BA8EC
	[Token(Token = "0x6001EEC")]
	[Address(RVA = "0xC8E8F0", Offset = "0xC8DCF0", VA = "0x10C8E8F0")]
	public void PNNIAEFGCLH(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-95L)))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)16L));
		}
		float num = this.ODHGAFLNIBJ();
		float num2 = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_Wavetint");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.FKOGFOHBLPL(bkmlejiecfg, kbdhidgldki, 1, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)0L), (TextureWrapMode)((ulong)0L), "_RimSize");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.MBHCFONHGCD(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 1, renderTextureFormat2);
		Graphics.Blit(this.JKJCMKJILME, temporary, mat, 0);
		this.DBFCEBFAMAF.PLJGIEFDNND.IPGBKHDFOBM(pgnedejdekn);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag2;
		if (flag2)
		{
		}
		RenderTexture jkjcmkjilme2 = temporary;
		this.JKJCMKJILME = jkjcmkjilme2;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num3 = dbfcebfamaf3.HCHOLDPOLHH();
		int num4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num5 = dbfcebfamaf4.HCHOLDPOLHH();
		int num6 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd3;
		ulong num7;
		num7 += num7;
		int bkmlejiecfg3 = num5;
		RenderTexture pgnedejdekn2 = elilnplggef2.BFEJHGNELKB(bkmlejiecfg3, (int)num7, 0, (RenderTextureFormat)((ulong)-23L), (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "");
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		elilnplggef2.NKFELINNCFD = typeof(Vector4).TypeHandle;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)2L)))
		{
		}
		this.DBFCEBFAMAF.LIIPAPHHMJM();
		this.DBFCEBFAMAF.PLJGIEFDNND.HDLDKCALLOO(pgnedejdekn2);
	}

	// Token: 0x06001EED RID: 7917 RVA: 0x000BC918 File Offset: 0x000BAB18
	[Token(Token = "0x6001EED")]
	[Address(RVA = "0xC8C890", Offset = "0xC8BC90", VA = "0x10C8C890")]
	private float JLDOFDPNBPE()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001EEE RID: 7918 RVA: 0x000BC93C File Offset: 0x000BAB3C
	[Token(Token = "0x6001EEE")]
	[Address(RVA = "0xC8CCF0", Offset = "0xC8C0F0", VA = "0x10C8CCF0")]
	private float MBBNFNCNAEJ()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001EEF RID: 7919 RVA: 0x000BC960 File Offset: 0x000BAB60
	[Token(Token = "0x6001EEF")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "26")]
	public DepthTextureMode KMOJFFKGBJK()
	{
	}

	// Token: 0x06001EF0 RID: 7920 RVA: 0x000BC970 File Offset: 0x000BAB70
	[Token(Token = "0x6001EF0")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "27")]
	public DepthTextureMode DIDBFPLNDDG()
	{
	}

	// Token: 0x06001EF1 RID: 7921 RVA: 0x000BC980 File Offset: 0x000BAB80
	[Token(Token = "0x6001EF1")]
	[Address(RVA = "0xC8C960", Offset = "0xC8BD60", VA = "0x10C8C960")]
	private RenderTextureFormat KGNLKONNEGN(RenderTextureFormat DEIMABJKMCI, RenderTextureFormat FMKPLAPGJFD)
	{
		if (!SystemInfo.SupportsRenderTextureFormat(DEIMABJKMCI))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat(FMKPLAPGJFD);
		}
		return DEIMABJKMCI;
	}

	// Token: 0x06001EF2 RID: 7922 RVA: 0x000BC9A0 File Offset: 0x000BABA0
	[Token(Token = "0x6001EF2")]
	[Address(RVA = "0xC89730", Offset = "0xC88B30", VA = "0x10C89730", Slot = "28")]
	public void EJMLLNLNMBE()
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag;
		if (flag)
		{
		}
		this.JKJCMKJILME = (ulong)0L;
	}

	// Token: 0x06001EF3 RID: 7923 RVA: 0x000BC9C4 File Offset: 0x000BABC4
	[Token(Token = "0x6001EF3")]
	[Address(RVA = "0xC86EF0", Offset = "0xC862F0", VA = "0x10C86EF0")]
	private RenderTextureFormat AJNGLCJMMMK(RenderTextureFormat DEIMABJKMCI, RenderTextureFormat FMKPLAPGJFD)
	{
		if (!SystemInfo.SupportsRenderTextureFormat(DEIMABJKMCI))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat(FMKPLAPGJFD);
		}
		return DEIMABJKMCI;
	}

	// Token: 0x06001EF4 RID: 7924 RVA: 0x000BC9E4 File Offset: 0x000BABE4
	[Token(Token = "0x6001EF4")]
	[Address(RVA = "0xC897A0", Offset = "0xC88BA0", VA = "0x10C897A0")]
	public void EKIPACPPLDB(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)43L)))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)-70L));
		}
		float num = this.LKBABNHGJKA();
		float num2 = Mathf.Max(0f, 0f);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_BlurScale");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.HDEJCOLHEED(bkmlejiecfg, kbdhidgldki, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "DepthCamera");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.PAMNPGPEKBA(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat2);
		Graphics.Blit(this.JKJCMKJILME, temporary, mat, 0);
		this.DBFCEBFAMAF.PLJGIEFDNND.BOPGMIOHCIK(pgnedejdekn);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag2;
		if (flag2)
		{
		}
		RenderTexture jkjcmkjilme2 = temporary;
		this.JKJCMKJILME = jkjcmkjilme2;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num3 = dbfcebfamaf3.HCHOLDPOLHH();
		int num4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num5 = dbfcebfamaf4.HCHOLDPOLHH();
		int kbdhidgldki3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd3;
		int bkmlejiecfg3 = num5;
		RenderTexture pgnedejdekn2 = elilnplggef2.JJBKONIMABH(bkmlejiecfg3, kbdhidgldki3, 0, (RenderTextureFormat)((ulong)-108L), (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "_FXColor");
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		elilnplggef2.NKFELINNCFD = typeof(Vector4).TypeHandle;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)7L)))
		{
		}
		this.DBFCEBFAMAF.AGMKADOGBMA();
		this.DBFCEBFAMAF.PLJGIEFDNND.MCDKFFHMJBB(pgnedejdekn2);
	}

	// Token: 0x06001EF5 RID: 7925 RVA: 0x000BCC0C File Offset: 0x000BAE0C
	[Token(Token = "0x6001EF5")]
	[Address(RVA = "0xC8AC50", Offset = "0xC8A050", VA = "0x10C8AC50")]
	private bool HKNCLDPFPIJ(int BKMLEJIECFG, int KBDHIDGLDKI)
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag = this.JKJCMKJILME.IsCreated();
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		RenderTexture jkjcmkjilme3 = this.JKJCMKJILME;
		bool result;
		return result;
	}

	// Token: 0x06001EF6 RID: 7926 RVA: 0x000BCC48 File Offset: 0x000BAE48
	[Token(Token = "0x6001EF6")]
	[Address(RVA = "0xC88D80", Offset = "0xC88180", VA = "0x10C88D80")]
	private RenderTextureFormat DHNLPCENOLO(RenderTextureFormat DEIMABJKMCI, RenderTextureFormat FMKPLAPGJFD)
	{
		if (!SystemInfo.SupportsRenderTextureFormat(DEIMABJKMCI))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat(FMKPLAPGJFD);
		}
		return DEIMABJKMCI;
	}

	// Token: 0x06001EF7 RID: 7927 RVA: 0x000BCC68 File Offset: 0x000BAE68
	[Token(Token = "0x6001EF7")]
	[Address(RVA = "0xC88D80", Offset = "0xC88180", VA = "0x10C88D80")]
	private RenderTextureFormat EGIOPPHIBAG(RenderTextureFormat DEIMABJKMCI, RenderTextureFormat FMKPLAPGJFD)
	{
		if (!SystemInfo.SupportsRenderTextureFormat(DEIMABJKMCI))
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat(FMKPLAPGJFD);
		}
		return DEIMABJKMCI;
	}

	// Token: 0x06001EF8 RID: 7928 RVA: 0x000BCC88 File Offset: 0x000BAE88
	[Token(Token = "0x6001EF8")]
	[Address(RVA = "0xC8D340", Offset = "0xC8C740", VA = "0x10C8D340")]
	public void OHDPHFGELPH(RenderTexture DIJGMPMCAGF, Material GIBJMICCJGN, bool DKMDKIMKFGG, Vector2 JFMMGEIHGDD, float JPALCDIAFCP)
	{
		bool flag = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)113L));
		if (!flag)
		{
			bool flag2 = SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)((ulong)29L));
		}
		Camera penolhjohed;
		if (flag)
		{
			penolhjohed = this.DBFCEBFAMAF.PENOLHJOHED;
			float fieldOfView = penolhjohed.fieldOfView;
		}
		float num = Mathf.Max(0f, 0f);
		float num2 = Mathf.Min(0f, JPALCDIAFCP);
		Material mat = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("PlayerName");
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd = dbfcebfamaf.PLJGIEFDNND;
		int bkmlejiecfg = dbfcebfamaf.HCHOLDPOLHH();
		int kbdhidgldki = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef = pljgiefdnnd;
		RenderTextureFormat renderTextureFormat;
		uint value__;
		renderTextureFormat.value__ = (int)value__;
		RenderTexture pgnedejdekn = elilnplggef.FKOGFOHBLPL(bkmlejiecfg, kbdhidgldki, 0, renderTextureFormat, (RenderTextureReadWrite)((ulong)1L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)1L), "_Green_C");
		int bkmlejiecfg2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		BCNFDAKNMMG dbfcebfamaf2 = this.DBFCEBFAMAF;
		int kbdhidgldki2 = dbfcebfamaf2.ABIPIDNFBOC();
		if (!this.PAMNPGPEKBA(bkmlejiecfg2, kbdhidgldki2))
		{
		}
		int noijfaojaih = NCPBOALBHKE.AIDGNFGEJCF.NOIJFAOJAIH;
		dbfcebfamaf2.GDBAMOMMCDI = typeof(Vector4).TypeHandle;
		int width = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int height = this.DBFCEBFAMAF.ABIPIDNFBOC();
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat2);
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		RenderTexture dest = temporary;
		Graphics.Blit(jkjcmkjilme, dest, mat, 1);
		this.DBFCEBFAMAF.PLJGIEFDNND.IPGBKHDFOBM(pgnedejdekn);
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		bool flag3;
		if (flag3)
		{
		}
		RenderTexture jkjcmkjilme3 = temporary;
		this.JKJCMKJILME = jkjcmkjilme3;
		BCNFDAKNMMG dbfcebfamaf3 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd2 = dbfcebfamaf3.PLJGIEFDNND;
		int num3 = dbfcebfamaf3.HCHOLDPOLHH();
		int num4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		BCNFDAKNMMG dbfcebfamaf4 = this.DBFCEBFAMAF;
		ELILNPLGGEF pljgiefdnnd3 = dbfcebfamaf4.PLJGIEFDNND;
		int num5 = dbfcebfamaf4.HCHOLDPOLHH();
		int kbdhidgldki3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		ELILNPLGGEF elilnplggef2 = pljgiefdnnd3;
		ulong num6;
		num6 += num6;
		RenderTexture pgnedejdekn2 = elilnplggef2.HDEJCOLHEED((int)num6, kbdhidgldki3, 0, (RenderTextureFormat)((ulong)-98L), (RenderTextureReadWrite)((ulong)0L), (FilterMode)((ulong)1L), (TextureWrapMode)((ulong)0L), "FactoryTempTexture");
		int oblgllfeehl = NCPBOALBHKE.AIDGNFGEJCF.OBLGLLFEEHL;
		Camera nkfelinncfd = penolhjohed;
		elilnplggef2.NKFELINNCFD = nkfelinncfd;
		if (!this.DBFCEBFAMAF.GDBAMOMMCDI.debugViews.NJJFBLGMLDO((BuiltinDebugViewsModel.LMBGMPDLHAB)((ulong)5L)))
		{
		}
		this.DBFCEBFAMAF.AGMKADOGBMA();
		this.DBFCEBFAMAF.PLJGIEFDNND.FHOJMBMGFMI(pgnedejdekn2);
	}

	// Token: 0x06001EF9 RID: 7929 RVA: 0x000BCED8 File Offset: 0x000BB0D8
	[Token(Token = "0x6001EF9")]
	[Address(RVA = "0xC8CA70", Offset = "0xC8BE70", VA = "0x10C8CA70")]
	private float KJDHKHNNHII(int GAJCGIHCHPI)
	{
		float result;
		return result;
	}

	// Token: 0x06001EFA RID: 7930 RVA: 0x000BCEEC File Offset: 0x000BB0EC
	[Token(Token = "0x6001EFA")]
	[Address(RVA = "0xC883B0", Offset = "0xC877B0", VA = "0x10C883B0")]
	private float DDBJBHDNPAJ()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001EFB RID: 7931 RVA: 0x000BCF10 File Offset: 0x000BB110
	[Token(Token = "0x6001EFB")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "29")]
	public DepthTextureMode HMAOCCNACME()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06001EFC RID: 7932 RVA: 0x000BCF20 File Offset: 0x000BB120
	[Token(Token = "0x6001EFC")]
	[Address(RVA = "0xC878D0", Offset = "0xC86CD0", VA = "0x10C878D0", Slot = "30")]
	public void BPENGEBLIKI()
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag;
		if (flag)
		{
		}
		this.JKJCMKJILME = (ulong)0L;
	}

	// Token: 0x06001EFD RID: 7933 RVA: 0x000BCF44 File Offset: 0x000BB144
	[Token(Token = "0x6001EFD")]
	[Address(RVA = "0xC8CB70", Offset = "0xC8BF70", VA = "0x10C8CB70")]
	private float LFJHPCDFOJH(int GAJCGIHCHPI)
	{
		float result;
		return result;
	}

	// Token: 0x06001EFE RID: 7934 RVA: 0x000BCF58 File Offset: 0x000BB158
	[Token(Token = "0x6001EFE")]
	[Address(RVA = "0xC8A140", Offset = "0xC89540", VA = "0x10C8A140")]
	private float GNCKIMCGGCO(int GAJCGIHCHPI)
	{
		float result;
		return result;
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x000BCF6C File Offset: 0x000BB16C
	[Token(Token = "0x6001EFF")]
	[Address(RVA = "0xC882E0", Offset = "0xC876E0", VA = "0x10C882E0")]
	private float CNFINLJJNGJ()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x000BCF90 File Offset: 0x000BB190
	[Token(Token = "0x6001F00")]
	[Address(RVA = "0xC87860", Offset = "0xC86C60", VA = "0x10C87860", Slot = "7")]
	public override void BIOPDIPANOP()
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag;
		if (flag)
		{
		}
		this.JKJCMKJILME = (ulong)0L;
	}

	// Token: 0x06001F01 RID: 7937 RVA: 0x000BCFB4 File Offset: 0x000BB1B4
	[Token(Token = "0x6001F01")]
	[Address(RVA = "0xC8BE70", Offset = "0xC8B270", VA = "0x10C8BE70")]
	private bool IAMHDGOCBOO(int BKMLEJIECFG, int KBDHIDGLDKI)
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag = this.JKJCMKJILME.IsCreated();
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		RenderTexture jkjcmkjilme3 = this.JKJCMKJILME;
		bool result;
		return result;
	}

	// Token: 0x06001F02 RID: 7938 RVA: 0x000BCFF0 File Offset: 0x000BB1F0
	[Token(Token = "0x6001F02")]
	[Address(RVA = "0xC8CE80", Offset = "0xC8C280", VA = "0x10C8CE80")]
	private float MDADOMIJAJG()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001F03 RID: 7939 RVA: 0x000BD014 File Offset: 0x000BB214
	[Token(Token = "0x6001F03")]
	[Address(RVA = "0xC8F130", Offset = "0xC8E530", VA = "0x10C8F130")]
	public NCPBOALBHKE()
	{
	}

	// Token: 0x06001F04 RID: 7940 RVA: 0x000BD028 File Offset: 0x000BB228
	[Token(Token = "0x6001F04")]
	[Address(RVA = "0xC8A020", Offset = "0xC89420", VA = "0x10C8A020")]
	private float FNMNPNNKBBO(int GAJCGIHCHPI)
	{
		float result;
		return result;
	}

	// Token: 0x06001F05 RID: 7941 RVA: 0x000BD03C File Offset: 0x000BB23C
	[Token(Token = "0x6001F05")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "31")]
	public DepthTextureMode BDICDNBGFCC()
	{
	}

	// Token: 0x06001F06 RID: 7942 RVA: 0x000BD04C File Offset: 0x000BB24C
	[Token(Token = "0x6001F06")]
	[Address(RVA = "0xC8C9A0", Offset = "0xC8BDA0", VA = "0x10C8C9A0")]
	private float KINFBHNFEFL()
	{
		float fieldOfView = this.DBFCEBFAMAF.PENOLHJOHED.fieldOfView;
		throw new NullReferenceException();
	}

	// Token: 0x06001F07 RID: 7943 RVA: 0x000BD070 File Offset: 0x000BB270
	[Token(Token = "0x6001F07")]
	[Address(RVA = "0xC87940", Offset = "0xC86D40", VA = "0x10C87940")]
	private float BPGKGGPNHMN(int GAJCGIHCHPI)
	{
		float result;
		return result;
	}

	// Token: 0x06001F08 RID: 7944 RVA: 0x000BD084 File Offset: 0x000BB284
	[Token(Token = "0x6001F08")]
	[Address(RVA = "0xC8CDC0", Offset = "0xC8C1C0", VA = "0x10C8CDC0")]
	private bool MBHCFONHGCD(int BKMLEJIECFG, int KBDHIDGLDKI)
	{
		RenderTexture jkjcmkjilme = this.JKJCMKJILME;
		bool flag = this.JKJCMKJILME.IsCreated();
		RenderTexture jkjcmkjilme2 = this.JKJCMKJILME;
		RenderTexture jkjcmkjilme3 = this.JKJCMKJILME;
		bool result;
		return result;
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x06001F09 RID: 7945 RVA: 0x000BD0C0 File Offset: 0x000BB2C0
	[Token(Token = "0x17000053")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x6001F09")]
		[Address(RVA = "0xC89FD0", Offset = "0xC893D0", VA = "0x10C89FD0", Slot = "5")]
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

	// Token: 0x04000466 RID: 1126
	[Token(Token = "0x4000466")]
	private const string OILBLNILALA = "Hidden/Post FX/Depth Of Field";

	// Token: 0x04000467 RID: 1127
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000467")]
	private RenderTexture JKJCMKJILME;

	// Token: 0x04000468 RID: 1128
	[Token(Token = "0x4000468")]
	private const float MLFJMFCLPME = 0.024f;

	// Token: 0x020000A6 RID: 166
	[Token(Token = "0x20000A6")]
	private static class AIDGNFGEJCF
	{
		// Token: 0x06001F0A RID: 7946 RVA: 0x000BD0E4 File Offset: 0x000BB2E4
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001F0A")]
		[Address(RVA = "0xC86880", Offset = "0xC85C80", VA = "0x10C86880")]
		static AIDGNFGEJCF()
		{
		}

		// Token: 0x04000469 RID: 1129
		[Token(Token = "0x4000469")]
		internal static readonly int MPPNINNLBEB = Shader.PropertyToID("_DepthOfFieldTex");

		// Token: 0x0400046A RID: 1130
		[Token(Token = "0x400046A")]
		internal static readonly int LJJCFJCPDHO = Shader.PropertyToID("_DepthOfFieldCoCTex");

		// Token: 0x0400046B RID: 1131
		[Token(Token = "0x400046B")]
		internal static readonly int IKHJPBGLIEA = Shader.PropertyToID("_Distance");

		// Token: 0x0400046C RID: 1132
		[Token(Token = "0x400046C")]
		internal static readonly int OOOBAPJNFAA = Shader.PropertyToID("_LensCoeff");

		// Token: 0x0400046D RID: 1133
		[Token(Token = "0x400046D")]
		internal static readonly int KDPMHBIECFE = Shader.PropertyToID("_MaxCoC");

		// Token: 0x0400046E RID: 1134
		[Token(Token = "0x400046E")]
		internal static readonly int OHDCGCBNIJH = Shader.PropertyToID("_RcpMaxCoC");

		// Token: 0x0400046F RID: 1135
		[Token(Token = "0x400046F")]
		internal static readonly int MDBGHEIJJDL = Shader.PropertyToID("_RcpAspect");

		// Token: 0x04000470 RID: 1136
		[Token(Token = "0x4000470")]
		internal static readonly int FGLPOICBLEL = Shader.PropertyToID("_MainTex");

		// Token: 0x04000471 RID: 1137
		[Token(Token = "0x4000471")]
		internal static readonly int DCOJOLGHCIM = Shader.PropertyToID("_CoCTex");

		// Token: 0x04000472 RID: 1138
		[Token(Token = "0x4000472")]
		internal static readonly int NOIJFAOJAIH = Shader.PropertyToID("_TaaParams");

		// Token: 0x04000473 RID: 1139
		[Token(Token = "0x4000473")]
		internal static readonly int OBLGLLFEEHL = Shader.PropertyToID("_DepthOfFieldParams");
	}
}
