using Nikse.SubtitleEdit.Core.Common;
using Nikse.SubtitleEdit.Core.Forms.FixCommonErrors;

namespace LibSETests.Forms.FixCommonErrors;

public class FixKoreanCommonTyposTest
{
    [Theory]
    [InlineData("ko", "그떄 안됬어.", "그때 안됐어.")]
    [InlineData("ko", "뺴고 첫쨰 꺠기", "빼고 첫째 깨기")]
    [InlineData("ko", "하곘어. 헀어. 넀어. 선생님꼐.", "하겠어. 했어. 냈어. 선생님께.")]
    [InlineData("ko", "걔, 얘, 쟤, 예기하지 못했다.", "걔, 얘, 쟤, 예기하지 못했다.")]
    [InlineData("en", "그떄 안됬어.", "그떄 안됬어.")]
    public void Fix_OnlyReplacesKnownTyposInKorean(string language, string input, string expected)
    {
        var subtitle = new Subtitle();
        subtitle.Paragraphs.Add(new Paragraph(input, 0, 2000));

        var rule = new FixKoreanCommonTypos();
        var callbacks = new EmptyFixCallback { Language = language };
        rule.Fix(subtitle, callbacks);
        Assert.Equal(expected, subtitle.Paragraphs[0].Text);

        rule.Fix(subtitle, callbacks);
        Assert.Equal(expected, subtitle.Paragraphs[0].Text);
    }
}
