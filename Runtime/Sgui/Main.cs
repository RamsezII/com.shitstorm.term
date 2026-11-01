using _SGUI_;
using TMPro;
using UnityEngine;

namespace _TERM_.Sgui
{
    public static partial class Main
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void InitSguiRuntimeSettings()
        {
            OSView.onRuntimeSettingsPrompt.Add(new(), window =>
            {
                window.SetDialogButtons(SguiCancelTypes.Off, SguiConfirmTypes.Ok);

                if (TermServer.instance != null)
                {
                    var field_cmd = window.AddButton<SguiCustom_InputField>();
                    field_cmd.trad_label.SetText($"{nameof(TermServer.port_cmd)}:");
                    field_cmd.input_field.text = TermServer.instance.port_cmd.ToString();
                    var field_log = window.AddButton<SguiCustom_InputField>();
                    field_log.trad_label.SetText($"{nameof(TermServer.port_log)}:");
                    field_log.input_field.text = TermServer.instance.port_log.ToString();

                    field_cmd.input_field.contentType = field_log.input_field.contentType = TMP_InputField.ContentType.IntegerNumber;
                    field_cmd.input_field.readOnly = field_log.input_field.readOnly = true;
                }
            });
        }
    }
}