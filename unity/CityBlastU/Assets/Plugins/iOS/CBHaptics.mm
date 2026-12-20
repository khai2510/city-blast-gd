// U-109: native taps for WebHaptics (Assets/Scripts/Haptics.cs), the same generators @capacitor/haptics uses on iOS
// (the web's "simple" route): impact LIGHT / MEDIUM / HEAVY, selection, notification SUCCESS / WARNING.
// Generators are made once and kept (prepared again after each tap so the next one has no lag). No retain / release
// calls: valid with or without ARC. Called by Unity on the main thread.
#import <UIKit/UIKit.h>

static UIImpactFeedbackGenerator *cbImp[3];
static UISelectionFeedbackGenerator *cbSel;
static UINotificationFeedbackGenerator *cbNote;

extern "C" {

void cbHapImpact(int style)
{
    if (style < 0 || style > 2) return;
    if (cbImp[style] == nil)
    {
        UIImpactFeedbackStyle st = style == 0 ? UIImpactFeedbackStyleLight : style == 1 ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleHeavy;
        cbImp[style] = [[UIImpactFeedbackGenerator alloc] initWithStyle:st];
    }
    [cbImp[style] impactOccurred];
    [cbImp[style] prepare];
}

void cbHapSelection(void)
{
    if (cbSel == nil) cbSel = [[UISelectionFeedbackGenerator alloc] init];
    [cbSel selectionChanged];
    [cbSel prepare];
}

void cbHapNotify(int type)
{
    if (cbNote == nil) cbNote = [[UINotificationFeedbackGenerator alloc] init];
    [cbNote notificationOccurred:(type == 1 ? UINotificationFeedbackTypeWarning : UINotificationFeedbackTypeSuccess)];
    [cbNote prepare];
}

}
