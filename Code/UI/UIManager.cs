using GodTools.Abstract;
using GodTools.Libraries;

namespace GodTools.UI;

[Dependency(typeof(GodPowers), typeof(Features.Rankings.BuiltInRankings))]
internal class UIManager : IManager
{
    public void Initialize()
    {
#if ENABLE_SPRITE_EDITOR
        WindowCreatureSpriteEditor.CreateWindow(nameof(WindowCreatureSpriteEditor), "window_creature_sprite_editor");
#endif
        WindowCreatureDataEditor.CreateAndInit(nameof(WindowCreatureDataEditor), pSize: new(300, 250));
        WindowCreatureSearch.CreateWindow(nameof(WindowCreatureSearch), "window_creature_search");
        WindowCreatureTitleEditor.CreateWindow(nameof(WindowCreatureTitleEditor), "window_creature_title_editor");
        WindowCreatureSavedList.CreateAndInit(nameof(WindowCreatureSavedList), pSize: new(352, 275));
        WindowSocializeTopicEditor.CreateWindow(nameof(WindowSocializeTopicEditor), "window_socialize_topic_editor");
        WindowPrinterEditor.CreateAndInit(nameof(WindowPrinterEditor), pSize: new(454, 275));
        WindowRankings.CreateAndInit(nameof(WindowRankings));
        WindowDetailedHistory.CreateAndInit(nameof(WindowDetailedHistory), pSize: new(534, 275));
        WindowWorldScript.CreateAndInit(nameof(WindowWorldScript));
        CanvasCreatureTitle.Init();
    }
}
