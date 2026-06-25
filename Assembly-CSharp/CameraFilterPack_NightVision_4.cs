using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200006C RID: 108
[Token(Token = "0x200006C")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x275D0", Offset = "0x269D0")]
public class CameraFilterPack_NightVision_4 : MonoBehaviour
{
	// Token: 0x0600138A RID: 5002 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600138A")]
	[Address(RVA = "0xE088E0", Offset = "0xE07CE0", VA = "0x10E088E0")]
	private void MDCJFEPBGBE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600138B RID: 5003 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600138B")]
	[Address(RVA = "0xE09E70", Offset = "0xE09270", VA = "0x10E09E70")]
	private void GENMHOHMCPA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600138C RID: 5004 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600138C")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void BILKOALCJOL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600138D RID: 5005 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600138D")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void FELDIFINPON()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x00078000 File Offset: 0x00076200
	[Token(Token = "0x600138E")]
	[Address(RVA = "0xE068B0", Offset = "0xE05CB0", VA = "0x10E068B0")]
	private void MBEHCBLPNEA()
	{
		float[] array = new float[64];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x00078028 File Offset: 0x00076228
	[Token(Token = "0x600138F")]
	[Address(RVA = "0xE06160", Offset = "0xE05560", VA = "0x10E06160")]
	private void ACKOGLJJPAB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 968f)
		{
			this.FOIGFDCKBGP = 609f;
		}
		Material material = this.BGMKEAIHOOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material material2 = this.HHDHHLGCGKE();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[0];
		material2.SetFloat("CameraFilterPack/VHS_Tracking", dcdcncelioh);
		Material material3 = this.JEHBEOJFPLN();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[1];
		material3.SetFloat(" Players Online", dcdcncelioh2);
		Material material4 = this.DLLKNBBENOL();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[1];
		material4.SetFloat("|", dcdcncelioh3);
		Material material5 = this.OBPDBMOIIIN();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[1];
		material5.SetFloat("Mechanics", dcdcncelioh4);
		Material material6 = this.OBPDBMOIIIN();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[7];
		material6.SetFloat("FactoryTempTexture", dcdcncelioh5);
		Material material7 = this.OPBEOHPODBH();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[1];
		material7.SetFloat("", dcdcncelioh6);
		Material material8 = this.OBPDBMOIIIN();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[8];
		material8.SetFloat("_MacroBlendDistance", dcdcncelioh7);
		Material material9 = this.BGMKEAIHOOD();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[5];
		material9.SetFloat("Mechanics", dcdcncelioh8);
		Material material10 = this.CKDKKDJOENG();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[1];
		material10.SetFloat("Stopped client!", dcdcncelioh9);
		Material material11 = this.KLECHEPAPKG();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 90)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[90];
		material11.SetFloat("Hidden/Post FX/Builtin Debug Views", dcdcncelioh10);
		Material material12 = this.BGMKEAIHOOD();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[6];
		material12.SetFloat("_ScreenResolution", dcdcncelioh11);
		Material material13 = this.OBPDBMOIIIN();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > -76)
		{
			float num13 = dcdcncelioh12[1073741748];
			material13.SetFloat(" for ", dcdcncelioh12);
			Material material14 = this.CKDKKDJOENG();
			float fadeFX = this.FadeFX;
			material14.SetFloat("0", dcdcncelioh12);
			Material material15 = this.GGAPELFPMPD;
			Material mat = this.CKDKKDJOENG();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x000783A0 File Offset: 0x000765A0
	[Token(Token = "0x6001390")]
	[Address(RVA = "0xE07FC0", Offset = "0xE073C0", VA = "0x10E07FC0")]
	private Material CDHLJFHMMPJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-108L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x000783E4 File Offset: 0x000765E4
	[Token(Token = "0x6001391")]
	[Address(RVA = "0xE080B0", Offset = "0xE074B0", VA = "0x10E080B0")]
	private void CHOPLLDDKKL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x0007840C File Offset: 0x0007660C
	[Token(Token = "0x6001392")]
	[Address(RVA = "0xE0D3C0", Offset = "0xE0C7C0", VA = "0x10E0D3C0")]
	private void MLJMHNFBPMF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x00078434 File Offset: 0x00076634
	[Token(Token = "0x6001393")]
	[Address(RVA = "0xE0E1E0", Offset = "0xE0D5E0", VA = "0x10E0E1E0")]
	private void PIPFMOEOODE()
	{
		float[] array = new float[96];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x0007845C File Offset: 0x0007665C
	[Token(Token = "0x6001394")]
	[Address(RVA = "0xE07000", Offset = "0xE06400", VA = "0x10E07000")]
	private void OnValidate()
	{
		float[] array = new float[12];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x06001395 RID: 5013 RVA: 0x00078484 File Offset: 0x00076684
	[Token(Token = "0x6001395")]
	[Address(RVA = "0xE0AF70", Offset = "0xE0A370", VA = "0x10E0AF70")]
	private void IKHJLFIIBFB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 101f)
		{
			this.FOIGFDCKBGP = 179f;
		}
		Material material = this.JEHBEOJFPLN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void Custard::RequestCollect()", 0f);
		Material material2 = this.HHDHHLGCGKE();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[0];
		material2.SetFloat("[PLAYERS]", dcdcncelioh);
		Material material3 = this.BGMKEAIHOOD();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat(" : Size = ", dcdcncelioh2);
		Material material4 = this.OPBEOHPODBH();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[5];
		material4.SetFloat("_Bloom", dcdcncelioh3);
		Material material5 = this.HJGNEGEPLCG();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[1];
		material5.SetFloat("_GreenAmplifier", dcdcncelioh4);
		Material material6 = this.DLLKNBBENOL();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[7];
		material6.SetFloat("Ignore Raycast", dcdcncelioh5);
		Material material7 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[8];
		material7.SetFloat("New location: ", dcdcncelioh6);
		Material material8 = this.HHDHHLGCGKE();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[5];
		material8.SetFloat("_Blue_C", dcdcncelioh7);
		Material material9 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[6];
		material9.SetFloat("", dcdcncelioh8);
		Material material10 = this.KLECHEPAPKG();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[7];
		material10.SetFloat("_USE_VC_INTERSECTION", dcdcncelioh9);
		Material material11 = this.GGAPELFPMPD;
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 126)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[126];
		material11.SetFloat("DepthCamera", dcdcncelioh10);
		Material material12 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= -85)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[1073741739];
		material12.SetFloat("_AO_tmpAlbedo", dcdcncelioh11);
		Material material13 = this.OPBEOHPODBH();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 14)
		{
			float num13 = dcdcncelioh12[14];
			material13.SetFloat("XFrame/XFrame Default", dcdcncelioh12);
			Material material14 = this.BLCLMGFNGPK();
			float fadeFX = this.FadeFX;
			material14.SetFloat("_Vignetting", dcdcncelioh12);
			Material material15 = this.HJGNEGEPLCG();
			Material mat = this.KLECHEPAPKG();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001396 RID: 5014 RVA: 0x00078800 File Offset: 0x00076A00
	[Token(Token = "0x6001396")]
	[Address(RVA = "0xE0DBC0", Offset = "0xE0CFC0", VA = "0x10E0DBC0")]
	private void OLJJBDMPFAM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 853f)
		{
			this.FOIGFDCKBGP = 20f;
		}
		Material material = this.HJGNEGEPLCG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Backstory", 0f);
		Material material2 = this.KLECHEPAPKG();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("SWS_IntersectionMask", dcdcncelioh);
		Material material3 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("8", dcdcncelioh2);
		Material material4 = this.HJGNEGEPLCG();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[6];
		material4.SetFloat("_TimeX", dcdcncelioh3);
		Material material5 = this.CKDKKDJOENG();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[8];
		material5.SetFloat("JoinButton", dcdcncelioh4);
		Material material6 = this.KLECHEPAPKG();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[5];
		material6.SetFloat("ModelRoot", dcdcncelioh5);
		Material material7 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[2];
		material7.SetFloat("NetworkManager", dcdcncelioh6);
		Material material8 = this.OPBEOHPODBH();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[3];
		material8.SetFloat("CameraFilterPack/Drawing_Comics", dcdcncelioh7);
		Material material9 = this.JEHBEOJFPLN();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[8];
		material9.SetFloat("ModelRoot", dcdcncelioh8);
		Material material10 = this.DLLKNBBENOL();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[7];
		material10.SetFloat("Menu", dcdcncelioh9);
		Material material11 = this.DLLKNBBENOL();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= -87)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[1073741737];
		material11.SetFloat("PlayerData", dcdcncelioh10);
		Material material12 = this.BGMKEAIHOOD();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= 103)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[103];
		material12.SetFloat("CharLight", dcdcncelioh11);
		Material material13 = this.JFIKMFAFHGF();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > -13)
		{
			float num13 = dcdcncelioh12[1073741811];
			material13.SetFloat("VIGNETTE_CLASSIC", dcdcncelioh12);
			Material material14 = this.OBPDBMOIIIN();
			float fadeFX = this.FadeFX;
			material14.SetFloat("l", dcdcncelioh12);
			Material material15 = this.DLLKNBBENOL();
			Material mat = this.CKDKKDJOENG();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x00078B80 File Offset: 0x00076D80
	[Token(Token = "0x6001397")]
	[Address(RVA = "0xE0A0F0", Offset = "0xE094F0", VA = "0x10E0A0F0")]
	private void HIEJBBLEKPI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x00078BA8 File Offset: 0x00076DA8
	[Token(Token = "0x6001398")]
	[Address(RVA = "0xE08C20", Offset = "0xE08020", VA = "0x10E08C20")]
	private void FBKCFPMECFO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1595f)
		{
			this.FOIGFDCKBGP = 732f;
		}
		Material material = this.DLLKNBBENOL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Rimfalloff", 0f);
		Material material2 = this.HHDHHLGCGKE();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("Prefab Name: ", dcdcncelioh);
		Material material3 = this.OPBEOHPODBH();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("_NORMAL_MAP_ON", dcdcncelioh2);
		Material material4 = this.DLLKNBBENOL();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[1];
		material4.SetFloat("", dcdcncelioh3);
		Material material5 = this.CDHKKAKMGCE();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[5];
		material5.SetFloat("SAFETY HELMET", dcdcncelioh4);
		Material material6 = this.DLLKNBBENOL();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[8];
		material6.SetFloat("Player", dcdcncelioh5);
		Material material7 = this.BLCLMGFNGPK();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[6];
		material7.SetFloat("Map Size: ", dcdcncelioh6);
		Material material8 = this.DLLKNBBENOL();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[6];
		material8.SetFloat("", dcdcncelioh7);
		Material material9 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[4];
		material9.SetFloat("HAT", dcdcncelioh8);
		Material material10 = this.HLFJFBIMKAI();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[2];
		material10.SetFloat("PlayerData", dcdcncelioh9);
		Material material11 = this.JFIKMFAFHGF();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 55)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[55];
		material11.SetFloat("_RotationMatrix", dcdcncelioh10);
		Material material12 = this.CKDKKDJOENG();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= 101)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[101];
		material12.SetFloat("Location", dcdcncelioh11);
		Material material13 = this.HLFJFBIMKAI();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 127)
		{
			float num13 = dcdcncelioh12[127];
			material13.SetFloat("_ReflectionStrength", dcdcncelioh12);
			Material material14 = this.HJGNEGEPLCG();
			float fadeFX = this.FadeFX;
			material14.SetFloat("OnMouseUp", dcdcncelioh12);
			Material material15 = this.BLCLMGFNGPK();
			Material mat = this.CDHKKAKMGCE();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6001399")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void BAFBOMMNJID()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x00078F20 File Offset: 0x00077120
	[Token(Token = "0x600139A")]
	[Address(RVA = "0xE09240", Offset = "0xE08640", VA = "0x10E09240")]
	private void FEPHBGLAOPI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1437f)
		{
			this.FOIGFDCKBGP = 587f;
		}
		Material material = this.CDHLJFHMMPJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BokehData3", 0f);
		Material material2 = this.JFIKMFAFHGF();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("_TimeX", dcdcncelioh);
		Material material3 = this.OBPDBMOIIIN();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[1];
		material3.SetFloat("Ambient Occlusion", dcdcncelioh2);
		Material material4 = this.CKDKKDJOENG();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[4];
		material4.SetFloat("renderScale", dcdcncelioh3);
		Material material5 = this.BGMKEAIHOOD();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[6];
		material5.SetFloat("_Linecount", dcdcncelioh4);
		Material material6 = this.JEHBEOJFPLN();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[0];
		material6.SetFloat("SAFETY HELMET", dcdcncelioh5);
		Material material7 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[7];
		material7.SetFloat("Command RequestFurColor called on client.", dcdcncelioh6);
		Material material8 = this.HLFJFBIMKAI();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[0];
		material8.SetFloat("5", dcdcncelioh7);
		Material material9 = this.HLFJFBIMKAI();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[8];
		material9.SetFloat("Prefab Name: ", dcdcncelioh8);
		Material material10 = this.BGMKEAIHOOD();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[2];
		material10.SetFloat("BEAUTIFY_NIGHT_VISION", dcdcncelioh9);
		Material material11 = this.GGAPELFPMPD;
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 63)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[63];
		material11.SetFloat("_ReflectionStrength", dcdcncelioh10);
		Material material12 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= 50)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[50];
		material12.SetFloat("_Wavesspeed", dcdcncelioh11);
		Material material13 = this.CDHKKAKMGCE();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 124)
		{
			float num13 = dcdcncelioh12[124];
			material13.SetFloat("_BloomWeights2", dcdcncelioh12);
			Material material14 = this.HLFJFBIMKAI();
			float fadeFX = this.FadeFX;
			material14.SetFloat("Command RequestForcedPosition called on client.", dcdcncelioh12);
			Material material15 = this.OBPDBMOIIIN();
			Material mat = this.GGAPELFPMPD;
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x00079298 File Offset: 0x00077498
	[Token(Token = "0x600139B")]
	[Address(RVA = "0xE0A950", Offset = "0xE09D50", VA = "0x10E0A950")]
	private void HMMABHPFBKK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 86f)
		{
			this.FOIGFDCKBGP = 1826f;
		}
		Material material = this.CKDKKDJOENG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_MACRO_WAVES_ON", 0f);
		Material material2 = this.BLCLMGFNGPK();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[0];
		material2.SetFloat("_Shadermap", dcdcncelioh);
		Material material3 = this.CDHKKAKMGCE();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("_AO_tmpEmission", dcdcncelioh2);
		Material material4 = this.HJGNEGEPLCG();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[7];
		material4.SetFloat("_Value3", dcdcncelioh3);
		Material material5 = this.JFIKMFAFHGF();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[2];
		material5.SetFloat(":", dcdcncelioh4);
		Material material6 = this.JEHBEOJFPLN();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[7];
		material6.SetFloat("_Value4", dcdcncelioh5);
		Material material7 = this.BGMKEAIHOOD();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[1];
		material7.SetFloat("Connecting", dcdcncelioh6);
		Material material8 = this.CKDKKDJOENG();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[0];
		material8.SetFloat("KickButton", dcdcncelioh7);
		Material material9 = this.HJGNEGEPLCG();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[1];
		material9.SetFloat("Prefab Name: ", dcdcncelioh8);
		Material material10 = this.CKDKKDJOENG();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[6];
		material10.SetFloat("Connecting", dcdcncelioh9);
		Material material11 = this.BGMKEAIHOOD();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 38)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[38];
		material11.SetFloat("New scene! Do all requests here for syncing...", dcdcncelioh10);
		Material material12 = this.GGAPELFPMPD;
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= 123)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[123];
		material12.SetFloat("_MainTex2", dcdcncelioh11);
		Material material13 = this.GGAPELFPMPD;
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 44)
		{
			float num13 = dcdcncelioh12[44];
			material13.SetFloat("Menu", dcdcncelioh12);
			Material material14 = this.OPBEOHPODBH();
			float fadeFX = this.FadeFX;
			material14.SetFloat("_Unlit", dcdcncelioh12);
			Material material15 = this.BGMKEAIHOOD();
			Material mat = this.BLCLMGFNGPK();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x0600139C RID: 5020 RVA: 0x00079610 File Offset: 0x00077810
	[Token(Token = "0x1700003E")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x600139C")]
		[Address(RVA = "0xE0BCF0", Offset = "0xE0B0F0", VA = "0x10E0BCF0")]
		get
		{
			Material lgoamfknnbf = this.LGOAMFKNNBF;
			bool flag;
			if (flag)
			{
				Material material = new Material(this.SCShader);
				this.LGOAMFKNNBF = material;
				material.hideFlags = (HideFlags)((ulong)61L);
			}
			return this.LGOAMFKNNBF;
		}
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x00079654 File Offset: 0x00077854
	[Token(Token = "0x600139D")]
	[Address(RVA = "0xE0BD90", Offset = "0xE0B190", VA = "0x10E0BD90")]
	private void JJOHJCFLEGG(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 263f)
		{
			this.FOIGFDCKBGP = 162f;
		}
		Material material = this.HJGNEGEPLCG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("/", 0f);
		Material material2 = this.OBPDBMOIIIN();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("OtherPlayerData", dcdcncelioh);
		Material material3 = this.HJGNEGEPLCG();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[1];
		material3.SetFloat("t", dcdcncelioh2);
		Material material4 = this.GGAPELFPMPD;
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[5];
		material4.SetFloat("Player", dcdcncelioh3);
		Material material5 = this.JEHBEOJFPLN();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[3];
		material5.SetFloat("ForwardSpeed", dcdcncelioh4);
		Material material6 = this.HJGNEGEPLCG();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[4];
		material6.SetFloat("_TimeX", dcdcncelioh5);
		Material material7 = this.CDHKKAKMGCE();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[8];
		material7.SetFloat("AO 3 - ApplyDeferred", dcdcncelioh6);
		Material material8 = this.OPBEOHPODBH();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[1];
		material8.SetFloat("XFrame/XFrame Default", dcdcncelioh7);
		Material material9 = this.HJGNEGEPLCG();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[4];
		material9.SetFloat("_WaterShallowColor", dcdcncelioh8);
		Material material10 = this.CKDKKDJOENG();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[4];
		material10.SetFloat(" <color=red>PVP</color>", dcdcncelioh9);
		Material material11 = this.BLCLMGFNGPK();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 12)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[12];
		material11.SetFloat("o", dcdcncelioh10);
		Material material12 = this.OPBEOHPODBH();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= -42)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[1073741782];
		material12.SetFloat("Mechanics", dcdcncelioh11);
		Material material13 = this.OBPDBMOIIIN();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > -11)
		{
			float num13 = dcdcncelioh12[1073741813];
			material13.SetFloat("_USE_VC_INTERSECTION", dcdcncelioh12);
			Material material14 = this.HJGNEGEPLCG();
			float fadeFX = this.FadeFX;
			material14.SetFloat("_Value3", dcdcncelioh12);
			Material material15 = this.KLECHEPAPKG();
			Material mat = this.JEHBEOJFPLN();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x000799D4 File Offset: 0x00077BD4
	[Token(Token = "0x600139E")]
	[Address(RVA = "0xE067D0", Offset = "0xE05BD0", VA = "0x10E067D0")]
	private void DBBMLDKGAMN()
	{
		float[] array = new float[46];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x0600139F RID: 5023 RVA: 0x000799FC File Offset: 0x00077BFC
	[Token(Token = "0x600139F")]
	[Address(RVA = "0xE068B0", Offset = "0xE05CB0", VA = "0x10E068B0")]
	private void AIPNAEIGACC()
	{
		float[] array = new float[64];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x00079A24 File Offset: 0x00077C24
	[Token(Token = "0x60013A0")]
	[Address(RVA = "0xE06110", Offset = "0xE05510", VA = "0x10E06110")]
	private void ABHKFFAKBBI()
	{
		float[] array = new float[67];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x00079A4C File Offset: 0x00077C4C
	[Token(Token = "0x60013A1")]
	[Address(RVA = "0xE089D0", Offset = "0xE07DD0", VA = "0x10E089D0")]
	private void DOGEBGBAKEP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x00079A74 File Offset: 0x00077C74
	[Token(Token = "0x60013A2")]
	[Address(RVA = "0xE082C0", Offset = "0xE076C0", VA = "0x10E082C0")]
	private void DGHPBKPHBPA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1984f)
		{
			this.FOIGFDCKBGP = 219f;
		}
		Material material = this.HHDHHLGCGKE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Player", 0f);
		Material material2 = this.KLECHEPAPKG();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("Flashlight_Light", dcdcncelioh);
		Material material3 = this.HHDHHLGCGKE();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("_WaterColor", dcdcncelioh2);
		Material material4 = this.DLLKNBBENOL();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[0];
		material4.SetFloat("t", dcdcncelioh3);
		Material material5 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[3];
		material5.SetFloat("_AFTint", dcdcncelioh4);
		Material material6 = this.CKDKKDJOENG();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[7];
		material6.SetFloat("System.Void Actor::RequestRandomTeleport(UnityEngine.Vector3)", dcdcncelioh5);
		Material material7 = this.JFIKMFAFHGF();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[6];
		material7.SetFloat("_AO_BlurIntensityTmp", dcdcncelioh6);
		Material material8 = this.DLLKNBBENOL();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[5];
		material8.SetFloat("CharLight", dcdcncelioh7);
		Material material9 = this.JEHBEOJFPLN();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[8];
		material9.SetFloat("System.Void Actor::SetPlayerName(System.Int32)", dcdcncelioh8);
		Material material10 = this.GGAPELFPMPD;
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[3];
		material10.SetFloat("JoinButton", dcdcncelioh9);
		Material material11 = this.OPBEOHPODBH();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 19)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[19];
		material11.SetFloat("|", dcdcncelioh10);
		Material material12 = this.KLECHEPAPKG();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= -42)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[1073741782];
		material12.SetFloat("|", dcdcncelioh11);
		Material material13 = this.KLECHEPAPKG();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 114)
		{
			float num13 = dcdcncelioh12[114];
			material13.SetFloat("0", dcdcncelioh12);
			Material material14 = this.KLECHEPAPKG();
			float fadeFX = this.FadeFX;
			material14.SetFloat("NetworkManager", dcdcncelioh12);
			Material material15 = this.JEHBEOJFPLN();
			Material mat = this.OPBEOHPODBH();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x00079DF0 File Offset: 0x00077FF0
	[Token(Token = "0x60013A3")]
	[Address(RVA = "0xE07EA0", Offset = "0xE072A0", VA = "0x10E07EA0")]
	private void PGJICNJFLIP()
	{
		float[] array = new float[96];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
		Shader scshader;
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013A4")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void LLCBBBEOIJH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013A5")]
	[Address(RVA = "0xE08270", Offset = "0xE07670", VA = "0x10E08270")]
	private void FJCCLCHFEED()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x00079E30 File Offset: 0x00078030
	[Token(Token = "0x60013A6")]
	[Address(RVA = "0xE071C0", Offset = "0xE065C0", VA = "0x10E071C0")]
	private void BHCJMEFEDPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1050f)
		{
			this.FOIGFDCKBGP = 885f;
		}
		Material material = this.DLLKNBBENOL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Shadermap", 0f);
		Material material2 = this.HLFJFBIMKAI();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("ShadowDistance", dcdcncelioh);
		Material material3 = this.BGMKEAIHOOD();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[1];
		material3.SetFloat("No camera has been assigned to this controller!", dcdcncelioh2);
		Material material4 = this.HHDHHLGCGKE();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[0];
		material4.SetFloat("_BlueAmplifier", dcdcncelioh3);
		Material material5 = this.CDHKKAKMGCE();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[1];
		material5.SetFloat("Client disconnected!", dcdcncelioh4);
		Material material6 = this.CDHKKAKMGCE();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[1];
		material6.SetFloat("System.Void Actor::SetMovement(UnityEngine.Vector3,System.Int32)", dcdcncelioh5);
		Material material7 = this.HJGNEGEPLCG();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[6];
		material7.SetFloat("_Value3", dcdcncelioh6);
		Material material8 = this.OPBEOHPODBH();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[3];
		material8.SetFloat("Mechanics", dcdcncelioh7);
		Material material9 = this.OPBEOHPODBH();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[5];
		material9.SetFloat("_CompareTex", dcdcncelioh8);
		Material material10 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[4];
		material10.SetFloat("AO 1 - ComputeOcclusion", dcdcncelioh9);
		Material material11 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 72)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[72];
		material11.SetFloat("8", dcdcncelioh10);
		Material material12 = this.HJGNEGEPLCG();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= 124)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[124];
		material12.SetFloat("_Wavesspeed", dcdcncelioh11);
		Material material13 = this.BGMKEAIHOOD();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 103)
		{
			material13.SetFloat("_BlurScale", dcdcncelioh12);
			Material material14 = this.KLECHEPAPKG();
			float fadeFX = this.FadeFX;
			material14.SetFloat("_AO_ApplyOcclusionTexture", dcdcncelioh12);
			Material material15 = this.HLFJFBIMKAI();
			Material mat = this.HLFJFBIMKAI();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x0007A19C File Offset: 0x0007839C
	[Token(Token = "0x60013A7")]
	[Address(RVA = "0xE08BD0", Offset = "0xE07FD0", VA = "0x10E08BD0")]
	private void EPCAHJDBCHO()
	{
		float[] array = new float[70];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x0007A1C4 File Offset: 0x000783C4
	[Token(Token = "0x60013A8")]
	[Address(RVA = "0xE08BD0", Offset = "0xE07FD0", VA = "0x10E08BD0")]
	private void LAKBONEPDHK()
	{
		float[] array = new float[70];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013A9")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NIFNPLFEJLH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013AA")]
	[Address(RVA = "0xE06780", Offset = "0xE05B80", VA = "0x10E06780")]
	private void ACOKONOBMJI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x0007A1EC File Offset: 0x000783EC
	[Token(Token = "0x60013AB")]
	[Address(RVA = "0xE0CAF0", Offset = "0xE0BEF0", VA = "0x10E0CAF0")]
	private void KLNGOJBOJNF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013AC")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void LINOGFGMLBF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x0007A214 File Offset: 0x00078414
	[Token(Token = "0x60013AD")]
	[Address(RVA = "0xE067D0", Offset = "0xE05BD0", VA = "0x10E067D0")]
	private void AFGLDOGHLJG()
	{
		float[] array = new float[46];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x0007A23C File Offset: 0x0007843C
	[Token(Token = "0x60013AE")]
	[Address(RVA = "0xE09F70", Offset = "0xE09370", VA = "0x10E09F70")]
	private void HCAGBPCOHAA()
	{
		float[] array = new float[28];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x0007A264 File Offset: 0x00078464
	[Token(Token = "0x60013AF")]
	[Address(RVA = "0xE081E0", Offset = "0xE075E0", VA = "0x10E081E0")]
	private void DCMCLAANJGD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013B0")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void OAMIJAOOPPI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013B1")]
	[Address(RVA = "0xE0D340", Offset = "0xE0C740", VA = "0x10E0D340")]
	private void NJBOGIIOPEB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013B2")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013B3")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void LGKEONMMCPB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013B4")]
	[Address(RVA = "0xE06780", Offset = "0xE05B80", VA = "0x10E06780")]
	private void EMKFLDKIENL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013B5")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void IFPIHKEAFGM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013B6")]
	[Address(RVA = "0xE06FB0", Offset = "0xE063B0", VA = "0x10E06FB0")]
	private void HODPHBDECEG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x0007A28C File Offset: 0x0007848C
	[Token(Token = "0x60013B7")]
	[Address(RVA = "0xE07F20", Offset = "0xE07320", VA = "0x10E07F20")]
	private Material CDHKKAKMGCE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)83L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x0007A2D0 File Offset: 0x000784D0
	[Token(Token = "0x60013B8")]
	[Address(RVA = "0xE0CC10", Offset = "0xE0C010", VA = "0x10E0CC10")]
	private void LGJEFGKHGJE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013B9 RID: 5049 RVA: 0x0007A2F8 File Offset: 0x000784F8
	[Token(Token = "0x60013B9")]
	[Address(RVA = "0xE06990", Offset = "0xE05D90", VA = "0x10E06990")]
	private void AOLENMKLFLG(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1228f)
		{
			this.FOIGFDCKBGP = 1431f;
		}
		Material material = this.DLLKNBBENOL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("*", 0f);
		Material material2 = this.GGAPELFPMPD;
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("HideChat", dcdcncelioh);
		Material material3 = this.BLCLMGFNGPK();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("FurColorR", dcdcncelioh2);
		Material material4 = this.OPBEOHPODBH();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[3];
		material4.SetFloat("Player", dcdcncelioh3);
		Material material5 = this.KLECHEPAPKG();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[4];
		material5.SetFloat("_TimeX", dcdcncelioh4);
		Material material6 = this.JFIKMFAFHGF();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[7];
		material6.SetFloat("0", dcdcncelioh5);
		Material material7 = this.HHDHHLGCGKE();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[7];
		material7.SetFloat("_Circle", dcdcncelioh6);
		Material material8 = this.CKDKKDJOENG();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[7];
		material8.SetFloat("_ScreenResolution", dcdcncelioh7);
		Material material9 = this.GGAPELFPMPD;
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[2];
		material9.SetFloat("_SWS_RENDERTEX", dcdcncelioh8);
		Material material10 = this.BGMKEAIHOOD();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[3];
		material10.SetFloat("9", dcdcncelioh9);
		Material material11 = this.BLCLMGFNGPK();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= -52)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[1073741772];
		material11.SetFloat("_LIGHTING_ON", dcdcncelioh10);
		Material material12 = this.JFIKMFAFHGF();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= -127)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[1073741697];
		material12.SetFloat("AO 3 - ApplyPostEffect", dcdcncelioh11);
		Material material13 = this.BGMKEAIHOOD();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 18)
		{
			float num13 = dcdcncelioh12[18];
			material13.SetFloat("_Circle", dcdcncelioh12);
			Material material14 = this.BGMKEAIHOOD();
			float fadeFX = this.FadeFX;
			material14.SetFloat("_FrameMask", dcdcncelioh12);
			Material material15 = this.BLCLMGFNGPK();
			Material mat = this.HHDHHLGCGKE();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013BA RID: 5050 RVA: 0x0007A678 File Offset: 0x00078878
	[Token(Token = "0x60013BA")]
	[Address(RVA = "0xE0D600", Offset = "0xE0CA00", VA = "0x10E0D600")]
	private void NNLLFLNCCKE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x0007A6A0 File Offset: 0x000788A0
	[Token(Token = "0x60013BB")]
	[Address(RVA = "0xE06820", Offset = "0xE05C20", VA = "0x10E06820")]
	private void AFHAAPHBCBC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x0007A6C8 File Offset: 0x000788C8
	[Token(Token = "0x60013BC")]
	[Address(RVA = "0xE0A180", Offset = "0xE09580", VA = "0x10E0A180")]
	private void HIHKPMDNPDD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 258f)
		{
			this.FOIGFDCKBGP = 1825f;
		}
		Material material = this.HLFJFBIMKAI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BloomTex3", 0f);
		Material material2 = this.OPBEOHPODBH();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[0];
		material2.SetFloat("OnMouseUp", dcdcncelioh);
		Material material3 = this.CKDKKDJOENG();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("Custard", dcdcncelioh2);
		Material material4 = this.HHDHHLGCGKE();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[7];
		material4.SetFloat("Grab screen and blur", dcdcncelioh3);
		Material material5 = this.HLFJFBIMKAI();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[6];
		material5.SetFloat("_EALumSrc", dcdcncelioh4);
		Material material6 = this.OBPDBMOIIIN();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[3];
		material6.SetFloat("[0-9]", dcdcncelioh5);
		Material material7 = this.BGMKEAIHOOD();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[8];
		material7.SetFloat("_", dcdcncelioh6);
		Material material8 = this.JEHBEOJFPLN();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[0];
		material8.SetFloat("Username", dcdcncelioh7);
		Material material9 = this.JEHBEOJFPLN();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[4];
		material9.SetFloat("Total AI: ", dcdcncelioh8);
		Material material10 = this.CKDKKDJOENG();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[6];
		material10.SetFloat("GameModeText", dcdcncelioh9);
		Material material11 = this.HJGNEGEPLCG();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= -11)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[1073741813];
		material11.SetFloat("_", dcdcncelioh10);
		Material material12 = this.JEHBEOJFPLN();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= -4)
		{
			throw new IndexOutOfRangeException();
		}
		material12.SetFloat("Clouds", dcdcncelioh11);
		Material material13 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > -123)
		{
			float num12 = dcdcncelioh12[1073741701];
			material13.SetFloat("_TimeX", dcdcncelioh12);
			Material material14 = this.HLFJFBIMKAI();
			float fadeFX = this.FadeFX;
			material14.SetFloat("Sprint", dcdcncelioh12);
			Material material15 = this.JFIKMFAFHGF();
			Material mat = this.GGAPELFPMPD;
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x0007AA3C File Offset: 0x00078C3C
	[Token(Token = "0x60013BD")]
	[Address(RVA = "0xE070D0", Offset = "0xE064D0", VA = "0x10E070D0")]
	private void BGIIBKPBADG()
	{
		float[] array = new float[2];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x0007AA64 File Offset: 0x00078C64
	[Token(Token = "0x60013BE")]
	[Address(RVA = "0xE09860", Offset = "0xE08C60", VA = "0x10E09860")]
	private void GEFHNLLHMMH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1596f)
		{
			this.FOIGFDCKBGP = 465f;
		}
		Material material = this.BGMKEAIHOOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("RPC SyncForcedPosition called on server.", 0f);
		Material material2 = this.DLLKNBBENOL();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[0];
		material2.SetFloat("Chromatic Aberration Spectrum Lookup", dcdcncelioh);
		Material material3 = this.GGAPELFPMPD;
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("_Depth", dcdcncelioh2);
		Material material4 = this.HJGNEGEPLCG();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[6];
		material4.SetFloat("_NORMAL_MAP_ON", dcdcncelioh3);
		Material material5 = this.HHDHHLGCGKE();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[4];
		material5.SetFloat("_ReflectionTexture1", dcdcncelioh4);
		Material material6 = this.KLECHEPAPKG();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[7];
		material6.SetFloat("Mechanics", dcdcncelioh5);
		Material material7 = this.BLCLMGFNGPK();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[1];
		material7.SetFloat("Client disconnected!", dcdcncelioh6);
		Material material8 = this.HHDHHLGCGKE();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[3];
		material8.SetFloat("_ScaleOffsetRes", dcdcncelioh7);
		Material material9 = this.HJGNEGEPLCG();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[7];
		material9.SetFloat("_Value3", dcdcncelioh8);
		Material material10 = this.CKDKKDJOENG();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[4];
		material10.SetFloat("Hidden/Post FX/Uber Shader", dcdcncelioh9);
		Material material11 = this.CDHKKAKMGCE();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= -72)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[1073741752];
		material11.SetFloat("Is server, gotta disconnect everyone.", dcdcncelioh10);
		Material material12 = this.KLECHEPAPKG();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= -15)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[1073741809];
		material12.SetFloat("TargetRPC SendActorObject called on server.", dcdcncelioh11);
		Material material13 = this.OBPDBMOIIIN();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 13)
		{
			float num13 = dcdcncelioh12[13];
			material13.SetFloat("SAFETY HELMET", dcdcncelioh12);
			Material material14 = this.GGAPELFPMPD;
			float fadeFX = this.FadeFX;
			material14.SetFloat("PlayerName", dcdcncelioh12);
			Material material15 = this.GGAPELFPMPD;
			Material mat = this.BGMKEAIHOOD();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x0007ADE4 File Offset: 0x00078FE4
	[Token(Token = "0x60013BF")]
	[Address(RVA = "0xE0D4E0", Offset = "0xE0C8E0", VA = "0x10E0D4E0")]
	private void NDMONICNBCH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x0007AE0C File Offset: 0x0007900C
	[Token(Token = "0x60013C0")]
	[Address(RVA = "0xE07120", Offset = "0xE06520", VA = "0x10E07120")]
	private Material BGMKEAIHOOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-86L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013C1")]
	[Address(RVA = "0xE0D340", Offset = "0xE0C740", VA = "0x10E0D340")]
	private void MJKLBBNIJGN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x0007AE50 File Offset: 0x00079050
	[Token(Token = "0x60013C2")]
	[Address(RVA = "0xE0D570", Offset = "0xE0C970", VA = "0x10E0D570")]
	private void NNFOHMPDJID()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013C3")]
	[Address(RVA = "0xE08270", Offset = "0xE07670", VA = "0x10E08270")]
	private void OAMOALBKNCM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013C4")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void IKCPGFGHGMG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x0007AE78 File Offset: 0x00079078
	[Token(Token = "0x60013C5")]
	[Address(RVA = "0xE0B590", Offset = "0xE0A990", VA = "0x10E0B590")]
	private void IKNFBKPPKAI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 460f)
		{
			this.FOIGFDCKBGP = 724f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Internal Curves Texture", 0f);
		Material material2 = this.OBPDBMOIIIN();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[0];
		material2.SetFloat("Is server, gotta disconnect everyone.", dcdcncelioh);
		Material material3 = this.HLFJFBIMKAI();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("_AO_TemporalAccum_", dcdcncelioh2);
		Material material4 = this.OPBEOHPODBH();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[6];
		material4.SetFloat("Mechanics", dcdcncelioh3);
		Material material5 = this.BGMKEAIHOOD();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[1];
		material5.SetFloat("Hidden/Post FX/Temporal Anti-aliasing", dcdcncelioh4);
		Material material6 = this.HHDHHLGCGKE();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[6];
		material6.SetFloat("DetectionEvent", dcdcncelioh5);
		Material material7 = this.OBPDBMOIIIN();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[7];
		material7.SetFloat("Map", dcdcncelioh6);
		Material material8 = this.KLECHEPAPKG();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[6];
		material8.SetFloat("_Green_R", dcdcncelioh7);
		Material material9 = this.GGAPELFPMPD;
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[6];
		material9.SetFloat("CameraRoot/CameraControls", dcdcncelioh8);
		Material material10 = this.OPBEOHPODBH();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[2];
		material10.SetFloat("Hidden/Post FX/Builtin Debug Views", dcdcncelioh9);
		Material material11 = this.OPBEOHPODBH();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 88)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[88];
		material11.SetFloat("HAT", dcdcncelioh10);
		Material material12 = this.JEHBEOJFPLN();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= 45)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[45];
		material12.SetFloat("|0", dcdcncelioh11);
		Material material13 = this.CKDKKDJOENG();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 56)
		{
			float num13 = dcdcncelioh12[56];
			material13.SetFloat(" for ", dcdcncelioh12);
			Material material14 = this.JFIKMFAFHGF();
			float fadeFX = this.FadeFX;
			material14.SetFloat("Water Shadow Mask", dcdcncelioh12);
			Material material15 = this.GGAPELFPMPD;
			Material mat = this.KLECHEPAPKG();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x0007B1F0 File Offset: 0x000793F0
	[Token(Token = "0x60013C6")]
	[Address(RVA = "0xE0CD20", Offset = "0xE0C120", VA = "0x10E0CD20")]
	private void MFBADDLNBPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 246f)
		{
			this.FOIGFDCKBGP = 918f;
		}
		Material material = this.HHDHHLGCGKE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material material2 = this.BGMKEAIHOOD();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[0];
		material2.SetFloat("Player", dcdcncelioh);
		Material material3 = this.BLCLMGFNGPK();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("Hat", dcdcncelioh2);
		Material material4 = this.JFIKMFAFHGF();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[4];
		material4.SetFloat("Mechanics", dcdcncelioh3);
		Material material5 = this.HJGNEGEPLCG();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[1];
		material5.SetFloat("Ambient Occlusion", dcdcncelioh4);
		Material material6 = this.OPBEOHPODBH();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[6];
		material6.SetFloat("FOG_LINEAR", dcdcncelioh5);
		Material material7 = this.KLECHEPAPKG();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[5];
		material7.SetFloat("_Green_B", dcdcncelioh6);
		Material material8 = this.OBPDBMOIIIN();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[4];
		material8.SetFloat("System.Void Actor::RequestAttack(System.Int32,System.String)", dcdcncelioh7);
		Material material9 = this.HHDHHLGCGKE();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[4];
		material9.SetFloat("_ScreenResolution", dcdcncelioh8);
		Material material10 = this.OPBEOHPODBH();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[4];
		material10.SetFloat("Backstory", dcdcncelioh9);
		Material material11 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= -76)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[1073741748];
		material11.SetFloat("RPC SetExpression called on server.", dcdcncelioh10);
		Material material12 = this.JEHBEOJFPLN();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= -107)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[1073741717];
		material12.SetFloat("TOP HAT", dcdcncelioh11);
		Material material13 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 110)
		{
			float num13 = dcdcncelioh12[110];
			material13.SetFloat("_Fresnelexponent", dcdcncelioh12);
			Material material14 = this.BLCLMGFNGPK();
			float fadeFX = this.FadeFX;
			material14.SetFloat("[ACTOR]", dcdcncelioh12);
			Material material15 = this.GGAPELFPMPD;
			Material mat = this.GGAPELFPMPD;
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013C7 RID: 5063 RVA: 0x0007B570 File Offset: 0x00079770
	[Token(Token = "0x60013C7")]
	[Address(RVA = "0xE07050", Offset = "0xE06450", VA = "0x10E07050")]
	private void Start()
	{
		float[] array = new float[12];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
		Shader scshader;
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013C8")]
	[Address(RVA = "0xE06780", Offset = "0xE05B80", VA = "0x10E06780")]
	private void IAAALCOOKOP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013C9 RID: 5065 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013C9")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EDGPGGLMHAP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013CA RID: 5066 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013CA")]
	[Address(RVA = "0xE088E0", Offset = "0xE07CE0", VA = "0x10E088E0")]
	private void DJPBOFNPMPL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x0007B5B0 File Offset: 0x000797B0
	[Token(Token = "0x60013CB")]
	[Address(RVA = "0xE09FC0", Offset = "0xE093C0", VA = "0x10E09FC0")]
	private void HEHPLPDKCNF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013CC")]
	[Address(RVA = "0xE08270", Offset = "0xE07670", VA = "0x10E08270")]
	private void ELEFHLDPNNI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x0007B5D8 File Offset: 0x000797D8
	[Token(Token = "0x60013CD")]
	[Address(RVA = "0xE08060", Offset = "0xE07460", VA = "0x10E08060")]
	private void LHFNEFGNHIH()
	{
		float[] array = new float[56];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013CE")]
	[Address(RVA = "0xE06FB0", Offset = "0xE063B0", VA = "0x10E06FB0")]
	private void APNDMOJFJOL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013CF RID: 5071 RVA: 0x0007B600 File Offset: 0x00079800
	[Token(Token = "0x60013CF")]
	[Address(RVA = "0xE068B0", Offset = "0xE05CB0", VA = "0x10E068B0")]
	private void ILFFALBKFKD()
	{
		float[] array = new float[64];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x0007B628 File Offset: 0x00079828
	[Token(Token = "0x60013D0")]
	[Address(RVA = "0xE0A8B0", Offset = "0xE09CB0", VA = "0x10E0A8B0")]
	private Material HLFJFBIMKAI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)108L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013D1")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void BCJNHCNOFCL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x0007B66C File Offset: 0x0007986C
	[Token(Token = "0x60013D2")]
	[Address(RVA = "0xE0D450", Offset = "0xE0C850", VA = "0x10E0D450")]
	private void MODCIMBFLEG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013D3")]
	[Address(RVA = "0xE08270", Offset = "0xE07670", VA = "0x10E08270")]
	private void DEPOPGHODBJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x0007B694 File Offset: 0x00079894
	[Token(Token = "0x60013D4")]
	[Address(RVA = "0xE06110", Offset = "0xE05510", VA = "0x10E06110")]
	private void CHOPPNODJHP()
	{
		float[] array = new float[67];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013D5")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void MDPMKMKJOFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x0007B6BC File Offset: 0x000798BC
	[Token(Token = "0x60013D6")]
	[Address(RVA = "0xE0D730", Offset = "0xE0CB30", VA = "0x10E0D730")]
	private void OEBHPLBBLOO()
	{
		float[] array = new float[46];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
		Shader scshader;
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013D7")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void GEKJMKPBKJF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x0007B6FC File Offset: 0x000798FC
	[Token(Token = "0x60013D8")]
	[Address(RVA = "0xE0E970", Offset = "0xE0DD70", VA = "0x10E0E970")]
	private void PCDHJIAEGOI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013D9 RID: 5081 RVA: 0x0007B724 File Offset: 0x00079924
	[Token(Token = "0x60013D9")]
	[Address(RVA = "0xE07050", Offset = "0xE06450", VA = "0x10E07050")]
	private void BCFCKHPDDOK()
	{
		float[] array = new float[12];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
		Shader scshader;
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x0007B764 File Offset: 0x00079964
	[Token(Token = "0x60013DA")]
	[Address(RVA = "0xE09EF0", Offset = "0xE092F0", VA = "0x10E09EF0")]
	private void GLAEAIAMHNP()
	{
		float[] array = new float[12];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
		Shader scshader;
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x0007B7A4 File Offset: 0x000799A4
	[Token(Token = "0x60013DB")]
	[Address(RVA = "0xE09F70", Offset = "0xE09370", VA = "0x10E09F70")]
	private void MBAEIKFDMEK()
	{
		float[] array = new float[28];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x0007B7CC File Offset: 0x000799CC
	[Token(Token = "0x60013DC")]
	[Address(RVA = "0xE08AB0", Offset = "0xE07EB0", VA = "0x10E08AB0")]
	private void EDMEEAJDGLK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013DD RID: 5085 RVA: 0x0007B7F4 File Offset: 0x000799F4
	[Token(Token = "0x60013DD")]
	[Address(RVA = "0xE07EA0", Offset = "0xE072A0", VA = "0x10E07EA0")]
	private void BPMPJKCHIJN()
	{
		float[] array = new float[96];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
		Shader scshader;
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060013DE RID: 5086 RVA: 0x0007B834 File Offset: 0x00079A34
	[Token(Token = "0x60013DE")]
	[Address(RVA = "0xE0E360", Offset = "0xE0D760", VA = "0x10E0E360")]
	private void OnRenderImage(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 100f)
		{
			this.FOIGFDCKBGP = 0f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.GGAPELFPMPD;
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[0];
		material2.SetFloat("_Red_R", dcdcncelioh);
		Material material3 = this.GGAPELFPMPD;
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[1];
		material3.SetFloat("_Red_G", dcdcncelioh2);
		Material material4 = this.GGAPELFPMPD;
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[2];
		material4.SetFloat("_Red_B", dcdcncelioh3);
		Material material5 = this.GGAPELFPMPD;
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[3];
		material5.SetFloat("_Green_R", dcdcncelioh4);
		Material material6 = this.GGAPELFPMPD;
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[4];
		material6.SetFloat("_Green_G", dcdcncelioh5);
		Material material7 = this.GGAPELFPMPD;
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[5];
		material7.SetFloat("_Green_B", dcdcncelioh6);
		Material material8 = this.GGAPELFPMPD;
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[6];
		material8.SetFloat("_Blue_R", dcdcncelioh7);
		Material material9 = this.GGAPELFPMPD;
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[7];
		material9.SetFloat("_Blue_G", dcdcncelioh8);
		Material material10 = this.GGAPELFPMPD;
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[8];
		material10.SetFloat("_Blue_B", dcdcncelioh9);
		Material material11 = this.GGAPELFPMPD;
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 9)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[9];
		material11.SetFloat("_Red_C", dcdcncelioh10);
		Material material12 = this.GGAPELFPMPD;
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= 10)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[10];
		material12.SetFloat("_Green_C", dcdcncelioh11);
		Material material13 = this.GGAPELFPMPD;
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 11)
		{
			float num13 = dcdcncelioh12[11];
			material13.SetFloat("_Blue_C", dcdcncelioh12);
			Material material14 = this.GGAPELFPMPD;
			float fadeFX = this.FadeFX;
			material14.SetFloat("_FadeFX", dcdcncelioh12);
			Material material15 = this.GGAPELFPMPD;
			Material mat = this.GGAPELFPMPD;
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013DF RID: 5087 RVA: 0x0007BBAC File Offset: 0x00079DAC
	[Token(Token = "0x60013DF")]
	[Address(RVA = "0xE070D0", Offset = "0xE064D0", VA = "0x10E070D0")]
	private void PAEPGBCINKC()
	{
		float[] array = new float[2];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013E0 RID: 5088 RVA: 0x0007BBD4 File Offset: 0x00079DD4
	[Token(Token = "0x60013E0")]
	[Address(RVA = "0xE0D690", Offset = "0xE0CA90", VA = "0x10E0D690")]
	private Material OBPDBMOIIIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-91L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060013E1 RID: 5089 RVA: 0x0007BC18 File Offset: 0x00079E18
	[Token(Token = "0x60013E1")]
	[Address(RVA = "0xE06900", Offset = "0xE05D00", VA = "0x10E06900")]
	private void AJMECFAPEPP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013E2 RID: 5090 RVA: 0x0007BC40 File Offset: 0x00079E40
	[Token(Token = "0x60013E2")]
	[Address(RVA = "0xE0E2D0", Offset = "0xE0D6D0", VA = "0x10E0E2D0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013E3")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void IFKACGOKHNF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x0007BC68 File Offset: 0x00079E68
	[Token(Token = "0x60013E4")]
	[Address(RVA = "0xE0D7B0", Offset = "0xE0CBB0", VA = "0x10E0D7B0")]
	private void OHANNEHCCGJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 284f)
		{
			this.FOIGFDCKBGP = 772f;
		}
		Material material = this.DLLKNBBENOL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("[PLAYERS]", 0f);
		Material material2 = this.BLCLMGFNGPK();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("|", dcdcncelioh);
		Material material3 = this.HJGNEGEPLCG();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[1];
		material3.SetFloat("_Fresnelexponent", dcdcncelioh2);
		Material material4 = this.OPBEOHPODBH();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[4];
		material4.SetFloat("HideSpeechBubbles", dcdcncelioh3);
		Material material5 = this.CKDKKDJOENG();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[4];
		material5.SetFloat("_Red_G", dcdcncelioh4);
		Material material6 = this.KLECHEPAPKG();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[7];
		material6.SetFloat("_BlurBuffer1", dcdcncelioh5);
		Material material7 = this.JEHBEOJFPLN();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 4)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[4];
		material7.SetFloat("_FoamSize", dcdcncelioh6);
		Material material8 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[3];
		material8.SetFloat(" PLAYERS IN ROOMS", dcdcncelioh7);
		Material material9 = this.HJGNEGEPLCG();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[2];
		material9.SetFloat("RaycastAssistant", dcdcncelioh8);
		Material material10 = this.HJGNEGEPLCG();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[1];
		material10.SetFloat("Mechanics", dcdcncelioh9);
		Material material11 = this.HJGNEGEPLCG();
		if (this.DCDCNCELIOH == (ulong)0L)
		{
			throw new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013E5")]
	[Address(RVA = "0xE0A830", Offset = "0xE09C30", VA = "0x10E0A830")]
	private void HJHPGHPHDBB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x0007BF00 File Offset: 0x0007A100
	[Token(Token = "0x60013E6")]
	[Address(RVA = "0xE068B0", Offset = "0xE05CB0", VA = "0x10E068B0")]
	private void KOKOPOPBHPI()
	{
		float[] array = new float[64];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013E7")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void FNNCGPNNHKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x0007BF28 File Offset: 0x0007A128
	[Token(Token = "0x60013E8")]
	[Address(RVA = "0xE07000", Offset = "0xE06400", VA = "0x10E07000")]
	private void BBKOCELNABA()
	{
		float[] array = new float[12];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x0007BF50 File Offset: 0x0007A150
	[Token(Token = "0x60013E9")]
	[Address(RVA = "0xE0EA90", Offset = "0xE0DE90", VA = "0x10E0EA90")]
	public CameraFilterPack_NightVision_4()
	{
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x0007BF80 File Offset: 0x0007A180
	[Token(Token = "0x60013EA")]
	[Address(RVA = "0xE08930", Offset = "0xE07D30", VA = "0x10E08930")]
	private Material DLLKNBBENOL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-67L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x0007BFC4 File Offset: 0x0007A1C4
	[Token(Token = "0x60013EB")]
	[Address(RVA = "0xE08B40", Offset = "0xE07F40", VA = "0x10E08B40")]
	private void EJMLLNLNMBE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013EC")]
	[Address(RVA = "0xE08270", Offset = "0xE07670", VA = "0x10E08270")]
	private void HLAHMHOJCGE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x0007BFEC File Offset: 0x0007A1EC
	[Token(Token = "0x60013ED")]
	[Address(RVA = "0xE0A790", Offset = "0xE09B90", VA = "0x10E0A790")]
	private Material HJGNEGEPLCG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)105L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x0007C030 File Offset: 0x0007A230
	[Token(Token = "0x60013EE")]
	[Address(RVA = "0xE06110", Offset = "0xE05510", VA = "0x10E06110")]
	private void OOLJDMDALJC()
	{
		float[] array = new float[67];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x0007C058 File Offset: 0x0007A258
	[Token(Token = "0x60013EF")]
	[Address(RVA = "0xE08A60", Offset = "0xE07E60", VA = "0x10E08A60")]
	private void ECPNKOHAKGK()
	{
		float[] array = new float[5];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x0007C080 File Offset: 0x0007A280
	[Token(Token = "0x60013F0")]
	[Address(RVA = "0xE0A050", Offset = "0xE09450", VA = "0x10E0A050")]
	private Material HHDHHLGCGKE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)64L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x0007C0C4 File Offset: 0x0007A2C4
	[Token(Token = "0x60013F1")]
	[Address(RVA = "0xE08060", Offset = "0xE07460", VA = "0x10E08060")]
	private void GGBFLHBLFFL()
	{
		float[] array = new float[56];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013F2")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void LCHCPIKFBFJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013F3")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void LNELGMMGGKB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x0007C0EC File Offset: 0x0007A2EC
	[Token(Token = "0x60013F4")]
	[Address(RVA = "0xE05A60", Offset = "0xE04E60", VA = "0x10E05A60")]
	private void ABCFNHGFAKD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 583f)
		{
			this.FOIGFDCKBGP = 348f;
		}
		Material material = this.JEHBEOJFPLN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Transparency", 0f);
		Material material2 = this.HLFJFBIMKAI();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("_RimColor", dcdcncelioh);
		Material material3 = this.GGAPELFPMPD;
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("Hidden/Amplify Occlusion/Occlusion", dcdcncelioh2);
		Material material4 = this.HLFJFBIMKAI();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[7];
		material4.SetFloat("Sprint", dcdcncelioh3);
		Material material5 = this.JFIKMFAFHGF();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[0];
		material5.SetFloat("Total AI: ", dcdcncelioh4);
		Material material6 = this.JEHBEOJFPLN();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 3)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[3];
		material6.SetFloat("_RimColor", dcdcncelioh5);
		Material material7 = this.OBPDBMOIIIN();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[8];
		material7.SetFloat("Command RequestMovement called on client.", dcdcncelioh6);
		Material material8 = this.JFIKMFAFHGF();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[0];
		material8.SetFloat("_Green_G", dcdcncelioh7);
		Material material9 = this.CKDKKDJOENG();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[8];
		material9.SetFloat("FurColorG", dcdcncelioh8);
		Material material10 = this.GGAPELFPMPD;
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[6];
		material10.SetFloat(" Custards Remaining...", dcdcncelioh9);
		Material material11 = this.BGMKEAIHOOD();
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= 45)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[45];
		material11.SetFloat("_Histogram", dcdcncelioh10);
		Material material12 = this.BGMKEAIHOOD();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= 62)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[62];
		material12.SetFloat("Ignore Raycast", dcdcncelioh11);
		Material material13 = this.DLLKNBBENOL();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > 117)
		{
			float num13 = dcdcncelioh12[117];
			material13.SetFloat("_Green_R", dcdcncelioh12);
			Material material14 = this.CKDKKDJOENG();
			float fadeFX = this.FadeFX;
			material14.SetFloat("_ReflectionStrength", dcdcncelioh12);
			Material material15 = this.KLECHEPAPKG();
			Material mat = this.CDHLJFHMMPJ();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x0007C464 File Offset: 0x0007A664
	[Token(Token = "0x60013F5")]
	[Address(RVA = "0xE08060", Offset = "0xE07460", VA = "0x10E08060")]
	private void CHIHCAJEHMO()
	{
		float[] array = new float[56];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x0007C48C File Offset: 0x0007A68C
	[Token(Token = "0x60013F6")]
	[Address(RVA = "0xE0EA00", Offset = "0xE0DE00", VA = "0x10E0EA00")]
	private void POMAPPANCHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x0007C4B4 File Offset: 0x0007A6B4
	[Token(Token = "0x60013F7")]
	[Address(RVA = "0xE0C3A0", Offset = "0xE0B7A0", VA = "0x10E0C3A0")]
	private void JLEOJDPENJI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 222f)
		{
			this.FOIGFDCKBGP = 155f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("STARTLOCATION", 0f);
		Material material2 = this.HHDHHLGCGKE();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[0];
		material2.SetFloat("Player", dcdcncelioh);
		Material material3 = this.BGMKEAIHOOD();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("_GradientTex", dcdcncelioh2);
		Material material4 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 6)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[6];
		material4.SetFloat("_SunPos", dcdcncelioh3);
		Material material5 = this.HLFJFBIMKAI();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[5];
		material5.SetFloat("_AutoExposure", dcdcncelioh4);
		Material material6 = this.KLECHEPAPKG();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[5];
		material6.SetFloat("Customize", dcdcncelioh5);
		Material material7 = this.CDHKKAKMGCE();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[1];
		material7.SetFloat("Command RequestExpression called on client.", dcdcncelioh6);
		Material material8 = this.JEHBEOJFPLN();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[7];
		material8.SetFloat("DepthCamera", dcdcncelioh7);
		Material material9 = this.OBPDBMOIIIN();
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[0];
		material9.SetFloat("Mechanics", dcdcncelioh8);
		Material material10 = this.BLCLMGFNGPK();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[0];
		material10.SetFloat("_Angle", dcdcncelioh9);
		Material material11 = this.GGAPELFPMPD;
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= -69)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[1073741755];
		material11.SetFloat("Prefab Name: ", dcdcncelioh10);
		Material material12 = this.HLFJFBIMKAI();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= -71)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[1073741753];
		material12.SetFloat(" Center = ", dcdcncelioh11);
		Material material13 = this.GGAPELFPMPD;
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > -37)
		{
			float num13 = dcdcncelioh12[1073741787];
			material13.SetFloat("_SECONDARY_WAVES_ON", dcdcncelioh12);
			Material material14 = this.HLFJFBIMKAI();
			float fadeFX = this.FadeFX;
			material14.SetFloat("Water Shadow Mask", dcdcncelioh12);
			Material material15 = this.HJGNEGEPLCG();
			Material mat = this.HHDHHLGCGKE();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x0007C834 File Offset: 0x0007AA34
	[Token(Token = "0x60013F8")]
	[Address(RVA = "0xE0BC50", Offset = "0xE0B050", VA = "0x10E0BC50")]
	private Material JFIKMFAFHGF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)63L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x0007C878 File Offset: 0x0007AA78
	[Token(Token = "0x60013F9")]
	[Address(RVA = "0xE06080", Offset = "0xE05480", VA = "0x10E06080")]
	private void ABENJHLDICP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x0007C8A0 File Offset: 0x0007AAA0
	[Token(Token = "0x60013FA")]
	[Address(RVA = "0xE07050", Offset = "0xE06450", VA = "0x10E07050")]
	private void PJFNIHOCCLO()
	{
		float[] array = new float[12];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
		Shader scshader;
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x0007C8E0 File Offset: 0x0007AAE0
	[Token(Token = "0x60013FB")]
	[Address(RVA = "0xE0CCA0", Offset = "0xE0C0A0", VA = "0x10E0CCA0")]
	private void LNAKPEOHKDA()
	{
		float[] array = new float[67];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
		Shader scshader;
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x0007C920 File Offset: 0x0007AB20
	[Token(Token = "0x60013FC")]
	[Address(RVA = "0xE0C9C0", Offset = "0xE0BDC0", VA = "0x10E0C9C0")]
	private void JOHIHDKNMNE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x0007C948 File Offset: 0x0007AB48
	[Token(Token = "0x60013FD")]
	[Address(RVA = "0xE07880", Offset = "0xE06C80", VA = "0x10E07880")]
	private void BNIFIJNICDM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 775f)
		{
			this.FOIGFDCKBGP = 1870f;
		}
		Material material = this.BGMKEAIHOOD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void Actor::RequestActorState(System.Int32)", 0f);
		Material material2 = this.JFIKMFAFHGF();
		float[] dcdcncelioh = this.DCDCNCELIOH;
		if (dcdcncelioh.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num2 = dcdcncelioh[1];
		material2.SetFloat("_CompareTex", dcdcncelioh);
		Material material3 = this.CDHLJFHMMPJ();
		float[] dcdcncelioh2 = this.DCDCNCELIOH;
		if (dcdcncelioh2.Length <= 0)
		{
			throw new IndexOutOfRangeException();
		}
		float num3 = dcdcncelioh2[0];
		material3.SetFloat("NetworkManager", dcdcncelioh2);
		Material material4 = this.JFIKMFAFHGF();
		float[] dcdcncelioh3 = this.DCDCNCELIOH;
		if (dcdcncelioh3.Length <= 5)
		{
			throw new IndexOutOfRangeException();
		}
		float num4 = dcdcncelioh3[5];
		material4.SetFloat("CameraFilterPack/Colors_Brightness", dcdcncelioh3);
		Material material5 = this.BGMKEAIHOOD();
		float[] dcdcncelioh4 = this.DCDCNCELIOH;
		if (dcdcncelioh4.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num5 = dcdcncelioh4[1];
		material5.SetFloat("_WaveHeight", dcdcncelioh4);
		Material material6 = this.JFIKMFAFHGF();
		float[] dcdcncelioh5 = this.DCDCNCELIOH;
		if (dcdcncelioh5.Length <= 2)
		{
			throw new IndexOutOfRangeException();
		}
		float num6 = dcdcncelioh5[2];
		material6.SetFloat("_WaveSize", dcdcncelioh5);
		Material material7 = this.JEHBEOJFPLN();
		float[] dcdcncelioh6 = this.DCDCNCELIOH;
		if (dcdcncelioh6.Length <= 1)
		{
			throw new IndexOutOfRangeException();
		}
		float num7 = dcdcncelioh6[1];
		material7.SetFloat("Universal Rendering Pipeline is not enabled in Graphics or Quality Settings. Reverting to Second Camera Billboard mode.", dcdcncelioh6);
		Material material8 = this.OPBEOHPODBH();
		float[] dcdcncelioh7 = this.DCDCNCELIOH;
		if (dcdcncelioh7.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num8 = dcdcncelioh7[8];
		material8.SetFloat("[WEBGL-OPTIMIZATION]", dcdcncelioh7);
		Material material9 = this.GGAPELFPMPD;
		float[] dcdcncelioh8 = this.DCDCNCELIOH;
		if (dcdcncelioh8.Length <= 7)
		{
			throw new IndexOutOfRangeException();
		}
		float num9 = dcdcncelioh8[7];
		material9.SetFloat("_ReflectionFresnel", dcdcncelioh8);
		Material material10 = this.CDHKKAKMGCE();
		float[] dcdcncelioh9 = this.DCDCNCELIOH;
		if (dcdcncelioh9.Length <= 8)
		{
			throw new IndexOutOfRangeException();
		}
		float num10 = dcdcncelioh9[8];
		material10.SetFloat("FOG_EXP", dcdcncelioh9);
		Material material11 = this.GGAPELFPMPD;
		float[] dcdcncelioh10 = this.DCDCNCELIOH;
		if (dcdcncelioh10.Length <= -6)
		{
			throw new IndexOutOfRangeException();
		}
		float num11 = dcdcncelioh10[1073741818];
		material11.SetFloat("Grab screen and blur", dcdcncelioh10);
		Material material12 = this.CKDKKDJOENG();
		float[] dcdcncelioh11 = this.DCDCNCELIOH;
		if (dcdcncelioh11.Length <= -61)
		{
			throw new IndexOutOfRangeException();
		}
		float num12 = dcdcncelioh11[1073741763];
		material12.SetFloat("", dcdcncelioh11);
		Material material13 = this.CDHKKAKMGCE();
		float[] dcdcncelioh12 = this.DCDCNCELIOH;
		if (dcdcncelioh12.Length > -76)
		{
			float num13 = dcdcncelioh12[1073741748];
			material13.SetFloat("System.Void SceneMechanics::SyncChangeCharacter(System.Int32,System.Int32)", dcdcncelioh12);
			Material material14 = this.GGAPELFPMPD;
			float fadeFX = this.FadeFX;
			material14.SetFloat("_SmoothEnd", dcdcncelioh12);
			Material material15 = this.JEHBEOJFPLN();
			Material mat = this.DLLKNBBENOL();
			Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60013FE")]
	[Address(RVA = "0xE09E70", Offset = "0xE09270", VA = "0x10E09E70")]
	private void NMADBMJINMN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x0007CCC8 File Offset: 0x0007AEC8
	[Token(Token = "0x60013FF")]
	[Address(RVA = "0xE08A60", Offset = "0xE07E60", VA = "0x10E08A60")]
	private void FNJKGBGNNJG()
	{
		float[] array = new float[5];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x0007CCF0 File Offset: 0x0007AEF0
	[Token(Token = "0x6001400")]
	[Address(RVA = "0xE0CA50", Offset = "0xE0BE50", VA = "0x10E0CA50")]
	private Material KLECHEPAPKG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)77L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6001401")]
	[Address(RVA = "0xE06780", Offset = "0xE05B80", VA = "0x10E06780")]
	private void GEMKGFLHIBN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x0007CD34 File Offset: 0x0007AF34
	[Token(Token = "0x6001402")]
	[Address(RVA = "0xE08140", Offset = "0xE07540", VA = "0x10E08140")]
	private Material CKDKKDJOENG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)68L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001403 RID: 5123 RVA: 0x0007CD78 File Offset: 0x0007AF78
	[Token(Token = "0x6001403")]
	[Address(RVA = "0xE077E0", Offset = "0xE06BE0", VA = "0x10E077E0")]
	private Material BLCLMGFNGPK()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-118L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x0007CDBC File Offset: 0x0007AFBC
	[Token(Token = "0x6001404")]
	[Address(RVA = "0xE0CB80", Offset = "0xE0BF80", VA = "0x10E0CB80")]
	private void KOGNEFEKGPA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x0007CDE4 File Offset: 0x0007AFE4
	[Token(Token = "0x6001405")]
	[Address(RVA = "0xE06110", Offset = "0xE05510", VA = "0x10E06110")]
	private void JOJPGKOHBKF()
	{
		float[] array = new float[67];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x0007CE0C File Offset: 0x0007B00C
	[Token(Token = "0x6001406")]
	[Address(RVA = "0xE06110", Offset = "0xE05510", VA = "0x10E06110")]
	private void MDFMHAKCKEP()
	{
		float[] array = new float[67];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6001407")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NIFCHKLBEAI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06001408 RID: 5128 RVA: 0x0007CE34 File Offset: 0x0007B034
	[Token(Token = "0x6001408")]
	[Address(RVA = "0xE0E230", Offset = "0xE0D630", VA = "0x10E0E230")]
	private Material OPBEOHPODBH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)119L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001409 RID: 5129 RVA: 0x0007CE78 File Offset: 0x0007B078
	[Token(Token = "0x6001409")]
	[Address(RVA = "0xE0E1E0", Offset = "0xE0D5E0", VA = "0x10E0E1E0")]
	private void OMMGMOOOEGB()
	{
		float[] array = new float[96];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x0007CEA0 File Offset: 0x0007B0A0
	[Token(Token = "0x600140A")]
	[Address(RVA = "0xE059E0", Offset = "0xE04DE0", VA = "0x10E059E0")]
	private void AAGBMECLONA()
	{
		float[] array = new float[2];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F67410C8F39EF676DF776183A98BDDD17C8B98F4).FieldHandle);
		this.DCDCNCELIOH = array;
		Shader scshader;
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x0007CEE0 File Offset: 0x0007B0E0
	[Token(Token = "0x600140B")]
	[Address(RVA = "0xE0BBB0", Offset = "0xE0AFB0", VA = "0x10E0BBB0")]
	private Material JEHBEOJFPLN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)124L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600140C")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void PDMBJDCBCIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x04000341 RID: 833
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000341")]
	private string EFJCJNKGDHK = "CameraFilterPack/NightVision_4";

	// Token: 0x04000342 RID: 834
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000342")]
	public Shader SCShader;

	// Token: 0x04000343 RID: 835
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000343")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
	public float FadeFX = 1f;

	// Token: 0x04000344 RID: 836
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000344")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000345 RID: 837
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000345")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x04000346 RID: 838
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000346")]
	private Material LGOAMFKNNBF;

	// Token: 0x04000347 RID: 839
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000347")]
	private float[] DCDCNCELIOH;

	// Token: 0x04000348 RID: 840
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000348")]
	private float FGDHJOGJHDC;
}
