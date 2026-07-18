using System;
using System.Globalization;

namespace WavEditor
{
    /// <summary>
    /// アプリケーションの表示言語
    /// </summary>
    public enum AppLanguage
    {
        Japanese,
        English
    }

    /// <summary>
    /// 日本語・英語の多言語文字列を一元管理するクラス
    /// </summary>
    public static class LanguageManager
    {
        /// <summary>
        /// 現在設定されている言語
        /// </summary>
        public static AppLanguage CurrentLanguage { get; set; }

        static LanguageManager()
        {
            // 初期状態はマシンのロケールを見て判定 (日本なら日本語、その他は英語)
            string culture = CultureInfo.CurrentUICulture.Name;
            if (culture.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
            {
                CurrentLanguage = AppLanguage.Japanese;
            }
            else
            {
                CurrentLanguage = AppLanguage.English;
            }
        }

        /// <summary>
        /// 現在の言語設定に応じた文字列を取得します
        /// </summary>
        /// <param name="ja">日本語の文字列</param>
        /// <param name="en">英語の文字列</param>
        /// <returns>設定に適合する言語の文字列</returns>
        public static string GetString(string ja, string en)
        {
            return CurrentLanguage == AppLanguage.Japanese ? ja : en;
        }
    }
}
