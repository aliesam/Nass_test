namespace NASS_BackEnd
{
    public class _RevokedTokenStore
    {
        private static readonly HashSet<string> _revokedTokens = new();

        public static Task<bool> IsRevokedAsync(string jti)
        {
            return Task.FromResult(_revokedTokens.Contains(jti));
        }

        public static Task RevokeAsync(string jti)
        {
            _revokedTokens.Add(jti);
            return Task.CompletedTask;
        }
    }
}
