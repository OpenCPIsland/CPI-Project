using MinigameFramework;

public class mg_pr_Resources : MinigameResources<mg_pr_EResourceList>
{
	protected override string Bundle
	{
		get
		{
			return "classicminigames/mg-puffleroundup.sa.unity3d.txt";
		}
	}

	public override void LoadResources()
	{
		LoadResource("PuffleRoundup/mg_pr_pf_TitleBG", mg_pr_EResourceList.TITLE_ASSET_BACKGROUND);
		LoadResource("PuffleRoundup/mg_pr_pf_GameBG", mg_pr_EResourceList.GAME_ASSET_BACKGROUND);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_black", mg_pr_EResourceList.GAME_ASSET_PUFFLE_BLACK);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_blue", mg_pr_EResourceList.GAME_ASSET_PUFFLE_BLUE);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_brown", mg_pr_EResourceList.GAME_ASSET_PUFFLE_BROWN);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_green", mg_pr_EResourceList.GAME_ASSET_PUFFLE_GREEN);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_orange", mg_pr_EResourceList.GAME_ASSET_PUFFLE_ORANGE);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_pink", mg_pr_EResourceList.GAME_ASSET_PUFFLE_PINK);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_purple", mg_pr_EResourceList.GAME_ASSET_PUFFLE_PURPLE);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_red", mg_pr_EResourceList.GAME_ASSET_PUFFLE_RED);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_white", mg_pr_EResourceList.GAME_ASSET_PUFFLE_WHITE);
		LoadResource("PuffleRoundup/mg_pr_pf_puffle_yellow", mg_pr_EResourceList.GAME_ASSET_PUFFLE_YELLOW);
		LoadResource("PuffleRoundup/mg_pr_pf_rock1", mg_pr_EResourceList.GAME_ASSET_OBSTICLE_ROCK1);
		LoadResource("PuffleRoundup/mg_pr_pf_rock2", mg_pr_EResourceList.GAME_ASSET_OBSTICLE_ROCK2);
		LoadResource("PuffleRoundup/mg_pr_pf_stump", mg_pr_EResourceList.GAME_ASSET_OBSTICLE_STUMP);
	}
}
