using DisneyMobile.CoreUnitySystems;

namespace MinigameFramework
{
	internal class MinigameFactory
	{
		internal static string GetInitialScene(EMinigameTypes _type)
		{
			string result = "";
			switch (_type)
			{
			case EMinigameTypes.BEAN_COUNTER:
				result = "mg_bc_LoadScene";
				break;
			case EMinigameTypes.ICE_FISHING:
				result = "mg_if_LoadScene";
				break;
			case EMinigameTypes.PUFFLE_ROUNDUP:
				result = "mg_pr_LoadScene";
				break;
			case EMinigameTypes.PIZZATRON:
				result = "mg_pt_LoadScene";
				break;
			case EMinigameTypes.SMOOTHIE_SMASH:
				result = "mg_ss_LoadScene";
				break;
			case EMinigameTypes.JETPACK_REBOOT:
				result = "mg_jr_LoadScene";
				break;
			case EMinigameTypes.SUSHI_DROP:
				result = "mg_sd_LoadScene";
				break;
			case EMinigameTypes.PUFFLE_RESCUE:
				result = "mg_pres_LoadScene";
				break;
			case EMinigameTypes.HYDRO_HOPPER:
				result = "mg_hh_LoadScene";
				break;
			case EMinigameTypes.SYSTEM_DEFENDER:
				result = "mg_sdef_LoadScene";
				break;
			case EMinigameTypes.AQUA_GRABBER:
				result = "mg_ag_LoadScene";
				break;
			case EMinigameTypes.CATCHIN_WAVES:
				result = "mg_cw_LoadScene";
				break;
			case EMinigameTypes.THIN_ICE:
				result = "mg_ti_LoadScene";
				break;
			case EMinigameTypes.PUFFLE_SCAPE:
				result = "mg_ps_LoadScene";
				break;
			case EMinigameTypes.CARD_JITSU:
				result = "mg_cj_LoadScene";
				break;
			case EMinigameTypes.DANCE_CONTEST:
				result = "mg_dc_LoadScene";
				break;
			case EMinigameTypes.CART_SURFER:
				result = "mg_cs_LoadScene";
				break;
			case EMinigameTypes.PUFFLE_LAUNCH:
				result = "mg_pl_LoadScene";
				break;
			case EMinigameTypes.SMOOTHIE_SMASH_CLASSIC:
				result = "mg_sc_LoadScene";
				break;
			case EMinigameTypes.ICE_FISHING_CLASSIC:
				result = "mg_ifc_LoadScene";
				break;
			default:
				Logger.LogWarning(_type, "Unhandled EMinigameType trying to get initial scene.");
				break;
			}
			return result;
		}
	}
}
