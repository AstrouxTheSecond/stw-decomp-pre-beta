using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200007D RID: 125
[Token(Token = "0x200007D")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x29230", Offset = "0x28630")]
[RequireComponent(typeof(Camera))]
public class MotionBlur : ImageEffectBase
{
	// Token: 0x06001883 RID: 6275 RVA: 0x00092894 File Offset: 0x00090A94
	[Token(Token = "0x6001883")]
	[Address(RVA = "0x3F4800", Offset = "0x3F3C00", VA = "0x103F4800")]
	private void EJJFEMFINGL(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-126L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		int value;
		if (this.extraBlur)
		{
			value = 0;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.GLLCIFEFMDE();
		base.DECPOPMJJPF().SetFloat("PlayerCountText", (float)value);
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material2 = base.GLLCIFEFMDE();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x00092960 File Offset: 0x00090B60
	[Token(Token = "0x6001884")]
	[Address(RVA = "0x3F34B0", Offset = "0x3F28B0", VA = "0x103F34B0")]
	private void ABCFNHGFAKD(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-85L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			ulong num;
			num += num;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num2 = this.blurAmount;
		Material material = base.KMCIGFCMBBI();
		Material material2 = base.FOPJDCHLMCA();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.OBPDBMOIIIN();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x00092A28 File Offset: 0x00090C28
	[Token(Token = "0x6001885")]
	[Address(RVA = "0x3F7E40", Offset = "0x3F7240", VA = "0x103F7E40", Slot = "67")]
	protected virtual void OLFCCCMHBGO()
	{
		base.AOODENJIKIE();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x00092A48 File Offset: 0x00090C48
	[Token(Token = "0x6001886")]
	[Address(RVA = "0x3F3EE0", Offset = "0x3F32E0", VA = "0x103F3EE0", Slot = "68")]
	protected virtual void APLHJHIMOAH()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x00092A60 File Offset: 0x00090C60
	[Token(Token = "0x6001887")]
	[Address(RVA = "0x3F7330", Offset = "0x3F6730", VA = "0x103F7330", Slot = "69")]
	protected virtual void MBDBLMJMMDM()
	{
		base.GJJHOLPNDIC();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x06001888 RID: 6280 RVA: 0x00092A80 File Offset: 0x00090C80
	[Token(Token = "0x6001888")]
	[Address(RVA = "0x3F5DB0", Offset = "0x3F51B0", VA = "0x103F5DB0")]
	private void IKHJLFIIBFB(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-76L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.OBPDBMOIIIN();
		Material material2 = base.IEJDCCICPFI();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.FOPJDCHLMCA();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x00092B40 File Offset: 0x00090D40
	[Token(Token = "0x6001889")]
	[Address(RVA = "0x3F4060", Offset = "0x3F3460", VA = "0x103F4060")]
	private void DADCGLJJDJM(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)43L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		ulong num;
		if (this.extraBlur)
		{
			num += num;
			ulong num2;
			num2 += num2;
			RenderTexture temporary = RenderTexture.GetTemporary((int)num2, (int)num, 0);
			this.CHMHACPBENP.MarkRestoreExpected();
			Graphics.Blit(this.CHMHACPBENP, temporary);
			RenderTexture.ReleaseTemporary(temporary);
		}
		float num3 = this.blurAmount;
		Material material = base.GLLCIFEFMDE();
		base.KPCHEJMAEEP().SetFloat("FurColorB", (float)num);
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material2 = base.OBPDBMOIIIN();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x0600188A RID: 6282 RVA: 0x00092C24 File Offset: 0x00090E24
	[Token(Token = "0x600188A")]
	[Address(RVA = "0x3F7F00", Offset = "0x3F7300", VA = "0x103F7F00")]
	private void OnRenderImage(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)61L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.GGAPELFPMPD;
		Material material2 = base.GGAPELFPMPD;
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.GGAPELFPMPD;
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x0600188B RID: 6283 RVA: 0x00092CE4 File Offset: 0x00090EE4
	[Token(Token = "0x600188B")]
	[Address(RVA = "0x3F6BA0", Offset = "0x3F5FA0", VA = "0x103F6BA0")]
	private void JNLPNAIHABJ(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-18L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			ulong num;
			num += num;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num2 = this.blurAmount;
		Material material = base.FOPJDCHLMCA();
		Material material2 = base.DJOGGEDJPPM();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.FFPCKHIAGLP();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x0600188C RID: 6284 RVA: 0x00092DAC File Offset: 0x00090FAC
	[Token(Token = "0x600188C")]
	[Address(RVA = "0x3F4000", Offset = "0x3F3400", VA = "0x103F4000", Slot = "9")]
	protected override void BPENGEBLIKI()
	{
		base.GFDIBAFAFNA();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x0600188D RID: 6285 RVA: 0x00092DCC File Offset: 0x00090FCC
	[Token(Token = "0x600188D")]
	[Address(RVA = "0x3F5650", Offset = "0x3F4A50", VA = "0x103F5650")]
	private void HCMJGFDPGPJ(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)73L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		ulong num;
		if (this.extraBlur)
		{
			num += num;
			ulong num2;
			num2 += num2;
			RenderTexture temporary = RenderTexture.GetTemporary((int)num2, (int)num, 1);
			this.CHMHACPBENP.MarkRestoreExpected();
			Graphics.Blit(this.CHMHACPBENP, temporary);
			RenderTexture.ReleaseTemporary(temporary);
		}
		float num3 = this.blurAmount;
		Material material = base.CGAKEEBPJJM();
		base.FFPCKHIAGLP().SetFloat("_TimeX", (float)num);
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material2 = base.DJOGGEDJPPM();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x0600188E RID: 6286 RVA: 0x00092EB0 File Offset: 0x000910B0
	[Token(Token = "0x600188E")]
	[Address(RVA = "0x3F43D0", Offset = "0x3F37D0", VA = "0x103F43D0", Slot = "70")]
	protected virtual void OFJLDPHPAGE()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x00092EC8 File Offset: 0x000910C8
	[Token(Token = "0x600188F")]
	[Address(RVA = "0x3F7AE0", Offset = "0x3F6EE0", VA = "0x103F7AE0")]
	private void OKPHPEPDCHI(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-99L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			ulong num;
			num += num;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num2 = this.blurAmount;
		Material material = base.KPCHEJMAEEP();
		Material material2 = base.GLLCIFEFMDE();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.DEEJKIJDGHN();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x00092F90 File Offset: 0x00091190
	[Token(Token = "0x6001890")]
	[Address(RVA = "0x3F52E0", Offset = "0x3F46E0", VA = "0x103F52E0")]
	private void GKGEOCAFHKP(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)14L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			ulong num;
			num += num;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num2 = this.blurAmount;
		Material material = base.CGAKEEBPJJM();
		Material material2 = base.LIAAPOPKABG();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.FOPJDCHLMCA();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x00093058 File Offset: 0x00091258
	[Token(Token = "0x6001891")]
	[Address(RVA = "0x3F3B80", Offset = "0x3F2F80", VA = "0x103F3B80")]
	private void AOLENMKLFLG(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-52L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		int value;
		if (this.extraBlur)
		{
			value = 0;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.DJOGGEDJPPM();
		base.EOHAJOIDKHF().SetFloat("profanity-blacklist", (float)value);
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material2 = base.OBPDBMOIIIN();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x06001892 RID: 6290 RVA: 0x00093124 File Offset: 0x00091324
	[Token(Token = "0x6001892")]
	[Address(RVA = "0x3F6470", Offset = "0x3F5870", VA = "0x103F6470")]
	private void IMFAECBLIBK(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)64L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		ulong num;
		if (this.extraBlur)
		{
			num += num;
			ulong num2;
			num2 += num2;
			RenderTexture temporary = RenderTexture.GetTemporary((int)num2, (int)num, 0);
			this.CHMHACPBENP.MarkRestoreExpected();
			Graphics.Blit(this.CHMHACPBENP, temporary);
			RenderTexture.ReleaseTemporary(temporary);
		}
		float num3 = this.blurAmount;
		Material material = base.PDDBBFBENID();
		base.DEEJKIJDGHN().SetFloat("ROOM ", (float)num);
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material2 = base.IPKCKDGLNBJ();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x06001893 RID: 6291 RVA: 0x00093208 File Offset: 0x00091408
	[Token(Token = "0x6001893")]
	[Address(RVA = "0x3F6F10", Offset = "0x3F6310", VA = "0x103F6F10", Slot = "71")]
	protected virtual void KLNGOJBOJNF()
	{
		base.KIOBKBMNEKL();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x00093228 File Offset: 0x00091428
	[Token(Token = "0x6001894")]
	[Address(RVA = "0x3F3F70", Offset = "0x3F3370", VA = "0x103F3F70", Slot = "44")]
	protected override void BNADOBELFCG()
	{
		base.GGBOEMLOABA();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x00093248 File Offset: 0x00091448
	[Token(Token = "0x6001895")]
	[Address(RVA = "0x3F72D0", Offset = "0x3F66D0", VA = "0x103F72D0", Slot = "48")]
	protected override void LEENPAJEGPH()
	{
		base.JCLDPOFBBDK();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x00093268 File Offset: 0x00091468
	[Token(Token = "0x6001896")]
	[Address(RVA = "0x3F7EA0", Offset = "0x3F72A0", VA = "0x103F7EA0", Slot = "34")]
	protected override void OnDisable()
	{
		base.OnDisable();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x06001897 RID: 6295 RVA: 0x00093288 File Offset: 0x00091488
	[Token(Token = "0x6001897")]
	[Address(RVA = "0x3F4C20", Offset = "0x3F4020", VA = "0x103F4C20")]
	private void GEFHNLLHMMH(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)127L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.PDDBBFBENID();
		Material material2 = base.BEMIAJGFDMJ();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.ACGFGPPAGEO();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x06001898 RID: 6296 RVA: 0x00093348 File Offset: 0x00091548
	[Token(Token = "0x6001898")]
	[Address(RVA = "0x3F4430", Offset = "0x3F3830", VA = "0x103F4430", Slot = "72")]
	protected virtual void DJACHDFJAHI()
	{
		base.GGBOEMLOABA();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x06001899 RID: 6297 RVA: 0x00093368 File Offset: 0x00091568
	[Token(Token = "0x6001899")]
	[Address(RVA = "0x3F6F70", Offset = "0x3F6370", VA = "0x103F6F70")]
	private void LAPFDGEGMHO(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-127L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		int value;
		if (this.extraBlur)
		{
			value = 0;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.EOHAJOIDKHF();
		base.EOHAJOIDKHF().SetFloat("_GlobalStrength", (float)value);
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material2 = base.OBIMIGNILLC();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x00093434 File Offset: 0x00091634
	[Token(Token = "0x600189A")]
	[Address(RVA = "0x3F82C0", Offset = "0x3F76C0", VA = "0x103F82C0")]
	private void PPJDAFMDAAK(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-73L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		int value;
		if (this.extraBlur)
		{
			value = 0;
			ulong num;
			num += num;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num2 = this.blurAmount;
		Material material = base.KLECHEPAPKG();
		base.KLECHEPAPKG().SetFloat("*", (float)value);
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material2 = base.FFPCKHIAGLP();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x00093508 File Offset: 0x00091708
	[Token(Token = "0x600189B")]
	[Address(RVA = "0x3F4B60", Offset = "0x3F3F60", VA = "0x103F4B60", Slot = "73")]
	protected virtual void EJMLLNLNMBE()
	{
		base.EFMJLBFIHEH();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x0600189C RID: 6300 RVA: 0x00093528 File Offset: 0x00091728
	[Token(Token = "0x600189C")]
	[Address(RVA = "0x3F3820", Offset = "0x3F2C20", VA = "0x103F3820")]
	private void AEACOLODOOO(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)7L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		int value;
		if (this.extraBlur)
		{
			value = 0;
			ulong num;
			num += num;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num2 = this.blurAmount;
		Material material = base.HECEOAFCMFD();
		base.KMCIGFCMBBI().SetFloat("A NEWBORN INVASION HAS BEGUN", (float)value);
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material2 = base.KMCIGFCMBBI();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x0600189D RID: 6301 RVA: 0x000935FC File Offset: 0x000917FC
	[Token(Token = "0x600189D")]
	[Address(RVA = "0x3F7390", Offset = "0x3F6790", VA = "0x103F7390")]
	private void MMLHAMDKOOL(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-83L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.LIAAPOPKABG();
		Material material2 = base.EOHAJOIDKHF();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.KPCHEJMAEEP();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x0600189E RID: 6302 RVA: 0x000936BC File Offset: 0x000918BC
	[Token(Token = "0x600189E")]
	[Address(RVA = "0x3F4490", Offset = "0x3F3890", VA = "0x103F4490")]
	private void EBKCOAGKMDN(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)125L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			ulong num;
			num += num;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num2 = this.blurAmount;
		Material material = base.FOPJDCHLMCA();
		Material material2 = base.KMCIGFCMBBI();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.GDLJALBBKHB();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x0600189F RID: 6303 RVA: 0x00093784 File Offset: 0x00091984
	[Token(Token = "0x600189F")]
	[Address(RVA = "0x3F4BC0", Offset = "0x3F3FC0", VA = "0x103F4BC0", Slot = "74")]
	protected virtual void FJFCFPLLHHK()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x060018A0 RID: 6304 RVA: 0x0009379C File Offset: 0x0009199C
	[Token(Token = "0x60018A0")]
	[Address(RVA = "0x3F7AB0", Offset = "0x3F6EB0", VA = "0x103F7AB0", Slot = "75")]
	protected virtual void OEBHPLBBLOO()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x060018A1 RID: 6305 RVA: 0x000937B4 File Offset: 0x000919B4
	[Token(Token = "0x60018A1")]
	[Address(RVA = "0x3F3F10", Offset = "0x3F3310", VA = "0x103F3F10", Slot = "76")]
	protected virtual void BFFKEGIKMEO()
	{
		base.PMIBCENEDON();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x060018A2 RID: 6306 RVA: 0x000937D4 File Offset: 0x000919D4
	[Token(Token = "0x60018A2")]
	[Address(RVA = "0x3F59C0", Offset = "0x3F4DC0", VA = "0x103F59C0")]
	private void HDPBHGCNBHP(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)28L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.IEJDCCICPFI();
		Material material2 = base.LDLKOBCJPGN();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.PDDBBFBENID();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x060018A3 RID: 6307 RVA: 0x00093894 File Offset: 0x00091A94
	[Token(Token = "0x60018A3")]
	[Address(RVA = "0x3F3FD0", Offset = "0x3F33D0", VA = "0x103F3FD0", Slot = "38")]
	protected override void BNGAOCKMLAP()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x060018A4 RID: 6308 RVA: 0x000938AC File Offset: 0x00091AAC
	[Token(Token = "0x60018A4")]
	[Address(RVA = "0x3F4400", Offset = "0x3F3800", VA = "0x103F4400", Slot = "77")]
	protected virtual void DIDEOIDOMMN()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x060018A5 RID: 6309 RVA: 0x000938C4 File Offset: 0x00091AC4
	[Token(Token = "0x60018A5")]
	[Address(RVA = "0x3F7A50", Offset = "0x3F6E50", VA = "0x103F7A50", Slot = "27")]
	protected override void NNLLFLNCCKE()
	{
		base.OnDisable();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x060018A6 RID: 6310 RVA: 0x000938E4 File Offset: 0x00091AE4
	[Token(Token = "0x60018A6")]
	[Address(RVA = "0x3F4BF0", Offset = "0x3F3FF0", VA = "0x103F4BF0", Slot = "78")]
	protected virtual void GDJHNIHCHKJ()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x060018A7 RID: 6311 RVA: 0x000938FC File Offset: 0x00091AFC
	[Token(Token = "0x60018A7")]
	[Address(RVA = "0x3F5D20", Offset = "0x3F5120", VA = "0x103F5D20", Slot = "12")]
	protected override void IFPHAKBMAGM()
	{
		base.EKHNLBNLIMJ();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x060018A8 RID: 6312 RVA: 0x0009391C File Offset: 0x00091B1C
	[Token(Token = "0x60018A8")]
	[Address(RVA = "0x3F5D80", Offset = "0x3F5180", VA = "0x103F5D80", Slot = "79")]
	protected virtual void IHPCENDNNAN()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x060018A9 RID: 6313 RVA: 0x00093934 File Offset: 0x00091B34
	[Token(Token = "0x60018A9")]
	[Address(RVA = "0x3F6B40", Offset = "0x3F5F40", VA = "0x103F6B40", Slot = "80")]
	protected virtual void JMFLEIEHBGO()
	{
		base.LEENPAJEGPH();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x060018AA RID: 6314 RVA: 0x00093954 File Offset: 0x00091B54
	[Token(Token = "0x60018AA")]
	[Address(RVA = "0x3F8620", Offset = "0x3F7A20", VA = "0x103F8620", Slot = "20")]
	protected override void Start()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x060018AB RID: 6315 RVA: 0x0009396C File Offset: 0x00091B6C
	[Token(Token = "0x60018AB")]
	[Address(RVA = "0x3F8650", Offset = "0x3F7A50", VA = "0x103F8650")]
	public MotionBlur()
	{
	}

	// Token: 0x060018AC RID: 6316 RVA: 0x00093984 File Offset: 0x00091B84
	[Token(Token = "0x60018AC")]
	[Address(RVA = "0x3F67E0", Offset = "0x3F5BE0", VA = "0x103F67E0")]
	private void INJODOEFCIK(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-126L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.HECEOAFCMFD();
		Material material2 = base.CEECHNGFLPD();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.PGMHNAFOBOD();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x060018AD RID: 6317 RVA: 0x00093A44 File Offset: 0x00091C44
	[Token(Token = "0x60018AD")]
	[Address(RVA = "0x3F4F70", Offset = "0x3F4370", VA = "0x103F4F70")]
	private void GIEKHMFODMG(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)85L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			ulong num;
			num += num;
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num2 = this.blurAmount;
		Material material = base.LIAAPOPKABG();
		Material material2 = base.FOPJDCHLMCA();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.LIAAPOPKABG();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x060018AE RID: 6318 RVA: 0x00093B0C File Offset: 0x00091D0C
	[Token(Token = "0x60018AE")]
	[Address(RVA = "0x3F8260", Offset = "0x3F7660", VA = "0x103F8260", Slot = "81")]
	protected virtual void PKCDHGGFFFA()
	{
		base.PBMHAHCNLLF();
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x00093B2C File Offset: 0x00091D2C
	[Token(Token = "0x60018AF")]
	[Address(RVA = "0x3F7700", Offset = "0x3F6B00", VA = "0x103F7700")]
	private void NACBNNBKLJL(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-107L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.HECEOAFCMFD();
		Material material2 = base.OBPDBMOIIIN();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.FFPCKHIAGLP();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x060018B0 RID: 6320 RVA: 0x00093BEC File Offset: 0x00091DEC
	[Token(Token = "0x60018B0")]
	[Address(RVA = "0x3F6110", Offset = "0x3F5510", VA = "0x103F6110")]
	private void IKNFBKPPKAI(RenderTexture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL)
	{
		RenderTexture chmhacpbenp = this.CHMHACPBENP;
		bool flag;
		if (!flag)
		{
			RenderTexture chmhacpbenp2 = this.CHMHACPBENP;
			RenderTexture chmhacpbenp3 = this.CHMHACPBENP;
		}
		UnityEngine.Object.DestroyImmediate(this.CHMHACPBENP);
		RenderTexture renderTexture;
		this.CHMHACPBENP = renderTexture;
		renderTexture.hideFlags = (HideFlags)((ulong)-121L);
		RenderTexture chmhacpbenp4 = this.CHMHACPBENP;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp4);
		if (this.extraBlur)
		{
			this.CHMHACPBENP.MarkRestoreExpected();
			RenderTexture renderTexture2;
			Graphics.Blit(this.CHMHACPBENP, renderTexture2);
			RenderTexture.ReleaseTemporary(renderTexture2);
		}
		float num = this.blurAmount;
		Material material = base.KLECHEPAPKG();
		Material material2 = base.IEJDCCICPFI();
		this.CHMHACPBENP.MarkRestoreExpected();
		RenderTexture chmhacpbenp5 = this.CHMHACPBENP;
		Material material3 = base.LDLKOBCJPGN();
		Material mat;
		Graphics.Blit(IAEBEHKHHPL, chmhacpbenp5, mat);
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x00093CAC File Offset: 0x00091EAC
	[Token(Token = "0x60018B1")]
	[Address(RVA = "0x3F43D0", Offset = "0x3F37D0", VA = "0x103F43D0", Slot = "82")]
	protected virtual void DDEBJBKMBNB()
	{
		if (Runtime.SetGCAllowSynchronousMajor(false))
		{
			return;
		}
	}

	// Token: 0x040003AC RID: 940
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003AC")]
	public float blurAmount = 0.8f;

	// Token: 0x040003AD RID: 941
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003AD")]
	public bool extraBlur;

	// Token: 0x040003AE RID: 942
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40003AE")]
	private RenderTexture CHMHACPBENP;
}
