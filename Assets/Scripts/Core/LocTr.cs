// 한국어 글자를 열쇠로 써서 번역을 찾아 주는 도우미
// 번역표에 "ko:한국어" 줄이 있으면 영어를, 없으면 원래 글자를 돌려준다
public static class LocTr
{
    // 짧은 이름이나 설명용 : 글자 자체가 열쇠
    public static string Of(string ko)
    {
        if (string.IsNullOrEmpty(ko)) return ko;

        string trimmed = ko.Trim();
        string key = "ko:" + trimmed;
        string value = Loc.Get(key);

        return value == key ? ko : value;
    }

    // 긴 글(이야기 등)용 : 따로 정한 열쇠를 쓴다
    public static string Of(string ko, string key)
    {
        string value = Loc.Get(key);
        return value == key ? ko : value;
    }
}
