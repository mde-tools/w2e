using System.Globalization;

namespace w2e
{
    /// <summary>
    /// UI表示文字列を提供するクラス
    /// </summary>
    /// <remarks>
    /// 日本語環境で起動した時は日本語、それ以外の環境では英語の文字列を返す
    /// </remarks>
    public static class Loc
    {
        /// <summary>
        /// 日本語環境か否か
        /// </summary>
        public static bool IsJapanese { get; } = ( "ja" == CultureInfo.CurrentUICulture.TwoLetterISOLanguageName );

        private static string T( string a_ja, string a_en ) { return IsJapanese ? a_ja : a_en; }

        /* メニュー */
        public static string MenuFile { get { return T( "ファイル(_F)", "_File" ); } }
        public static string MenuExit { get { return T( "終了(X)", "E_xit" ); } }
        public static string MenuAbout { get { return T( "バージョン情報(A)", "_About" ); } }

        /* ラベル・ボタン */
        public static string LabelWordFile { get { return T( "Wordファイルを指定", "Select Word file" ); } }
        public static string LabelOutputFormat { get { return T( "出力フォーマットを選択", "Select output format" ); } }
        public static string SplitFiles { get { return T( "章別ファイル", "Split by chapter" ); } }
        public static string SingleFile { get { return T( "単一ファイル", "Single file" ); } }
        public static string SingleFileToolTip { get { return T( "章別にファイルを分割せず、Wordの見出し階層を維持した1つのMarkDownファイルに出力します", "Write one Markdown file that keeps the Word heading hierarchy instead of one file per chapter" ); } }
        public static string CheckShowImage { get { return T( "画像を表示する", "Show images" ); } }
        public static string CheckListNumber { get { return T( "箇条書き番号", "List numbers" ); } }
        public static string CheckIgnoreTab { get { return T( "タブを無視する", "Ignore tabs" ); } }
        public static string ButtonConvert { get { return T( "変換実行", "Convert" ); } }
        public static string ButtonCancel { get { return T( "処理中断", "Cancel" ); } }

        /* ダイアログ・ログ・進捗 */
        public static string OpenFileFilter { get { return T( "Word文書 (*.docx)|*.docx|すべてのファイル (*.*)|*.*", "Word documents (*.docx)|*.docx|All files (*.*)|*.*" ); } }
        public static string LogReadingWord { get { return T( "Wordファイル読込中...", "Reading Word file..." ); } }
        public static string LogCanceled { get { return T( "===== 処理中断 =====", "===== Canceled =====" ); } }
        public static string LogCompleted { get { return T( "===== 変換完了 =====", "===== Conversion complete =====" ); } }
        public static string ProgressDone { get { return T( "完了", "Done" ); } }
        public static string ErrorOccurred { get { return T( "エラーが発生しました", "An error occurred" ); } }

        /* 出力ファイル内の名称 */
        public static string TopFileName { get { return T( "0 トップ.md", "0 Top.md" ); } }
        public static string TopSheetName { get { return T( "トップ", "Top" ); } }
    }
}
