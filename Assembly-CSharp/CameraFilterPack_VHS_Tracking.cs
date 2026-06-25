using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000073 RID: 115
[Token(Token = "0x2000073")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x29040", Offset = "0x28440")]
public class CameraFilterPack_VHS_Tracking : MonoBehaviour
{
	// Token: 0x0600167F RID: 5759 RVA: 0x00089CF0 File Offset: 0x00087EF0
	[Token(Token = "0x600167F")]
	[Address(RVA = "0x6A4D60", Offset = "0x6A4160", VA = "0x106A4D60")]
	private void DGHKKLEOLDL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 443f)
		{
			this.FOIGFDCKBGP = 931f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)55L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("NetworkManager", 0f);
		Material material2 = this.GGAPELFPMPD;
		float tracking = this.Tracking;
		material2.SetFloat("Horizontal", 0f);
		Material material3 = this.DLOBBBPOLIP();
		Material mat = this.DLOBBBPOLIP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x00089DD0 File Offset: 0x00087FD0
	[Token(Token = "0x6001680")]
	[Address(RVA = "0x6A5430", Offset = "0x6A4830", VA = "0x106A5430")]
	private void OLFCCCMHBGO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x00089DF8 File Offset: 0x00087FF8
	[Token(Token = "0x6001681")]
	[Address(RVA = "0x6A5080", Offset = "0x6A4480", VA = "0x106A5080")]
	private void FJFCFPLLHHK()
	{
		CameraFilterPack_VHS_Tracking.ChangeTracking = this.Tracking;
		Shader scshader = Shader.Find("Location");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x00089E34 File Offset: 0x00088034
	[Token(Token = "0x6001682")]
	[Address(RVA = "0x6A4C80", Offset = "0x6A4080", VA = "0x106A4C80")]
	private Material AKLJJOPPCAL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-53L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x00089E78 File Offset: 0x00088078
	[Token(Token = "0x6001683")]
	[Address(RVA = "0x6A4FE0", Offset = "0x6A43E0", VA = "0x106A4FE0")]
	private Material DLOBBBPOLIP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)79L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x00089EBC File Offset: 0x000880BC
	[Token(Token = "0x6001684")]
	[Address(RVA = "0x6A54C0", Offset = "0x6A48C0", VA = "0x106A54C0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x06001685 RID: 5765 RVA: 0x00089EE4 File Offset: 0x000880E4
	[Token(Token = "0x17000045")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6001685")]
		[Address(RVA = "0x6A51B0", Offset = "0x6A45B0", VA = "0x106A51B0")]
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

	// Token: 0x06001686 RID: 5766 RVA: 0x00089F28 File Offset: 0x00088128
	[Token(Token = "0x6001686")]
	[Address(RVA = "0x6A5760", Offset = "0x6A4B60", VA = "0x106A5760")]
	private void OnValidate()
	{
		CameraFilterPack_VHS_Tracking.ChangeTracking = this.Tracking;
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x00089F40 File Offset: 0x00088140
	[Token(Token = "0x6001687")]
	[Address(RVA = "0x6A52A0", Offset = "0x6A46A0", VA = "0x106A52A0")]
	private void LDGGALIDJLM()
	{
		CameraFilterPack_VHS_Tracking.ChangeTracking = this.Tracking;
		Shader scshader = Shader.Find("_BloomTex3");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x00089F7C File Offset: 0x0008817C
	[Token(Token = "0x6001688")]
	[Address(RVA = "0x6A5800", Offset = "0x6A4C00", VA = "0x106A5800")]
	private void Start()
	{
		CameraFilterPack_VHS_Tracking.ChangeTracking = this.Tracking;
		Shader scshader = Shader.Find("CameraFilterPack/VHS_Tracking");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x00089FB8 File Offset: 0x000881B8
	[Token(Token = "0x6001689")]
	[Address(RVA = "0x6A5550", Offset = "0x6A4950", VA = "0x106A5550")]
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
		float tracking = this.Tracking;
		material2.SetFloat("_Value", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x0008A068 File Offset: 0x00088268
	[Token(Token = "0x600168A")]
	[Address(RVA = "0x6A4D20", Offset = "0x6A4120", VA = "0x106A4D20")]
	private void BGIIBKPBADG()
	{
		CameraFilterPack_VHS_Tracking.ChangeTracking = this.Tracking;
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x0008A080 File Offset: 0x00088280
	[Token(Token = "0x600168B")]
	[Address(RVA = "0x6A58B0", Offset = "0x6A4CB0", VA = "0x106A58B0")]
	public CameraFilterPack_VHS_Tracking()
	{
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x0008A0A4 File Offset: 0x000882A4
	[Token(Token = "0x600168C")]
	[Address(RVA = "0x6A5170", Offset = "0x6A4570", VA = "0x106A5170")]
	private void IKFMCFNEEKD()
	{
		CameraFilterPack_VHS_Tracking.ChangeTracking = this.Tracking;
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x0008A0BC File Offset: 0x000882BC
	[Token(Token = "0x600168D")]
	[Address(RVA = "0x6A5860", Offset = "0x6A4C60", VA = "0x106A5860")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeTracking = CameraFilterPack_VHS_Tracking.ChangeTracking;
			this.Tracking = changeTracking;
		}
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x0008A0E0 File Offset: 0x000882E0
	[Token(Token = "0x600168E")]
	[Address(RVA = "0x6A5130", Offset = "0x6A4530", VA = "0x106A5130")]
	private void IBJJIEFGKKE()
	{
		CameraFilterPack_VHS_Tracking.ChangeTracking = this.Tracking;
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x0008A0F8 File Offset: 0x000882F8
	[Token(Token = "0x600168F")]
	[Address(RVA = "0x6A5300", Offset = "0x6A4700", VA = "0x106A5300")]
	private Material LDLKOBCJPGN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)55L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x0008A13C File Offset: 0x0008833C
	[Token(Token = "0x6001690")]
	[Address(RVA = "0x6A5250", Offset = "0x6A4650", VA = "0x106A5250")]
	private void JNCMMINFHPD()
	{
		if (Application.isPlaying)
		{
			float changeTracking = CameraFilterPack_VHS_Tracking.ChangeTracking;
			this.Tracking = changeTracking;
		}
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x0008A160 File Offset: 0x00088360
	[Token(Token = "0x6001691")]
	[Address(RVA = "0x6A50E0", Offset = "0x6A44E0", VA = "0x106A50E0")]
	private void HDDNPPLHDLJ()
	{
		if (Application.isPlaying)
		{
			float changeTracking = CameraFilterPack_VHS_Tracking.ChangeTracking;
			this.Tracking = changeTracking;
		}
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x0008A184 File Offset: 0x00088384
	[Token(Token = "0x6001692")]
	[Address(RVA = "0x6A53A0", Offset = "0x6A47A0", VA = "0x106A53A0")]
	private void NNLLFLNCCKE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x0008A1AC File Offset: 0x000883AC
	[Token(Token = "0x6001693")]
	[Address(RVA = "0x6A57A0", Offset = "0x6A4BA0", VA = "0x106A57A0")]
	private void PGJICNJFLIP()
	{
		CameraFilterPack_VHS_Tracking.ChangeTracking = this.Tracking;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x0008A1E8 File Offset: 0x000883E8
	[Token(Token = "0x6001694")]
	[Address(RVA = "0x6A4C40", Offset = "0x6A4040", VA = "0x106A4C40")]
	private void AAAGOJBHHCH()
	{
		CameraFilterPack_VHS_Tracking.ChangeTracking = this.Tracking;
	}

	// Token: 0x0400037B RID: 891
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400037B")]
	public Shader SCShader;

	// Token: 0x0400037C RID: 892
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400037C")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x0400037D RID: 893
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400037D")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x0400037E RID: 894
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400037E")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400037F RID: 895
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400037F")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25C20", Offset = "0x25020")]
	public float Tracking = 1f;

	// Token: 0x04000380 RID: 896
	[Token(Token = "0x4000380")]
	public static float ChangeTracking;
}
