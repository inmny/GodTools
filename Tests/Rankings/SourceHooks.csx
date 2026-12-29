// Run in a disposable game with GodTools, without any provider mods.
using System;
using System.Collections.Generic;
using System.Linq;
using GodTools.Features.Rankings;
using GodTools.UI;
using NeoModLoader;
using UnityEngine;
using UnityEngine.UI;

void Check(bool value, string error)
{
    if (!value) throw new Exception(error);
}

Check(!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CHINESENAME_DEV_RUN")) ||
      Application.persistentDataPath.Contains("godtools-review") ||
      Application.persistentDataPath.Contains("cultiway-dev"), "Use an isolated WorldBox profile.");
Check(!WorldBoxMod.LoadedMods.Any(m => m.GetDeclaration().UID == "CHINESENAME"), "Requires GodTools alone");
while (SmoothLoader.isLoading() || World.world == null) await Game.NextFrame();
Config.paused = true;
var id = "test:portraits-" + Guid.NewGuid().ToString("N");
var title = "印章回调验收";
var active = new HashSet<Image>();
int prepared = 0, bound = 0, released = 0;
var sprite = SpriteTextureLoader.getSprite("ui/Icons/iconFamilyList");
Check(sprite != null, "Missing test sprite");
Check(RankingRegistry.RegisterSource(new RankingSource<int>
{
    ID = id, Read = () => Enumerable.Range(1, 100),
    Key = n => n.ToString(), Name = n => "成员" + n,
    PrepareRows = context =>
    {
        Check(context.BoardID == id && context.Conditions.Count == 0 && context.DisplayConditions.Count == 0,
            "Unexpected query context");
        prepared++;
        return key => int.Parse(key) % 2 == 1;
    },
    BindPortrait = (key, image) =>
    {
        Check(int.Parse(key) % 2 == 1 && active.Add(image), "Incorrect scope or unreleased portrait");
        image.sprite = sprite;
        bound++;
    },
    UnbindPortrait = image =>
    {
        Check(active.Remove(image), "Released an unbound portrait");
        image.sprite = null;
        released++;
    }
}), "Register source");
Check(RankingRegistry.RegisterField(id, new RankingField<int>
{
    ID = "value", Name = "点数", Kind = RankingFieldKind.Integer, Read = n => RankingValue.Integer(n)
}), "Register field");
Check(RankingRegistry.RegisterBoard(new RankingBoard
{
    ID = id, SourceID = id, Name = title, Columns = new[] { "value" }, DefaultSort = "value",
    RowLayout = new RankingRowLayout { ShowPortraitFrame = false }
}), "Register board");
ScrollWindow.showWindow("WindowRankings", pSkipAnimation:true);
for (int i=0; i<15; i++) await Game.NextFrame();
var window = WindowRankings.Instance;
var nav = window.GetComponentsInChildren<ScrollRect>().Single(t => t.name=="RankingNavigation");
void Select(string name) => nav.GetComponentsInChildren<Button>().Single(t=>t.name==name).onClick.Invoke();
Check(!nav.GetComponentsInChildren<Button>().Any(t => t.name=="姓氏榜" || t.name=="天下同名榜"),
    "Missing provider should not contribute boards");
Select(title);
for (int i=0; i<10; i++) await Game.NextFrame();
Check(prepared > 0 && active.Count > 0 && active.Count < 50, "Expected lazy visible portraits");
Check(active.All(img => img.sprite == sprite && img.enabled && !img.transform.parent.GetComponent<Image>().enabled),
    "Unexpected sprite or frame");
Check(window.GetComponentsInChildren<Button>().Any(t=>t.name=="成员99") &&
    !window.GetComponentsInChildren<Button>().Any(t=>t.name=="成员100"), "Scope before sorting");
Select("人物榜");
for (int i=0; i<10; i++) await Game.NextFrame();
Check(active.Count == 0 && released == bound, "Leaked bindings after switching boards");
Select(title);
for (int i=0; i<10; i++) await Game.NextFrame();
Check(active.Count > 0, "Expected fresh bindings");
ScrollWindow.hideAllEvent(pWithAnimation:false);
for (int i=0; i<12; i++) await Game.NextFrame();
Check(active.Count == 0 && released == bound, "Leaked bindings after closing");
return new { prepared, bound, released };
