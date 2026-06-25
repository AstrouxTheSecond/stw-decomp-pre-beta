using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityEngine.Rendering;

// Token: 0x020000B7 RID: 183
[Token(Token = "0x20000B7")]
public sealed class NCDHGKAGOCK : BDEMFHAJHNH<ScreenSpaceReflectionModel>
{
	// Token: 0x06002213 RID: 8723 RVA: 0x000D2740 File Offset: 0x000D0940
	[Token(Token = "0x6002213")]
	[Address(RVA = "0x3FC740", Offset = "0x3FBB40", VA = "0x103FC740", Slot = "13")]
	public CameraEvent DPKBNOPDNJH()
	{
		return (CameraEvent)(-99);
	}

	// Token: 0x06002214 RID: 8724 RVA: 0x000D2750 File Offset: 0x000D0950
	[Token(Token = "0x6002214")]
	[Address(RVA = "0x3FB580", Offset = "0x3FA980", VA = "0x103FB580", Slot = "14")]
	public void DBEGMJLBHLD(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("_Value2");
		material.SetInt(num, 0);
		int mbnpdhhcfbi = NCDHGKAGOCK.DLIPMJPNHAG.MBNPDHHCFBI;
		bool value;
		material.SetInt(mbnpdhhcfbi, value ? 1 : 0);
		int num6 = 0;
		bool nameID = (this.BCOPGCJNJIP ? 1 : 0) != num6;
		material.SetInt(nameID ? 1 : 0, 0);
		material.SetInt(1, 0);
		int kaodoghcaoe = NCDHGKAGOCK.DLIPMJPNHAG.KAODOGHCAOE;
		bool value2;
		material.SetInt(kaodoghcaoe, value2 ? 1 : 0);
		int num7 = 0;
		bool nameID2 = (this.AILFCACGOJH ? 1 : 0) != num7;
		material.SetInt(nameID2 ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		int meobapmkkag = NCDHGKAGOCK.DLIPMJPNHAG.MEOBAPMKKAG;
		bool value3;
		material.SetInt(meobapmkkag, value3 ? 1 : 0);
		material.SetInt(1, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num8 = matrix4x.get_Item(1);
		float num9 = matrix4x.get_Item(6);
		float num10 = matrix4x.get_Item(7);
		float num11 = matrix4x.get_Item(0);
		float num12 = matrix4x.get_Item(7);
		float num13 = matrix4x.get_Item(8);
		float farClipPlane = penolhjohed.farClipPlane;
		if (float.IsPositiveInfinity((float)meobapmkkag))
		{
			float nearClipPlane = penolhjohed.nearClipPlane;
		}
		float farClipPlane2 = penolhjohed.farClipPlane;
		float nearClipPlane2 = penolhjohed.nearClipPlane;
		float farClipPlane3 = penolhjohed.farClipPlane;
		float farClipPlane4 = penolhjohed.farClipPlane;
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		int num14 = 0;
		int x2 = num14;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num15 = 0;
		int x3 = num15;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num16 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		int eilhonffbnj = NCDHGKAGOCK.DLIPMJPNHAG.EILHONFFBNJ;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, num2, num3, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		int num17 = 0;
		int width = num3;
		int nameID3 = num2;
		IOJOAOAJMLA.GetTemporaryRT(nameID3, width, 0, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
		num17++;
		int num18 = 0;
		bool value__ = "{il2cpp array field local138->}" != num18;
		FilterMode filterMode;
		filterMode.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, num2, num3, 0, filterMode, (RenderTextureFormat)((ulong)1L));
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, num2, num3, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L));
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value4 = num16;
		depthSlice2.m_value = (int)value4;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value5 = num16;
		depthSlice4.m_value = (int)value5;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value6 = num16;
		depthSlice6.m_value = (int)value6;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice8 = renderTargetIdentifier5.m_DepthSlice;
		float value7 = num16;
		depthSlice8.m_value = (int)value7;
		int width2 = depthSlice8.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice9 = renderTargetIdentifier6.m_DepthSlice;
		float value8 = num16;
		depthSlice9.m_value = (int)value8;
		width2 = penolhjohed.pixelWidth;
		int pixelHeight = penolhjohed.pixelHeight;
		IOJOAOAJMLA.GetTemporaryRT(eilhonffbnj, width2, pixelHeight, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L));
		BuiltinRenderTextureType builtinRenderTextureType3;
		builtinRenderTextureType3.value__ = pixelHeight;
		int depthSlice10 = builtinRenderTextureType3.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier7;
		int depthSlice11 = renderTargetIdentifier7.m_DepthSlice;
		float value9 = num16;
		depthSlice11.m_value = (int)value9;
		int nameID4 = eilhonffbnj;
		int depthSlice12 = depthSlice11.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier8;
		int depthSlice13 = renderTargetIdentifier8.m_DepthSlice;
		float value10 = num16;
		depthSlice13.m_value = (int)value10;
		IOJOAOAJMLA.ReleaseTemporaryRT(nameID4);
	}

	// Token: 0x06002215 RID: 8725 RVA: 0x000D2C70 File Offset: 0x000D0E70
	[Token(Token = "0x6002215")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "15")]
	public DepthTextureMode NJGNGCHCNPO()
	{
	}

	// Token: 0x06002216 RID: 8726 RVA: 0x000D2C80 File Offset: 0x000D0E80
	[Token(Token = "0x6002216")]
	[Address(RVA = "0x405040", Offset = "0x404440", VA = "0x10405040", Slot = "16")]
	public bool NAHBLNOFGPL()
	{
		if (this.DBFCEBFAMAF.FBHMHHCAJPP())
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002217 RID: 8727 RVA: 0x000D2CB4 File Offset: 0x000D0EB4
	[Token(Token = "0x6002217")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "17")]
	public DepthTextureMode CENGABPFCCA()
	{
	}

	// Token: 0x06002218 RID: 8728 RVA: 0x000D2CC4 File Offset: 0x000D0EC4
	[Token(Token = "0x6002218")]
	[Address(RVA = "0x3FF940", Offset = "0x3FED40", VA = "0x103FF940", Slot = "18")]
	public string GOHDCEMDKGE()
	{
		return "Connecting";
	}

	// Token: 0x06002219 RID: 8729 RVA: 0x000D2CD8 File Offset: 0x000D0ED8
	[Token(Token = "0x6002219")]
	[Address(RVA = "0x3FFCF0", Offset = "0x3FF0F0", VA = "0x103FFCF0", Slot = "19")]
	public string IOEBBHLHKJD()
	{
		return "_AO_SmallOcclusionTexture";
	}

	// Token: 0x0600221A RID: 8730 RVA: 0x000D2CEC File Offset: 0x000D0EEC
	[Token(Token = "0x600221A")]
	[Address(RVA = "0x3FB330", Offset = "0x3FA730", VA = "0x103FB330", Slot = "20")]
	public string BCGFIDNJBFJ()
	{
		return "[WEBGL-OPTIMIZATION]";
	}

	// Token: 0x0600221B RID: 8731 RVA: 0x000D2D00 File Offset: 0x000D0F00
	[Token(Token = "0x600221B")]
	[Address(RVA = "0x3FFC90", Offset = "0x3FF090", VA = "0x103FFC90", Slot = "21")]
	public string IEKLCEPFBEE()
	{
		return "*";
	}

	// Token: 0x0600221C RID: 8732 RVA: 0x000D2D14 File Offset: 0x000D0F14
	[Token(Token = "0x600221C")]
	[Address(RVA = "0x3FFB70", Offset = "0x3FEF70", VA = "0x103FFB70", Slot = "22")]
	public void IEGIFENALGE()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("");
		eakheecdedl[1] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("");
		eakheecdedl2[0] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("Q: ");
		eakheecdedl3[8] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("_USE_VC_INTERSECTION");
		eakheecdedl4[5] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("Text");
		if (eakheecdedl5.Length > 5)
		{
			eakheecdedl5[5] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600221D RID: 8733 RVA: 0x000D2DE0 File Offset: 0x000D0FE0
	[Token(Token = "0x600221D")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "23")]
	public DepthTextureMode CEIMOEHODEF()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x0600221E RID: 8734 RVA: 0x000D2DF0 File Offset: 0x000D0FF0
	[Token(Token = "0x600221E")]
	[Address(RVA = "0x402020", Offset = "0x401420", VA = "0x10402020", Slot = "24")]
	public string KKNBCJHGPBD()
	{
		return "AmplifyOcclusion_Apply_";
	}

	// Token: 0x0600221F RID: 8735 RVA: 0x000D2E04 File Offset: 0x000D1004
	[Token(Token = "0x600221F")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "25")]
	public DepthTextureMode EHKDMMIPGNP()
	{
	}

	// Token: 0x06002220 RID: 8736 RVA: 0x000D2E14 File Offset: 0x000D1014
	[Token(Token = "0x6002220")]
	[Address(RVA = "0x402E50", Offset = "0x402250", VA = "0x10402E50", Slot = "26")]
	public CameraEvent LHNKEPGNJEE()
	{
		return (CameraEvent)(-128);
	}

	// Token: 0x06002221 RID: 8737 RVA: 0x000D2E24 File Offset: 0x000D1024
	[Token(Token = "0x6002221")]
	[Address(RVA = "0x4011D0", Offset = "0x4005D0", VA = "0x104011D0", Slot = "27")]
	public string JKPCFAEAAPA()
	{
		return "_MacroBlendDistance";
	}

	// Token: 0x06002222 RID: 8738 RVA: 0x000D2E38 File Offset: 0x000D1038
	[Token(Token = "0x6002222")]
	[Address(RVA = "0x3F9D20", Offset = "0x3F9120", VA = "0x103F9D20", Slot = "28")]
	public void ALNLEJINLEJ(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		if (penolhjohed == 0)
		{
		}
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("NetworkManager");
		material.SetInt(num, 0);
		material.SetInt(1, 0);
		int num6 = 0;
		bool nameID = (this.BCOPGCJNJIP ? 1 : 0) == num6;
		material.SetInt(nameID ? 1 : 0, 0);
		material.SetInt(1, 0);
		material.SetInt(1, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		int meobapmkkag = NCDHGKAGOCK.DLIPMJPNHAG.MEOBAPMKKAG;
		bool value;
		material.SetInt(meobapmkkag, value ? 1 : 0);
		int num7 = 0;
		bool nameID2 = (this.JDODLEIDAAJ ? 1 : 0) == num7;
		material.SetInt(nameID2 ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num8 = matrix4x.get_Item(1);
		float num9 = matrix4x.get_Item(5);
		float num10 = matrix4x.get_Item(2);
		float num11 = matrix4x.get_Item(1);
		float num12 = matrix4x.get_Item(7);
		float num13 = matrix4x.get_Item(0);
		bool flag;
		if (flag)
		{
		}
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		bool bjnkdhkhboi = flag;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		NCDHGKAGOCK.DLIPMJPNHAG.BJNKDHKHBOI = (bjnkdhkhboi ? 1 : 0);
		int num14 = 0;
		int x2 = num14;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num15 = 0;
		int x3 = num15;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num16 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int bmpmlnfnlap = NCDHGKAGOCK.DLIPMJPNHAG.BMPMLNFNLAP;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		ulong num17;
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, (int)num17, num3, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)8L), (RenderTextureReadWrite)((ulong)0L));
		int num18 = 0;
		int width = num3;
		ulong nameID3 = num17;
		FilterMode filterMode;
		uint num19;
		filterMode.value__ = (int)num19;
		IOJOAOAJMLA.GetTemporaryRT((int)nameID3, width, 1, 1, filterMode, (RenderTextureFormat)((ulong)0L));
		int num20 = num18;
		num20++;
		uint value__ = num19;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, (int)num17, num3, 0, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, (int)num17, num3, 0, (FilterMode)((ulong)0L), renderTextureFormat2);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value2 = num16;
		depthSlice2.m_value = (int)value2;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value3 = num16;
		depthSlice4.m_value = (int)value3;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value4 = num16;
		depthSlice6.m_value = (int)value4;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		int depthSlice8 = depthSlice7.m_DepthSlice;
		float value5 = num16;
		depthSlice8.m_value = (int)value5;
		int height = num3;
		ulong width2 = num17;
		RenderTextureFormat renderTextureFormat3;
		renderTextureFormat3.value__ = (int)num19;
		IOJOAOAJMLA.GetTemporaryRT(bmpmlnfnlap, (int)width2, height, 1, (FilterMode)((ulong)0L), renderTextureFormat3);
		int eamnghofnap = 0;
		int danllefnnlo = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap;
		uint nameID4;
		IOJOAOAJMLA.SetGlobalFloat((int)nameID4, 0f);
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice9 = renderTargetIdentifier5.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice10 = renderTargetIdentifier6.m_DepthSlice;
		float value6 = num16;
		depthSlice10.m_value = (int)value6;
		int eamnghofnap2 = 0;
		int danllefnnlo2 = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap2;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002223 RID: 8739 RVA: 0x000D32D4 File Offset: 0x000D14D4
	[Token(Token = "0x6002223")]
	[Address(RVA = "0x401F90", Offset = "0x401390", VA = "0x10401F90", Slot = "29")]
	public CameraEvent KADJDFOPCEH()
	{
		return (CameraEvent)68;
	}

	// Token: 0x06002224 RID: 8740 RVA: 0x000D32E4 File Offset: 0x000D14E4
	[Token(Token = "0x6002224")]
	[Address(RVA = "0x402E60", Offset = "0x402260", VA = "0x10402E60", Slot = "30")]
	public string LJKNFABDBMF()
	{
		return "_ScreenResolution";
	}

	// Token: 0x06002225 RID: 8741 RVA: 0x000D32F8 File Offset: 0x000D14F8
	[Token(Token = "0x6002225")]
	[Address(RVA = "0x40C470", Offset = "0x40B870", VA = "0x1040C470", Slot = "31")]
	public string PJPKLBLNCMG()
	{
		return ":";
	}

	// Token: 0x06002226 RID: 8742 RVA: 0x000D330C File Offset: 0x000D150C
	[Token(Token = "0x6002226")]
	[Address(RVA = "0x408CA0", Offset = "0x4080A0", VA = "0x10408CA0", Slot = "32")]
	public string OCODFJEGFOO()
	{
		return "_SunGhosts4";
	}

	// Token: 0x06002227 RID: 8743 RVA: 0x000D3320 File Offset: 0x000D1520
	[Token(Token = "0x6002227")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "33")]
	public DepthTextureMode MOACEPJEFLC()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06002228 RID: 8744 RVA: 0x000D3330 File Offset: 0x000D1530
	[Token(Token = "0x6002228")]
	[Address(RVA = "0x3FF910", Offset = "0x3FED10", VA = "0x103FF910", Slot = "11")]
	public override string GKNNEAPDOGG()
	{
		return "Screen Space Reflection";
	}

	// Token: 0x06002229 RID: 8745 RVA: 0x000D3344 File Offset: 0x000D1544
	[Token(Token = "0x6002229")]
	[Address(RVA = "0x404ED0", Offset = "0x4042D0", VA = "0x10404ED0", Slot = "34")]
	public CameraEvent MCEJJNACEKC()
	{
		return (CameraEvent)30;
	}

	// Token: 0x0600222A RID: 8746 RVA: 0x000D3354 File Offset: 0x000D1554
	[Token(Token = "0x600222A")]
	[Address(RVA = "0x4050B0", Offset = "0x4044B0", VA = "0x104050B0", Slot = "35")]
	public CameraEvent NBENDBJPGFK()
	{
		return (CameraEvent)57;
	}

	// Token: 0x0600222B RID: 8747 RVA: 0x000D3364 File Offset: 0x000D1564
	[Token(Token = "0x600222B")]
	[Address(RVA = "0x3FFB30", Offset = "0x3FEF30", VA = "0x103FFB30", Slot = "36")]
	public CameraEvent HPAKCNNELOD()
	{
		return (CameraEvent)(-69);
	}

	// Token: 0x0600222C RID: 8748 RVA: 0x000D3374 File Offset: 0x000D1574
	[Token(Token = "0x600222C")]
	[Address(RVA = "0x3FB360", Offset = "0x3FA760", VA = "0x103FB360", Slot = "37")]
	public CameraEvent BHLJCMJJJDK()
	{
		return CameraEvent.BeforeForwardOpaque;
	}

	// Token: 0x0600222D RID: 8749 RVA: 0x000D3384 File Offset: 0x000D1584
	[Token(Token = "0x600222D")]
	[Address(RVA = "0x3FD7F0", Offset = "0x3FCBF0", VA = "0x103FD7F0", Slot = "38")]
	public bool FAEMDLFGLAP()
	{
		return !this.DBFCEBFAMAF.LAFGDJHEHPA() || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x0600222E RID: 8750 RVA: 0x000D33B8 File Offset: 0x000D15B8
	[Token(Token = "0x600222E")]
	[Address(RVA = "0x403C10", Offset = "0x403010", VA = "0x10403C10", Slot = "39")]
	public void LMBNDCOCIBJ(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("_Value2");
		material.SetInt(num, 0);
		int mbnpdhhcfbi = NCDHGKAGOCK.DLIPMJPNHAG.MBNPDHHCFBI;
		bool value;
		material.SetInt(mbnpdhhcfbi, value ? 1 : 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		int kaodoghcaoe = NCDHGKAGOCK.DLIPMJPNHAG.KAODOGHCAOE;
		bool value2;
		material.SetInt(kaodoghcaoe, value2 ? 1 : 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		material.SetFloatImpl(kaodoghcaoe, 0f);
		material.SetFloatImpl(kaodoghcaoe, 0f);
		material.SetFloatImpl(kaodoghcaoe, 0f);
		material.SetFloatImpl(kaodoghcaoe, 0f);
		material.SetFloatImpl(kaodoghcaoe, 0f);
		material.SetFloatImpl(kaodoghcaoe, 0f);
		material.SetFloatImpl(kaodoghcaoe, 0f);
		material.SetFloatImpl(kaodoghcaoe, 0f);
		material.SetFloatImpl(kaodoghcaoe, 0f);
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num6 = matrix4x.get_Item(1);
		float num7 = matrix4x.get_Item(8);
		float num8 = matrix4x.get_Item(5);
		float num9 = matrix4x.get_Item(1);
		float num10 = matrix4x.get_Item(8);
		float num11 = matrix4x.get_Item(2);
		bool flag = float.IsPositiveInfinity((float)kaodoghcaoe);
		if (flag)
		{
		}
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		bool bjnkdhkhboi = flag;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		NCDHGKAGOCK.DLIPMJPNHAG.BJNKDHKHBOI = (bjnkdhkhboi ? 1 : 0);
		int num12 = 0;
		int x2 = num12;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num13 = 0;
		int x3 = num13;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num14 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int bmpmlnfnlap = NCDHGKAGOCK.DLIPMJPNHAG.BMPMLNFNLAP;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, num2, num3, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)2L), (RenderTextureReadWrite)((ulong)0L));
		int width = num3;
		int nameID = num2;
		FilterMode filterMode;
		filterMode.value__ = (flag2 ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(nameID, width, 1, 0, filterMode, (RenderTextureFormat)((ulong)0L));
		uint num16;
		uint num15 = num16;
		num15 += (uint)4;
		uint num17;
		num17 += (uint)1;
		bool value__ = flag2;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, num2, num3, 1, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, num2, num3, 0, (FilterMode)((ulong)1L), renderTextureFormat2);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value3 = num14;
		depthSlice2.m_value = (int)value3;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value4 = num14;
		depthSlice4.m_value = (int)value4;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value5 = num14;
		depthSlice6.m_value = (int)value5;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600222F RID: 8751 RVA: 0x000D3890 File Offset: 0x000D1A90
	[Token(Token = "0x600222F")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "40")]
	public DepthTextureMode MMHEAIMNAGD()
	{
	}

	// Token: 0x06002230 RID: 8752 RVA: 0x000D38A0 File Offset: 0x000D1AA0
	[Token(Token = "0x6002230")]
	[Address(RVA = "0x3FE640", Offset = "0x3FDA40", VA = "0x103FE640", Slot = "41")]
	public void FLIFPFMFAON()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("_Value");
		eakheecdedl[0] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("FactoryTempTexture");
		eakheecdedl2[1] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("*");
		eakheecdedl3[4] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("Hidden/Post FX/Uber Shader");
		eakheecdedl4[8] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("FurColorB");
		if (eakheecdedl5.Length > 5)
		{
			eakheecdedl5[5] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002231 RID: 8753 RVA: 0x000D396C File Offset: 0x000D1B6C
	[Token(Token = "0x6002231")]
	[Address(RVA = "0x3FEB30", Offset = "0x3FDF30", VA = "0x103FEB30", Slot = "42")]
	public bool GIHMLMPINGN()
	{
		return !this.DBFCEBFAMAF.ACBEEAIIOGB() || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002232 RID: 8754 RVA: 0x000D39A0 File Offset: 0x000D1BA0
	[Token(Token = "0x6002232")]
	[Address(RVA = "0x40A220", Offset = "0x409620", VA = "0x1040A220", Slot = "43")]
	public void PIBFKIDKAKF(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int width = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num3 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_Glow");
		material.SetInt(num, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		int kaodoghcaoe = NCDHGKAGOCK.DLIPMJPNHAG.KAODOGHCAOE;
		bool value;
		material.SetInt(kaodoghcaoe, value ? 1 : 0);
		int num5 = 0;
		bool nameID = (this.AILFCACGOJH ? 1 : 0) == num5;
		material.SetInt(nameID ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		int num6 = 0;
		bool nameID2 = (this.JDODLEIDAAJ ? 1 : 0) == num6;
		material.SetInt(nameID2 ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num7 = matrix4x.get_Item(1);
		float num8 = matrix4x.get_Item(3);
		float num9 = matrix4x.get_Item(5);
		float num10 = matrix4x.get_Item(0);
		float num11 = matrix4x.get_Item(8);
		float num12 = matrix4x.get_Item(5);
		float farClipPlane = penolhjohed.farClipPlane;
		bool flag;
		if (flag)
		{
			float nearClipPlane = penolhjohed.nearClipPlane;
		}
		float farClipPlane2 = penolhjohed.farClipPlane;
		float nearClipPlane2 = penolhjohed.nearClipPlane;
		float farClipPlane3 = penolhjohed.farClipPlane;
		float farClipPlane4 = penolhjohed.farClipPlane;
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		int num13 = 0;
		int x2 = num13;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num14 = 0;
		int x3 = num14;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		IOJOAOAJMLA.GetTemporaryRT(-1, -1, 0, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		int[] eakheecdedl = this.EAKHEECDEDL;
		ulong nameID3;
		IOJOAOAJMLA.GetTemporaryRT((int)nameID3, width, 0, 0, (FilterMode)((uint)8), (RenderTextureFormat)((ulong)0L));
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002233 RID: 8755 RVA: 0x000D3C60 File Offset: 0x000D1E60
	[Token(Token = "0x6002233")]
	[Address(RVA = "0x408C60", Offset = "0x408060", VA = "0x10408C60", Slot = "44")]
	public CameraEvent NMOAJDKDNNK()
	{
		return (CameraEvent)(-106);
	}

	// Token: 0x06002234 RID: 8756 RVA: 0x000D3C70 File Offset: 0x000D1E70
	[Token(Token = "0x6002234")]
	[Address(RVA = "0x3FB4A0", Offset = "0x3FA8A0", VA = "0x103FB4A0", Slot = "45")]
	public bool CCFJJIIKLDM()
	{
		if (this.DBFCEBFAMAF.OOAKEFNAODE())
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002235 RID: 8757 RVA: 0x000D3CA4 File Offset: 0x000D1EA4
	[Token(Token = "0x6002235")]
	[Address(RVA = "0x3FE760", Offset = "0x3FDB60", VA = "0x103FE760", Slot = "46")]
	public bool FNNLCNMAEPB()
	{
		return !this.DBFCEBFAMAF.LIAEDBLPFIK() || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002236 RID: 8758 RVA: 0x000D3CD8 File Offset: 0x000D1ED8
	[Token(Token = "0x6002236")]
	[Address(RVA = "0x408C70", Offset = "0x408070", VA = "0x10408C70", Slot = "47")]
	public string NNKJFJMGKPG()
	{
		return "ConnectingFade";
	}

	// Token: 0x06002237 RID: 8759 RVA: 0x000D3CEC File Offset: 0x000D1EEC
	[Token(Token = "0x6002237")]
	[Address(RVA = "0x3FC7C0", Offset = "0x3FBBC0", VA = "0x103FC7C0", Slot = "48")]
	public bool EEDOOGADCDA()
	{
		if (this.DBFCEBFAMAF.IMHPKKCLKFJ)
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002238 RID: 8760 RVA: 0x000D3D20 File Offset: 0x000D1F20
	[Token(Token = "0x6002238")]
	[Address(RVA = "0x3FB290", Offset = "0x3FA690", VA = "0x103FB290", Slot = "49")]
	public bool APIEDBEGLGF()
	{
		return !this.DBFCEBFAMAF.IMHPKKCLKFJ || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002239 RID: 8761 RVA: 0x000D3D54 File Offset: 0x000D1F54
	[Token(Token = "0x6002239")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "50")]
	public DepthTextureMode LAGHEHDDDHO()
	{
	}

	// Token: 0x0600223A RID: 8762 RVA: 0x000D3D64 File Offset: 0x000D1F64
	[Token(Token = "0x600223A")]
	[Address(RVA = "0x3FC830", Offset = "0x3FBC30", VA = "0x103FC830", Slot = "51")]
	public void EFLOHJIAFGG(CommandBuffer IOJOAOAJMLA)
	{
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		int num = dbfcebfamaf.HCHOLDPOLHH();
		int width = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Mechanics");
		int mbnpdhhcfbi = NCDHGKAGOCK.DLIPMJPNHAG.MBNPDHHCFBI;
		bool value;
		material.SetInt(mbnpdhhcfbi, value ? 1 : 0);
		int num4 = 0;
		bool nameID = (this.BCOPGCJNJIP ? 1 : 0) == num4;
		material.SetInt(nameID ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		int num5 = 0;
		bool nameID2 = (this.AILFCACGOJH ? 1 : 0) != num5;
		material.SetInt(nameID2 ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		int num6 = 0;
		bool nameID3 = (this.JDODLEIDAAJ ? 1 : 0) == num6;
		material.SetInt(nameID3 ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num7 = matrix4x.get_Item(1);
		float num8 = matrix4x.get_Item(2);
		float num9 = matrix4x.get_Item(2);
		float num10 = matrix4x.get_Item(1);
		float num11 = matrix4x.get_Item(5);
		float num12 = matrix4x.get_Item(0);
		float farClipPlane = penolhjohed.farClipPlane;
		bool flag;
		if (flag)
		{
			float nearClipPlane = penolhjohed.nearClipPlane;
		}
		float nearClipPlane2 = penolhjohed.nearClipPlane;
		float farClipPlane2 = penolhjohed.farClipPlane;
		float nearClipPlane3 = penolhjohed.nearClipPlane;
		float farClipPlane3 = penolhjohed.farClipPlane;
		float farClipPlane4 = penolhjohed.farClipPlane;
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		Vector4 vector;
		int x;
		vector.x = (float)x;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		int num13 = 0;
		int x2 = num13;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num14 = 0;
		int x3 = num14;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		IOJOAOAJMLA.GetTemporaryRT(-1, -1, 1, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		int[] eakheecdedl = this.EAKHEECDEDL;
		FilterMode filterMode;
		filterMode.value__ = (value__ ? 1 : 0);
		ulong nameID4;
		IOJOAOAJMLA.GetTemporaryRT((int)nameID4, width, 1, 1, filterMode, (RenderTextureFormat)((ulong)0L));
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600223B RID: 8763 RVA: 0x000D4030 File Offset: 0x000D2230
	[Token(Token = "0x600223B")]
	[Address(RVA = "0x40C4A0", Offset = "0x40B8A0", VA = "0x1040C4A0")]
	public NCDHGKAGOCK()
	{
		int[] eakheecdedl = new int[5];
		this.EAKHEECDEDL = eakheecdedl;
	}

	// Token: 0x0600223C RID: 8764 RVA: 0x000D405C File Offset: 0x000D225C
	[Token(Token = "0x600223C")]
	[Address(RVA = "0x3FB520", Offset = "0x3FA920", VA = "0x103FB520", Slot = "52")]
	public string CMNJHKMNDGK()
	{
		return " ";
	}

	// Token: 0x0600223D RID: 8765 RVA: 0x000D4070 File Offset: 0x000D2270
	[Token(Token = "0x600223D")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "53")]
	public CameraEvent KMDCKBANHLJ()
	{
	}

	// Token: 0x0600223E RID: 8766 RVA: 0x000D4080 File Offset: 0x000D2280
	[Token(Token = "0x600223E")]
	[Address(RVA = "0x3FFCC0", Offset = "0x3FF0C0", VA = "0x103FFCC0", Slot = "54")]
	public string IFGHIHHCPED()
	{
		return "_MACRO_WAVES_ON";
	}

	// Token: 0x0600223F RID: 8767 RVA: 0x000D4094 File Offset: 0x000D2294
	[Token(Token = "0x600223F")]
	[Address(RVA = "0x3F9C40", Offset = "0x3F9040", VA = "0x103F9C40", Slot = "55")]
	public bool AHCNDPJOLLH()
	{
		return !this.DBFCEBFAMAF.LAFGDJHEHPA() || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002240 RID: 8768 RVA: 0x000D40C8 File Offset: 0x000D22C8
	[Token(Token = "0x6002240")]
	[Address(RVA = "0x3FB1F0", Offset = "0x3FA5F0", VA = "0x103FB1F0", Slot = "56")]
	public string AMIMKOIAAFL()
	{
		return "_TimeX";
	}

	// Token: 0x06002241 RID: 8769 RVA: 0x000D40DC File Offset: 0x000D22DC
	[Token(Token = "0x6002241")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "57")]
	public DepthTextureMode NJFHAJACECJ()
	{
	}

	// Token: 0x06002242 RID: 8770 RVA: 0x000D40EC File Offset: 0x000D22EC
	[Token(Token = "0x6002242")]
	[Address(RVA = "0x407780", Offset = "0x406B80", VA = "0x10407780", Slot = "58")]
	public void NLMBGFDDLOG(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		if (penolhjohed == 0)
		{
		}
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("Disconnected from relay!");
		material.SetInt(num, 0);
		int mbnpdhhcfbi = NCDHGKAGOCK.DLIPMJPNHAG.MBNPDHHCFBI;
		bool value;
		material.SetInt(mbnpdhhcfbi, value ? 1 : 0);
		int num6 = 0;
		bool nameID = (this.BCOPGCJNJIP ? 1 : 0) != num6;
		material.SetInt(nameID ? 1 : 0, 0);
		int num7 = 0;
		bool nameID2 = (this.OOLNAAIJBLM ? 1 : 0) == num7;
		material.SetInt(nameID2 ? 1 : 0, 0);
		int kaodoghcaoe = NCDHGKAGOCK.DLIPMJPNHAG.KAODOGHCAOE;
		bool value2;
		material.SetInt(kaodoghcaoe, value2 ? 1 : 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		int num8 = 0;
		bool nameID3 = (this.JDODLEIDAAJ ? 1 : 0) != num8;
		material.SetInt(nameID3 ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num9 = matrix4x.get_Item(1);
		float num10 = matrix4x.get_Item(2);
		float num11 = matrix4x.get_Item(8);
		float num12 = matrix4x.get_Item(1);
		float num13 = matrix4x.get_Item(5);
		float num14 = matrix4x.get_Item(3);
		bool flag;
		if (flag)
		{
		}
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		bool bjnkdhkhboi = flag;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		NCDHGKAGOCK.DLIPMJPNHAG.BJNKDHKHBOI = (bjnkdhkhboi ? 1 : 0);
		int num15 = 0;
		int x2 = num15;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num16 = 0;
		int x3 = num16;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num17 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int bmpmlnfnlap = NCDHGKAGOCK.DLIPMJPNHAG.BMPMLNFNLAP;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		int eilhonffbnj = NCDHGKAGOCK.DLIPMJPNHAG.EILHONFFBNJ;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		ulong num18;
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, (int)num18, num3, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)7L), (RenderTextureReadWrite)((ulong)1L));
		int width = num3;
		ulong nameID4 = num18;
		FilterMode filterMode;
		uint num19;
		filterMode.value__ = (int)num19;
		IOJOAOAJMLA.GetTemporaryRT((int)nameID4, width, 1, 1, filterMode, (RenderTextureFormat)((ulong)0L));
		uint num21;
		uint num20 = num21;
		num20 += (uint)1;
		uint value__ = num19;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, (int)num18, num3, 0, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, (int)num18, num3, 1, (FilterMode)((ulong)0L), renderTextureFormat2);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value3 = num17;
		depthSlice2.m_value = (int)value3;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value4 = num17;
		depthSlice4.m_value = (int)value4;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value5 = num17;
		depthSlice6.m_value = (int)value5;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		int depthSlice8 = depthSlice7.m_DepthSlice;
		float value6 = num17;
		depthSlice8.m_value = (int)value6;
		int height = num3;
		ulong width2 = num18;
		RenderTextureFormat renderTextureFormat3;
		renderTextureFormat3.value__ = (int)num19;
		IOJOAOAJMLA.GetTemporaryRT(bmpmlnfnlap, (int)width2, height, 0, (FilterMode)((ulong)1L), renderTextureFormat3);
		int eamnghofnap = 0;
		int danllefnnlo = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap;
		uint nameID5;
		IOJOAOAJMLA.SetGlobalFloat((int)nameID5, 0f);
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice9 = renderTargetIdentifier5.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice10 = renderTargetIdentifier6.m_DepthSlice;
		float value7 = num17;
		depthSlice10.m_value = (int)value7;
		int eamnghofnap2 = 0;
		int danllefnnlo2 = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap2;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002243 RID: 8771 RVA: 0x000D45A4 File Offset: 0x000D27A4
	[Token(Token = "0x6002243")]
	[Address(RVA = "0x3FD7C0", Offset = "0x3FCBC0", VA = "0x103FD7C0", Slot = "59")]
	public string FAEAANHLEEJ()
	{
		return "BEAUTIFY_DEPTH_OF_FIELD_TRANSPARENT";
	}

	// Token: 0x06002244 RID: 8772 RVA: 0x000D45B8 File Offset: 0x000D27B8
	[Token(Token = "0x6002244")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "60")]
	public DepthTextureMode PHIAHCBAGLJ()
	{
	}

	// Token: 0x06002245 RID: 8773 RVA: 0x000D45C8 File Offset: 0x000D27C8
	[Token(Token = "0x6002245")]
	[Address(RVA = "0x390240", Offset = "0x38F640", VA = "0x10390240", Slot = "61")]
	public CameraEvent CEHNDLBKGLG()
	{
		return CameraEvent.AfterFinalPass;
	}

	// Token: 0x06002246 RID: 8774 RVA: 0x000D45D8 File Offset: 0x000D27D8
	[Token(Token = "0x6002246")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "62")]
	public DepthTextureMode ILBMMKKJLKA()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06002247 RID: 8775 RVA: 0x000D45E8 File Offset: 0x000D27E8
	[Token(Token = "0x6002247")]
	[Address(RVA = "0x3FF970", Offset = "0x3FED70", VA = "0x103FF970", Slot = "63")]
	public CameraEvent HADDDGBOODF()
	{
		return (CameraEvent)(-9);
	}

	// Token: 0x06002248 RID: 8776 RVA: 0x000D45F8 File Offset: 0x000D27F8
	[Token(Token = "0x6002248")]
	[Address(RVA = "0x3FFB40", Offset = "0x3FEF40", VA = "0x103FFB40", Slot = "64")]
	public string HPJHADKBJFK()
	{
		return "Player";
	}

	// Token: 0x06002249 RID: 8777 RVA: 0x000D460C File Offset: 0x000D280C
	[Token(Token = "0x6002249")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "65")]
	public DepthTextureMode MLLBMNIDNMJ()
	{
	}

	// Token: 0x0600224A RID: 8778 RVA: 0x000D461C File Offset: 0x000D281C
	[Token(Token = "0x600224A")]
	[Address(RVA = "0x4020C0", Offset = "0x4014C0", VA = "0x104020C0", Slot = "66")]
	public void LEFDCBKLBBM(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("FootStep");
		material.SetInt(num, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		int num6 = 0;
		bool nameID = (this.OOLNAAIJBLM ? 1 : 0) == num6;
		material.SetInt(nameID ? 1 : 0, 0);
		int kaodoghcaoe = NCDHGKAGOCK.DLIPMJPNHAG.KAODOGHCAOE;
		bool value;
		material.SetInt(kaodoghcaoe, value ? 1 : 0);
		int num7 = 0;
		bool nameID2 = (this.AILFCACGOJH ? 1 : 0) != num7;
		material.SetInt(nameID2 ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		int meobapmkkag = NCDHGKAGOCK.DLIPMJPNHAG.MEOBAPMKKAG;
		bool value2;
		material.SetInt(meobapmkkag, value2 ? 1 : 0);
		int num8 = 0;
		bool nameID3 = (this.JDODLEIDAAJ ? 1 : 0) != num8;
		material.SetInt(nameID3 ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num9 = matrix4x.get_Item(0);
		float num10 = matrix4x.get_Item(8);
		float num11 = matrix4x.get_Item(6);
		float num12 = matrix4x.get_Item(0);
		float num13 = matrix4x.get_Item(1);
		float num14 = matrix4x.get_Item(0);
		float farClipPlane = penolhjohed.farClipPlane;
		bool flag;
		if (flag)
		{
			float nearClipPlane = penolhjohed.nearClipPlane;
		}
		float farClipPlane2 = penolhjohed.farClipPlane;
		float nearClipPlane2 = penolhjohed.nearClipPlane;
		float farClipPlane3 = penolhjohed.farClipPlane;
		float farClipPlane4 = penolhjohed.farClipPlane;
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		int num15 = 0;
		int x2 = num15;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num16 = 0;
		int x3 = num16;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		IOJOAOAJMLA.GetTemporaryRT(-1, -1, 0, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int[] eakheecdedl = this.EAKHEECDEDL;
		int width = num3;
		ulong num17;
		ulong nameID4 = num17;
		IOJOAOAJMLA.GetTemporaryRT((int)nameID4, width, 1, 0, (FilterMode)((uint)4), (RenderTextureFormat)((ulong)0L));
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600224B RID: 8779 RVA: 0x000D4908 File Offset: 0x000D2B08
	[Token(Token = "0x600224B")]
	[Address(RVA = "0x402050", Offset = "0x401450", VA = "0x10402050", Slot = "67")]
	public bool LBHHKDIPAMM()
	{
		if (this.DBFCEBFAMAF.OOAKEFNAODE())
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x0600224C RID: 8780 RVA: 0x000D493C File Offset: 0x000D2B3C
	[Token(Token = "0x600224C")]
	[Address(RVA = "0x40AFA0", Offset = "0x40A3A0", VA = "0x1040AFA0", Slot = "68")]
	public void PJJAJOMGMMC(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		if (penolhjohed != 0)
		{
		}
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("");
		material.SetInt(num, 0);
		material.SetInt(1, 0);
		int num6 = 0;
		bool nameID = (this.BCOPGCJNJIP ? 1 : 0) != num6;
		material.SetInt(nameID ? 1 : 0, 0);
		int num7 = 0;
		bool nameID2 = (this.OOLNAAIJBLM ? 1 : 0) == num7;
		material.SetInt(nameID2 ? 1 : 0, 0);
		int kaodoghcaoe = NCDHGKAGOCK.DLIPMJPNHAG.KAODOGHCAOE;
		bool value;
		material.SetInt(kaodoghcaoe, value ? 1 : 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		int num8 = 0;
		bool nameID3 = (this.JDODLEIDAAJ ? 1 : 0) == num8;
		material.SetInt(nameID3 ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num9 = matrix4x.get_Item(0);
		float num10 = matrix4x.get_Item(1);
		float num11 = matrix4x.get_Item(6);
		float num12 = matrix4x.get_Item(0);
		float num13 = matrix4x.get_Item(0);
		float num14 = matrix4x.get_Item(1);
		bool flag;
		if (flag)
		{
		}
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		bool bjnkdhkhboi = flag;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		NCDHGKAGOCK.DLIPMJPNHAG.BJNKDHKHBOI = (bjnkdhkhboi ? 1 : 0);
		int num15 = 0;
		int x2 = num15;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num16 = 0;
		int x3 = num16;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num17 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = !this.DBFCEBFAMAF.LKAHFEAMOJF;
		int bmpmlnfnlap = NCDHGKAGOCK.DLIPMJPNHAG.BMPMLNFNLAP;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		int eilhonffbnj = NCDHGKAGOCK.DLIPMJPNHAG.EILHONFFBNJ;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)1L));
		ulong num18;
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, (int)num18, num3, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)7L), (RenderTextureReadWrite)((ulong)1L));
		int num19 = 0;
		int width = num3;
		ulong nameID4 = num18;
		FilterMode filterMode;
		filterMode.value__ = (flag2 ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT((int)nameID4, width, 0, 1, filterMode, (RenderTextureFormat)((ulong)0L));
		int num20 = num19;
		num20++;
		bool value__ = flag2;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, (int)num18, num3, 1, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, (int)num18, num3, 0, (FilterMode)((ulong)0L), renderTextureFormat2);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value2 = num17;
		depthSlice2.m_value = (int)value2;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value3 = num17;
		depthSlice4.m_value = (int)value3;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value4 = num17;
		depthSlice6.m_value = (int)value4;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		int depthSlice8 = depthSlice7.m_DepthSlice;
		float value5 = num17;
		depthSlice8.m_value = (int)value5;
		int height = num3;
		ulong width2 = num18;
		RenderTextureFormat renderTextureFormat3;
		renderTextureFormat3.value__ = (flag2 ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(bmpmlnfnlap, (int)width2, height, 1, (FilterMode)((ulong)1L), renderTextureFormat3);
		int eamnghofnap = 0;
		int danllefnnlo = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap;
		uint nameID5;
		IOJOAOAJMLA.SetGlobalFloat((int)nameID5, 0f);
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice9 = renderTargetIdentifier5.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice10 = renderTargetIdentifier6.m_DepthSlice;
		float value6 = num17;
		depthSlice10.m_value = (int)value6;
		int eamnghofnap2 = 0;
		int danllefnnlo2 = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap2;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600224D RID: 8781 RVA: 0x000D4DF8 File Offset: 0x000D2FF8
	[Token(Token = "0x600224D")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "69")]
	public DepthTextureMode PAPOGCGEFDH()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x0600224E RID: 8782 RVA: 0x000D4E08 File Offset: 0x000D3008
	[Token(Token = "0x600224E")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "70")]
	public DepthTextureMode DNDCNKALAKP()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x0600224F RID: 8783 RVA: 0x000D4E18 File Offset: 0x000D3018
	[Token(Token = "0x600224F")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "71")]
	public DepthTextureMode ICGEPDGGAON()
	{
	}

	// Token: 0x06002250 RID: 8784 RVA: 0x000D4E28 File Offset: 0x000D3028
	[Token(Token = "0x6002250")]
	[Address(RVA = "0x408CD0", Offset = "0x4080D0", VA = "0x10408CD0", Slot = "72")]
	public string ODCJJDKMMBB()
	{
		return "RPC SyncChangeCharacter called on server.";
	}

	// Token: 0x06002251 RID: 8785 RVA: 0x000D4E3C File Offset: 0x000D303C
	[Token(Token = "0x6002251")]
	[Address(RVA = "0x3FEBA0", Offset = "0x3FDFA0", VA = "0x103FEBA0", Slot = "73")]
	public void GJCLFKGFDCC(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("_ScreenResolution");
		material.SetInt(num, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		int kaodoghcaoe = NCDHGKAGOCK.DLIPMJPNHAG.KAODOGHCAOE;
		bool value;
		material.SetInt(kaodoghcaoe, value ? 1 : 0);
		int num6 = 0;
		bool nameID = (this.AILFCACGOJH ? 1 : 0) != num6;
		material.SetInt(nameID ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num7 = matrix4x.get_Item(1);
		float num8 = matrix4x.get_Item(2);
		float num9 = matrix4x.get_Item(6);
		float num10 = matrix4x.get_Item(1);
		float num11 = matrix4x.get_Item(8);
		float num12 = matrix4x.get_Item(0);
		float farClipPlane = penolhjohed.farClipPlane;
		bool flag;
		if (flag)
		{
			float nearClipPlane = penolhjohed.nearClipPlane;
		}
		float farClipPlane2 = penolhjohed.farClipPlane;
		float nearClipPlane2 = penolhjohed.nearClipPlane;
		float farClipPlane3 = penolhjohed.farClipPlane;
		float farClipPlane4 = penolhjohed.farClipPlane;
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		int num13 = 0;
		int x2 = num13;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num14 = 0;
		int x3 = num14;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		IOJOAOAJMLA.GetTemporaryRT(-1, -1, 0, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		ulong num15;
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, (int)num15, num3, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)3L), (RenderTextureReadWrite)((ulong)0L));
		int[] eakheecdedl = this.EAKHEECDEDL;
		FilterMode filterMode;
		bool value__;
		filterMode.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT((int)num15, num3, 1, 1, filterMode, (RenderTextureFormat)((ulong)0L));
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002252 RID: 8786 RVA: 0x000D5114 File Offset: 0x000D3314
	[Token(Token = "0x6002252")]
	[Address(RVA = "0x40AF90", Offset = "0x40A390", VA = "0x1040AF90", Slot = "74")]
	public CameraEvent PJHCHLEEEEH()
	{
		return CameraEvent.AfterImageEffectsOpaque;
	}

	// Token: 0x06002253 RID: 8787 RVA: 0x000D5124 File Offset: 0x000D3324
	[Token(Token = "0x6002253")]
	[Address(RVA = "0x3FE7D0", Offset = "0x3FDBD0", VA = "0x103FE7D0", Slot = "75")]
	public void GBGIPGIDFCJ()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("i");
		eakheecdedl[1] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("_Vignetting");
		eakheecdedl2[0] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("Hidden/Amplify Occlusion/Occlusion");
		eakheecdedl3[8] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("STARTLOCATION");
		eakheecdedl4[8] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("Custard");
		if (eakheecdedl5.Length > 5)
		{
			eakheecdedl5[5] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002254 RID: 8788 RVA: 0x000D51F0 File Offset: 0x000D33F0
	[Token(Token = "0x6002254")]
	[Address(RVA = "0x406510", Offset = "0x405910", VA = "0x10406510", Slot = "76")]
	public void NJEGMPPLBJC(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		if (penolhjohed != 0)
		{
		}
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("CameraFilterPack/Drawing_Manga_Flash");
		material.SetInt(num, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		int meobapmkkag = NCDHGKAGOCK.DLIPMJPNHAG.MEOBAPMKKAG;
		bool value;
		material.SetInt(meobapmkkag, value ? 1 : 0);
		int num6 = 0;
		bool nameID = (this.JDODLEIDAAJ ? 1 : 0) == num6;
		material.SetInt(nameID ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num7 = matrix4x.get_Item(1);
		float num8 = matrix4x.get_Item(4);
		float num9 = matrix4x.get_Item(1);
		float num10 = matrix4x.get_Item(1);
		float num11 = matrix4x.get_Item(7);
		float num12 = matrix4x.get_Item(3);
		bool flag;
		if (flag)
		{
		}
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		bool bjnkdhkhboi = flag;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		NCDHGKAGOCK.DLIPMJPNHAG.BJNKDHKHBOI = (bjnkdhkhboi ? 1 : 0);
		int num13 = 0;
		int x2 = num13;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num14 = 0;
		int x3 = num14;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num15 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int bmpmlnfnlap = NCDHGKAGOCK.DLIPMJPNHAG.BMPMLNFNLAP;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, num2, num3, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)8L), (RenderTextureReadWrite)((ulong)1L));
		int num16 = 0;
		int width = num3;
		int nameID2 = num2;
		IOJOAOAJMLA.GetTemporaryRT(nameID2, width, 0, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L));
		uint num18;
		uint num17 = num18;
		num17 += (uint)4;
		num16++;
		int width2 = num2;
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, width2, num3, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L));
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, width2, num3, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L));
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value2 = num15;
		depthSlice2.m_value = (int)value2;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value3 = num15;
		depthSlice4.m_value = (int)value3;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value4 = num15;
		depthSlice6.m_value = (int)value4;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002255 RID: 8789 RVA: 0x000D5624 File Offset: 0x000D3824
	[Token(Token = "0x6002255")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "77")]
	public DepthTextureMode OKPBIHHFFNB()
	{
	}

	// Token: 0x06002256 RID: 8790 RVA: 0x000D5634 File Offset: 0x000D3834
	[Token(Token = "0x6002256")]
	[Address(RVA = "0x4064A0", Offset = "0x4058A0", VA = "0x104064A0", Slot = "78")]
	public bool NICDMPECDFD()
	{
		return !this.DBFCEBFAMAF.OOAKEFNAODE() || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002257 RID: 8791 RVA: 0x000D5668 File Offset: 0x000D3868
	[Token(Token = "0x6002257")]
	[Address(RVA = "0x3FD690", Offset = "0x3FCA90", VA = "0x103FD690", Slot = "79")]
	public void EJCFOMDGFJD()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("Command RequestAttack called on client.");
		eakheecdedl[0] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("Sprint");
		eakheecdedl2[0] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("HAT");
		eakheecdedl3[7] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("Custards");
		eakheecdedl4[3] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("Starting client");
		if (eakheecdedl5.Length > 1)
		{
			eakheecdedl5[1] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002258 RID: 8792 RVA: 0x000D5734 File Offset: 0x000D3934
	[Token(Token = "0x6002258")]
	[Address(RVA = "0x3FB220", Offset = "0x3FA620", VA = "0x103FB220", Slot = "80")]
	public bool ANIGJIDGBOA()
	{
		if (this.DBFCEBFAMAF.OOAKEFNAODE())
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002259 RID: 8793 RVA: 0x000D5768 File Offset: 0x000D3968
	[Token(Token = "0x6002259")]
	[Address(RVA = "0x3FEA10", Offset = "0x3FDE10", VA = "0x103FEA10", Slot = "81")]
	public void GDBDAAACCIH()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("[AmplifyOcclusion] Target platform does not meet the minimum requirements for this effect to work properly.");
		eakheecdedl[0] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("CameraFilterPack/Drawing_Manga_Flash");
		eakheecdedl2[1] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("Ignore Raycast");
		eakheecdedl3[4] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("_FurColor");
		eakheecdedl4[8] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("_BloomTex2");
		if (eakheecdedl5.Length > 6)
		{
			eakheecdedl5[6] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600225A RID: 8794 RVA: 0x000D5834 File Offset: 0x000D3A34
	[Token(Token = "0x600225A")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "82")]
	public DepthTextureMode APECANJEIDI()
	{
	}

	// Token: 0x0600225B RID: 8795 RVA: 0x000D5844 File Offset: 0x000D3A44
	[Token(Token = "0x600225B")]
	[Address(RVA = "0x401FA0", Offset = "0x4013A0", VA = "0x10401FA0", Slot = "83")]
	public bool KCONGLFMGCM()
	{
		return !this.DBFCEBFAMAF.FBHMHHCAJPP() || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x0600225C RID: 8796 RVA: 0x000D5878 File Offset: 0x000D3A78
	[Token(Token = "0x1700005C")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x600225C")]
		[Address(RVA = "0x3FE5D0", Offset = "0x3FD9D0", VA = "0x103FE5D0", Slot = "5")]
		get
		{
			if (this.DBFCEBFAMAF.IMHPKKCLKFJ)
			{
				return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
			}
			throw new NullReferenceException();
		}
	}

	// Token: 0x0600225D RID: 8797 RVA: 0x000D58AC File Offset: 0x000D3AAC
	[Token(Token = "0x600225D")]
	[Address(RVA = "0x3FB490", Offset = "0x3FA890", VA = "0x103FB490", Slot = "84")]
	public CameraEvent CBPDGNPIAJK()
	{
		return (CameraEvent)(-103);
	}

	// Token: 0x0600225E RID: 8798 RVA: 0x000D58BC File Offset: 0x000D3ABC
	[Token(Token = "0x600225E")]
	[Address(RVA = "0x408D10", Offset = "0x408110", VA = "0x10408D10", Slot = "85")]
	public void OLDCPBAPCEP(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		if (penolhjohed == 0)
		{
		}
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_DotSize");
		material.SetInt(num, 0);
		int mbnpdhhcfbi = NCDHGKAGOCK.DLIPMJPNHAG.MBNPDHHCFBI;
		bool value;
		material.SetInt(mbnpdhhcfbi, value ? 1 : 0);
		int num6 = 0;
		bool nameID = (this.BCOPGCJNJIP ? 1 : 0) == num6;
		material.SetInt(nameID ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		int num7 = 0;
		bool nameID2 = (this.AILFCACGOJH ? 1 : 0) != num7;
		material.SetInt(nameID2 ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		int meobapmkkag = NCDHGKAGOCK.DLIPMJPNHAG.MEOBAPMKKAG;
		bool value2;
		material.SetInt(meobapmkkag, value2 ? 1 : 0);
		int num8 = 0;
		bool nameID3 = (this.JDODLEIDAAJ ? 1 : 0) == num8;
		material.SetInt(nameID3 ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num9 = matrix4x.get_Item(1);
		float num10 = matrix4x.get_Item(2);
		float num11 = matrix4x.get_Item(6);
		float num12 = matrix4x.get_Item(1);
		float num13 = matrix4x.get_Item(6);
		float num14 = matrix4x.get_Item(5);
		bool flag;
		if (flag)
		{
		}
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		bool bjnkdhkhboi = flag;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		NCDHGKAGOCK.DLIPMJPNHAG.BJNKDHKHBOI = (bjnkdhkhboi ? 1 : 0);
		int num15 = 0;
		int x2 = num15;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num16 = 0;
		int x3 = num16;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num17 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int bmpmlnfnlap = NCDHGKAGOCK.DLIPMJPNHAG.BMPMLNFNLAP;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		int eilhonffbnj = NCDHGKAGOCK.DLIPMJPNHAG.EILHONFFBNJ;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		ulong num18;
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, (int)num18, num3, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)2L), (RenderTextureReadWrite)((ulong)1L));
		int width = num3;
		ulong nameID4 = num18;
		FilterMode filterMode;
		filterMode.value__ = (flag2 ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT((int)nameID4, width, 0, 0, filterMode, (RenderTextureFormat)((ulong)0L));
		uint num20;
		uint num19 = num20;
		num19 += (uint)1;
		bool value__ = flag2;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, (int)num18, num3, 1, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, (int)num18, num3, 0, (FilterMode)((ulong)1L), renderTextureFormat2);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value3 = num17;
		depthSlice2.m_value = (int)value3;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value4 = num17;
		depthSlice4.m_value = (int)value4;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value5 = num17;
		depthSlice6.m_value = (int)value5;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		int depthSlice8 = depthSlice7.m_DepthSlice;
		float value6 = num17;
		depthSlice8.m_value = (int)value6;
		int nameID5 = 0;
		int height = num3;
		ulong width2 = num18;
		RenderTextureFormat renderTextureFormat3;
		renderTextureFormat3.value__ = (flag2 ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(bmpmlnfnlap, (int)width2, height, 0, (FilterMode)((ulong)1L), renderTextureFormat3);
		int eamnghofnap = 0;
		int danllefnnlo = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap;
		IOJOAOAJMLA.SetGlobalFloat(nameID5, 0f);
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice9 = renderTargetIdentifier5.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice10 = renderTargetIdentifier6.m_DepthSlice;
		float value7 = num17;
		depthSlice10.m_value = (int)value7;
		int eamnghofnap2 = 0;
		int danllefnnlo2 = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap2;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600225F RID: 8799 RVA: 0x000D5D7C File Offset: 0x000D3F7C
	[Token(Token = "0x600225F")]
	[Address(RVA = "0x3FE8F0", Offset = "0x3FDCF0", VA = "0x103FE8F0", Slot = "86")]
	public void GCFCBNCNILO()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("_SunHalo");
		eakheecdedl[1] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("Map Size: ");
		eakheecdedl2[1] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("s");
		eakheecdedl3[8] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("*");
		eakheecdedl4[7] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("_FrameMask");
		if (eakheecdedl5.Length > 3)
		{
			eakheecdedl5[3] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002260 RID: 8800 RVA: 0x000D5E48 File Offset: 0x000D4048
	[Token(Token = "0x6002260")]
	[Address(RVA = "0x401270", Offset = "0x400670", VA = "0x10401270", Slot = "87")]
	public void JPHECHINFLI(CommandBuffer IOJOAOAJMLA)
	{
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		int num = dbfcebfamaf.HCHOLDPOLHH();
		int width = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num2 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MOLLAJJGODA("_MainTex");
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		int kaodoghcaoe = NCDHGKAGOCK.DLIPMJPNHAG.KAODOGHCAOE;
		bool value;
		material.SetInt(kaodoghcaoe, value ? 1 : 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		int num4 = 0;
		bool nameID = (this.JDODLEIDAAJ ? 1 : 0) != num4;
		material.SetInt(nameID ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num5 = matrix4x.get_Item(1);
		float num6 = matrix4x.get_Item(6);
		float num7 = matrix4x.get_Item(3);
		float num8 = matrix4x.get_Item(0);
		float num9 = matrix4x.get_Item(1);
		float num10 = matrix4x.get_Item(3);
		float farClipPlane = penolhjohed.farClipPlane;
		bool flag;
		if (flag)
		{
			float nearClipPlane = penolhjohed.nearClipPlane;
		}
		float nearClipPlane2 = penolhjohed.nearClipPlane;
		float farClipPlane2 = penolhjohed.farClipPlane;
		float nearClipPlane3 = penolhjohed.nearClipPlane;
		float farClipPlane3 = penolhjohed.farClipPlane;
		float farClipPlane4 = penolhjohed.farClipPlane;
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		Vector4 vector;
		int x;
		vector.x = (float)x;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		int num11 = 0;
		int x2 = num11;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num12 = 0;
		int x3 = num12;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		IOJOAOAJMLA.GetTemporaryRT(-1, -1, 0, 1, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		int[] eakheecdedl = this.EAKHEECDEDL;
		FilterMode filterMode;
		filterMode.value__ = (value__ ? 1 : 0);
		ulong nameID2;
		IOJOAOAJMLA.GetTemporaryRT((int)nameID2, width, 1, 1, filterMode, (RenderTextureFormat)((ulong)0L));
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002261 RID: 8801 RVA: 0x000D60F8 File Offset: 0x000D42F8
	[Token(Token = "0x6002261")]
	[Address(RVA = "0x3FC750", Offset = "0x3FBB50", VA = "0x103FC750", Slot = "88")]
	public bool ECENKJDPJPN()
	{
		return !this.DBFCEBFAMAF.LAFGDJHEHPA() || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002262 RID: 8802 RVA: 0x000D612C File Offset: 0x000D432C
	[Token(Token = "0x6002262")]
	[Address(RVA = "0x404EE0", Offset = "0x4042E0", VA = "0x10404EE0", Slot = "89")]
	public string MFFOKOILCIP()
	{
		return "FactoryTempTexture";
	}

	// Token: 0x06002263 RID: 8803 RVA: 0x000D6140 File Offset: 0x000D4340
	[Token(Token = "0x6002263")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "90")]
	public DepthTextureMode ILJPKHDOJBH()
	{
	}

	// Token: 0x06002264 RID: 8804 RVA: 0x000D6150 File Offset: 0x000D4350
	[Token(Token = "0x6002264")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "91")]
	public DepthTextureMode HHMGDPMMMML()
	{
	}

	// Token: 0x06002265 RID: 8805 RVA: 0x000D6160 File Offset: 0x000D4360
	[Token(Token = "0x6002265")]
	[Address(RVA = "0x405030", Offset = "0x404430", VA = "0x10405030", Slot = "92")]
	public CameraEvent NAGEAGBABLC()
	{
		return (CameraEvent)125;
	}

	// Token: 0x06002266 RID: 8806 RVA: 0x000D6170 File Offset: 0x000D4370
	[Token(Token = "0x6002266")]
	[Address(RVA = "0x3FB510", Offset = "0x3FA910", VA = "0x103FB510", Slot = "93")]
	public CameraEvent CEIOCHCHKJA()
	{
		return (CameraEvent)(-101);
	}

	// Token: 0x06002267 RID: 8807 RVA: 0x000D6180 File Offset: 0x000D4380
	[Token(Token = "0x6002267")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "94")]
	public DepthTextureMode LBLOJADOLBP()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06002268 RID: 8808 RVA: 0x000D6190 File Offset: 0x000D4390
	[Token(Token = "0x6002268")]
	[Address(RVA = "0x4050C0", Offset = "0x4044C0", VA = "0x104050C0", Slot = "95")]
	public void NCHJDAFLDLE()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("https://zeoworks.com/games/SlendytubbiesWorlds.html");
		eakheecdedl[0] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("Text");
		eakheecdedl2[0] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("/");
		eakheecdedl3[2] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("_EALumSrc");
		eakheecdedl4[2] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("Prefab Name: ");
		if (eakheecdedl5.Length > 6)
		{
			eakheecdedl5[6] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002269 RID: 8809 RVA: 0x000D625C File Offset: 0x000D445C
	[Token(Token = "0x6002269")]
	[Address(RVA = "0x3F8670", Offset = "0x3F7A70", VA = "0x103F8670", Slot = "96")]
	public bool ADHKOOHGGCG()
	{
		return !this.DBFCEBFAMAF.ACBEEAIIOGB() || this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x0600226A RID: 8810 RVA: 0x000D6290 File Offset: 0x000D4490
	[Token(Token = "0x600226A")]
	[Address(RVA = "0x4051E0", Offset = "0x4045E0", VA = "0x104051E0", Slot = "97")]
	public void NGCIMDMKBBC(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		if (penolhjohed == 0)
		{
		}
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("GameModeText");
		material.SetInt(num, 0);
		int mbnpdhhcfbi = NCDHGKAGOCK.DLIPMJPNHAG.MBNPDHHCFBI;
		bool value;
		material.SetInt(mbnpdhhcfbi, value ? 1 : 0);
		material.SetInt(0, 0);
		int num6 = 0;
		bool nameID = (this.OOLNAAIJBLM ? 1 : 0) != num6;
		material.SetInt(nameID ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		int num7 = 0;
		bool nameID2 = (this.JDODLEIDAAJ ? 1 : 0) != num7;
		material.SetInt(nameID2 ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num8 = matrix4x.get_Item(0);
		float num9 = matrix4x.get_Item(8);
		float num10 = matrix4x.get_Item(3);
		float num11 = matrix4x.get_Item(1);
		float num12 = matrix4x.get_Item(8);
		float num13 = matrix4x.get_Item(1);
		bool flag;
		if (flag)
		{
		}
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		bool bjnkdhkhboi = flag;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		NCDHGKAGOCK.DLIPMJPNHAG.BJNKDHKHBOI = (bjnkdhkhboi ? 1 : 0);
		int num14 = 0;
		int x2 = num14;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num15 = 0;
		int x3 = num15;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num16 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int bmpmlnfnlap = NCDHGKAGOCK.DLIPMJPNHAG.BMPMLNFNLAP;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, num2, num3, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)6L), (RenderTextureReadWrite)((ulong)1L));
		int num17 = 0;
		int width = num3;
		int nameID3 = num2;
		FilterMode filterMode;
		uint num18;
		filterMode.value__ = (int)num18;
		IOJOAOAJMLA.GetTemporaryRT(nameID3, width, 0, 0, filterMode, (RenderTextureFormat)((ulong)0L));
		uint num20;
		uint num19 = num20;
		num19 += (uint)4;
		num17++;
		uint value__ = num18;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, num2, num3, 1, (FilterMode)((ulong)1L), renderTextureFormat);
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (int)value__;
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, num2, num3, 1, (FilterMode)((ulong)0L), renderTextureFormat2);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value2 = num16;
		depthSlice2.m_value = (int)value2;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value3 = num16;
		depthSlice4.m_value = (int)value3;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value4 = num16;
		depthSlice6.m_value = (int)value4;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600226B RID: 8811 RVA: 0x000D66FC File Offset: 0x000D48FC
	[Token(Token = "0x600226B")]
	[Address(RVA = "0x402010", Offset = "0x401410", VA = "0x10402010", Slot = "98")]
	public CameraEvent KIJNDFLHFPO()
	{
		return (CameraEvent)126;
	}

	// Token: 0x0600226C RID: 8812 RVA: 0x000D670C File Offset: 0x000D490C
	[Token(Token = "0x600226C")]
	[Address(RVA = "0x3FD860", Offset = "0x3FCC60", VA = "0x103FD860", Slot = "99")]
	public void FFKOOFIPLDG(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int width = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num3 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("Gender");
		material.SetInt(num, 0);
		int mbnpdhhcfbi = NCDHGKAGOCK.DLIPMJPNHAG.MBNPDHHCFBI;
		bool value;
		material.SetInt(mbnpdhhcfbi, value ? 1 : 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		int num5 = 0;
		bool nameID = (this.JDODLEIDAAJ ? 1 : 0) != num5;
		material.SetInt(nameID ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num6 = matrix4x.get_Item(0);
		float num7 = matrix4x.get_Item(4);
		float num8 = matrix4x.get_Item(4);
		float num9 = matrix4x.get_Item(0);
		float num10 = matrix4x.get_Item(4);
		float num11 = matrix4x.get_Item(8);
		float farClipPlane = penolhjohed.farClipPlane;
		bool flag;
		if (flag)
		{
			float nearClipPlane = penolhjohed.nearClipPlane;
		}
		float farClipPlane2 = penolhjohed.farClipPlane;
		float nearClipPlane2 = penolhjohed.nearClipPlane;
		float farClipPlane3 = penolhjohed.farClipPlane;
		float farClipPlane4 = penolhjohed.farClipPlane;
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		int num12 = 0;
		int x2 = num12;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num13 = 0;
		int x3 = num13;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		IOJOAOAJMLA.GetTemporaryRT(-1, -1, 0, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int[] eakheecdedl = this.EAKHEECDEDL;
		ulong nameID2;
		IOJOAOAJMLA.GetTemporaryRT((int)nameID2, width, 1, 1, (FilterMode)((uint)7), (RenderTextureFormat)((ulong)0L));
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600226D RID: 8813 RVA: 0x000D69C0 File Offset: 0x000D4BC0
	[Token(Token = "0x600226D")]
	[Address(RVA = "0x3F8750", Offset = "0x3F7B50", VA = "0x103F8750", Slot = "12")]
	public override void AFDNNAIDCFJ(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		if (penolhjohed != 0)
		{
		}
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.NLDMNBHPCBG("Hidden/Post FX/Screen Space Reflection");
		material.SetInt(num, 0);
		int mbnpdhhcfbi = NCDHGKAGOCK.DLIPMJPNHAG.MBNPDHHCFBI;
		bool value;
		material.SetInt(mbnpdhhcfbi, value ? 1 : 0);
		int num6 = 0;
		bool nameID = (this.BCOPGCJNJIP ? 1 : 0) != num6;
		material.SetInt(nameID ? 1 : 0, 0);
		int num7 = 0;
		bool nameID2 = (this.OOLNAAIJBLM ? 1 : 0) != num7;
		material.SetInt(nameID2 ? 1 : 0, 0);
		int kaodoghcaoe = NCDHGKAGOCK.DLIPMJPNHAG.KAODOGHCAOE;
		bool value2;
		material.SetInt(kaodoghcaoe, value2 ? 1 : 0);
		int num8 = 0;
		bool nameID3 = (this.AILFCACGOJH ? 1 : 0) != num8;
		material.SetInt(nameID3 ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		int meobapmkkag = NCDHGKAGOCK.DLIPMJPNHAG.MEOBAPMKKAG;
		bool value3;
		material.SetInt(meobapmkkag, value3 ? 1 : 0);
		int num9 = 0;
		bool nameID4 = (this.JDODLEIDAAJ ? 1 : 0) != num9;
		material.SetInt(nameID4 ? 1 : 0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num10 = matrix4x.get_Item(0);
		float num11 = matrix4x.get_Item(5);
		float num12 = matrix4x.get_Item(2);
		float num13 = matrix4x.get_Item(0);
		float num14 = matrix4x.get_Item(6);
		float num15 = matrix4x.get_Item(5);
		bool flag;
		if (flag)
		{
		}
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		bool bjnkdhkhboi = flag;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		NCDHGKAGOCK.DLIPMJPNHAG.BJNKDHKHBOI = (bjnkdhkhboi ? 1 : 0);
		int x2 = 0;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num16 = 0;
		int x3 = num16;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num17 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int bmpmlnfnlap = NCDHGKAGOCK.DLIPMJPNHAG.BMPMLNFNLAP;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 0, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)1L));
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, num2, num3, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)2L), (RenderTextureReadWrite)((ulong)1L));
		int num18 = 0;
		int width = num3;
		int nameID5 = num2;
		FilterMode filterMode;
		filterMode.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(nameID5, width, 0, 1, filterMode, (RenderTextureFormat)((ulong)0L));
		uint num20;
		uint num19 = num20;
		int num21 = num18;
		num19 += (uint)4;
		num21++;
		int num22 = 0;
		int width2 = num2;
		bool value__2 = "{il2cpp array field local144->}" == num22;
		FilterMode filterMode2;
		filterMode2.value__ = (value__2 ? 1 : 0);
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, width2, num3, 0, filterMode2, renderTextureFormat);
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, width2, num3, 0, (FilterMode)((ulong)0L), renderTextureFormat2);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value4 = num17;
		depthSlice2.m_value = (int)value4;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value5 = num17;
		depthSlice4.m_value = (int)value5;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value6 = num17;
		depthSlice6.m_value = (int)value6;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		int depthSlice8 = depthSlice7.m_DepthSlice;
		float value7 = num17;
		depthSlice8.m_value = (int)value7;
		int height = num3;
		int width3 = num2;
		RenderTextureFormat renderTextureFormat3;
		renderTextureFormat3.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(bmpmlnfnlap, width3, height, 0, (FilterMode)((ulong)1L), renderTextureFormat3);
		int eamnghofnap = 0;
		int danllefnnlo = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap;
		uint nameID6;
		IOJOAOAJMLA.SetGlobalFloat((int)nameID6, 0f);
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice9 = renderTargetIdentifier5.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice10 = renderTargetIdentifier6.m_DepthSlice;
		float value8 = num17;
		depthSlice10.m_value = (int)value8;
		int eamnghofnap2 = 0;
		int danllefnnlo2 = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap2;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600226E RID: 8814 RVA: 0x000D6EB0 File Offset: 0x000D50B0
	[Token(Token = "0x600226E")]
	[Address(RVA = "0x406470", Offset = "0x405870", VA = "0x10406470", Slot = "100")]
	public string NGHBFIALJEA()
	{
		return "_FoamTiling";
	}

	// Token: 0x0600226F RID: 8815 RVA: 0x000D6EC4 File Offset: 0x000D50C4
	[Token(Token = "0x600226F")]
	[Address(RVA = "0x3FB550", Offset = "0x3FA950", VA = "0x103FB550", Slot = "101")]
	public string CNNHMEBCCOK()
	{
		return "Command RequestActorID called on client.";
	}

	// Token: 0x06002270 RID: 8816 RVA: 0x000D6ED8 File Offset: 0x000D50D8
	[Token(Token = "0x6002270")]
	[Address(RVA = "0x3FD570", Offset = "0x3FC970", VA = "0x103FD570", Slot = "102")]
	public void EGCOLDEMOLN()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("Q: ");
		eakheecdedl[1] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("ALERT");
		eakheecdedl2[0] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("System.Void Actor::SetMovement(UnityEngine.Vector3,System.Int32)");
		eakheecdedl3[3] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("Player ");
		eakheecdedl4[5] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("RPC SyncChangeCharacter called on server.");
		if (eakheecdedl5.Length > 6)
		{
			eakheecdedl5[6] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002271 RID: 8817 RVA: 0x000D6FA4 File Offset: 0x000D51A4
	[Token(Token = "0x6002271")]
	[Address(RVA = "0x390240", Offset = "0x38F640", VA = "0x10390240", Slot = "10")]
	public override CameraEvent LPEIJJPAAPP()
	{
		return CameraEvent.AfterFinalPass;
	}

	// Token: 0x06002272 RID: 8818 RVA: 0x000D6FB4 File Offset: 0x000D51B4
	[Token(Token = "0x6002272")]
	[Address(RVA = "0x402E90", Offset = "0x402290", VA = "0x10402E90", Slot = "103")]
	public void LKDMBGPPFIM(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int width = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num3 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num4 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.MKIMOAOLDFJ("_SmoothStart");
		material.SetInt(num, 0);
		int mbnpdhhcfbi = NCDHGKAGOCK.DLIPMJPNHAG.MBNPDHHCFBI;
		bool value;
		material.SetInt(mbnpdhhcfbi, value ? 1 : 0);
		int num5 = 0;
		bool nameID = (this.BCOPGCJNJIP ? 1 : 0) != num5;
		material.SetInt(nameID ? 1 : 0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		int num6 = 0;
		bool nameID2 = (this.AILFCACGOJH ? 1 : 0) == num6;
		material.SetInt(nameID2 ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		int meobapmkkag = NCDHGKAGOCK.DLIPMJPNHAG.MEOBAPMKKAG;
		bool value2;
		material.SetInt(meobapmkkag, value2 ? 1 : 0);
		material.SetInt(0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		material.SetFloatImpl(meobapmkkag, 0f);
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num7 = matrix4x.get_Item(1);
		float num8 = matrix4x.get_Item(5);
		float num9 = matrix4x.get_Item(3);
		float num10 = matrix4x.get_Item(1);
		float num11 = matrix4x.get_Item(2);
		float num12 = matrix4x.get_Item(7);
		float farClipPlane = penolhjohed.farClipPlane;
		if (float.IsPositiveInfinity((float)meobapmkkag))
		{
			float nearClipPlane = penolhjohed.nearClipPlane;
		}
		float farClipPlane2 = penolhjohed.farClipPlane;
		float nearClipPlane2 = penolhjohed.nearClipPlane;
		float farClipPlane3 = penolhjohed.farClipPlane;
		float farClipPlane4 = penolhjohed.farClipPlane;
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		int num13 = 0;
		int x2 = num13;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num14 = 0;
		int x3 = num14;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool value__ = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		IOJOAOAJMLA.GetTemporaryRT(-1, -1, 1, 0, (FilterMode)((ulong)1L), (RenderTextureFormat)((ulong)0L), (RenderTextureReadWrite)((ulong)0L));
		int[] eakheecdedl = this.EAKHEECDEDL;
		FilterMode filterMode;
		filterMode.value__ = (value__ ? 1 : 0);
		ulong nameID3;
		IOJOAOAJMLA.GetTemporaryRT((int)nameID3, width, 1, 0, filterMode, (RenderTextureFormat)((ulong)0L));
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002273 RID: 8819 RVA: 0x000D730C File Offset: 0x000D550C
	[Token(Token = "0x6002273")]
	[Address(RVA = "0x3F86E0", Offset = "0x3F7AE0", VA = "0x103F86E0", Slot = "104")]
	public bool AEHAPOFPILL()
	{
		return !this.DBFCEBFAMAF.OJDLKNAANPO() || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002274 RID: 8820 RVA: 0x000D7340 File Offset: 0x000D5540
	[Token(Token = "0x6002274")]
	[Address(RVA = "0x3FF9E0", Offset = "0x3FEDE0", VA = "0x103FF9E0", Slot = "105")]
	public void HHIBCEKCCJC()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("_BloomTex2");
		eakheecdedl[1] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("_WaveSize");
		eakheecdedl2[0] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("HideChat");
		eakheecdedl3[0] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("g");
		eakheecdedl4[5] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("System.Void Actor::RequestRandomTeleport(UnityEngine.Vector3)");
		if (eakheecdedl5.Length > 5)
		{
			eakheecdedl5[5] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002275 RID: 8821 RVA: 0x000D740C File Offset: 0x000D560C
	[Token(Token = "0x6002275")]
	[Address(RVA = "0x404F10", Offset = "0x404310", VA = "0x10404F10", Slot = "106")]
	public void MJINLAKPABI()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("Builtin Debug Views");
		eakheecdedl[0] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("[AmplifyOcclusion] Camera Normals not supported for Deferred Method. Switching to GBuffer Normals.");
		eakheecdedl2[0] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("PlayerData");
		eakheecdedl3[1] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("Mechanics");
		eakheecdedl4[5] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)");
		if (eakheecdedl5.Length > 5)
		{
			eakheecdedl5[5] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002276 RID: 8822 RVA: 0x000D74D8 File Offset: 0x000D56D8
	[Token(Token = "0x6002276")]
	[Address(RVA = "0x404E60", Offset = "0x404260", VA = "0x10404E60", Slot = "107")]
	public bool LPPMDAOBLFD()
	{
		if (this.DBFCEBFAMAF.OOAKEFNAODE())
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x06002277 RID: 8823 RVA: 0x000D750C File Offset: 0x000D570C
	[Token(Token = "0x6002277")]
	[Address(RVA = "0x3F9CB0", Offset = "0x3F90B0", VA = "0x103F9CB0", Slot = "108")]
	public bool AJJJAJMCIBN()
	{
		return !this.DBFCEBFAMAF.OOAKEFNAODE() || !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06002278 RID: 8824 RVA: 0x000D7540 File Offset: 0x000D5740
	[Token(Token = "0x6002278")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "109")]
	public DepthTextureMode FNPCEFAPIMN()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x06002279 RID: 8825 RVA: 0x000D7550 File Offset: 0x000D5750
	[Token(Token = "0x6002279")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "110")]
	public DepthTextureMode OIOAHKDHNPA()
	{
	}

	// Token: 0x0600227A RID: 8826 RVA: 0x000D7560 File Offset: 0x000D5760
	[Token(Token = "0x600227A")]
	[Address(RVA = "0x408D00", Offset = "0x408100", VA = "0x10408D00", Slot = "111")]
	public CameraEvent OFALMPLINMH()
	{
		return (CameraEvent)(-68);
	}

	// Token: 0x0600227B RID: 8827 RVA: 0x000D7570 File Offset: 0x000D5770
	[Token(Token = "0x600227B")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "112")]
	public DepthTextureMode CCCFOGPGLCN()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x0600227C RID: 8828 RVA: 0x000D7580 File Offset: 0x000D5780
	[Token(Token = "0x600227C")]
	[Address(RVA = "0x401200", Offset = "0x400600", VA = "0x10401200", Slot = "113")]
	public bool JOGJAKEIHNC()
	{
		if (this.DBFCEBFAMAF.OOAKEFNAODE())
		{
			return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
		throw new NullReferenceException();
	}

	// Token: 0x0600227D RID: 8829 RVA: 0x000D75B4 File Offset: 0x000D57B4
	[Token(Token = "0x600227D")]
	[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
	public override DepthTextureMode DHIHAAGINEO()
	{
		return DepthTextureMode.Depth;
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x000D75C4 File Offset: 0x000D57C4
	[Token(Token = "0x600227E")]
	[Address(RVA = "0x3FFB00", Offset = "0x3FEF00", VA = "0x103FFB00", Slot = "114")]
	public string HOJGJDKCDAB()
	{
		return "RPC SyncForcedPosition called on server.";
	}

	// Token: 0x0600227F RID: 8831 RVA: 0x000D75D8 File Offset: 0x000D57D8
	[Token(Token = "0x600227F")]
	[Address(RVA = "0x3FF980", Offset = "0x3FED80", VA = "0x103FF980", Slot = "115")]
	public string HAFFDNFCLEA()
	{
		return "_TimeX";
	}

	// Token: 0x06002280 RID: 8832 RVA: 0x000D75EC File Offset: 0x000D57EC
	[Token(Token = "0x6002280")]
	[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "116")]
	public DepthTextureMode BFKODLNEJKM()
	{
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x000D75FC File Offset: 0x000D57FC
	[Token(Token = "0x6002281")]
	[Address(RVA = "0x3FB370", Offset = "0x3FA770", VA = "0x103FB370", Slot = "6")]
	public override void BJFHOCNDOIO()
	{
		int[] eakheecdedl = this.EAKHEECDEDL;
		int num = Shader.PropertyToID("_ReflectionTexture0");
		eakheecdedl[0] = num;
		int[] eakheecdedl2 = this.EAKHEECDEDL;
		int num2 = Shader.PropertyToID("_ReflectionTexture1");
		eakheecdedl2[1] = num2;
		int[] eakheecdedl3 = this.EAKHEECDEDL;
		int num3 = Shader.PropertyToID("_ReflectionTexture2");
		eakheecdedl3[2] = num3;
		int[] eakheecdedl4 = this.EAKHEECDEDL;
		int num4 = Shader.PropertyToID("_ReflectionTexture3");
		eakheecdedl4[3] = num4;
		int[] eakheecdedl5 = this.EAKHEECDEDL;
		int num5 = Shader.PropertyToID("_ReflectionTexture4");
		if (eakheecdedl5.Length > 4)
		{
			eakheecdedl5[4] = num5;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x000D76C8 File Offset: 0x000D58C8
	[Token(Token = "0x6002282")]
	[Address(RVA = "0x40A1F0", Offset = "0x4095F0", VA = "0x1040A1F0", Slot = "117")]
	public string PBDHALLIOKM()
	{
		return "_WaveFoam";
	}

	// Token: 0x06002283 RID: 8835 RVA: 0x000D76DC File Offset: 0x000D58DC
	[Token(Token = "0x6002283")]
	[Address(RVA = "0x3FD7B0", Offset = "0x3FCBB0", VA = "0x103FD7B0", Slot = "118")]
	public CameraEvent ELAGCOFELCJ()
	{
		return (CameraEvent)(-50);
	}

	// Token: 0x06002284 RID: 8836 RVA: 0x000D76EC File Offset: 0x000D58EC
	[Token(Token = "0x6002284")]
	[Address(RVA = "0x3FF9B0", Offset = "0x3FEDB0", VA = "0x103FF9B0", Slot = "119")]
	public string HBMDFMJGEID()
	{
		return "BEAUTIFY_TONEMAP_ACES";
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x000D7700 File Offset: 0x000D5900
	[Token(Token = "0x6002285")]
	[Address(RVA = "0x3FFD20", Offset = "0x3FF120", VA = "0x103FFD20", Slot = "120")]
	public void JAENOBHGHPI(CommandBuffer IOJOAOAJMLA)
	{
		int num = 0;
		BCNFDAKNMMG dbfcebfamaf = this.DBFCEBFAMAF;
		Camera penolhjohed = dbfcebfamaf.PENOLHJOHED;
		if (penolhjohed == 0)
		{
		}
		int num2 = dbfcebfamaf.HCHOLDPOLHH();
		int num3 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		int num4 = this.DBFCEBFAMAF.HCHOLDPOLHH();
		int num5 = this.DBFCEBFAMAF.ABIPIDNFBOC();
		Material material = this.DBFCEBFAMAF.KBIAIMHKHOI.CPBFJKFPDIB("FOG_EXP2");
		material.SetInt(num, 0);
		material.SetInt(1, 0);
		int num6 = 0;
		bool nameID = (this.BCOPGCJNJIP ? 1 : 0) != num6;
		material.SetInt(nameID ? 1 : 0, 0);
		int num7 = 0;
		bool nameID2 = (this.OOLNAAIJBLM ? 1 : 0) == num7;
		material.SetInt(nameID2 ? 1 : 0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		material.SetInt(1, 0);
		material.SetInt(0, 0);
		material.SetInt(0, 0);
		float fieldOfView = penolhjohed.fieldOfView;
		Matrix4x4 matrix4x;
		float m = matrix4x.m01;
		float m2 = matrix4x.m02;
		float m3 = matrix4x.m03;
		float num8 = matrix4x.get_Item(0);
		float num9 = matrix4x.get_Item(8);
		float num10 = matrix4x.get_Item(8);
		float num11 = matrix4x.get_Item(0);
		float num12 = matrix4x.get_Item(0);
		float num13 = matrix4x.get_Item(6);
		bool flag;
		if (flag)
		{
		}
		int acdhcpmkpnn = NCDHGKAGOCK.DLIPMJPNHAG.ACDHCPMKPNN;
		int bkiandeiefm = NCDHGKAGOCK.DLIPMJPNHAG.BKIANDEIEFM;
		int jbfmgbcaaep = NCDHGKAGOCK.DLIPMJPNHAG.JBFMGBCAAEP;
		int x = num;
		Vector4 vector;
		vector.x = (float)x;
		bool bjnkdhkhboi = flag;
		int gbmphbglkmd = NCDHGKAGOCK.DLIPMJPNHAG.GBMPHBGLKMD;
		NCDHGKAGOCK.DLIPMJPNHAG.BJNKDHKHBOI = (bjnkdhkhboi ? 1 : 0);
		int num14 = 0;
		int x2 = num14;
		Vector4 vector2;
		vector2.x = (float)x2;
		int num15 = 0;
		int x3 = num15;
		vector2.x = (float)x3;
		int x4 = 0;
		vector2.x = (float)x4;
		int x5 = 0;
		Vector4 vector3;
		vector3.x = (float)x5;
		float num16 = m3;
		Matrix4x4 matrix4x2;
		float m4 = matrix4x2.m01;
		float m5 = matrix4x2.m02;
		float m6 = matrix4x2.m03;
		int fibhmcmpkdk = NCDHGKAGOCK.DLIPMJPNHAG.FIBHMCMPKDK;
		Matrix4x4 matrix4x3;
		float m7 = matrix4x3.m01;
		float m8 = matrix4x3.m02;
		float m9 = matrix4x3.m03;
		int ieogmnjjjbk = NCDHGKAGOCK.DLIPMJPNHAG.IEOGMNJJJBK;
		Matrix4x4 matrix4x4;
		Matrix4x4 inverse = matrix4x4.inverse;
		float m10 = inverse.m01;
		float m11 = inverse.m02;
		float m12 = inverse.m03;
		bool flag2 = this.DBFCEBFAMAF.LKAHFEAMOJF;
		int bmpmlnfnlap = NCDHGKAGOCK.DLIPMJPNHAG.BMPMLNFNLAP;
		int bcjipiccbde = NCDHGKAGOCK.DLIPMJPNHAG.BCJIPICCBDE;
		int mneocpknojp = NCDHGKAGOCK.DLIPMJPNHAG.MNEOCPKNOJP;
		int gichalnleff = NCDHGKAGOCK.DLIPMJPNHAG.GICHALNLEFF;
		int oignpfjhjce = NCDHGKAGOCK.DLIPMJPNHAG.OIGNPFJHJCE;
		int eilhonffbnj = NCDHGKAGOCK.DLIPMJPNHAG.EILHONFFBNJ;
		IOJOAOAJMLA.GetTemporaryRT(bcjipiccbde, -1, -1, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)1L), (RenderTextureReadWrite)((ulong)0L));
		ulong num17;
		IOJOAOAJMLA.GetTemporaryRT(mneocpknojp, (int)num17, num3, 1, (FilterMode)((ulong)0L), (RenderTextureFormat)((ulong)4L), (RenderTextureReadWrite)((ulong)1L));
		int num18 = 0;
		int width = num3;
		ulong nameID3 = num17;
		FilterMode filterMode;
		filterMode.value__ = (flag2 ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT((int)nameID3, width, 0, 1, filterMode, (RenderTextureFormat)((ulong)0L));
		int num19 = num18;
		num19++;
		bool value__ = flag2;
		RenderTextureFormat renderTextureFormat;
		renderTextureFormat.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(gichalnleff, (int)num17, num3, 0, (FilterMode)((ulong)0L), renderTextureFormat);
		RenderTextureFormat renderTextureFormat2;
		renderTextureFormat2.value__ = (value__ ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(oignpfjhjce, (int)num17, num3, 0, (FilterMode)((ulong)0L), renderTextureFormat2);
		RenderTargetIdentifier renderTargetIdentifier;
		int depthSlice = renderTargetIdentifier.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier2;
		int depthSlice2 = renderTargetIdentifier2.m_DepthSlice;
		float value = num16;
		depthSlice2.m_value = (int)value;
		BuiltinRenderTextureType builtinRenderTextureType;
		builtinRenderTextureType.value__ = depthSlice2;
		int depthSlice3 = builtinRenderTextureType.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier3;
		int depthSlice4 = renderTargetIdentifier3.m_DepthSlice;
		float value2 = num16;
		depthSlice4.m_value = (int)value2;
		BuiltinRenderTextureType builtinRenderTextureType2;
		builtinRenderTextureType2.value__ = depthSlice4;
		int depthSlice5 = builtinRenderTextureType2.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier4;
		int depthSlice6 = renderTargetIdentifier4.m_DepthSlice;
		float value3 = num16;
		depthSlice6.m_value = (int)value3;
		int depthSlice7 = depthSlice6.m_DepthSlice;
		int depthSlice8 = depthSlice7.m_DepthSlice;
		float value4 = num16;
		depthSlice8.m_value = (int)value4;
		int nameID4 = 0;
		int height = num3;
		ulong width2 = num17;
		RenderTextureFormat renderTextureFormat3;
		renderTextureFormat3.value__ = (flag2 ? 1 : 0);
		IOJOAOAJMLA.GetTemporaryRT(bmpmlnfnlap, (int)width2, height, 0, (FilterMode)((ulong)0L), renderTextureFormat3);
		int eamnghofnap = 0;
		int danllefnnlo = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap;
		IOJOAOAJMLA.SetGlobalFloat(nameID4, 0f);
		RenderTargetIdentifier renderTargetIdentifier5;
		int depthSlice9 = renderTargetIdentifier5.m_DepthSlice;
		RenderTargetIdentifier renderTargetIdentifier6;
		int depthSlice10 = renderTargetIdentifier6.m_DepthSlice;
		float value5 = num16;
		depthSlice10.m_value = (int)value5;
		int eamnghofnap2 = 0;
		int danllefnnlo2 = NCDHGKAGOCK.DLIPMJPNHAG.DANLLEFNNLO;
		NCDHGKAGOCK.DLIPMJPNHAG.EAMNGHOFNAP = eamnghofnap2;
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06002286 RID: 8838 RVA: 0x000D7BC0 File Offset: 0x000D5DC0
	[Token(Token = "0x6002286")]
	[Address(RVA = "0x3FB300", Offset = "0x3FA700", VA = "0x103FB300", Slot = "121")]
	public string BBFFHEIILKC()
	{
		return "Action";
	}

	// Token: 0x040004C8 RID: 1224
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004C8")]
	private bool JDODLEIDAAJ;

	// Token: 0x040004C9 RID: 1225
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40004C9")]
	private bool AILFCACGOJH = true;

	// Token: 0x040004CA RID: 1226
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x40004CA")]
	private bool OOLNAAIJBLM;

	// Token: 0x040004CB RID: 1227
	[FieldOffset(Offset = "0x13")]
	[Token(Token = "0x40004CB")]
	private bool BCOPGCJNJIP = true;

	// Token: 0x040004CC RID: 1228
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40004CC")]
	private readonly int[] EAKHEECDEDL;

	// Token: 0x020000B8 RID: 184
	[Token(Token = "0x20000B8")]
	private static class DLIPMJPNHAG
	{
		// Token: 0x06002287 RID: 8839 RVA: 0x000D7BD4 File Offset: 0x000D5DD4
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002287")]
		[Address(RVA = "0xC869C0", Offset = "0xC85DC0", VA = "0x10C869C0")]
		static DLIPMJPNHAG()
		{
		}

		// Token: 0x040004CD RID: 1229
		[Token(Token = "0x40004CD")]
		internal static readonly int EAMNGHOFNAP = Shader.PropertyToID("_RayStepSize");

		// Token: 0x040004CE RID: 1230
		[Token(Token = "0x40004CE")]
		internal static readonly int MBNPDHHCFBI = Shader.PropertyToID("_AdditiveReflection");

		// Token: 0x040004CF RID: 1231
		[Token(Token = "0x40004CF")]
		internal static readonly int BJNKDHKHBOI = Shader.PropertyToID("_BilateralUpsampling");

		// Token: 0x040004D0 RID: 1232
		[Token(Token = "0x40004D0")]
		internal static readonly int OPILBNGEACG = Shader.PropertyToID("_TreatBackfaceHitAsMiss");

		// Token: 0x040004D1 RID: 1233
		[Token(Token = "0x40004D1")]
		internal static readonly int KAODOGHCAOE = Shader.PropertyToID("_AllowBackwardsRays");

		// Token: 0x040004D2 RID: 1234
		[Token(Token = "0x40004D2")]
		internal static readonly int MMJIJOGFAIO = Shader.PropertyToID("_TraceBehindObjects");

		// Token: 0x040004D3 RID: 1235
		[Token(Token = "0x40004D3")]
		internal static readonly int DEPKBIJCGGP = Shader.PropertyToID("_MaxSteps");

		// Token: 0x040004D4 RID: 1236
		[Token(Token = "0x40004D4")]
		internal static readonly int JGEOJIPKIDE = Shader.PropertyToID("_FullResolutionFiltering");

		// Token: 0x040004D5 RID: 1237
		[Token(Token = "0x40004D5")]
		internal static readonly int MEOBAPMKKAG = Shader.PropertyToID("_HalfResolution");

		// Token: 0x040004D6 RID: 1238
		[Token(Token = "0x40004D6")]
		internal static readonly int EGHBLJLPANA = Shader.PropertyToID("_HighlightSuppression");

		// Token: 0x040004D7 RID: 1239
		[Token(Token = "0x40004D7")]
		internal static readonly int IEEJMDLFJKP = Shader.PropertyToID("_PixelsPerMeterAtOneMeter");

		// Token: 0x040004D8 RID: 1240
		[Token(Token = "0x40004D8")]
		internal static readonly int BEEOCMMPLKE = Shader.PropertyToID("_ScreenEdgeFading");

		// Token: 0x040004D9 RID: 1241
		[Token(Token = "0x40004D9")]
		internal static readonly int HFJBGJCMFKD = Shader.PropertyToID("_ReflectionBlur");

		// Token: 0x040004DA RID: 1242
		[Token(Token = "0x40004DA")]
		internal static readonly int EACFMOBKKDE = Shader.PropertyToID("_MaxRayTraceDistance");

		// Token: 0x040004DB RID: 1243
		[Token(Token = "0x40004DB")]
		internal static readonly int LHLENJFBOMG = Shader.PropertyToID("_FadeDistance");

		// Token: 0x040004DC RID: 1244
		[Token(Token = "0x40004DC")]
		internal static readonly int LPFDFHOLELL = Shader.PropertyToID("_LayerThickness");

		// Token: 0x040004DD RID: 1245
		[Token(Token = "0x40004DD")]
		internal static readonly int POOMNMOOBPB = Shader.PropertyToID("_SSRMultiplier");

		// Token: 0x040004DE RID: 1246
		[Token(Token = "0x40004DE")]
		internal static readonly int GLKPGGKFANG = Shader.PropertyToID("_FresnelFade");

		// Token: 0x040004DF RID: 1247
		[Token(Token = "0x40004DF")]
		internal static readonly int CKEPNFAHNBK = Shader.PropertyToID("_FresnelFadePower");

		// Token: 0x040004E0 RID: 1248
		[Token(Token = "0x40004E0")]
		internal static readonly int ACDHCPMKPNN = Shader.PropertyToID("_ReflectionBufferSize");

		// Token: 0x040004E1 RID: 1249
		[Token(Token = "0x40004E1")]
		internal static readonly int BKIANDEIEFM = Shader.PropertyToID("_ScreenSize");

		// Token: 0x040004E2 RID: 1250
		[Token(Token = "0x40004E2")]
		internal static readonly int JBFMGBCAAEP = Shader.PropertyToID("_InvScreenSize");

		// Token: 0x040004E3 RID: 1251
		[Token(Token = "0x40004E3")]
		internal static readonly int MNKMBNHPGLF = Shader.PropertyToID("_ProjInfo");

		// Token: 0x040004E4 RID: 1252
		[Token(Token = "0x40004E4")]
		internal static readonly int GBMPHBGLKMD = Shader.PropertyToID("_CameraClipInfo");

		// Token: 0x040004E5 RID: 1253
		[Token(Token = "0x40004E5")]
		internal static readonly int PONECPILDOJ = Shader.PropertyToID("_ProjectToPixelMatrix");

		// Token: 0x040004E6 RID: 1254
		[Token(Token = "0x40004E6")]
		internal static readonly int FIBHMCMPKDK = Shader.PropertyToID("_WorldToCameraMatrix");

		// Token: 0x040004E7 RID: 1255
		[Token(Token = "0x40004E7")]
		internal static readonly int IEOGMNJJJBK = Shader.PropertyToID("_CameraToWorldMatrix");

		// Token: 0x040004E8 RID: 1256
		[Token(Token = "0x40004E8")]
		internal static readonly int DANLLEFNNLO = Shader.PropertyToID("_Axis");

		// Token: 0x040004E9 RID: 1257
		[Token(Token = "0x40004E9")]
		internal static readonly int DDMDBGJIDIJ = Shader.PropertyToID("_CurrentMipLevel");

		// Token: 0x040004EA RID: 1258
		[Token(Token = "0x40004EA")]
		internal static readonly int BCJIPICCBDE = Shader.PropertyToID("_NormalAndRoughnessTexture");

		// Token: 0x040004EB RID: 1259
		[Token(Token = "0x40004EB")]
		internal static readonly int MNEOCPKNOJP = Shader.PropertyToID("_HitPointTexture");

		// Token: 0x040004EC RID: 1260
		[Token(Token = "0x40004EC")]
		internal static readonly int BMPMLNFNLAP = Shader.PropertyToID("_BlurTexture");

		// Token: 0x040004ED RID: 1261
		[Token(Token = "0x40004ED")]
		internal static readonly int GICHALNLEFF = Shader.PropertyToID("_FilteredReflections");

		// Token: 0x040004EE RID: 1262
		[Token(Token = "0x40004EE")]
		internal static readonly int OIGNPFJHJCE = Shader.PropertyToID("_FinalReflectionTexture");

		// Token: 0x040004EF RID: 1263
		[Token(Token = "0x40004EF")]
		internal static readonly int EILHONFFBNJ = Shader.PropertyToID("_TempTexture");
	}

	// Token: 0x020000B9 RID: 185
	[Token(Token = "0x20000B9")]
	private enum NFEIGEIHKDL
	{
		// Token: 0x040004F1 RID: 1265
		[Token(Token = "0x40004F1")]
		RayTraceStep,
		// Token: 0x040004F2 RID: 1266
		[Token(Token = "0x40004F2")]
		CompositeFinal,
		// Token: 0x040004F3 RID: 1267
		[Token(Token = "0x40004F3")]
		Blur,
		// Token: 0x040004F4 RID: 1268
		[Token(Token = "0x40004F4")]
		CompositeSSR,
		// Token: 0x040004F5 RID: 1269
		[Token(Token = "0x40004F5")]
		MinMipGeneration,
		// Token: 0x040004F6 RID: 1270
		[Token(Token = "0x40004F6")]
		HitPointToReflections,
		// Token: 0x040004F7 RID: 1271
		[Token(Token = "0x40004F7")]
		BilateralKeyPack,
		// Token: 0x040004F8 RID: 1272
		[Token(Token = "0x40004F8")]
		BlitDepthAsCSZ,
		// Token: 0x040004F9 RID: 1273
		[Token(Token = "0x40004F9")]
		PoissonBlur
	}
}
