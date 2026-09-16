using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace _TERM_.Tests
{
    static partial class TestCommands
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OnAfterSceneLoad()
        {
            TermServer.root_namespace.AddCommand("echo", static context =>
            {
                if (context.Reader.TryRead(out string output))
                {
                    context.EnqueueArg(output);
                    return CmdExecution.Function(static context => context.DequeueArg<string>());
                }

                context.Reader.Error($"expected argument");
                return null;
            });

            TermServer.root_namespace.AddCommand("test_options", static context =>
            {
                if (context.TryReadOptions(
                    input: new(
                        "non-interactive",
                        ('f', "force"),
                        ('p', "Path", reader =>
                        {
                            reader.TryRead(out string path);
                            if (reader.IsOnCompletion())
                                reader.AddCompletions(path, "path1/path2/path3", "chemin1/chemin2");
                            return path;
                        }
                )
                )
                    ) > 0)
                    return CmdExecution.Function(function: static context =>
                    {
                        StringBuilder sb = new();
                        foreach (var pair in context.dict_options)
                            sb.AppendLine($"{pair.Key}: '{pair.Value}'");
                        return sb.TroncatedForLog();
                    });
                return null;
            });

            TermServer.root_namespace.AddCommand("wait_seconds", static context =>
            {
                if (!context.Reader.TryRead(out string output) || !float.TryParse(output, out float seconds))
                    seconds = 0;
                context.EnqueueArg(seconds);

                return CmdExecution.Routine(ERoutine);
                static IEnumerator<CmdStep> ERoutine(CmdContext context)
                {
                    float timer = 0;
                    float seconds = context.DequeueArg<float>();
                    while (timer < seconds)
                    {
                        timer += Time.unscaledDeltaTime;
                        yield return default;
                    }
                }
            });

            TermServer.root_namespace.AddCommand("wait_1second", static context =>
            {
                return CmdExecution.Routine(ERoutine);
                static IEnumerator<CmdStep> ERoutine(CmdContext context)
                {
                    float timer = 0;
                    while (timer < 1)
                    {
                        timer += Time.unscaledDeltaTime;
                        yield return default;
                    }
                }
            });

            TermServer.root_namespace.AddCommand("prompt_test", static context =>
            {
                return CmdExecution.Routine(ERoutine);
                static IEnumerator<CmdStep> ERoutine(CmdContext context)
                {
                    yield return CmdStep.Prompt("name: ", static reader =>
                    {
                        reader.TryRead(out string arg);
                        if (reader.IsOnCompletion())
                            reader.AddCompletions(arg, "Josué", "Devante", "ShittyG");
                        else
                        {
                            reader.TryRead(out arg);
                            if (reader.IsOnCompletion())
                                reader.AddCompletions(arg, "Jamaguil", "Diesel-Vincock");
                        }
                    });

                    context.Reader.TryRead(out string name1);
                    context.Reader.TryRead(out string name2);

                    yield return CmdStep.Prompt("colors: ", static reader =>
                    {
                        reader.TryRead(out var arg);
                        if (reader.IsOnCompletion())
                            reader.AddCompletions(arg, "bleu", "jaune", "rouge", "vert");
                    });

                    context.Reader.TryRead(out string color);

                    yield return CmdStep.Result($"Salut {name1} {name2}, ta couleur préférée est {color}.");
                }
            });

            TermServer.root_namespace.AddNamespace("ns1").AddNamespace("ns2").AddNamespace("ns3").AddCommand(
                name: "test",
                execution: static context =>
                {
                    context.Reader.TryRead(out string output);
                    context.EnqueueArg(output);
                    return CmdExecution.Function(static context => context.DequeueArg<string>());
                }
            );
        }
    }
}
