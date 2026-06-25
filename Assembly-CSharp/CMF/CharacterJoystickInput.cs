using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000137 RID: 311
	[Token(Token = "0x2000137")]
	public class CharacterJoystickInput : CharacterInput
	{
		// Token: 0x060035CB RID: 13771 RVA: 0x00130C14 File Offset: 0x0012EE14
		[Token(Token = "0x60035CB")]
		[Address(RVA = "0xE17180", Offset = "0xE16580", VA = "0x10E17180", Slot = "8")]
		public virtual float IKKPOJHMDLI()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035CC RID: 13772 RVA: 0x00130C48 File Offset: 0x0012EE48
		[Token(Token = "0x60035CC")]
		[Address(RVA = "0xE14FA0", Offset = "0xE143A0", VA = "0x10E14FA0", Slot = "9")]
		public virtual float BDLEPPBOIAK()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035CD RID: 13773 RVA: 0x00130C7C File Offset: 0x0012EE7C
		[Token(Token = "0x60035CD")]
		[Address(RVA = "0xE18FE0", Offset = "0xE183E0", VA = "0x10E18FE0", Slot = "10")]
		public virtual float POGIGGLJMIA()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035CE RID: 13774 RVA: 0x00130CB0 File Offset: 0x0012EEB0
		[Token(Token = "0x60035CE")]
		[Address(RVA = "0xE16340", Offset = "0xE15740", VA = "0x10E16340", Slot = "11")]
		public virtual bool ELIDFOCPBNM()
		{
			return Input.GetKey((KeyCode)((ulong)-75L));
		}

		// Token: 0x060035CF RID: 13775 RVA: 0x00130CC8 File Offset: 0x0012EEC8
		[Token(Token = "0x60035CF")]
		[Address(RVA = "0xE16B90", Offset = "0xE15F90", VA = "0x10E16B90", Slot = "12")]
		public virtual float GJNKIHJMILG()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035D0 RID: 13776 RVA: 0x00130CFC File Offset: 0x0012EEFC
		[Token(Token = "0x60035D0")]
		[Address(RVA = "0xE15840", Offset = "0xE14C40", VA = "0x10E15840", Slot = "13")]
		public virtual float CNIAEJILIID()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035D1 RID: 13777 RVA: 0x00130D30 File Offset: 0x0012EF30
		[Token(Token = "0x60035D1")]
		[Address(RVA = "0xE17000", Offset = "0xE16400", VA = "0x10E17000", Slot = "14")]
		public virtual bool HHKHDFHPKCO()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035D2 RID: 13778 RVA: 0x00130D48 File Offset: 0x0012EF48
		[Token(Token = "0x60035D2")]
		[Address(RVA = "0xE15E30", Offset = "0xE15230", VA = "0x10E15E30", Slot = "15")]
		public virtual bool EFMDINLNKEC()
		{
			return Input.GetKey((KeyCode)((ulong)27L));
		}

		// Token: 0x060035D3 RID: 13779 RVA: 0x00130D60 File Offset: 0x0012EF60
		[Token(Token = "0x60035D3")]
		[Address(RVA = "0xE17AF0", Offset = "0xE16EF0", VA = "0x10E17AF0", Slot = "16")]
		public virtual float LLMOGGHFKLO()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035D4 RID: 13780 RVA: 0x00130D94 File Offset: 0x0012EF94
		[Token(Token = "0x60035D4")]
		[Address(RVA = "0xE16D60", Offset = "0xE16160", VA = "0x10E16D60", Slot = "5")]
		public override float GetVerticalMovementInput()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035D5 RID: 13781 RVA: 0x00130DC8 File Offset: 0x0012EFC8
		[Token(Token = "0x60035D5")]
		[Address(RVA = "0xE169C0", Offset = "0xE15DC0", VA = "0x10E169C0", Slot = "17")]
		public virtual bool GALNDMELEJN()
		{
			KeyCode key;
			return Input.GetKey(key);
		}

		// Token: 0x060035D6 RID: 13782 RVA: 0x00130DDC File Offset: 0x0012EFDC
		[Token(Token = "0x60035D6")]
		[Address(RVA = "0xE15A10", Offset = "0xE14E10", VA = "0x10E15A10", Slot = "18")]
		public virtual float DBLDJADIFHK()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035D7 RID: 13783 RVA: 0x00130E10 File Offset: 0x0012F010
		[Token(Token = "0x60035D7")]
		[Address(RVA = "0xE18F70", Offset = "0xE18370", VA = "0x10E18F70", Slot = "19")]
		public virtual bool PGNGBJFDKPP()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035D8 RID: 13784 RVA: 0x00130E28 File Offset: 0x0012F028
		[Token(Token = "0x60035D8")]
		[Address(RVA = "0xE14CC0", Offset = "0xE140C0", VA = "0x10E14CC0", Slot = "20")]
		public virtual float AMPKGPOMPHF()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035D9 RID: 13785 RVA: 0x00130E5C File Offset: 0x0012F05C
		[Token(Token = "0x60035D9")]
		[Address(RVA = "0xE18990", Offset = "0xE17D90", VA = "0x10E18990", Slot = "21")]
		public virtual float OGOKLIJJHIK()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035DA RID: 13786 RVA: 0x00130E90 File Offset: 0x0012F090
		[Token(Token = "0x60035DA")]
		[Address(RVA = "0xE18B00", Offset = "0xE17F00", VA = "0x10E18B00", Slot = "22")]
		public virtual float OLFDPBNHAAK()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035DB RID: 13787 RVA: 0x00130EC4 File Offset: 0x0012F0C4
		[Token(Token = "0x60035DB")]
		[Address(RVA = "0xE17C00", Offset = "0xE17000", VA = "0x10E17C00", Slot = "23")]
		public virtual bool LNAAINBNAGK()
		{
			return Input.GetKey((KeyCode)((ulong)-58L));
		}

		// Token: 0x060035DC RID: 13788 RVA: 0x00130EDC File Offset: 0x0012F0DC
		[Token(Token = "0x60035DC")]
		[Address(RVA = "0xE186F0", Offset = "0xE17AF0", VA = "0x10E186F0", Slot = "24")]
		public virtual float NJCOEIICOEA()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035DD RID: 13789 RVA: 0x00130F10 File Offset: 0x0012F110
		[Token(Token = "0x60035DD")]
		[Address(RVA = "0xE17360", Offset = "0xE16760", VA = "0x10E17360", Slot = "7")]
		public override bool IsSprintKeyPressed()
		{
			return Input.GetKey((KeyCode)((ulong)304L));
		}

		// Token: 0x060035DE RID: 13790 RVA: 0x00130F2C File Offset: 0x0012F12C
		[Token(Token = "0x60035DE")]
		[Address(RVA = "0xE15120", Offset = "0xE14520", VA = "0x10E15120", Slot = "25")]
		public virtual bool BFLCEIKNIKL()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x00130F44 File Offset: 0x0012F144
		[Token(Token = "0x60035DF")]
		[Address(RVA = "0xE14D80", Offset = "0xE14180", VA = "0x10E14D80", Slot = "26")]
		public virtual float ANPIIADNJLM()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035E0 RID: 13792 RVA: 0x00130F78 File Offset: 0x0012F178
		[Token(Token = "0x60035E0")]
		[Address(RVA = "0xE17C50", Offset = "0xE17050", VA = "0x10E17C50", Slot = "27")]
		public virtual float LOCPKJKPJIP()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035E1 RID: 13793 RVA: 0x00130FAC File Offset: 0x0012F1AC
		[Token(Token = "0x60035E1")]
		[Address(RVA = "0xE17970", Offset = "0xE16D70", VA = "0x10E17970", Slot = "28")]
		public virtual bool LEMDJIDPKMJ()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035E2 RID: 13794 RVA: 0x00130FC4 File Offset: 0x0012F1C4
		[Token(Token = "0x60035E2")]
		[Address(RVA = "0xE18420", Offset = "0xE17820", VA = "0x10E18420", Slot = "29")]
		public virtual bool MPAJBEBALHO()
		{
			KeyCode key;
			return Input.GetKey(key);
		}

		// Token: 0x060035E3 RID: 13795 RVA: 0x00130FD8 File Offset: 0x0012F1D8
		[Token(Token = "0x60035E3")]
		[Address(RVA = "0xE18AB0", Offset = "0xE17EB0", VA = "0x10E18AB0", Slot = "30")]
		public virtual bool OJPAPJAEJHN()
		{
			return Input.GetKey((KeyCode)((ulong)-56L));
		}

		// Token: 0x060035E4 RID: 13796 RVA: 0x00130FF0 File Offset: 0x0012F1F0
		[Token(Token = "0x60035E4")]
		[Address(RVA = "0xE17D10", Offset = "0xE17110", VA = "0x10E17D10", Slot = "31")]
		public virtual float LOHJFEOLEIK()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035E5 RID: 13797 RVA: 0x00131024 File Offset: 0x0012F224
		[Token(Token = "0x60035E5")]
		[Address(RVA = "0xE187B0", Offset = "0xE17BB0", VA = "0x10E187B0", Slot = "32")]
		public virtual bool NPHJCOPHJLO()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035E6 RID: 13798 RVA: 0x0013103C File Offset: 0x0012F23C
		[Token(Token = "0x60035E6")]
		[Address(RVA = "0xE163E0", Offset = "0xE157E0", VA = "0x10E163E0", Slot = "33")]
		public virtual float ENEEMKBECEG()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035E7 RID: 13799 RVA: 0x00131070 File Offset: 0x0012F270
		[Token(Token = "0x60035E7")]
		[Address(RVA = "0xE17700", Offset = "0xE16B00", VA = "0x10E17700", Slot = "34")]
		public virtual bool KEBHEPMFKFJ()
		{
			KeyCode key;
			return Input.GetKey(key);
		}

		// Token: 0x060035E8 RID: 13800 RVA: 0x00131084 File Offset: 0x0012F284
		[Token(Token = "0x60035E8")]
		[Address(RVA = "0xE16610", Offset = "0xE15A10", VA = "0x10E16610", Slot = "35")]
		public virtual float FKDENFEJOHE()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035E9 RID: 13801 RVA: 0x001310B8 File Offset: 0x0012F2B8
		[Token(Token = "0x60035E9")]
		[Address(RVA = "0xE17EE0", Offset = "0xE172E0", VA = "0x10E17EE0", Slot = "36")]
		public virtual float MBGEPMMDIFB()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x001310EC File Offset: 0x0012F2EC
		[Token(Token = "0x60035EA")]
		[Address(RVA = "0xE14960", Offset = "0xE13D60", VA = "0x10E14960", Slot = "37")]
		public virtual float ADDLBALIHIB()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x00131120 File Offset: 0x0012F320
		[Token(Token = "0x60035EB")]
		[Address(RVA = "0xE16500", Offset = "0xE15900", VA = "0x10E16500", Slot = "38")]
		public virtual bool ENJCALMPBFD()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x00131138 File Offset: 0x0012F338
		[Token(Token = "0x60035EC")]
		[Address(RVA = "0xE177F0", Offset = "0xE16BF0", VA = "0x10E177F0", Slot = "39")]
		public virtual float KLLNBPEOHCM()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x0013116C File Offset: 0x0012F36C
		[Token(Token = "0x60035ED")]
		[Address(RVA = "0xE17300", Offset = "0xE16700", VA = "0x10E17300", Slot = "6")]
		public override bool IsJumpKeyPressed()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x00131184 File Offset: 0x0012F384
		[Token(Token = "0x60035EE")]
		[Address(RVA = "0xE17BB0", Offset = "0xE16FB0", VA = "0x10E17BB0", Slot = "40")]
		public virtual bool LLOPLCJPBFL()
		{
			return Input.GetKey((KeyCode)((ulong)-103L));
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x0013119C File Offset: 0x0012F39C
		[Token(Token = "0x60035EF")]
		[Address(RVA = "0xE16FA0", Offset = "0xE163A0", VA = "0x10E16FA0", Slot = "41")]
		public virtual bool HHHCKOEEFFD()
		{
			return Input.GetKey((KeyCode)((ulong)-81L));
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x001311B4 File Offset: 0x0012F3B4
		[Token(Token = "0x60035F0")]
		[Address(RVA = "0xE188D0", Offset = "0xE17CD0", VA = "0x10E188D0", Slot = "42")]
		public virtual float OFDNLMGGMAJ()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x001311E8 File Offset: 0x0012F3E8
		[Token(Token = "0x60035F1")]
		[Address(RVA = "0xE18C80", Offset = "0xE18080", VA = "0x10E18C80", Slot = "43")]
		public virtual bool OOHNJBEMIEJ()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x00131200 File Offset: 0x0012F400
		[Token(Token = "0x60035F2")]
		[Address(RVA = "0xE18A50", Offset = "0xE17E50", VA = "0x10E18A50", Slot = "44")]
		public virtual bool OJGOJINDGHP()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x00131218 File Offset: 0x0012F418
		[Token(Token = "0x60035F3")]
		[Address(RVA = "0xE14AE0", Offset = "0xE13EE0", VA = "0x10E14AE0", Slot = "45")]
		public virtual float AFAMNMIKOFA()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x0013124C File Offset: 0x0012F44C
		[Token(Token = "0x60035F4")]
		[Address(RVA = "0xE17FA0", Offset = "0xE173A0", VA = "0x10E17FA0", Slot = "46")]
		public virtual bool MCLCDKDBMMN()
		{
			return Input.GetKey((KeyCode)((ulong)12L));
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x00131264 File Offset: 0x0012F464
		[Token(Token = "0x60035F5")]
		[Address(RVA = "0xE14900", Offset = "0xE13D00", VA = "0x10E14900", Slot = "47")]
		public virtual bool ACOLBAJPOIC()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x0013127C File Offset: 0x0012F47C
		[Token(Token = "0x60035F6")]
		[Address(RVA = "0xE18DA0", Offset = "0xE181A0", VA = "0x10E18DA0", Slot = "48")]
		public virtual bool PAMMEKOILHG()
		{
			return Input.GetKey((KeyCode)((ulong)167L));
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x00131298 File Offset: 0x0012F498
		[Token(Token = "0x60035F7")]
		[Address(RVA = "0xE16230", Offset = "0xE15630", VA = "0x10E16230", Slot = "49")]
		public virtual bool EKMEGCIOIKC()
		{
			return Input.GetKey((KeyCode)((ulong)53L));
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x001312B0 File Offset: 0x0012F4B0
		[Token(Token = "0x60035F8")]
		[Address(RVA = "0xE14E40", Offset = "0xE14240", VA = "0x10E14E40", Slot = "50")]
		public virtual bool APDABAGEDDK()
		{
			return Input.GetKey((KeyCode)((ulong)92L));
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x001312C8 File Offset: 0x0012F4C8
		[Token(Token = "0x60035F9")]
		[Address(RVA = "0xE18DF0", Offset = "0xE181F0", VA = "0x10E18DF0", Slot = "51")]
		public virtual float PCKHJNJMMJH()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x001312FC File Offset: 0x0012F4FC
		[Token(Token = "0x60035FA")]
		[Address(RVA = "0xE17520", Offset = "0xE16920", VA = "0x10E17520", Slot = "52")]
		public virtual float JOKLALHNILL()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x00131330 File Offset: 0x0012F530
		[Token(Token = "0x60035FB")]
		[Address(RVA = "0xE16000", Offset = "0xE15400", VA = "0x10E16000", Slot = "53")]
		public virtual float EGHKJMMGNAG()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x00131364 File Offset: 0x0012F564
		[Token(Token = "0x60035FC")]
		[Address(RVA = "0xE16E20", Offset = "0xE16220", VA = "0x10E16E20", Slot = "54")]
		public virtual bool HCPDKNEGONK()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x0013137C File Offset: 0x0012F57C
		[Token(Token = "0x60035FD")]
		[Address(RVA = "0xE15180", Offset = "0xE14580", VA = "0x10E15180", Slot = "55")]
		public virtual float BGFGDBAGFFL()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x001313B0 File Offset: 0x0012F5B0
		[Token(Token = "0x60035FE")]
		[Address(RVA = "0xE185F0", Offset = "0xE179F0", VA = "0x10E185F0", Slot = "56")]
		public virtual bool NCKMLEPIGJP()
		{
			KeyCode key;
			return Input.GetKey(key);
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x001313C4 File Offset: 0x0012F5C4
		[Token(Token = "0x60035FF")]
		[Address(RVA = "0xE18BC0", Offset = "0xE17FC0", VA = "0x10E18BC0", Slot = "57")]
		public virtual float OLKMGIHCKEE()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x001313F8 File Offset: 0x0012F5F8
		[Token(Token = "0x6003600")]
		[Address(RVA = "0xE15950", Offset = "0xE14D50", VA = "0x10E15950", Slot = "58")]
		public virtual float DAMLBKMBPHK()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x0013142C File Offset: 0x0012F62C
		[Token(Token = "0x6003601")]
		[Address(RVA = "0xE18640", Offset = "0xE17A40", VA = "0x10E18640", Slot = "59")]
		public virtual bool NGIBAGAKNCI()
		{
			return Input.GetKey((KeyCode)((ulong)104L));
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x00131444 File Offset: 0x0012F644
		[Token(Token = "0x6003602")]
		[Address(RVA = "0xE166D0", Offset = "0xE15AD0", VA = "0x10E166D0", Slot = "60")]
		public virtual float FLMMNNLGCNH()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x00131478 File Offset: 0x0012F678
		[Token(Token = "0x6003603")]
		[Address(RVA = "0xE17640", Offset = "0xE16A40", VA = "0x10E17640", Slot = "61")]
		public virtual float KBIDPIMHCEO()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x001314AC File Offset: 0x0012F6AC
		[Token(Token = "0x6003604")]
		[Address(RVA = "0xE153C0", Offset = "0xE147C0", VA = "0x10E153C0", Slot = "62")]
		public virtual float BNMFDLNJNDB()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x001314E0 File Offset: 0x0012F6E0
		[Token(Token = "0x6003605")]
		[Address(RVA = "0xE18470", Offset = "0xE17870", VA = "0x10E18470", Slot = "63")]
		public virtual float MPKKMIKEHCI()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x00131514 File Offset: 0x0012F714
		[Token(Token = "0x6003606")]
		[Address(RVA = "0xE15480", Offset = "0xE14880", VA = "0x10E15480", Slot = "64")]
		public virtual float CADOOLKJFAA()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x00131548 File Offset: 0x0012F748
		[Token(Token = "0x6003607")]
		[Address(RVA = "0xE14780", Offset = "0xE13B80", VA = "0x10E14780", Slot = "65")]
		public virtual float ACJIFHDKPCA()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x0013157C File Offset: 0x0012F77C
		[Token(Token = "0x6003608")]
		[Address(RVA = "0xE161E0", Offset = "0xE155E0", VA = "0x10E161E0", Slot = "66")]
		public virtual bool EJNNPFDILJC()
		{
			return Input.GetKey((KeyCode)((ulong)-25L));
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x00131594 File Offset: 0x0012F794
		[Token(Token = "0x6003609")]
		[Address(RVA = "0xE15540", Offset = "0xE14940", VA = "0x10E15540", Slot = "67")]
		public virtual float CAKEMNHPFCK()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x001315C8 File Offset: 0x0012F7C8
		[Token(Token = "0x600360A")]
		[Address(RVA = "0xE156C0", Offset = "0xE14AC0", VA = "0x10E156C0", Slot = "68")]
		public virtual bool CKHAHLCCBLD()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x001315E0 File Offset: 0x0012F7E0
		[Token(Token = "0x600360B")]
		[Address(RVA = "0xE16840", Offset = "0xE15C40", VA = "0x10E16840", Slot = "69")]
		public virtual float FPGBDEONFPG()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x00131614 File Offset: 0x0012F814
		[Token(Token = "0x600360C")]
		[Address(RVA = "0xE16CA0", Offset = "0xE160A0", VA = "0x10E16CA0", Slot = "4")]
		public override float GetHorizontalMovementInput()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x00131648 File Offset: 0x0012F848
		[Token(Token = "0x600360D")]
		[Address(RVA = "0xE14F50", Offset = "0xE14350", VA = "0x10E14F50", Slot = "70")]
		public virtual bool BBFODJMIPGF()
		{
			return Input.GetKey((KeyCode)((ulong)7L));
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x00131660 File Offset: 0x0012F860
		[Token(Token = "0x600360E")]
		[Address(RVA = "0xE18060", Offset = "0xE17460", VA = "0x10E18060", Slot = "71")]
		public virtual float MGEPECLLDBC()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x00131694 File Offset: 0x0012F894
		[Token(Token = "0x600360F")]
		[Address(RVA = "0xE17A90", Offset = "0xE16E90", VA = "0x10E17A90", Slot = "72")]
		public virtual bool LLEANKCCOBC()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x001316AC File Offset: 0x0012F8AC
		[Token(Token = "0x6003610")]
		[Address(RVA = "0xE14730", Offset = "0xE13B30", VA = "0x10E14730", Slot = "73")]
		public virtual bool ACIOAHEKJPF()
		{
			return Input.GetKey((KeyCode)((ulong)2L));
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x001316C4 File Offset: 0x0012F8C4
		[Token(Token = "0x6003611")]
		[Address(RVA = "0xE14BA0", Offset = "0xE13FA0", VA = "0x10E14BA0", Slot = "74")]
		public virtual float AFIOHICCFPE()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003612 RID: 13842 RVA: 0x001316F8 File Offset: 0x0012F8F8
		[Token(Token = "0x6003612")]
		[Address(RVA = "0xE160C0", Offset = "0xE154C0", VA = "0x10E160C0", Slot = "75")]
		public virtual float EHLDBLLFNOG()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003613 RID: 13843 RVA: 0x0013172C File Offset: 0x0012F92C
		[Token(Token = "0x6003613")]
		[Address(RVA = "0xE15900", Offset = "0xE14D00", VA = "0x10E15900", Slot = "76")]
		public virtual bool COBMKLHNADA()
		{
			return Input.GetKey((KeyCode)((ulong)68L));
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x00131744 File Offset: 0x0012F944
		[Token(Token = "0x6003614")]
		[Address(RVA = "0xE165C0", Offset = "0xE159C0", VA = "0x10E165C0", Slot = "77")]
		public virtual bool FFFOGBEENJH()
		{
			return Input.GetKey((KeyCode)((ulong)85L));
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x0013175C File Offset: 0x0012F95C
		[Token(Token = "0x6003615")]
		[Address(RVA = "0xE18360", Offset = "0xE17760", VA = "0x10E18360", Slot = "78")]
		public virtual bool MNKDDINACHP()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x00131774 File Offset: 0x0012F974
		[Token(Token = "0x6003616")]
		[Address(RVA = "0xE14E90", Offset = "0xE14290", VA = "0x10E14E90", Slot = "79")]
		public virtual float BAEPGAHAKKI()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x001317A8 File Offset: 0x0012F9A8
		[Token(Token = "0x6003617")]
		[Address(RVA = "0xE179D0", Offset = "0xE16DD0", VA = "0x10E179D0", Slot = "80")]
		public virtual float LGCFOKFLJHF()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003618 RID: 13848 RVA: 0x001317DC File Offset: 0x0012F9DC
		[Token(Token = "0x6003618")]
		[Address(RVA = "0xE15AD0", Offset = "0xE14ED0", VA = "0x10E15AD0", Slot = "81")]
		public virtual float DBOIHONJHGA()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x00131810 File Offset: 0x0012FA10
		[Token(Token = "0x6003619")]
		[Address(RVA = "0xE16E80", Offset = "0xE16280", VA = "0x10E16E80", Slot = "82")]
		public virtual bool HGECDMAJMIP()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x00131828 File Offset: 0x0012FA28
		[Token(Token = "0x600361A")]
		[Address(RVA = "0xE15BF0", Offset = "0xE14FF0", VA = "0x10E15BF0", Slot = "83")]
		public virtual float DKKLOEJMAJD()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x0013185C File Offset: 0x0012FA5C
		[Token(Token = "0x600361B")]
		[Address(RVA = "0xE15720", Offset = "0xE14B20", VA = "0x10E15720", Slot = "84")]
		public virtual float CMBKANCNKLG()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x00131890 File Offset: 0x0012FA90
		[Token(Token = "0x600361C")]
		[Address(RVA = "0xE18530", Offset = "0xE17930", VA = "0x10E18530", Slot = "85")]
		public virtual float NAGCJIOJCGL()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x001318C4 File Offset: 0x0012FAC4
		[Token(Token = "0x600361D")]
		[Address(RVA = "0xE173B0", Offset = "0xE167B0", VA = "0x10E173B0", Slot = "86")]
		public virtual bool JCGGFPOCCIM()
		{
			KeyCode key;
			return Input.GetKey(key);
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x001318D8 File Offset: 0x0012FAD8
		[Token(Token = "0x600361E")]
		[Address(RVA = "0xE16280", Offset = "0xE15680", VA = "0x10E16280", Slot = "87")]
		public virtual float ELFODPLCKGE()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x0013190C File Offset: 0x0012FB0C
		[Token(Token = "0x600361F")]
		[Address(RVA = "0xE177A0", Offset = "0xE16BA0", VA = "0x10E177A0", Slot = "88")]
		public virtual bool KLFPBKJNMFO()
		{
			return Input.GetKey((KeyCode)((ulong)-84L));
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x00131924 File Offset: 0x0012FB24
		[Token(Token = "0x6003620")]
		[Address(RVA = "0xE16AD0", Offset = "0xE15ED0", VA = "0x10E16AD0", Slot = "89")]
		public virtual float GFHCBELFDFF()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x00131958 File Offset: 0x0012FB58
		[Token(Token = "0x6003621")]
		[Address(RVA = "0xE15600", Offset = "0xE14A00", VA = "0x10E15600", Slot = "90")]
		public virtual bool CDDCLNOLCFE()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x00131970 File Offset: 0x0012FB70
		[Token(Token = "0x6003622")]
		[Address(RVA = "0xE16A70", Offset = "0xE15E70", VA = "0x10E16A70", Slot = "91")]
		public virtual bool GDIKOEKELAG()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x00131988 File Offset: 0x0012FB88
		[Token(Token = "0x6003623")]
		[Address(RVA = "0xE190A0", Offset = "0xE184A0", VA = "0x10E190A0")]
		public CharacterJoystickInput()
		{
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x001319CC File Offset: 0x0012FBCC
		[Token(Token = "0x6003624")]
		[Address(RVA = "0xE15360", Offset = "0xE14760", VA = "0x10E15360", Slot = "92")]
		public virtual bool BLFJDOHAGCH()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x001319E4 File Offset: 0x0012FBE4
		[Token(Token = "0x6003625")]
		[Address(RVA = "0xE16390", Offset = "0xE15790", VA = "0x10E16390", Slot = "93")]
		public virtual bool ELKFKOAIJPE()
		{
			return Input.GetKey((KeyCode)((ulong)92L));
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x001319FC File Offset: 0x0012FBFC
		[Token(Token = "0x6003626")]
		[Address(RVA = "0xE157E0", Offset = "0xE14BE0", VA = "0x10E157E0", Slot = "94")]
		public virtual bool CNADOGCJBAL()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x00131A14 File Offset: 0x0012FC14
		[Token(Token = "0x6003627")]
		[Address(RVA = "0xE15D70", Offset = "0xE15170", VA = "0x10E15D70", Slot = "95")]
		public virtual float ECMNCGELLIH()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x00131A48 File Offset: 0x0012FC48
		[Token(Token = "0x6003628")]
		[Address(RVA = "0xE18690", Offset = "0xE17A90", VA = "0x10E18690", Slot = "96")]
		public virtual bool NIKHJOENPKM()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x00131A60 File Offset: 0x0012FC60
		[Token(Token = "0x6003629")]
		[Address(RVA = "0xE15E80", Offset = "0xE15280", VA = "0x10E15E80", Slot = "97")]
		public virtual float EFMMDDDDBGD()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x00131A94 File Offset: 0x0012FC94
		[Token(Token = "0x600362A")]
		[Address(RVA = "0xE15060", Offset = "0xE14460", VA = "0x10E15060", Slot = "98")]
		public virtual float BECEGFNABHB()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x00131AC8 File Offset: 0x0012FCC8
		[Token(Token = "0x600362B")]
		[Address(RVA = "0xE175E0", Offset = "0xE169E0", VA = "0x10E175E0", Slot = "99")]
		public virtual bool JPBDCLFDMGB()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x00131AE0 File Offset: 0x0012FCE0
		[Token(Token = "0x600362C")]
		[Address(RVA = "0xE15660", Offset = "0xE14A60", VA = "0x10E15660", Slot = "100")]
		public virtual bool CILGPKBLMCA()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x00131AF8 File Offset: 0x0012FCF8
		[Token(Token = "0x600362D")]
		[Address(RVA = "0xE15F40", Offset = "0xE15340", VA = "0x10E15F40", Slot = "101")]
		public virtual float EGHKHEMGGKE()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x00131B2C File Offset: 0x0012FD2C
		[Token(Token = "0x600362E")]
		[Address(RVA = "0xE14840", Offset = "0xE13C40", VA = "0x10E14840", Slot = "102")]
		public virtual float ACJPPNDAALF()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x00131B60 File Offset: 0x0012FD60
		[Token(Token = "0x600362F")]
		[Address(RVA = "0xE16900", Offset = "0xE15D00", VA = "0x10E16900", Slot = "103")]
		public virtual float FPMBECFMIIE()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x00131B94 File Offset: 0x0012FD94
		[Token(Token = "0x6003630")]
		[Address(RVA = "0xE16790", Offset = "0xE15B90", VA = "0x10E16790", Slot = "104")]
		public virtual bool FMLHGCICJMF()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x00131BAC File Offset: 0x0012FDAC
		[Token(Token = "0x6003631")]
		[Address(RVA = "0xE18810", Offset = "0xE17C10", VA = "0x10E18810", Slot = "105")]
		public virtual float OACHHLEHAHJ()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x00131BE0 File Offset: 0x0012FDE0
		[Token(Token = "0x6003632")]
		[Address(RVA = "0xE14A20", Offset = "0xE13E20", VA = "0x10E14A20", Slot = "106")]
		public virtual float ADGABPNGDJB()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x00131C14 File Offset: 0x0012FE14
		[Token(Token = "0x6003633")]
		[Address(RVA = "0xE18120", Offset = "0xE17520", VA = "0x10E18120", Slot = "107")]
		public virtual float MHFJAHDCCEN()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x00131C48 File Offset: 0x0012FE48
		[Token(Token = "0x6003634")]
		[Address(RVA = "0xE18CE0", Offset = "0xE180E0", VA = "0x10E18CE0", Slot = "108")]
		public virtual float PADEBGILAKC()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x00131C7C File Offset: 0x0012FE7C
		[Token(Token = "0x6003635")]
		[Address(RVA = "0xE17750", Offset = "0xE16B50", VA = "0x10E17750", Slot = "109")]
		public virtual bool KJAAMLMIFGK()
		{
			return Input.GetKey((KeyCode)((ulong)133L));
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x00131C98 File Offset: 0x0012FE98
		[Token(Token = "0x6003636")]
		[Address(RVA = "0xE178B0", Offset = "0xE16CB0", VA = "0x10E178B0", Slot = "110")]
		public virtual float LANHLOCBMKE()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x00131CCC File Offset: 0x0012FECC
		[Token(Token = "0x6003637")]
		[Address(RVA = "0xE17240", Offset = "0xE16640", VA = "0x10E17240", Slot = "111")]
		public virtual float ILBJCOKIIJA()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x00131D00 File Offset: 0x0012FF00
		[Token(Token = "0x6003638")]
		[Address(RVA = "0xE182A0", Offset = "0xE176A0", VA = "0x10E182A0", Slot = "112")]
		public virtual float MNGHICGIHEI()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x00131D34 File Offset: 0x0012FF34
		[Token(Token = "0x6003639")]
		[Address(RVA = "0xE17060", Offset = "0xE16460", VA = "0x10E17060", Slot = "113")]
		public virtual bool HKIBIDJPBNP()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x00131D4C File Offset: 0x0012FF4C
		[Token(Token = "0x600363A")]
		[Address(RVA = "0xE15240", Offset = "0xE14640", VA = "0x10E15240", Slot = "114")]
		public virtual bool BGPDEEFNHML()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x00131D64 File Offset: 0x0012FF64
		[Token(Token = "0x600363B")]
		[Address(RVA = "0xE17460", Offset = "0xE16860", VA = "0x10E17460", Slot = "115")]
		public virtual float JGJKCJHKBJJ()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x00131D98 File Offset: 0x0012FF98
		[Token(Token = "0x600363C")]
		[Address(RVA = "0xE17DD0", Offset = "0xE171D0", VA = "0x10E17DD0", Slot = "116")]
		public virtual float LPPHKIGCDMD()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x00131DCC File Offset: 0x0012FFCC
		[Token(Token = "0x600363D")]
		[Address(RVA = "0xE16A10", Offset = "0xE15E10", VA = "0x10E16A10", Slot = "117")]
		public virtual bool GBHHIJOJPPN()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x00131DE4 File Offset: 0x0012FFE4
		[Token(Token = "0x600363E")]
		[Address(RVA = "0xE15B90", Offset = "0xE14F90", VA = "0x10E15B90", Slot = "118")]
		public virtual bool DKDEDHHLOMH()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x00131DFC File Offset: 0x0012FFFC
		[Token(Token = "0x600363F")]
		[Address(RVA = "0xE17E90", Offset = "0xE17290", VA = "0x10E17E90", Slot = "119")]
		public virtual bool LPPJKOJNICF()
		{
			return Input.GetKey((KeyCode)((ulong)-121L));
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x00131E14 File Offset: 0x00130014
		[Token(Token = "0x6003640")]
		[Address(RVA = "0xE16180", Offset = "0xE15580", VA = "0x10E16180", Slot = "120")]
		public virtual bool EJKOLGGNIDA()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x00131E2C File Offset: 0x0013002C
		[Token(Token = "0x6003641")]
		[Address(RVA = "0xE16C50", Offset = "0xE16050", VA = "0x10E16C50", Slot = "121")]
		public virtual bool GKONKHBHGBE()
		{
			return Input.GetKey((KeyCode)((ulong)168L));
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x00131E48 File Offset: 0x00130048
		[Token(Token = "0x6003642")]
		[Address(RVA = "0xE164A0", Offset = "0xE158A0", VA = "0x10E164A0", Slot = "122")]
		public virtual bool ENGDIKJJODN()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x00131E60 File Offset: 0x00130060
		[Token(Token = "0x6003643")]
		[Address(RVA = "0xE152A0", Offset = "0xE146A0", VA = "0x10E152A0", Slot = "123")]
		public virtual float BKEIAHPLJDJ()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x00131E94 File Offset: 0x00130094
		[Token(Token = "0x6003644")]
		[Address(RVA = "0xE167F0", Offset = "0xE15BF0", VA = "0x10E167F0", Slot = "124")]
		public virtual bool FOHOEEDECKH()
		{
			return Input.GetKey((KeyCode)((ulong)-33L));
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x00131EAC File Offset: 0x001300AC
		[Token(Token = "0x6003645")]
		[Address(RVA = "0xE18000", Offset = "0xE17400", VA = "0x10E18000", Slot = "125")]
		public virtual bool MEFBKPGKOJJ()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x00131EC4 File Offset: 0x001300C4
		[Token(Token = "0x6003646")]
		[Address(RVA = "0xE183C0", Offset = "0xE177C0", VA = "0x10E183C0", Slot = "126")]
		public virtual bool MOMFPJJJEAL()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x00131EDC File Offset: 0x001300DC
		[Token(Token = "0x6003647")]
		[Address(RVA = "0xE181E0", Offset = "0xE175E0", VA = "0x10E181E0", Slot = "127")]
		public virtual float MLAPCNMLBCB()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x00131F10 File Offset: 0x00130110
		[Token(Token = "0x6003648")]
		[Address(RVA = "0xE17400", Offset = "0xE16800", VA = "0x10E17400", Slot = "128")]
		public virtual bool JEKAOPLMDIC()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x00131F28 File Offset: 0x00130128
		[Token(Token = "0x6003649")]
		[Address(RVA = "0xE16560", Offset = "0xE15960", VA = "0x10E16560", Slot = "129")]
		public virtual bool FDHPGDEBMLK()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x00131F40 File Offset: 0x00130140
		[Token(Token = "0x600364A")]
		[Address(RVA = "0xE18EB0", Offset = "0xE182B0", VA = "0x10E18EB0", Slot = "130")]
		public virtual float PFBIEGFHKKL()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x00131F74 File Offset: 0x00130174
		[Token(Token = "0x600364B")]
		[Address(RVA = "0xE15CB0", Offset = "0xE150B0", VA = "0x10E15CB0", Slot = "131")]
		public virtual float DONDNCKPEFA()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x00131FA8 File Offset: 0x001301A8
		[Token(Token = "0x600364C")]
		[Address(RVA = "0xE170C0", Offset = "0xE164C0", VA = "0x10E170C0", Slot = "132")]
		public virtual float HMPDBCEJFDB()
		{
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x00131FDC File Offset: 0x001301DC
		[Token(Token = "0x600364D")]
		[Address(RVA = "0xE14C60", Offset = "0xE14060", VA = "0x10E14C60", Slot = "133")]
		public virtual bool AIDJMNCLMJC()
		{
			return Input.GetKey(this.jumpKey);
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x00131FF4 File Offset: 0x001301F4
		[Token(Token = "0x600364E")]
		[Address(RVA = "0xE16EE0", Offset = "0xE162E0", VA = "0x10E16EE0", Slot = "134")]
		public virtual float HGPHNNKIHPP()
		{
			string axis = this.verticalInputAxis;
			if (!this.useRawInput)
			{
				float axis2 = Input.GetAxis(axis);
			}
			float axisRaw = Input.GetAxisRaw(axis);
			return this.deadZoneThreshold;
		}

		// Token: 0x040008CD RID: 2253
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008CD")]
		public string horizontalInputAxis = "Horizontal";

		// Token: 0x040008CE RID: 2254
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008CE")]
		public string verticalInputAxis = "Vertical";

		// Token: 0x040008CF RID: 2255
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008CF")]
		public KeyCode jumpKey = (KeyCode)((ulong)350L);

		// Token: 0x040008D0 RID: 2256
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008D0")]
		public bool useRawInput = true;

		// Token: 0x040008D1 RID: 2257
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008D1")]
		public float deadZoneThreshold = 0.2f;
	}
}
