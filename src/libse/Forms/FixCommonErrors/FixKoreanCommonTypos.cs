using Nikse.SubtitleEdit.Core.Common;
using Nikse.SubtitleEdit.Core.Interfaces;

namespace Nikse.SubtitleEdit.Core.Forms.FixCommonErrors
{
    public class FixKoreanCommonTypos : IFixCommonError
    {
        public string FixAction { get; set; } = "Fix common Korean typos";

        public void Fix(Subtitle subtitle, IFixCallbacks callbacks)
        {
            if (callbacks.Language != "ko")
            {
                return;
            }

            var fixCount = 0;
            foreach (var paragraph in subtitle.Paragraphs)
            {
                var before = paragraph.Text;
                // Only unambiguous syllable pairs, not general vowel or spelling rules.
                var after = before.Replace('됬', '됐')
                    .Replace('뺴', '빼')
                    .Replace('쨰', '째')
                    .Replace('떄', '때')
                    .Replace('꺠', '깨')
                    .Replace('곘', '겠')
                    .Replace('헀', '했')
                    .Replace('넀', '냈')
                    .Replace('꼐', '께');

                if (before == after || !callbacks.AllowFix(paragraph, FixAction))
                {
                    continue;
                }

                paragraph.Text = after;
                callbacks.AddFixToListView(paragraph, FixAction, before, after);
                fixCount++;
            }

            callbacks.UpdateFixStatus(fixCount, FixAction);
        }
    }
}
