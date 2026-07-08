namespace VeganShooter.Game
{
    public static class MatchSettings
    {
        public const int PlayersPerTeam = 3;
        public const int MaxPlayers = PlayersPerTeam * 2;
        public const int HerdsPerMap = 2;
        public const int AnimalsPerHerd = 5;
        public const int RoundsToWin = 7;
        public const float RoundTime = 180f;
        public const float BuyPhaseTime = 15f;
        public const float WarmupTime = 20f;
        public const float RescueInteractTime = 3f;
        public const float AnimalMoveSpeed = 2.5f;
    }
}
