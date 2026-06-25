using System;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x02000004 RID: 4
[Token(Token = "0x2000004")]
public class AOE : MonoBehaviour
{
	// Token: 0x060000A1 RID: 161 RVA: 0x00008F5C File Offset: 0x0000715C
	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x2146A0", Offset = "0x213AA0", VA = "0x102146A0")]
	private void HDDNPPLHDLJ()
	{
		string tag;
		do
		{
			float fjecblmpmnh = this.FJECBLMPMNH;
			float deltaTime = Time.deltaTime;
			float fjecblmpmnh2;
			this.FJECBLMPMNH = fjecblmpmnh2;
			if (this.EBNFOMDBBNO)
			{
				goto IL_DA;
			}
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			RaycastHit[] array;
			if (array.Length <= 1)
			{
				goto IL_BF;
			}
			Transform transform;
			tag = transform.tag;
		}
		while (!string.Equals(tag, tag));
		while (!this.hasAuthority)
		{
		}
		throw new IndexOutOfRangeException();
		IL_BF:
		this.FJECBLMPMNH = 1548f;
		if (!this.repeatAttack)
		{
			this.EBNFOMDBBNO = true;
		}
		IL_DA:
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num2;
			this.JLPHCCFOAIH = num2;
			if (num2 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num3;
				if (num3 > eghigkikeel)
				{
					num3 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x000090E4 File Offset: 0x000072E4
	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x214AB0", Offset = "0x213EB0", VA = "0x10214AB0")]
	private void HPPCOBHICCM()
	{
		string tag;
		do
		{
			float fjecblmpmnh = this.FJECBLMPMNH;
			float deltaTime = Time.deltaTime;
			float fjecblmpmnh2;
			this.FJECBLMPMNH = fjecblmpmnh2;
			if (this.EBNFOMDBBNO)
			{
				goto IL_DA;
			}
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			RaycastHit[] array;
			if (array.Length <= 0)
			{
				goto IL_BF;
			}
			Transform transform;
			tag = transform.tag;
		}
		while (!string.Equals(tag, tag));
		while (!this.hasAuthority)
		{
		}
		throw new IndexOutOfRangeException();
		IL_BF:
		this.FJECBLMPMNH = 81f;
		if (!this.repeatAttack)
		{
			this.EBNFOMDBBNO = false;
		}
		IL_DA:
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num2;
			this.JLPHCCFOAIH = num2;
			if (num2 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num3;
				if (num3 > eghigkikeel)
				{
					num3 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00009264 File Offset: 0x00007464
	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x215450", Offset = "0x214850", VA = "0x10215450")]
	private void JBANGJOEFHC()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(true);
		if (componentsInChildren.Length > 0)
		{
			UnityEngine.Object.Destroy(componentsInChildren[0].gameObject);
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x000092D8 File Offset: 0x000074D8
	[Token(Token = "0x60000A4")]
	[Address(RVA = "0x215DF0", Offset = "0x2151F0", VA = "0x10215DF0")]
	private void MFBBDHKJPIP()
	{
		float fjecblmpmnh = this.FJECBLMPMNH;
		float deltaTime = Time.deltaTime;
		float fjecblmpmnh2;
		this.FJECBLMPMNH = fjecblmpmnh2;
		if (!this.EBNFOMDBBNO)
		{
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			int num2 = 0;
			int num3 = 0;
			RaycastHit[] array;
			int length = array.Length;
			if (num3 < length)
			{
				Transform transform;
				string tag = transform.tag;
				if (string.Equals(tag, tag) && this.hasAuthority)
				{
					throw new IndexOutOfRangeException();
				}
				num2++;
			}
			this.FJECBLMPMNH = 1665f;
			if (!this.repeatAttack)
			{
				this.EBNFOMDBBNO = false;
			}
		}
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num4;
			this.JLPHCCFOAIH = num4;
			if (num4 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num5;
				if (num5 > eghigkikeel)
				{
					num5 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x0000946C File Offset: 0x0000766C
	[Token(Token = "0x60000A5")]
	[Address(RVA = "0x2155B0", Offset = "0x2149B0", VA = "0x102155B0")]
	private void LBCJJLBBILI()
	{
		string tag;
		do
		{
			float fjecblmpmnh = this.FJECBLMPMNH;
			float deltaTime = Time.deltaTime;
			float fjecblmpmnh2;
			this.FJECBLMPMNH = fjecblmpmnh2;
			if (this.EBNFOMDBBNO)
			{
				goto IL_DA;
			}
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			RaycastHit[] array;
			if (array.Length <= 1)
			{
				goto IL_BF;
			}
			Transform transform;
			tag = transform.tag;
		}
		while (!string.Equals(tag, tag));
		while (!this.hasAuthority)
		{
		}
		throw new IndexOutOfRangeException();
		IL_BF:
		this.FJECBLMPMNH = 1206f;
		if (!this.repeatAttack)
		{
			this.EBNFOMDBBNO = false;
		}
		IL_DA:
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num2;
			this.JLPHCCFOAIH = num2;
			if (num2 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num3;
				if (num3 > eghigkikeel)
				{
					num3 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x000095F4 File Offset: 0x000077F4
	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x212FF0", Offset = "0x2123F0", VA = "0x10212FF0")]
	private void AIHKILKOHCM()
	{
		float fjecblmpmnh = this.FJECBLMPMNH;
		float deltaTime = Time.deltaTime;
		float fjecblmpmnh2;
		this.FJECBLMPMNH = fjecblmpmnh2;
		if (!this.EBNFOMDBBNO)
		{
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			int num2 = 0;
			int num3 = 0;
			RaycastHit[] array;
			int length = array.Length;
			if (num3 < length)
			{
				Transform transform;
				string tag = transform.tag;
				if (string.Equals(tag, tag) && this.hasAuthority)
				{
					throw new IndexOutOfRangeException();
				}
				num2++;
			}
			this.FJECBLMPMNH = 1046f;
			if (!this.repeatAttack)
			{
				this.EBNFOMDBBNO = true;
			}
		}
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num4;
			this.JLPHCCFOAIH = num4;
			if (num4 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num5;
				if (num5 > eghigkikeel)
				{
					num5 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00009788 File Offset: 0x00007988
	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x213850", Offset = "0x212C50", VA = "0x10213850")]
	private void Awake()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(true);
		int num = 0;
		int num2 = 0;
		int length = componentsInChildren.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject obj;
			UnityEngine.Object.Destroy(obj);
			num++;
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00009808 File Offset: 0x00007A08
	[Token(Token = "0x60000A8")]
	[Address(RVA = "0x216940", Offset = "0x215D40", VA = "0x10216940")]
	private void Update()
	{
		float fjecblmpmnh = this.FJECBLMPMNH;
		float deltaTime = Time.deltaTime;
		float fjecblmpmnh2;
		this.FJECBLMPMNH = fjecblmpmnh2;
		if (!this.EBNFOMDBBNO)
		{
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			int num2 = 0;
			int num3 = 0;
			RaycastHit[] array;
			int length = array.Length;
			if (num3 < length)
			{
				Transform transform;
				string tag = transform.tag;
				if (string.Equals(tag, tag) && this.hasAuthority)
				{
					throw new IndexOutOfRangeException();
				}
				num2++;
			}
			this.FJECBLMPMNH = 0f;
			if (!this.repeatAttack)
			{
				this.EBNFOMDBBNO = true;
			}
		}
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num4;
			this.JLPHCCFOAIH = num4;
			if (num4 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num5;
				if (num5 > eghigkikeel)
				{
					num5 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x0000999C File Offset: 0x00007B9C
	[Token(Token = "0x60000A9")]
	[Address(RVA = "0x216510", Offset = "0x215910", VA = "0x10216510")]
	private void PLMPGOFEIKD()
	{
		float fjecblmpmnh = this.FJECBLMPMNH;
		float deltaTime = Time.deltaTime;
		float fjecblmpmnh2;
		this.FJECBLMPMNH = fjecblmpmnh2;
		if (!this.EBNFOMDBBNO)
		{
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			int num2 = 0;
			int num3 = 0;
			RaycastHit[] array;
			int length = array.Length;
			if (num3 < length)
			{
				Transform transform;
				string tag = transform.tag;
				if (string.Equals(tag, tag) && this.hasAuthority)
				{
					throw new IndexOutOfRangeException();
				}
				num2++;
			}
			this.FJECBLMPMNH = 397f;
			if (!this.repeatAttack)
			{
				this.EBNFOMDBBNO = false;
			}
		}
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num4;
			this.JLPHCCFOAIH = num4;
			if (num4 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num5;
				if (num5 > eghigkikeel)
				{
					num5 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00009B30 File Offset: 0x00007D30
	[Token(Token = "0x60000AA")]
	[Address(RVA = "0x215B30", Offset = "0x214F30", VA = "0x10215B30")]
	private void MBFMDKANDDG()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(true);
		if (componentsInChildren.Length > 0)
		{
			UnityEngine.Object.Destroy(componentsInChildren[0].gameObject);
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00009BA4 File Offset: 0x00007DA4
	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x2159C0", Offset = "0x214DC0", VA = "0x102159C0")]
	private void LJAHGDHCIIC()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(true);
		if (componentsInChildren.Length > 1)
		{
			if (componentsInChildren.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			UnityEngine.Object.Destroy(componentsInChildren[1].gameObject);
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00009C24 File Offset: 0x00007E24
	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x216D60", Offset = "0x216160", VA = "0x10216D60")]
	public AOE()
	{
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00009C68 File Offset: 0x00007E68
	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x215020", Offset = "0x214420", VA = "0x10215020")]
	private void IKHEMDFOIHB()
	{
		float fjecblmpmnh = this.FJECBLMPMNH;
		float deltaTime = Time.deltaTime;
		float fjecblmpmnh2;
		this.FJECBLMPMNH = fjecblmpmnh2;
		if (!this.EBNFOMDBBNO)
		{
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			RaycastHit[] array;
			int length = array.Length;
			uint num2;
			if (num2 < (uint)length)
			{
				Transform transform;
				string tag = transform.tag;
				if (string.Equals(tag, tag) && this.hasAuthority)
				{
					throw new IndexOutOfRangeException();
				}
				num2 += (uint)1;
			}
			this.FJECBLMPMNH = 12f;
			if (!this.repeatAttack)
			{
				this.EBNFOMDBBNO = false;
			}
		}
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num3;
			this.JLPHCCFOAIH = num3;
			if (num3 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num4;
				if (num4 > eghigkikeel)
				{
					num4 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00009DF8 File Offset: 0x00007FF8
	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x216380", Offset = "0x215780", VA = "0x10216380")]
	private void PCLCHKEEDKN()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(true);
		int num = 0;
		int num2 = 0;
		int length = componentsInChildren.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject obj;
			UnityEngine.Object.Destroy(obj);
			num++;
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00009E78 File Offset: 0x00008078
	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x2139E0", Offset = "0x212DE0", VA = "0x102139E0")]
	private void BHMMCJKBJFC()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(false);
		int num = 0;
		int num2 = 0;
		int length = componentsInChildren.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject obj;
			UnityEngine.Object.Destroy(obj);
			num++;
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00009EF8 File Offset: 0x000080F8
	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x213CF0", Offset = "0x2130F0", VA = "0x10213CF0")]
	private void FELDIFINPON()
	{
		string tag;
		do
		{
			float fjecblmpmnh = this.FJECBLMPMNH;
			float deltaTime = Time.deltaTime;
			float fjecblmpmnh2;
			this.FJECBLMPMNH = fjecblmpmnh2;
			if (this.EBNFOMDBBNO)
			{
				goto IL_DA;
			}
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			RaycastHit[] array;
			if (array.Length <= 1)
			{
				goto IL_BF;
			}
			Transform transform;
			tag = transform.tag;
		}
		while (!string.Equals(tag, tag));
		while (!this.hasAuthority)
		{
		}
		throw new IndexOutOfRangeException();
		IL_BF:
		this.FJECBLMPMNH = 1961f;
		if (!this.repeatAttack)
		{
			this.EBNFOMDBBNO = true;
		}
		IL_DA:
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num2;
			this.JLPHCCFOAIH = num2;
			if (num2 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num3;
				if (num3 > eghigkikeel)
				{
					num3 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x0000A080 File Offset: 0x00008280
	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x214100", Offset = "0x213500", VA = "0x10214100")]
	private void FKKAMAJHLNG()
	{
		string tag;
		do
		{
			float fjecblmpmnh = this.FJECBLMPMNH;
			float deltaTime = Time.deltaTime;
			float fjecblmpmnh2;
			this.FJECBLMPMNH = fjecblmpmnh2;
			if (this.EBNFOMDBBNO)
			{
				goto IL_DA;
			}
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			RaycastHit[] array;
			if (array.Length <= 1)
			{
				goto IL_BF;
			}
			Transform transform;
			tag = transform.tag;
		}
		while (!string.Equals(tag, tag));
		while (!this.hasAuthority)
		{
		}
		throw new IndexOutOfRangeException();
		IL_BF:
		this.FJECBLMPMNH = 1085f;
		if (!this.repeatAttack)
		{
			this.EBNFOMDBBNO = true;
		}
		IL_DA:
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num2;
			this.JLPHCCFOAIH = num2;
			if (num2 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num3;
				if (num3 > eghigkikeel)
				{
					num3 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x0000A208 File Offset: 0x00008408
	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x214510", Offset = "0x213910", VA = "0x10214510")]
	private void GBKPMBMDKEG()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(true);
		int num = 0;
		int num2 = 0;
		int length = componentsInChildren.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			GameObject obj;
			UnityEngine.Object.Destroy(obj);
			num++;
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x0000A288 File Offset: 0x00008488
	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x214EB0", Offset = "0x2142B0", VA = "0x10214EB0")]
	private void IIPBFABCJLJ()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(true);
		if (componentsInChildren.Length > 1)
		{
			if (componentsInChildren.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			UnityEngine.Object.Destroy(componentsInChildren[1].gameObject);
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x0000A308 File Offset: 0x00008508
	[Token(Token = "0x60000B4")]
	[Address(RVA = "0x213420", Offset = "0x212820", VA = "0x10213420")]
	private void AOGOOHCJHEL()
	{
		float fjecblmpmnh = this.FJECBLMPMNH;
		float deltaTime = Time.deltaTime;
		float fjecblmpmnh2;
		this.FJECBLMPMNH = fjecblmpmnh2;
		if (!this.EBNFOMDBBNO)
		{
			float z = base.transform.position.z;
			float num = this.attackRadius;
			float z2 = base.transform.forward.z;
			int num2 = 0;
			int num3 = 0;
			RaycastHit[] array;
			int length = array.Length;
			if (num3 < length)
			{
				Transform transform;
				string tag = transform.tag;
				if (string.Equals(tag, tag) && this.hasAuthority)
				{
					throw new IndexOutOfRangeException();
				}
				num2++;
			}
			this.FJECBLMPMNH = 868f;
			if (!this.repeatAttack)
			{
				this.EBNFOMDBBNO = false;
			}
		}
		AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
		bool flag;
		if (flag)
		{
			float jlphccfoaih = this.JLPHCCFOAIH;
			float deltaTime2 = Time.deltaTime;
			float num4;
			this.JLPHCCFOAIH = num4;
			if (num4 >= deltaTime2)
			{
				AudioSource fnldjiefdmf2 = this.FNLDJIEFDMF;
				float volume = fnldjiefdmf2.volume;
				float deltaTime3 = Time.deltaTime;
				fnldjiefdmf2.volume = 0f;
				return;
			}
			if (this.smoothInAudio)
			{
				float volume2 = this.FNLDJIEFDMF.volume;
				float deltaTime4 = Time.deltaTime;
				float eghigkikeel = this.EGHIGKIKEEL;
				float num5;
				if (num5 > eghigkikeel)
				{
					num5 = eghigkikeel;
				}
				this.FNLDJIEFDMF.volume = 0f;
			}
		}
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x0000A49C File Offset: 0x0000869C
	[Token(Token = "0x60000B5")]
	[Address(RVA = "0x213B70", Offset = "0x212F70", VA = "0x10213B70")]
	private void DFPPOALODOH()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(false);
		if (componentsInChildren.Length > 1)
		{
			if (componentsInChildren.Length <= 1)
			{
				throw new IndexOutOfRangeException();
			}
			UnityEngine.Object.Destroy(componentsInChildren[1].gameObject);
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x0000A51C File Offset: 0x0000871C
	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x216220", Offset = "0x215620", VA = "0x10216220")]
	private void MPBKAFGPIHC()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(false);
		if (componentsInChildren.Length > 0)
		{
			UnityEngine.Object.Destroy(componentsInChildren[0].gameObject);
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x0000A590 File Offset: 0x00008790
	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x215C90", Offset = "0x215090", VA = "0x10215C90")]
	private void MCJKLLFPKJE()
	{
		GameObject gameObject = base.gameObject;
		Light[] componentsInChildren = base.GetComponentsInChildren<Light>(false);
		if (componentsInChildren.Length > 0)
		{
			UnityEngine.Object.Destroy(componentsInChildren[0].gameObject);
		}
		AudioSource component = base.GetComponent<AudioSource>();
		bool flag;
		if (flag)
		{
			AudioSource component2 = base.GetComponent<AudioSource>();
			this.FNLDJIEFDMF = component2;
			if (this.smoothInAudio)
			{
				float volume = component2.volume;
				AudioSource fnldjiefdmf = this.FNLDJIEFDMF;
			}
		}
	}

	// Token: 0x0400002A RID: 42
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400002A")]
	public bool smoothInAudio;

	// Token: 0x0400002B RID: 43
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002B")]
	private float EGHIGKIKEEL;

	// Token: 0x0400002C RID: 44
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400002C")]
	private float JLPHCCFOAIH;

	// Token: 0x0400002D RID: 45
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002D")]
	public int damage = (int)((ulong)50L);

	// Token: 0x0400002E RID: 46
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400002E")]
	public bool repeatAttack;

	// Token: 0x0400002F RID: 47
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002F")]
	public float attackRadius = 3f;

	// Token: 0x04000030 RID: 48
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000030")]
	public int DestroyAfterTimer = (int)((ulong)5L);

	// Token: 0x04000031 RID: 49
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000031")]
	public float attackTime = 0.1f;

	// Token: 0x04000032 RID: 50
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000032")]
	private float FJECBLMPMNH;

	// Token: 0x04000033 RID: 51
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000033")]
	[HideInInspector]
	public string enemyTag = "Ally";

	// Token: 0x04000034 RID: 52
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000034")]
	[HideInInspector]
	public bool hasAuthority;

	// Token: 0x04000035 RID: 53
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000035")]
	private AudioSource FNLDJIEFDMF;

	// Token: 0x04000036 RID: 54
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000036")]
	private bool EBNFOMDBBNO;
}
