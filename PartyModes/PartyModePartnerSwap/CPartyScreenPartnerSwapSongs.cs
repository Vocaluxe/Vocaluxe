using VocaluxeLib.Menu;
using VocaluxeLib.Songs;

namespace VocaluxeLib.PartyModes.PartnerSwap
{
    class CPartyScreenPartnerSwapSongs : CMenuPartySongSelection
    {
        protected override int _ScreenVersion
        {
            get { return 1; }
        }

        private new CPartyModePartnerSwap _PartyMode;

        public override void Init()
        {
            base.Init();
            _PartyMode = (CPartyModePartnerSwap)base._PartyMode;
        }

        public override void OnShow()
        {
            Source = _PartyMode.GameData.SongSource;
            Sorting = _PartyMode.GameData.Sorting;
            Category = _PartyMode.GameData.CategoryIndex;
            Playlist = _PartyMode.GameData.PlaylistId;
            SongMode = _PartyMode.GameData.GameMode;
            NumMedleySongs = _PartyMode.GameData.NumMedleySongs;

            base.OnShow();
        }

        public override void Back()
        {
            _SaveConfig();
            _PartyMode.Back();
        }

        public override void Next()
        {
            _SaveConfig();
            _PartyMode.Next();
        }

        public override bool UpdateGame()
        {
            return true;
        }

        protected override void _SetAllowedOptions()
        {
            base._SetAllowedOptions();

            AllowedSongModes = new EGameMode[] { EGameMode.TR_GAMEMODE_NORMAL, EGameMode.TR_GAMEMODE_SHORTSONG, EGameMode.TR_GAMEMODE_MEDLEY };
        }

        protected override bool _IsSongUsable(CSong song)
        {
            if (SongMode == EGameMode.TR_GAMEMODE_MEDLEY)
            {
                return !song.IsDuet && song.IsGameModeAvailable(SongMode);
            }

            switch (_PartyMode.GetDuetOptions())
            {
                case EDuetOptions.NoDuets:
                    return !song.IsDuet;
                case EDuetOptions.Duets:
                    return song.IsDuet;
                default:
                    return true;
            }
        }

        private void _SaveConfig()
        {
            _PartyMode.GameData.SongSource = Source;
            _PartyMode.GameData.Sorting = Sorting;
            _PartyMode.GameData.CategoryIndex = Category;
            _PartyMode.GameData.PlaylistId = Playlist;
            _PartyMode.GameData.GameMode = SongMode;
            _PartyMode.GameData.NumMedleySongs = NumMedleySongs;
        }
    }
}