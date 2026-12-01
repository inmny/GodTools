using GodTools.Abstract;
using UnityEngine;

namespace GodTools.Libraries;

public class Tooltips : ExtendLibrary<TooltipAsset, Tooltips>
{
    internal const string TextTooltip = "inmny.godtools.text_tooltip";

    internal static void ShowText(GameObject target, string title, string description = null) =>
        Tooltip.show(target, TextTooltip, new TooltipData { tip_name = title, tip_description = description });

    protected override void OnInit() => Add(new TooltipAsset
    {
        id = TextTooltip,
        callback = (tooltip, _, data) =>
        {
            tooltip.name.text = data.tip_name ?? "";
            tooltip.setDescription(data.tip_description ?? "");
        }
    });
}
