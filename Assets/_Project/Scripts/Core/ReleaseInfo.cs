namespace ZooChaos.Core
{
    /// <summary>
    /// Store-facing build identity shared by the editor build tools and runtime UI.
    /// Bump <see cref="Version"/> and <see cref="AndroidVersionCode"/> together for
    /// every Google Play upload; the version code must always increase.
    /// </summary>
    public static class ReleaseInfo
    {
        public const string Version = "1.1.0";
        public const int AndroidVersionCode = 2;
        public const int AndroidTargetSdk = 36;
        public const int AndroidMinSdk = 26;
        public const string AndroidPackageName = "com.zoochaos.monkeyprank";
        public const string ProductName = "Monkey Prank in the Zoo";
        public const string CompanyName = "Monkey Prank Studio";
    }
}
