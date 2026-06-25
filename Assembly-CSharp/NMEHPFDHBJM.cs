using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

// Token: 0x0200015A RID: 346
[Token(Token = "0x200015A")]
public static class NMEHPFDHBJM
{
	// Token: 0x06003A56 RID: 14934 RVA: 0x00148998 File Offset: 0x00146B98
	[Token(Token = "0x6003A56")]
	[Address(RVA = "0xC941B0", Offset = "0xC935B0", VA = "0x10C941B0")]
	public static void JGJHGBHBIBA(CommandBuffer IOJOAOAJMLA, uint JJFPMNANMCI)
	{
		float[] aghcpjlcman = NMEHPFDHBJM.AGHCPJLCMAN;
		uint num;
		num += num;
		if (JJFPMNANMCI < (uint)aghcpjlcman.Length)
		{
			float num2 = aghcpjlcman[(int)JJFPMNANMCI];
			float[] geohbgdkbeb = NMEHPFDHBJM.GEOHBGDKBEB;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06003A57 RID: 14935 RVA: 0x001489DC File Offset: 0x00146BDC
	[Token(Token = "0x6003A57")]
	[Address(RVA = "0xC93FD0", Offset = "0xC933D0", VA = "0x10C93FD0")]
	public static Material GMKCDKADIOB(string CIMJNEMNBIA, bool KIKOIPGEDIH)
	{
		Shader shader = Shader.Find(CIMJNEMNBIA);
		bool flag;
		if (!flag)
		{
			return new Material(shader)
			{
				hideFlags = (HideFlags)((ulong)52L)
			};
		}
		object[] array = new object[1];
		if (CIMJNEMNBIA != 0 && array == 0)
		{
			throw new ArrayTypeMismatchException();
		}
		if (array.Length > 0)
		{
			array[0] = CIMJNEMNBIA;
			Debug.LogErrorFormat("[AmplifyOcclusion] Cannot find shader: \"{0}\" Please contact support@amplify.pt", array);
			throw new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06003A58 RID: 14936 RVA: 0x00148A48 File Offset: 0x00146C48
	[Token(Token = "0x6003A58")]
	[Address(RVA = "0xC94100", Offset = "0xC93500", VA = "0x10C94100")]
	public static int HBKGALMPKCO(CommandBuffer IOJOAOAJMLA, string BMGOGLPGFIK, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN = RenderTextureFormat.Default, RenderTextureReadWrite ENCFBKIEDGO = RenderTextureReadWrite.Default, FilterMode GNCIDELNALH = FilterMode.Point)
	{
		int num = Shader.PropertyToID(BMGOGLPGFIK);
		IOJOAOAJMLA.GetTemporaryRT(num, BKMLEJIECFG, KBDHIDGLDKI, 0, GNCIDELNALH, JLBEPKNJELN, ENCFBKIEDGO);
		return num;
	}

	// Token: 0x06003A59 RID: 14937 RVA: 0x00148A74 File Offset: 0x00146C74
	[Token(Token = "0x6003A59")]
	[Address(RVA = "0xC93F50", Offset = "0xC93350", VA = "0x10C93F50")]
	public static void BNLIBDOJECK(CommandBuffer IOJOAOAJMLA, int DGHLMPAFBJB)
	{
		while (IOJOAOAJMLA == 0)
		{
		}
	}

	// Token: 0x06003A5A RID: 14938 RVA: 0x00148A88 File Offset: 0x00146C88
	[Token(Token = "0x6003A5A")]
	[Address(RVA = "0xC94760", Offset = "0xC93B60", VA = "0x10C94760")]
	public static RenderTexture PLBNIBCEHKP(string CKBKEEKGMIG, int BKMLEJIECFG, int KBDHIDGLDKI, RenderTextureFormat JLBEPKNJELN, RenderTextureReadWrite ENCFBKIEDGO, FilterMode GNCIDELNALH = FilterMode.Point, int CALMDGEKDKN = 1, bool OICCLDANPNL = false)
	{
		int width = Mathf.Clamp(BKMLEJIECFG, 1, 65536);
		int height = Mathf.Clamp(KBDHIDGLDKI, 1, 65536);
		RenderTexture renderTexture = new RenderTexture(width, height, 0, JLBEPKNJELN, ENCFBKIEDGO);
		renderTexture.hideFlags = (HideFlags)((ulong)52L);
		renderTexture.name = CKBKEEKGMIG;
		renderTexture.filterMode = GNCIDELNALH;
		renderTexture.wrapMode = (TextureWrapMode)((ulong)1L);
		int antiAliasing = Mathf.Max(CALMDGEKDKN, 1);
		renderTexture.antiAliasing = antiAliasing;
		renderTexture.useMipMap = OICCLDANPNL;
		bool flag = renderTexture.Create();
		return renderTexture;
	}

	// Token: 0x06003A5B RID: 14939 RVA: 0x00148B04 File Offset: 0x00146D04
	[Token(Token = "0x6003A5B")]
	[Address(RVA = "0xC946B0", Offset = "0xC93AB0", VA = "0x10C946B0")]
	public static void OJCAMFKDANJ(ref RenderTexture PGNEDEJDEKN)
	{
		bool flag;
		if (flag)
		{
		}
	}

	// Token: 0x06003A5C RID: 14940 RVA: 0x00148B1C File Offset: 0x00146D1C
	[Token(Token = "0x6003A5C")]
	[Address(RVA = "0xC93F70", Offset = "0xC93370", VA = "0x10C93F70")]
	public static bool FGIPEGOELDJ(Camera KLKGBHECAPP)
	{
		bool stereoEnabled = KLKGBHECAPP.stereoEnabled;
		if (!stereoEnabled)
		{
			return stereoEnabled;
		}
		return XRSettings.eyeTextureDesc == (ulong)2L;
	}

	// Token: 0x06003A5D RID: 14941 RVA: 0x00148B48 File Offset: 0x00146D48
	[Token(Token = "0x6003A5D")]
	[Address(RVA = "0xC94150", Offset = "0xC93550", VA = "0x10C94150")]
	public static bool JEPBKDLCBML(Camera KLKGBHECAPP)
	{
		bool stereoEnabled = KLKGBHECAPP.stereoEnabled;
		if (!stereoEnabled)
		{
			return stereoEnabled;
		}
		return XRSettings.eyeTextureDesc == (ulong)1L;
	}

	// Token: 0x06003A5E RID: 14942 RVA: 0x00148B74 File Offset: 0x00146D74
	[Token(Token = "0x6003A5E")]
	[Address(RVA = "0xC942F0", Offset = "0xC936F0", VA = "0x10C942F0")]
	public static void KKLIADCMKOF(CommandBuffer IOJOAOAJMLA, ref EELECLABBGB JIJGAEBFNHH, Camera KLKGBHECAPP, bool CLKMMGAGLFD, bool DOJLNJHJDCF)
	{
		if (!XRSettings.enabled)
		{
			int pixelWidth = KLKGBHECAPP.pixelWidth;
			JIJGAEBFNHH.EFBBCKEHCMA = pixelWidth;
			int pixelHeight = KLKGBHECAPP.pixelHeight;
		}
		RenderTextureDescriptor eyeTextureDesc = XRSettings.eyeTextureDesc;
		float eyeTextureResolutionScale = XRSettings.eyeTextureResolutionScale;
		DOJLNJHJDCF.m_value = (eyeTextureDesc != null);
		RenderTextureDescriptor eyeTextureDesc2 = XRSettings.eyeTextureDesc;
		float eyeTextureResolutionScale2 = XRSettings.eyeTextureResolutionScale;
		float fieldOfView = KLKGBHECAPP.fieldOfView;
		int num = 0;
		int mlninpdbegm = KINPFMKIICF.MLNINPDBEGM;
		int value = num;
		mlninpdbegm.m_value = value;
		if (!KLKGBHECAPP.orthographic)
		{
		}
		float orthographicSize = KLKGBHECAPP.orthographicSize;
	}

	// Token: 0x06003A5F RID: 14943 RVA: 0x00148BFC File Offset: 0x00146DFC
	// Note: this type is marked as 'beforefieldinit'.
	[Token(Token = "0x6003A5F")]
	[Address(RVA = "0xC94860", Offset = "0xC93C60", VA = "0x10C94860")]
	static NMEHPFDHBJM()
	{
		float[] array = new float[6];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.01BFAA60D59D03B8CFDED166E81428741E1E5096).FieldHandle);
		NMEHPFDHBJM.AGHCPJLCMAN = array;
		float[] array2 = new float[4];
		RuntimeHelpers.InitializeArray(array2, fieldof(<PrivateImplementationDetails>.2277B245F935EBA3EA2D03B6871C13871FD4D572).FieldHandle);
		NMEHPFDHBJM.GEOHBGDKBEB = array2;
	}

	// Token: 0x04000A23 RID: 2595
	[Token(Token = "0x4000A23")]
	public static readonly int PNENACFEMCN;

	// Token: 0x04000A24 RID: 2596
	[Token(Token = "0x4000A24")]
	public static readonly float[] AGHCPJLCMAN;

	// Token: 0x04000A25 RID: 2597
	[Token(Token = "0x4000A25")]
	public static readonly float[] GEOHBGDKBEB;
}
