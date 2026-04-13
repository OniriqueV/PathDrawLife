using System;
using UnityEngine;

[Serializable]
public class LifeStats
{
    [Range(0, 100)] public int caring   = 0;
    [Range(0, 100)] public int logic    = 0;
    [Range(0, 100)] public int brave    = 0;
    [Range(0, 100)] public int creative = 0;
    [Range(0, 100)] public int social   = 0;
    [Range(0, 100)] public int stress   = 0;

    public void Apply(StatDelta delta)
    {
        caring   = Mathf.Clamp(caring   + delta.caring,   0, 100);
        logic    = Mathf.Clamp(logic    + delta.logic,    0, 100);
        brave    = Mathf.Clamp(brave    + delta.brave,    0, 100);
        creative = Mathf.Clamp(creative + delta.creative, 0, 100);
        social   = Mathf.Clamp(social   + delta.social,   0, 100);
        stress   = Mathf.Clamp(stress   + delta.stress,   0, 100);
    }

    public (string name, int value)[] GetTop3()
    {
        var all = new (string, int)[]
        {
            ("Caring",   caring),
            ("Logic",    logic),
            ("Brave",    brave),
            ("Creative", creative),
            ("Social",   social),
        };

        var touched = Array.FindAll(all, x => x.Item2 > 0);

        if (touched.Length == 0)
            return new[] { ("--", 0), ("--", 0), ("--", 0) };

        Array.Sort(touched, (a, b) => b.Item2.CompareTo(a.Item2));

        var result = new (string, int)[3];
        for (int i = 0; i < 3; i++)
            result[i] = i < touched.Length ? touched[i] : ("--", 0);

        return result;
    }

    public string GenerateDescription()
    {
        var top = GetTop3();

        // Nếu chưa có stat nào
        if (top[0].name == "--")
            return "Hành trình của bạn vừa bắt đầu...";

        string t1 = top[0].name;
        string t2 = top[1].name != "--" ? top[1].name : "";

        if (t1 == "Caring"   && t2 == "Creative") return "Bạn là người sống giàu cảm xúc, thích sáng tạo và luôn quan tâm đến người khác.";
        if (t1 == "Caring"   && t2 == "Social")   return "Bạn ấm áp và hòa đồng — ai cũng muốn có bạn bên cạnh.";
        if (t1 == "Logic"    && t2 == "Creative") return "Bạn kết hợp tư duy sắc bén với trí tưởng tượng phong phú — một nhà phát minh tiềm năng.";
        if (t1 == "Logic"    && t2 == "Social")   return "Bạn vừa thông minh vừa biết cách làm việc với người khác — nhà lãnh đạo tương lai.";
        if (t1 == "Brave"    && t2 == "Social")   return "Bạn dũng cảm và năng động, không ngại thử thách mới.";
        if (t1 == "Brave"    && t2 == "Creative") return "Bạn có chút nổi loạn, thích sáng tạo và không sợ khác biệt.";
        if (t1 == "Creative" && t2 == "Social")   return "Bạn là linh hồn của mọi buổi tụ họp — sáng tạo và cuốn hút.";
        if (t1 == "Social"   && t2 == "Brave")    return "Bạn hướng ngoại và can đảm — luôn là người đi đầu.";

        return t1 switch
        {
            "Caring"   => "Bạn là người sống bằng trái tim — ấm áp và chân thành.",
            "Logic"    => "Bạn là người của lý trí — luôn phân tích trước khi hành động.",
            "Brave"    => "Bạn là người dũng cảm — không ngại bước vào vùng chưa biết.",
            "Creative" => "Bạn là người sáng tạo — thế giới trong mắt bạn luôn đẹp hơn.",
            "Social"   => "Bạn là người của cộng đồng — năng lượng bạn truyền cho người khác là vô giá.",
            _          => "Bạn là một người độc đáo theo cách riêng của mình."
        };
    }
}

[Serializable]
public class StatDelta
{
    public int caring;
    public int logic;
    public int brave;
    public int creative;
    public int social;
    public int stress;

    public StatDelta() {}

    public StatDelta(int caring=0, int logic=0, int brave=0,
                     int creative=0, int social=0, int stress=0)
    {
        this.caring   = caring;
        this.logic    = logic;
        this.brave    = brave;
        this.creative = creative;
        this.social   = social;
        this.stress   = stress;
    }
}