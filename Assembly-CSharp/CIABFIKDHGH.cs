using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.PostProcessing;

// Token: 0x020000A1 RID: 161
[Token(Token = "0x20000A1")]
public sealed class CIABFIKDHGH : OAMBEMJPJAD<ChromaticAberrationModel>
{
	// Token: 0x06001E50 RID: 7760 RVA: 0x000B8D24 File Offset: 0x000B6F24
	[Token(Token = "0x6001E50")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "11")]
	public void JMFLEIEHBGO()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E51 RID: 7761 RVA: 0x000B8D3C File Offset: 0x000B6F3C
	[Token(Token = "0x6001E51")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "12")]
	public void PPPLNJCEDBM()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E52 RID: 7762 RVA: 0x000B8D54 File Offset: 0x000B6F54
	[Token(Token = "0x6001E52")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "13")]
	public void POMAPPANCHA()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E53 RID: 7763 RVA: 0x000B8D6C File Offset: 0x000B6F6C
	[Token(Token = "0x6001E53")]
	[Address(RVA = "0xCF5FC0", Offset = "0xCF53C0", VA = "0x10CF5FC0", Slot = "14")]
	public bool LEBNCGECLAI()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E54 RID: 7764 RVA: 0x000B8D90 File Offset: 0x000B6F90
	[Token(Token = "0x6001E54")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "15")]
	public void EJMLLNLNMBE()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E55 RID: 7765 RVA: 0x000B8DA8 File Offset: 0x000B6FA8
	[Token(Token = "0x6001E55")]
	[Address(RVA = "0xCF6C10", Offset = "0xCF6010", VA = "0x10CF6C10", Slot = "10")]
	public override void PCFIKCDHECN(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(3, 1, (TextureFormat)((ulong)3L), false)
				{
					name = "Chromatic Aberration Spectrum Lookup",
					filterMode = (FilterMode)((ulong)1L),
					wrapMode = (TextureWrapMode)((ulong)1L),
					anisoLevel = 0,
					hideFlags = (HideFlags)((ulong)52L)
				};
				Color[] array = new Color[3];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[4] = num2;
				int num3 = 0;
				if (array.Length <= 2)
				{
					throw new IndexOutOfRangeException();
				}
				array[8] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("CHROMATIC_ABERRATION");
	}

	// Token: 0x06001E56 RID: 7766 RVA: 0x000B8E80 File Offset: 0x000B7080
	[Token(Token = "0x6001E56")]
	[Address(RVA = "0xCF54E0", Offset = "0xCF48E0", VA = "0x10CF54E0", Slot = "16")]
	public void EOBBOIABIAF(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(1, 1, (TextureFormat)((ulong)0L), true)
				{
					name = "Player",
					filterMode = (FilterMode)((ulong)0L),
					wrapMode = (TextureWrapMode)((ulong)1L),
					anisoLevel = 1,
					hideFlags = (HideFlags)((ulong)-54L)
				};
				Color[] array = new Color[4];
				int num = 0;
				array[4] = num;
				int num2 = 0;
				array[0] = num2;
				int num3 = 0;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[4] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("AO 1 - ComputeOcclusion");
	}

	// Token: 0x06001E57 RID: 7767 RVA: 0x000B8F58 File Offset: 0x000B7158
	[Token(Token = "0x6001E57")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "17")]
	public void NEFMIPCAHGI()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E58 RID: 7768 RVA: 0x000B8F70 File Offset: 0x000B7170
	[Token(Token = "0x6001E58")]
	[Address(RVA = "0xCF6950", Offset = "0xCF5D50", VA = "0x10CF6950", Slot = "18")]
	public void PBMAEDBBGAF(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(0, 0, (TextureFormat)((ulong)0L), true)
				{
					name = "System.Void Actor::SyncForcedPosition(UnityEngine.Vector3)",
					filterMode = (FilterMode)((ulong)1L),
					wrapMode = (TextureWrapMode)((ulong)0L),
					anisoLevel = 0,
					hideFlags = (HideFlags)((ulong)-81L)
				};
				Color[] array = new Color[7];
				int num = 0;
				array[4] = num;
				int num2 = 0;
				array[4] = num2;
				int num3 = 0;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("_ScreenResolution");
	}

	// Token: 0x06001E59 RID: 7769 RVA: 0x000B9048 File Offset: 0x000B7248
	[Token(Token = "0x6001E59")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "19")]
	public void NBPGMLIDHEE()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E5A RID: 7770 RVA: 0x000B9060 File Offset: 0x000B7260
	[Token(Token = "0x6001E5A")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "20")]
	public void KMLPBBPEINA()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E5B RID: 7771 RVA: 0x000B9078 File Offset: 0x000B7278
	[Token(Token = "0x6001E5B")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "21")]
	public void DJACHDFJAHI()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E5C RID: 7772 RVA: 0x000B9090 File Offset: 0x000B7290
	[Token(Token = "0x6001E5C")]
	[Address(RVA = "0xCF4A70", Offset = "0xCF3E70", VA = "0x10CF4A70", Slot = "22")]
	public bool ACIMKBGMHPN()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E5D RID: 7773 RVA: 0x000B90B4 File Offset: 0x000B72B4
	[Token(Token = "0x6001E5D")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "23")]
	public void PKCDHGGFFFA()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E5E RID: 7774 RVA: 0x000B90CC File Offset: 0x000B72CC
	[Token(Token = "0x6001E5E")]
	[Address(RVA = "0xCF4E80", Offset = "0xCF4280", VA = "0x10CF4E80", Slot = "24")]
	public bool CECJAJDJMEA()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E5F RID: 7775 RVA: 0x000B90F0 File Offset: 0x000B72F0
	[Token(Token = "0x6001E5F")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "25")]
	public void JLDBNICFKOL()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E60 RID: 7776 RVA: 0x000B9108 File Offset: 0x000B7308
	[Token(Token = "0x6001E60")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "26")]
	public void LJCJBNIBJEM()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E61 RID: 7777 RVA: 0x000B9120 File Offset: 0x000B7320
	[Token(Token = "0x6001E61")]
	[Address(RVA = "0xCF6620", Offset = "0xCF5A20", VA = "0x10CF6620", Slot = "27")]
	public bool OLFMGPGEKLI()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E62 RID: 7778 RVA: 0x000B9144 File Offset: 0x000B7344
	[Token(Token = "0x6001E62")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "28")]
	public void DDFHIDLLHLG()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x06001E63 RID: 7779 RVA: 0x000B915C File Offset: 0x000B735C
	[Token(Token = "0x17000051")]
	public override bool DFDHKHECKGK
	{
		[Token(Token = "0x6001E63")]
		[Address(RVA = "0xCF5810", Offset = "0xCF4C10", VA = "0x10CF5810", Slot = "5")]
		get
		{
			return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
		}
	}

	// Token: 0x06001E64 RID: 7780 RVA: 0x000B9180 File Offset: 0x000B7380
	[Token(Token = "0x6001E64")]
	[Address(RVA = "0xCF4B50", Offset = "0xCF3F50", VA = "0x10CF4B50", Slot = "29")]
	public bool BAHAKGOGOEP()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E65 RID: 7781 RVA: 0x000B91A4 File Offset: 0x000B73A4
	[Token(Token = "0x6001E65")]
	[Address(RVA = "0xCF5BB0", Offset = "0xCF4FB0", VA = "0x10CF5BB0", Slot = "30")]
	public void IGLBJOLGLGA(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(5, 0, (TextureFormat)((ulong)2L), false)
				{
					name = "System.Void Actor::SyncScream()",
					filterMode = (FilterMode)((ulong)1L),
					wrapMode = (TextureWrapMode)((ulong)1L),
					anisoLevel = 0,
					hideFlags = (HideFlags)((ulong)-71L)
				};
				Color[] array = new Color[0];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[0] = num2;
				int num3 = 0;
				if (array.Length <= 8)
				{
					throw new IndexOutOfRangeException();
				}
				array[32] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("_Red_R");
	}

	// Token: 0x06001E66 RID: 7782 RVA: 0x000B927C File Offset: 0x000B747C
	[Token(Token = "0x6001E66")]
	[Address(RVA = "0xCF57A0", Offset = "0xCF4BA0", VA = "0x10CF57A0", Slot = "31")]
	public bool FAEMDLFGLAP()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E67 RID: 7783 RVA: 0x000B92A0 File Offset: 0x000B74A0
	[Token(Token = "0x6001E67")]
	[Address(RVA = "0xCF5F50", Offset = "0xCF5350", VA = "0x10CF5F50", Slot = "32")]
	public bool KLPIDAADIAJ()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E68 RID: 7784 RVA: 0x000B92C4 File Offset: 0x000B74C4
	[Token(Token = "0x6001E68")]
	[Address(RVA = "0xCF5220", Offset = "0xCF4620", VA = "0x10CF5220", Slot = "33")]
	public void EKIPACPPLDB(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(6, 1, (TextureFormat)((ulong)8L), false)
				{
					name = "|",
					filterMode = (FilterMode)((ulong)1L),
					wrapMode = (TextureWrapMode)((ulong)0L),
					anisoLevel = 0,
					hideFlags = (HideFlags)((ulong)72L)
				};
				Color[] array = new Color[6];
				int num = 0;
				array[4] = num;
				int num2 = 0;
				array[0] = num2;
				int num3 = 0;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[4] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("_Value");
	}

	// Token: 0x06001E69 RID: 7785 RVA: 0x000B939C File Offset: 0x000B759C
	[Token(Token = "0x6001E69")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "34")]
	public void NNLLFLNCCKE()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E6A RID: 7786 RVA: 0x000B93B4 File Offset: 0x000B75B4
	[Token(Token = "0x6001E6A")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "35")]
	public void FGCCHKBEKEH()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E6B RID: 7787 RVA: 0x000B93CC File Offset: 0x000B75CC
	[Token(Token = "0x6001E6B")]
	[Address(RVA = "0xCF6690", Offset = "0xCF5A90", VA = "0x10CF6690", Slot = "36")]
	public void OOJGJIANEHE(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(4, 0, (TextureFormat)((ulong)6L), false)
				{
					name = "_Fresnelexponent",
					filterMode = (FilterMode)((ulong)0L),
					wrapMode = (TextureWrapMode)((ulong)0L),
					anisoLevel = 0,
					hideFlags = (HideFlags)((ulong)20L)
				};
				Color[] array = new Color[0];
				int num = 0;
				array[4] = num;
				int num2 = 0;
				array[4] = num2;
				int num3 = 0;
				if (array.Length <= 5)
				{
					throw new IndexOutOfRangeException();
				}
				array[20] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("");
	}

	// Token: 0x06001E6C RID: 7788 RVA: 0x000B94A4 File Offset: 0x000B76A4
	[Token(Token = "0x6001E6C")]
	[Address(RVA = "0xCF51B0", Offset = "0xCF45B0", VA = "0x10CF51B0", Slot = "37")]
	public bool DLBODACABDM()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E6D RID: 7789 RVA: 0x000B94C8 File Offset: 0x000B76C8
	[Token(Token = "0x6001E6D")]
	[Address(RVA = "0xCF6ED0", Offset = "0xCF62D0", VA = "0x10CF6ED0")]
	public CIABFIKDHGH()
	{
	}

	// Token: 0x06001E6E RID: 7790 RVA: 0x000B94DC File Offset: 0x000B76DC
	[Token(Token = "0x6001E6E")]
	[Address(RVA = "0xCF5E70", Offset = "0xCF5270", VA = "0x10CF5E70", Slot = "38")]
	public bool IGOIPPLKLHE()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E6F RID: 7791 RVA: 0x000B9500 File Offset: 0x000B7700
	[Token(Token = "0x6001E6F")]
	[Address(RVA = "0xCF5EE0", Offset = "0xCF52E0", VA = "0x10CF5EE0", Slot = "39")]
	public bool IKAHAMNAHEJ()
	{
		return this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E70 RID: 7792 RVA: 0x000B9524 File Offset: 0x000B7724
	[Token(Token = "0x6001E70")]
	[Address(RVA = "0xCF4BC0", Offset = "0xCF3FC0", VA = "0x10CF4BC0", Slot = "40")]
	public void BJEHDAOFLOD(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(8, 0, (TextureFormat)((ulong)0L), true)
				{
					name = "_Outline",
					filterMode = (FilterMode)((ulong)1L),
					wrapMode = (TextureWrapMode)((ulong)1L),
					anisoLevel = 0,
					hideFlags = (HideFlags)((ulong)-95L)
				};
				Color[] array = new Color[7];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[4] = num2;
				int num3 = 0;
				if (array.Length <= 2)
				{
					throw new IndexOutOfRangeException();
				}
				array[8] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("Custard");
	}

	// Token: 0x06001E71 RID: 7793 RVA: 0x000B95FC File Offset: 0x000B77FC
	[Token(Token = "0x6001E71")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "41")]
	public void LOFBKHJHPNM()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E72 RID: 7794 RVA: 0x000B9614 File Offset: 0x000B7814
	[Token(Token = "0x6001E72")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "42")]
	public void LEENPAJEGPH()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E73 RID: 7795 RVA: 0x000B962C File Offset: 0x000B782C
	[Token(Token = "0x6001E73")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "43")]
	public void PMIBCENEDON()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E74 RID: 7796 RVA: 0x000B9644 File Offset: 0x000B7844
	[Token(Token = "0x6001E74")]
	[Address(RVA = "0xCF5880", Offset = "0xCF4C80", VA = "0x10CF5880", Slot = "44")]
	public void FKBACFPFDOK(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(2, 0, (TextureFormat)((ulong)0L), true)
				{
					name = "AO 1 - ComputeOcclusion",
					filterMode = (FilterMode)((ulong)1L),
					wrapMode = (TextureWrapMode)((ulong)0L),
					anisoLevel = 0,
					hideFlags = (HideFlags)((ulong)77L)
				};
				Color[] array = new Color[4];
				int num = 0;
				array[4] = num;
				int num2 = 0;
				array[0] = num2;
				int num3 = 0;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[4] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("[AmplifyOcclusion] Deferred Method requires a Deferred Shading path. Switching to Post Effect Method.");
	}

	// Token: 0x06001E75 RID: 7797 RVA: 0x000B971C File Offset: 0x000B791C
	[Token(Token = "0x6001E75")]
	[Address(RVA = "0xCF4EF0", Offset = "0xCF42F0", VA = "0x10CF4EF0", Slot = "45")]
	public void DCNBIKFEBOJ(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(5, 1, (TextureFormat)((ulong)6L), true)
				{
					name = "Custard",
					filterMode = (FilterMode)((ulong)0L),
					wrapMode = (TextureWrapMode)((ulong)0L),
					anisoLevel = 1,
					hideFlags = (HideFlags)((ulong)-18L)
				};
				Color[] array = new Color[2];
				int num = 0;
				array[4] = num;
				int num2 = 0;
				array[0] = num2;
				int num3 = 0;
				if (array.Length <= 8)
				{
					throw new IndexOutOfRangeException();
				}
				array[32] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("_Bloom");
	}

	// Token: 0x06001E76 RID: 7798 RVA: 0x000B97F4 File Offset: 0x000B79F4
	[Token(Token = "0x6001E76")]
	[Address(RVA = "0xCF6030", Offset = "0xCF5430", VA = "0x10CF6030", Slot = "46")]
	public bool NDJAANHIMAD()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E77 RID: 7799 RVA: 0x000B9818 File Offset: 0x000B7A18
	[Token(Token = "0x6001E77")]
	[Address(RVA = "0xCF4AE0", Offset = "0xCF3EE0", VA = "0x10CF4AE0", Slot = "47")]
	public bool AGFFNBNDGJG()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E78 RID: 7800 RVA: 0x000B983C File Offset: 0x000B7A3C
	[Token(Token = "0x6001E78")]
	[Address(RVA = "0xCF5B40", Offset = "0xCF4F40", VA = "0x10CF5B40", Slot = "48")]
	public bool GNGDBJPENOP()
	{
		return !this.DBFCEBFAMAF.<KCDIDAFBGFP>k__BackingField;
	}

	// Token: 0x06001E79 RID: 7801 RVA: 0x000B9860 File Offset: 0x000B7A60
	[Token(Token = "0x6001E79")]
	[Address(RVA = "0xCF60A0", Offset = "0xCF54A0", VA = "0x10CF60A0", Slot = "49")]
	public void NDJEAEKDONM(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(0, 1, (TextureFormat)((ulong)1L), true)
				{
					name = "_TimeX",
					filterMode = (FilterMode)((ulong)1L),
					wrapMode = (TextureWrapMode)((ulong)1L),
					anisoLevel = 0,
					hideFlags = (HideFlags)((ulong)-64L)
				};
				Color[] array = new Color[8];
				int num = 0;
				array[4] = num;
				int num2 = 0;
				array[0] = num2;
				int num3 = 0;
				if (array.Length <= 8)
				{
					throw new IndexOutOfRangeException();
				}
				array[32] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("_Red_B");
	}

	// Token: 0x06001E7A RID: 7802 RVA: 0x000B9938 File Offset: 0x000B7B38
	[Token(Token = "0x6001E7A")]
	[Address(RVA = "0xCEFAD0", Offset = "0xCEEED0", VA = "0x10CEFAD0", Slot = "7")]
	public override void BIOPDIPANOP()
	{
		this.ACIIKIBIMCK = (ulong)0L;
	}

	// Token: 0x06001E7B RID: 7803 RVA: 0x000B9950 File Offset: 0x000B7B50
	[Token(Token = "0x6001E7B")]
	[Address(RVA = "0xCF6360", Offset = "0xCF5760", VA = "0x10CF6360", Slot = "50")]
	public void OGIHIGMIMLD(Material GIBJMICCJGN)
	{
		bool flag;
		if (flag)
		{
			Texture2D aciikibimck = this.ACIIKIBIMCK;
			bool flag2;
			if (flag2)
			{
				this.ACIIKIBIMCK = new Texture2D(6, 1, (TextureFormat)((ulong)0L), false)
				{
					name = "Ambient Occlusion",
					filterMode = (FilterMode)((ulong)1L),
					wrapMode = (TextureWrapMode)((ulong)1L),
					anisoLevel = 0,
					hideFlags = (HideFlags)((ulong)92L)
				};
				Color[] array = new Color[0];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[0] = num2;
				int num3 = 0;
				if (array.Length <= 2)
				{
					throw new IndexOutOfRangeException();
				}
				array[8] = num3;
				this.ACIIKIBIMCK.SetPixels(array);
				this.ACIIKIBIMCK.Apply();
			}
		}
		GIBJMICCJGN.EnableKeyword("7");
	}

	// Token: 0x0400044A RID: 1098
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400044A")]
	private Texture2D ACIIKIBIMCK;

	// Token: 0x020000A2 RID: 162
	[Token(Token = "0x20000A2")]
	private static class HFIMKEFMDMO
	{
		// Token: 0x06001E7C RID: 7804 RVA: 0x000B9A28 File Offset: 0x000B7C28
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001E7C")]
		[Address(RVA = "0xD01040", Offset = "0xD00440", VA = "0x10D01040")]
		static HFIMKEFMDMO()
		{
		}

		// Token: 0x0400044B RID: 1099
		[Token(Token = "0x400044B")]
		internal static readonly int FHNNKFMGCAM = Shader.PropertyToID("_ChromaticAberration_Amount");

		// Token: 0x0400044C RID: 1100
		[Token(Token = "0x400044C")]
		internal static readonly int BCDCAMEMHGC = Shader.PropertyToID("_ChromaticAberration_Spectrum");
	}
}
